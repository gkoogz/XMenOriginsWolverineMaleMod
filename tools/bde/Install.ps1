param([ValidateSet('Install','Upgrade','Uninstall','Rollback')][string]$Mode='Install',[string]$GamePath)
$ErrorActionPreference='Stop'
$name=if($Mode -in 'Uninstall','Rollback'){'Uninstall.exe'}else{'Install.exe'}
$exe=Join-Path (Split-Path $PSScriptRoot -Parent) $name
if($GamePath){
    & $exe --game $GamePath | Out-Host
    if($LASTEXITCODE){throw "$Mode failed. See the message above."}
}else{ & $exe }
