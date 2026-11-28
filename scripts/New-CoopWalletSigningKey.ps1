param(
    [string]$KeytoolPath = 'keytool',
    [string]$OutputDirectory = (Join-Path $PSScriptRoot '..\signing')
)

$ErrorActionPreference = 'Stop'
New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null
$keystore = Join-Path $OutputDirectory 'coopwallet-upload.jks'
$envFile = Join-Path $OutputDirectory 'local-signing.env'

if (Test-Path $keystore) {
    throw "Ya existe $keystore. No se sobrescribirá la clave de firma."
}

$bytes = New-Object byte[] 36
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
try { $rng.GetBytes($bytes) } finally { $rng.Dispose() }
$password = 'Cw!' + [Convert]::ToBase64String($bytes).Replace('+', 'a').Replace('/', 'b').TrimEnd('=')

& $KeytoolPath -genkeypair `
    -keystore $keystore `
    -storetype JKS `
    -alias coopwallet-upload `
    -keyalg RSA `
    -keysize 4096 `
    -validity 10000 `
    -storepass $password `
    -keypass $password `
    -dname 'CN=CoopWallet Group 2, OU=Academic Project, O=Group 2, L=Honduras, C=HN' `
    -noprompt

if ($LASTEXITCODE -ne 0) { throw 'keytool no pudo crear la clave.' }

@(
    "COOPWALLET_KEYSTORE=$($keystore.Replace('\', '/'))",
    "COOPWALLET_KEYSTORE_PASSWORD=$password",
    'COOPWALLET_KEY_ALIAS=coopwallet-upload',
    "COOPWALLET_KEY_PASSWORD=$password"
) | Set-Content -Path $envFile -Encoding ASCII

Write-Host "Clave creada: $keystore"
Write-Host "Configuración local: $envFile"
Write-Host 'Guarda ambos archivos fuera del repositorio y haz una copia de seguridad. No los compartas ni los subas a GitHub.'
Write-Host 'Para habilitar Play App Signing, conserva esta clave como clave de carga.'
