[CmdletBinding()]
param([switch]$Test)
$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compiler)) { throw 'Install the .NET Framework 4.8 developer tools.' }
Push-Location $PSScriptRoot
try {
    [void][IO.Directory]::CreateDirectory("$PSScriptRoot\dist")
    $inputs = @('/nologo','/platform:x64','/optimize+','/warnaserror+','/utf8output','/codepage:65001',
        '/reference:System.Windows.Forms.dll','/reference:System.Drawing.dll',
        '/win32icon:art\reborn.ico','/resource:art\real-steel-reborn.png,banner.png',
        '/resource:src\preset.toml,preset.toml','src\Runtime.cs','src\Game.cs','src\Program.cs')
    & $compiler /target:winexe '/out:dist\Real Steel Reborn.exe' @inputs
    if ($LASTEXITCODE) { throw 'Launcher build failed.' }
    if ($Test) {
        & $compiler /target:exe /main:Reborn.Checks '/out:dist\Checks.exe' @inputs 'tests\Checks.cs'
        if ($LASTEXITCODE) { throw 'Test build failed.' }
    }
    Get-Item -LiteralPath '.\dist\Real Steel Reborn.exe'
} finally {
    Pop-Location
}
