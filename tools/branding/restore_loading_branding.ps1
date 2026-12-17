param([Parameter(Mandatory=$true)][string]$Receipt,[switch]$ValidateOnly)
$ErrorActionPreference='Stop'
$data=Get-Content -LiteralPath $Receipt -Raw | ConvertFrom-Json
if((Get-FileHash -LiteralPath $data.originalPath).Hash -ne $data.originalSha256){throw 'Original movie backup hash mismatch'}
$current=(Get-FileHash -LiteralPath $data.installedPath).Hash
if($current -notin @($data.installedSha256,$data.originalSha256)){throw 'Loading movie has another change; refusing to overwrite it'}
if($ValidateOnly){Write-Output 'Loading-movie rollback validated';return}
if($current -eq $data.originalSha256){Write-Output 'Original loading movie already restored';return}
$temporary="$($data.installedPath).branding-restore"
if(Test-Path -LiteralPath $temporary){throw 'Restore staging path already exists'}
try{
  Copy-Item -LiteralPath $data.originalPath -Destination $temporary
  [IO.File]::SetAttributes($temporary,[IO.FileAttributes]::Normal)
  [IO.File]::SetAttributes($data.installedPath,[IO.FileAttributes]::Normal)
  [IO.File]::Replace($temporary,$data.installedPath,[NullString]::Value)
}finally{
  [IO.File]::SetAttributes($data.installedPath,[IO.FileAttributes]$data.originalAttributes)
  if(Test-Path -LiteralPath $temporary){Remove-Item -LiteralPath $temporary -Force}
}
if((Get-FileHash -LiteralPath $data.installedPath).Hash -ne $data.originalSha256){throw 'Restored movie hash mismatch'}
Write-Output 'Original loading movie restored and hash-verified'
