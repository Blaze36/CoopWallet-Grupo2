param(
    [string]$SdkRoot = 'D:\AndroidSdk',
    [string]$AvdName = 'CoopWallet_API30',
    [string]$ApkPath = (Join-Path $PSScriptRoot '..\deliverables\CoopWallet-v1.0.0.apk'),
    [string]$EvidenceDirectory = (Join-Path $PSScriptRoot '..\docs\evidence'),
    [int]$TimeoutSeconds = 90
)

$ErrorActionPreference = 'Stop'
$adb = Join-Path $SdkRoot 'platform-tools\adb.exe'
$emulator = Join-Path $SdkRoot 'emulator\emulator.exe'
$package = 'com.coopwallet.app'
New-Item -ItemType Directory -Force -Path $EvidenceDirectory | Out-Null
$uiFile = Join-Path $env:TEMP 'coopwallet-ui.xml'
$remoteUi = '/sdcard/coopwallet-ui.xml'

function Invoke-Adb([string[]]$Arguments) {
    & $adb @Arguments
    if ($LASTEXITCODE -ne 0) { throw "adb falló: $($Arguments -join ' ')" }
}

function Wait-Boot {
    Invoke-Adb @('wait-for-device')
    $deadline = (Get-Date).AddMinutes(4)
    do {
        $boot = (& $adb shell getprop sys.boot_completed 2>$null | Out-String).Trim()
        if ($boot -eq '1') { return }
        Start-Sleep -Seconds 2
    } while ((Get-Date) -lt $deadline)
    throw 'El emulador no terminó de arrancar.'
}

function Get-Ui {
    Invoke-Adb @('shell', 'uiautomator', 'dump', $remoteUi) | Out-Null
    Invoke-Adb @('pull', $remoteUi, $uiFile) | Out-Null
    return [xml](Get-Content -LiteralPath $uiFile -Raw)
}

function Find-Node([xml]$Xml, [string]$ResourceId, [string]$Text) {
    foreach ($node in $Xml.GetElementsByTagName('node')) {
        $id = $node.GetAttribute('resource-id')
        $value = $node.GetAttribute('text')
        if (($ResourceId -and $id -eq $ResourceId) -or ($Text -and $value -match [regex]::Escape($Text))) {
            return $node
        }
    }
    return $null
}

function Get-Center([System.Xml.XmlElement]$Node) {
    if ($null -eq $Node) { throw 'Elemento no encontrado.' }
    $match = [regex]::Match($Node.GetAttribute('bounds'), '\[(\d+),(\d+)\]\[(\d+),(\d+)\]')
    if (-not $match.Success) { throw 'Coordenadas inválidas.' }
    return @([int](([int]$match.Groups[1].Value + [int]$match.Groups[3].Value) / 2),
             [int](([int]$match.Groups[2].Value + [int]$match.Groups[4].Value) / 2))
}

function Tap-Node($Node) { $p = Get-Center $Node; Invoke-Adb @('shell', 'input', 'tap', "$($p[0])", "$($p[1])") }

function Wait-Node([string]$ResourceId, [string]$Text) {
    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    do {
        $xml = Get-Ui
        $node = Find-Node $xml $ResourceId $Text
        if ($null -ne $node) { return $node }
        Start-Sleep -Milliseconds 500
    } while ((Get-Date) -lt $deadline)
    throw "No apareció el elemento: $ResourceId $Text"
}

function Enter-Text([string]$ResourceId, [string]$Text) {
    $node = Wait-Node -ResourceId $ResourceId
    Tap-Node $node
    $escaped = $Text.Replace(' ', '%s').Replace("'", "\\'")
    Invoke-Adb @('shell', 'input', 'text', $escaped)
}

function Capture([string]$Name) {
    $remote = "/sdcard/$Name"
    $local = Join-Path $EvidenceDirectory $Name
    Invoke-Adb @('shell', 'screencap', '-p', $remote) | Out-Null
    Invoke-Adb @('pull', $remote, $local) | Out-Null
    Write-Host "Captura: $local"
}

function Login([string]$Email, [string]$Password) {
    Invoke-Adb @('shell', 'pm', 'clear', $package) | Out-Null
    Invoke-Adb @('shell', 'am', 'start', '-n', "$package/.ui.splash.SplashActivity") | Out-Null
    Enter-Text -ResourceId "$package:id/email" -Text $Email
    Enter-Text -ResourceId "$package:id/password" -Text $Password
    Tap-Node (Wait-Node -ResourceId "$package:id/loginButton")
    Wait-Node -ResourceId "$package:id/greeting" | Out-Null
    Start-Sleep -Seconds 2
}

if (-not (Test-Path $ApkPath)) { throw "No existe el APK: $ApkPath" }
if (-not (Test-Path $emulator)) { throw "No existe el emulador: $emulator" }

$devices = (& $adb devices | Out-String)
if ($devices -notmatch 'emulator-\d+\s+device') {
    Start-Process -FilePath $emulator -ArgumentList @('-avd', $AvdName, '-no-window', '-no-audio', '-no-boot-anim', '-no-snapshot', '-gpu', 'swiftshader_indirect') | Out-Null
}
Wait-Boot
Invoke-Adb @('shell', 'settings', 'put', 'global', 'window_animation_scale', '0') | Out-Null
Invoke-Adb @('shell', 'settings', 'put', 'global', 'transition_animation_scale', '0') | Out-Null
Invoke-Adb @('shell', 'settings', 'put', 'global', 'animator_duration_scale', '0') | Out-Null
Invoke-Adb @('install', '-r', $ApkPath) | Out-Null

$remoteVideo = '/sdcard/coopwallet-demo.mp4'
Invoke-Adb @('shell', 'rm', '-f', $remoteVideo) | Out-Null
Start-Process -FilePath $adb -ArgumentList @('shell', 'screenrecord', '--time-limit', '300', '--bit-rate', '2000000', $remoteVideo) -WindowStyle Hidden | Out-Null
Start-Sleep -Seconds 2

try {
    Login 'socio@coopwallet.test' 'Socio123!'
    Capture '01-inicio-socio.png'

    Tap-Node (Wait-Node -ResourceId "$package:id/actionTransfer")
    Enter-Text -ResourceId "$package:id/destination" -Text '001-000002'
    Enter-Text -ResourceId "$package:id/amount" -Text '25'
    Tap-Node (Wait-Node -ResourceId "$package:id/requestOtpButton")
    $otpNode = Wait-Node -ResourceId "$package:id/otp"
    $xml = Get-Ui
    $messageNode = Find-Node $xml "$package:id/otpMessage"
    $message = if ($messageNode) { $messageNode.GetAttribute('text') } else { '' }
    $otpMatch = [regex]::Match($message, '(\d{6})')
    if (-not $otpMatch.Success) { throw "No se encontró el OTP de demostración en pantalla: $message" }
    $otp = $otpMatch.Groups[1].Value
    Tap-Node $otpNode
    Invoke-Adb @('shell', 'input', 'text', $otp)
    Capture '02-transferencia-otp.png'
    Tap-Node (Wait-Node -ResourceId "$package:id/confirmButton")
    Tap-Node (Wait-Node -Text 'Confirmar transferencia')
    Wait-Node -ResourceId "$package:id/successCard" | Out-Null
    Start-Sleep -Seconds 2
    Capture '03-transferencia-completada.png'

    Tap-Node (Wait-Node -ResourceId "$package:id/historyButton")
    Wait-Node -ResourceId "$package:id/recycler" | Out-Null
    Start-Sleep -Seconds 2
    Capture '04-historial.png'

    Invoke-Adb @('shell', 'input', 'keyevent', '4') | Out-Null
    Start-Sleep -Seconds 1
    Tap-Node (Wait-Node -ResourceId "$package:id/actionLoans")
    Enter-Text -ResourceId "$package:id/amount" -Text '5000'
    Tap-Node (Wait-Node -ResourceId "$package:id/simulateButton")
    Wait-Node -ResourceId "$package:id/monthlyPayment" | Out-Null
    Start-Sleep -Seconds 2
    Capture '05-simulador-prestamo.png'
    Tap-Node (Wait-Node -ResourceId "$package:id/requestButton")
    Start-Sleep -Seconds 3
    Tap-Node (Wait-Node -ResourceId "$package:id/requestsButton")
    Wait-Node -ResourceId "$package:id/recycler" | Out-Null
    Start-Sleep -Seconds 2
    Capture '06-solicitudes-socio.png'

    Login 'oficial@coopwallet.test' 'Oficial123!'
    Tap-Node (Wait-Node -ResourceId "$package:id/actionRequests")
    Wait-Node -ResourceId "$package:id/recycler" | Out-Null
    Start-Sleep -Seconds 2
    Capture '07-oficial-creditos.png'

    Login 'admin@coopwallet.test' 'Admin123!'
    Tap-Node (Wait-Node -ResourceId "$package:id/actionMembers")
    Wait-Node -ResourceId "$package:id/recycler" | Out-Null
    Start-Sleep -Seconds 2
    Capture '08-administrador.png'
} finally {
    Start-Sleep -Seconds 3
    & $adb shell pkill -INT screenrecord 2>$null | Out-Null
    Start-Sleep -Seconds 3
    Invoke-Adb @('pull', $remoteVideo, (Join-Path $EvidenceDirectory 'CoopWallet-demo raw.mp4')) | Out-Null
}

Write-Host "Evidencia completa en $EvidenceDirectory"
