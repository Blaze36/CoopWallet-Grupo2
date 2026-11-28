param(
    [string]$Root = (Split-Path $PSScriptRoot -Parent)
)

$ErrorActionPreference = 'Stop'
$checks = [System.Collections.Generic.List[object]]::new()

function Add-Check([string]$Name, [bool]$Ok, [string]$Detail) {
    $checks.Add([pscustomobject]@{ Elemento=$Name; Correcto=$Ok; Detalle=$Detail })
}

$api = Test-Path (Join-Path $Root 'api\CoopWallet.sln')
Add-Check 'Solución API' $api 'api/CoopWallet.sln'

$mobile = Test-Path (Join-Path $Root 'mobile\gradlew.bat')
Add-Check 'Proyecto Android' $mobile 'mobile/gradlew.bat'

$apk = Get-ChildItem (Join-Path $Root 'deliverables\*.apk') -ErrorAction SilentlyContinue | Select-Object -First 1
Add-Check 'APK firmado' ($null -ne $apk) $(if ($apk) { "$($apk.Name), $($apk.Length) bytes" } else { 'Falta APK' })

$aab = Get-ChildItem (Join-Path $Root 'deliverables\*.aab') -ErrorAction SilentlyContinue | Select-Object -First 1
Add-Check 'AAB para Google Play' ($null -ne $aab) $(if ($aab) { "$($aab.Name), $($aab.Length) bytes" } else { 'Falta AAB' })

$pdf = Get-ChildItem (Join-Path $Root 'deliverables\*Informe*.pdf') -ErrorAction SilentlyContinue | Select-Object -First 1
Add-Check 'Informe PDF' ($null -ne $pdf) $(if ($pdf) { $pdf.Name } else { 'Falta informe PDF' })

$pptx = Get-ChildItem (Join-Path $Root 'deliverables\*.pptx') -ErrorAction SilentlyContinue | Select-Object -First 1
Add-Check 'Presentación PPTX' ($null -ne $pptx) $(if ($pptx) { $pptx.Name } else { 'Falta presentación' })

$readme = Get-Content (Join-Path $Root 'README.md') -Raw -ErrorAction SilentlyContinue
Add-Check 'URL pública documentada' (($readme -notmatch '\[COMPLETAR URL\]') -and ($readme -notmatch '\[COMPLETAR URL\]')) 'Revisar README: API, Swagger y repositorio no deben contener placeholders'

$checks | Format-Table -AutoSize
if ($checks | Where-Object { -not $_.Correcto }) { exit 1 }
