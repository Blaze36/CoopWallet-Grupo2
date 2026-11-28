param(
    [string]$Root = (Split-Path $PSScriptRoot -Parent),
    [string]$Version = '1.0.0'
)

$ErrorActionPreference = 'Stop'
$delivery = Join-Path $Root 'deliverables'
New-Item -ItemType Directory -Force -Path $delivery | Out-Null

function Copy-One([string]$SourcePattern, [string]$DestinationName) {
    $source = Get-ChildItem $SourcePattern -File -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if (-not $source) { Write-Warning "No se encontró: $SourcePattern"; return }
    Copy-Item $source.FullName (Join-Path $delivery $DestinationName) -Force
    Write-Host "Copiado: $DestinationName"
}

Copy-One (Join-Path $Root 'mobile\app\build\outputs\apk\release\*.apk') "CoopWallet-v$Version.apk"
Copy-One (Join-Path $Root 'mobile\app\build\outputs\bundle\release\*.aab') "CoopWallet-v$Version.aab"
Copy-One (Join-Path $Root 'docs\*Informe*.pdf') 'CoopWallet-Informe-Tecnico.pdf'
Copy-One (Join-Path $Root 'docs\*Informe*.docx') 'CoopWallet-Informe-Tecnico.docx'
Copy-One (Join-Path $Root 'docs\*.pptx') 'CoopWallet-Presentacion.pptx'

$apk = Join-Path $delivery "CoopWallet-v$Version.apk"
if (Test-Path $apk) {
    $test = Join-Path $delivery 'apk-signing.txt'
    $apksigner = Get-ChildItem "$env:LOCALAPPDATA\Android\Sdk\build-tools\*\apksigner.bat" -ErrorAction SilentlyContinue |
        Sort-Object { [version]($_.Directory.Name -replace '[^\d.]','') } -Descending | Select-Object -First 1
    if ($apksigner) {
        & $apksigner.FullName verify --verbose --print-certs $apk | Set-Content $test -Encoding UTF8
    } else {
        'No se encontró apksigner. Verifica la firma con Android SDK Build Tools.' | Set-Content $test -Encoding UTF8
    }
}

Get-ChildItem $delivery -File | Where-Object { $_.Name -notin @('SHA256SUMS.txt', 'CoopWallet-Entrega.zip') } |
    Get-FileHash -Algorithm SHA256 |
    ForEach-Object { "$($_.Hash.ToLower())  $($_.Path | Split-Path -Leaf)" } |
    Set-Content (Join-Path $delivery 'SHA256SUMS.txt') -Encoding ASCII

$zip = Join-Path $delivery 'CoopWallet-Entrega.zip'
if (Test-Path $zip) { Remove-Item $zip -Force }
Compress-Archive -Path (Join-Path $delivery '*') -DestinationPath $zip -Force
Write-Host "Paquete creado: $zip"
& (Join-Path $PSScriptRoot 'Verify-Delivery.ps1') -Root $Root
