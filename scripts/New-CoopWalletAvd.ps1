param(
    [string]$SdkRoot = 'D:\AndroidSdk',
    [string]$AvdName = 'CoopWallet_API30',
    [string]$SystemImage = 'system-images;android-30;google_apis;x86_64'
)

$ErrorActionPreference = 'Stop'
$env:JAVA_HOME = 'C:\Program Files\Microsoft\jdk-17.0.21.102-hotspot'
$env:Path = "$env:JAVA_HOME\bin;$env:Path"
$avdmanager = 'C:\Users\Oliver\AppData\Local\Android\Sdk\cmdline-tools\latest\bin\avdmanager.bat'
if (-not (Test-Path $avdmanager)) { throw "No se encontró avdmanager: $avdmanager" }

'no' | & $avdmanager create avd --name $AvdName --package $SystemImage --device pixel --sdk_root $SdkRoot
if ($LASTEXITCODE -ne 0) { throw 'No se pudo crear el AVD.' }
Write-Host "AVD creado: $AvdName"
