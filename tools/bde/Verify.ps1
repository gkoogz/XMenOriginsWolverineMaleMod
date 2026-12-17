$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
foreach($row in Get-Content -LiteralPath (Join-Path $root 'SHA256SUMS.txt')){
    if($row -notmatch '^([0-9a-f]{64})  ([a-zA-Z0-9_./ -]+)$' -or $row.Contains('..')){throw 'Invalid checksum entry.'}
    $hash=$Matches[1]
    $name=$Matches[2]
    if((Get-FileHash -LiteralPath (Join-Path $root $name) -Algorithm SHA256).Hash -ne $hash){throw "Checksum error in $name"}
}
Write-Output 'All distribution checksums match.'
