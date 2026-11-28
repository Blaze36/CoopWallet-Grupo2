param(
    [string]$OutputFile = (Join-Path $PSScriptRoot '..\.env.render')
)

$ErrorActionPreference = 'Stop'
if (Test-Path $OutputFile) { throw "Ya existe $OutputFile. No se sobrescribirán los secretos." }

$bytes = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
try { $rng.GetBytes($bytes) } finally { $rng.Dispose() }
$jwtKey = [Convert]::ToBase64String($bytes)

@(
    'ASPNETCORE_ENVIRONMENT=Production',
    'DemoMode__Enabled=true',
    "Jwt__Key=$jwtKey",
    'Jwt__Issuer=CoopWallet',
    'Jwt__Audience=CoopWalletClient',
    'Jwt__AccessTokenMinutes=15',
    'Database__Path=/tmp/coopwallet.db',
    'Seed__Enabled=true',
    'Swagger__Enabled=true',
    'Cors__AllowedOrigins__0=https://blaze36.github.io'
) | Set-Content -Path $OutputFile -Encoding ASCII

Write-Host "Secretos creados en $OutputFile"
Write-Host 'Este archivo está ignorado por Git. Carga sus valores en Render y no los publiques.'
Write-Host 'La conexión SQLite es solo para demostración: Render borra el sistema de archivos cuando el servicio gratuito se suspende.'
