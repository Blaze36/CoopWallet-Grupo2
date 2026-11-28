param(
    [string]$Root = (Split-Path $PSScriptRoot -Parent)
)

$ErrorActionPreference = 'Stop'
$checks = [System.Collections.Generic.List[object]]::new()

function Add-Check([string]$Name, [bool]$Ok, [string]$Detail) {
    $checks.Add([pscustomobject]@{ Elemento=$Name; Correcto=$Ok; Detalle=$Detail })
}

$api = Test-Path (Join-Path $Root 'api\CoopWallet.slnx')
Add-Check 'Solución API' $api 'api/CoopWallet.slnx'

$mobile = Test-Path (Join-Path $Root 'mobile\gradlew.bat')
Add-Check 'Proyecto Android' $mobile 'mobile/gradlew.bat'

$apk = Get-ChildItem (Join-Path $Root 'deliverables\*.apk') -ErrorAction SilentlyContinue | Select-Object -First 1
Add-Check 'APK firmado' ($null -ne $apk) $(if ($apk) { "$($apk.Name), $($apk.Length) bytes" } else { 'Falta APK' })

$aab = Get-ChildItem (Join-Path $Root 'deliverables\*.aab') -ErrorAction SilentlyContinue | Select-Object -First 1
Add-Check 'AAB para Google Play' ($null -ne $aab) $(if ($aab) { "$($aab.Name), $($aab.Length) bytes" } else { 'Falta AAB' })

$pdf = Get-ChildItem (Join-Path $Root 'deliverables\*Informe*.pdf') -ErrorAction SilentlyContinue | Select-Object -First 1
Add-Check 'Informe PDF' ($null -ne $pdf) $(if ($pdf) { $pdf.Name } else { 'Falta informe PDF' })

$docx = Get-ChildItem (Join-Path $Root 'deliverables\*Informe*.docx') -ErrorAction SilentlyContinue | Select-Object -First 1
Add-Check 'Informe editable' ($null -ne $docx) $(if ($docx) { $docx.Name } else { 'Falta DOCX' })

$pptx = Get-ChildItem (Join-Path $Root 'deliverables\*.pptx') -ErrorAction SilentlyContinue | Select-Object -First 1
Add-Check 'Presentación PPTX' ($null -ne $pptx) $(if ($pptx) { $pptx.Name } else { 'Falta presentación' })

$postman = Test-Path (Join-Path $Root 'api\postman\CoopWallet.postman_collection.json')
Add-Check 'Colección Postman' $postman 'api/postman/CoopWallet.postman_collection.json'

$tests = Test-Path (Join-Path $Root 'api\CoopWallet.Tests')
Add-Check 'Proyecto de pruebas' $tests 'api/CoopWallet.Tests'

$readme = Get-Content (Join-Path $Root 'README.md') -Raw -ErrorAction SilentlyContinue
$urlOk = $readme -and $readme -notmatch '\[COMPLETAR URL\]'
Add-Check 'URLs públicas documentadas' $urlOk 'README no debe contener [COMPLETAR URL]'

$apksigner = Get-ChildItem "$env:LOCALAPPDATA\Android\Sdk\build-tools\*\apksigner.bat" -ErrorAction SilentlyContinue |
    Sort-Object { [version]($_.Directory.Name -replace '[^\d.]','') } -Descending | Select-Object -First 1
if ($apk -and $apksigner) {
    & $apksigner.FullName verify $apk.FullName
    Add-Check 'Firma criptográfica del APK' ($LASTEXITCODE -eq 0) 'apksigner verify'
} else {
    Add-Check 'Firma criptográfica del APK' $false 'Requiere APK y apksigner'
}

$checks | Format-Table -AutoSize
if ($checks | Where-Object { -not $_.Correcto }) { exit 1 }
