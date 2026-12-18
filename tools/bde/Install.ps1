# Right-click and choose Run with PowerShell (Windows PowerShell 5.1).
# Offline. The C# sources in Setup provide the form, patcher and backup logic.
[CmdletBinding()]
param(
    [ValidateSet('Install','Upgrade','Uninstall','Rollback')][string]$Mode='Install',
    [string]$GamePath,
    [string]$Documents
)
$ErrorActionPreference = 'Stop'
try {
    if ($PSVersionTable.PSEdition -ne 'Desktop' -or $PSVersionTable.PSVersion -lt [version]'5.1') {
        throw 'Use Windows PowerShell 5.1. Right-click the script and select Run with PowerShell.'
    }
    $expected = [ordered]@{
        'manifest.json'   = 'a791765b2d6ac62e5d328c72cd45a59b916ff98a7d5112c2e838520e1d2a86dc'
        'Setup\Engine.cs' = 'a0fd20bdedb4ab691de2e244db398869de107de6e4c0a621f03c4fdd935d23f0'
        'Setup\Patch.cs'  = '5ff62ea9b43ef82d140a99a7736cfc5ded78c691df4e5beb4f39640aae260216'
        'Setup\Stock.cs'  = '9fc23661383618c035c1e570bc98abc59fbd993045be38e85c0d9fe9e63fdd21'
        'Setup\Window.cs' = '7403d14f6d3384997858f659f4ff97d1302cf6b7e8ea5507d9d0952707c9aa90'
    }
    $sources = foreach ($name in $expected.Keys) {
        $path = Join-Path $PSScriptRoot $name
        if ((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $expected[$name]) {
            throw "Checksum error in $name. Extract the entire archive again."
        }
        if ($name.EndsWith('.cs')) { $path }
    }
    $references = 'System','System.Core','System.Drawing','System.Windows.Forms','System.Web.Extensions'
    Add-Type -LiteralPath $sources -ReferencedAssemblies $references
    [LoganWindow]::Run($PSScriptRoot, ($Mode -in 'Uninstall','Rollback'), $GamePath, $Documents)
} catch {
    $reason = $_.Exception.GetBaseException().Message
    if ($GamePath) {
        [Console]::Error.WriteLine($reason)
        exit 1
    }
    Add-Type -AssemblyName System.Windows.Forms
    [void][System.Windows.Forms.MessageBox]::Show($reason, 'Big Dick Logan - Setup stopped', 'OK', 'Warning')
    exit 1
}
