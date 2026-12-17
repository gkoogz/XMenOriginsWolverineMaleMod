param([Parameter(Mandatory=$true)][string]$Package,[string]$Codec=(Join-Path $PSScriptRoot '..\PatchCodec.cs'))
$ErrorActionPreference='Stop'
$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
$files=@('Engine.cs','Stock.cs','Window.cs') | ForEach-Object {Join-Path $PSScriptRoot $_}
foreach($name in @('Install','Uninstall')){
    $flag=if($name -eq 'Uninstall'){'/define:REMOVE'}else{'/define:INSTALL'}
    & $compiler /nologo /optimize+ /target:winexe /platform:anycpu $flag "/out:$Package\$name.exe" "/resource:$Package\manifest.json,manifest.json" /reference:System.Web.Extensions.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll $files $Codec
    if($LASTEXITCODE){throw "Could not compile $name"}
}
