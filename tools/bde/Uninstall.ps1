# Uses the same verified setup code to restore the previous game files.
[CmdletBinding()]
param([string]$GamePath, [string]$Documents)
$ErrorActionPreference = 'Stop'
& (Join-Path $PSScriptRoot 'Install.ps1') -Mode Uninstall @PSBoundParameters
if (-not $?) { exit 1 }
