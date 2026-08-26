param(
    [switch] $Release
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
$binRoot = Join-Path $repoRoot 'bin'
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'

if (-not (Test-Path -LiteralPath $csc)) {
    throw '.NET Framework C# compiler was not found.'
}

New-Item -ItemType Directory -Path $binRoot -Force | Out-Null
$sources = @(Get-ChildItem -LiteralPath (Join-Path $repoRoot 'src') -Filter '*.cs' -File -ErrorAction SilentlyContinue | Select-Object -ExpandProperty FullName)
if ($sources.Count -eq 0) {
    throw 'RED: production source does not exist yet.'
}

$common = @('/nologo', '/optimize+', '/warnaserror+', '/r:System.Runtime.Serialization.dll')
& $csc @common '/target:library' "/out:$binRoot\BetterDiscordAutoRepair.Core.dll" @($sources | Where-Object { (Split-Path $_ -Leaf) -ne 'Program.cs' })
if ($LASTEXITCODE -ne 0) { throw 'Core compilation failed.' }

& $csc @common '/target:exe' "/out:$binRoot\LauncherCore.Tests.exe" "/r:$binRoot\BetterDiscordAutoRepair.Core.dll" (Join-Path $repoRoot 'tests\LauncherCore.Tests.cs')
if ($LASTEXITCODE -ne 0) { throw 'Test compilation failed.' }
& (Join-Path $binRoot 'LauncherCore.Tests.exe')
if ($LASTEXITCODE -ne 0) { throw 'Tests failed.' }

& $csc @common '/target:winexe' '/r:System.Windows.Forms.dll' "/out:$binRoot\BetterDiscordAutoRepairLauncher.exe" @sources
if ($LASTEXITCODE -ne 0) { throw 'Launcher compilation failed.' }

& (Join-Path $repoRoot 'tests\Package.Tests.ps1')

Write-Host 'BUILD PASS'
