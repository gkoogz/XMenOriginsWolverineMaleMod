param(
  [Parameter(Mandatory=$true)][string]$Candidate,
  [Parameter(Mandatory=$true)][string]$BackupDirectory,
  [string]$GamePath='C:\Games\X-Men Origins Wolverine'
)
$ErrorActionPreference='Stop'
$originalHash='D5BFB1F25794D2DC94B80ACCBD717D1C7261D87355B65E143D94C9F7E126D8DC'
$candidateHash='115F056A7979DC86CEDA22FFF0F30CF72402647E053CE522B1592A6A863B4F3D'
$target=Join-Path $GamePath 'WGame\Movies\loading_screen_final.bik'
if((Get-FileHash -LiteralPath $Candidate).Hash -ne $candidateHash){throw 'Candidate hash mismatch'}
if((Get-FileHash -LiteralPath $target).Hash -ne $originalHash){throw 'Expected stock loading movie; refusing to overwrite another change'}
$backupRoot=[IO.Path]::GetFullPath($BackupDirectory)
New-Item -ItemType Directory -Force -Path $backupRoot | Out-Null
$backup=Join-Path $backupRoot 'loading_screen_final.original.bik'
if(Test-Path -LiteralPath $backup){
  if((Get-FileHash -LiteralPath $backup).Hash -ne $originalHash){throw 'Backup path contains another file'}
}else{Copy-Item -LiteralPath $target -Destination $backup}
$attributes=(Get-Item -LiteralPath $target).Attributes
$temporary="$target.branding-pending"
if(Test-Path -LiteralPath $temporary){throw 'Staging path already exists'}
try{
  Copy-Item -LiteralPath $Candidate -Destination $temporary
  [IO.File]::SetAttributes($target,($attributes -band (-bnot [IO.FileAttributes]::ReadOnly)))
  # A sharing violation leaves the existing movie intact. Never stop a game.
  [IO.File]::Replace($temporary,$target,[NullString]::Value)
}finally{
  [IO.File]::SetAttributes($target,$attributes)
  if(Test-Path -LiteralPath $temporary){Remove-Item -LiteralPath $temporary -Force}
}
if((Get-FileHash -LiteralPath $target).Hash -ne $candidateHash){throw 'Installed movie hash mismatch'}
[ordered]@{installedPath=$target;installedSha256=$candidateHash;originalPath=$backup;originalSha256=$originalHash;originalAttributes=[int]$attributes;inGameObserved=$false} |
  ConvertTo-Json | Set-Content -LiteralPath (Join-Path $backupRoot 'install.json')
Write-Output "Installed and hash-verified: $target"
