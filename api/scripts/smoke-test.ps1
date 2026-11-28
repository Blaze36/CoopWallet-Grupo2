param(
    [string]$BaseUrl = "http://localhost:5080"
)

$ErrorActionPreference = "Stop"
$BaseUrl = $BaseUrl.TrimEnd('/')

function Assert-True($Condition, [string]$Message) {
    if (-not [bool]$Condition) { throw $Message }
}

function Send-Api {
    param(
        [string]$Method,
        [string]$Path,
        [string]$Token,
        [object]$Body,
        [string]$OutFile,
        [hashtable]$RequestHeaders
    )
    $headers = @{}
    if ($Token) { $headers["Authorization"] = "Bearer $Token" }
    if ($RequestHeaders) {
        foreach ($entry in $RequestHeaders.GetEnumerator()) { $headers[$entry.Key] = $entry.Value }
    }
    $parameters = @{
        Uri = "$BaseUrl$Path"
        Method = $Method
        Headers = $headers
        TimeoutSec = 30
        UseBasicParsing = $true
    }
    if ($null -ne $Body) {
        $parameters["ContentType"] = "application/json"
        $parameters["Body"] = ($Body | ConvertTo-Json -Depth 12)
    }
    if ($OutFile) { $parameters["OutFile"] = $OutFile }
    try {
        return Invoke-WebRequest @parameters
    }
    catch {
        $response = $_.Exception.Response
        $detail = if ($response) {
            $stream = $response.GetResponseStream()
            $reader = New-Object System.IO.StreamReader($stream)
            $reader.ReadToEnd()
        } else { $_.Exception.Message }
        throw "$Method $Path failed: $detail"
    }
}

Write-Host "CoopWallet mobile-compatible smoke test against $BaseUrl"
$live = (Send-Api -Method GET -Path "/health/live").Content | ConvertFrom-Json
Assert-True ($live.status -eq "Healthy") "Liveness check failed."
$ready = (Send-Api -Method GET -Path "/health/ready").Content | ConvertFrom-Json
Assert-True ($ready.status -eq "Healthy") "Readiness check failed."

$socio = (Send-Api -Method POST -Path "/api/auth/login" -Body @{ email = "socio@coopwallet.test"; password = "Socio123!" }).Content | ConvertFrom-Json
Assert-True ($socio.accessToken -and $socio.user.id) "Socio login/user mapping failed."
$accountPage = (Send-Api -Method GET -Path "/api/cuentas?pageNumber=1&pageSize=20" -Token $socio.accessToken).Content | ConvertFrom-Json
Assert-True ($accountPage.totalItems -eq 1 -and $accountPage.items.Count -eq 1) "Paginated account items alias failed."
$account = $accountPage.items[0]
Assert-True ($account.id -eq $account.numeroCuenta -and $account.tipoCuenta -eq "Ahorros") "Account aliases failed."
Write-Host "Account: $($account.numeroCuenta), balance HNL $($account.saldo)"
$movements = (Send-Api -Method GET -Path "/api/cuentas/$($account.id)/movimientos?desde=2000-01-01T00:00:00Z&hasta=2100-01-01T00:00:00Z" -Token $socio.accessToken).Content | ConvertFrom-Json
Assert-True ($movements.totalItems -ge 1) "Movement aliases failed."

$simulation = (Send-Api -Method POST -Path "/api/prestamos/simular" -Token $socio.accessToken -Body @{
    tipo = "personal"
    monto = 5000
    meses = 12
}).Content | ConvertFrom-Json
Assert-True ($simulation.comisiones -eq 0 -and $simulation.cuotaMensual -gt 0) "Loan simulation policy failed."

$otp = (Send-Api -Method POST -Path "/api/transferencias/otp" -Token $socio.accessToken -Body @{
    cuentaOrigenId = $account.id
    cuentaDestinoId = "001-000002"
    monto = 100
}).Content | ConvertFrom-Json
Assert-True ($otp.demoOtp) "DemoMode did not return a transfer OTP."
$key = "smoke-$([Guid]::NewGuid().ToString('N'))"
$transferBody = @{
    cuentaOrigenId = $account.id
    cuentaDestinoId = "001-000002"
    monto = 100
    otp = $otp.demoOtp
    idempotencyKey = $key
}
$confirm = Send-Api -Method POST -Path "/api/transferencias" -Token $socio.accessToken -Body $transferBody -RequestHeaders @{ "Idempotency-Key" = $key }
$receipt = $confirm.Content | ConvertFrom-Json
Assert-True ($receipt.reference -and $receipt.transferId -eq $otp.transferId) "Mobile transfer confirmation failed."

# Repeat the request with the same key: same receipt, no second debit.
$repeat = Send-Api -Method POST -Path "/api/transferencias" -Token $socio.accessToken -Body $transferBody -RequestHeaders @{ "Idempotency-Key" = $key }
$repeatReceipt = $repeat.Content | ConvertFrom-Json
Assert-True ($repeatReceipt.transferId -eq $receipt.transferId) "Idempotency replay failed."

$receiptPath = Join-Path ([System.IO.Path]::GetTempPath()) "CoopWallet-smoke-$($otp.transferId).pdf"
$pdf = Send-Api -Method GET -Path "/api/transferencias/$($otp.transferId)/comprobante" -Token $socio.accessToken -OutFile $receiptPath
$bytes = [System.IO.File]::ReadAllBytes($receiptPath)
Assert-True ([System.Text.Encoding]::ASCII.GetString($bytes, 0, 5) -eq "%PDF-") "PDF receipt signature is invalid."
Remove-Item -LiteralPath $receiptPath -Force
$notifications = (Send-Api -Method GET -Path "/api/notificaciones?unreadOnly=true" -Token $socio.accessToken).Content | ConvertFrom-Json
Assert-True ($notifications.totalItems -ge 1) "In-app notification alias failed."

$oficial = (Send-Api -Method POST -Path "/api/auth/login" -Body @{ email = "oficial@coopwallet.test"; password = "Oficial123!" }).Content | ConvertFrom-Json
$pending = (Send-Api -Method GET -Path "/api/prestamos/solicitudes" -Token $oficial.accessToken).Content | ConvertFrom-Json
Assert-True ($pending.totalItems -ge 1) "Officer pending-loan alias was not found."
$admin = (Send-Api -Method POST -Path "/api/auth/login" -Body @{ email = "admin@coopwallet.test"; password = "Admin123!" }).Content | ConvertFrom-Json
$socios = (Send-Api -Method GET -Path "/api/admin/socios" -Token $admin.accessToken).Content | ConvertFrom-Json
Assert-True ($socios.totalItems -ge 2) "Admin socios alias failed."
$report = (Send-Api -Method GET -Path "/api/admin/transacciones?pageSize=20" -Token $admin.accessToken).Content | ConvertFrom-Json
Assert-True ($report.totalItems -ge 1) "Transaction report alias is empty."

$refreshed = (Send-Api -Method POST -Path "/api/auth/refresh" -Body @{ token = $socio.refreshToken }).Content | ConvertFrom-Json
Assert-True ($refreshed.refreshToken -ne $socio.refreshToken) "Refresh token did not rotate."
$logout = Send-Api -Method POST -Path "/api/auth/logout" -Body @{ token = $refreshed.refreshToken }
Assert-True ($logout.StatusCode -eq 204) "Logout did not return 204."

Write-Host "PASS: mobile auth, accounts/movements, OTP transfer/idempotency, PDF, loans, notifications, admin aliases, refresh and logout." -ForegroundColor Green
