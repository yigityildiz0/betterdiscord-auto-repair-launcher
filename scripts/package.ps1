param([string] $Version = '1.0.3')

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
$distRoot = [IO.Path]::GetFullPath((Join-Path $repoRoot 'dist'))
$expectedDistRoot = [IO.Path]::GetFullPath((Join-Path $repoRoot 'dist'))
if ($distRoot -ne $expectedDistRoot -or -not $distRoot.StartsWith([IO.Path]::GetFullPath($repoRoot), [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Safety check failed: unexpected dist path.'
}

& (Join-Path $PSScriptRoot 'build.ps1') -Release
if (Test-Path -LiteralPath $distRoot) { Remove-Item -LiteralPath $distRoot -Recurse -Force }
New-Item -ItemType Directory -Path $distRoot -Force | Out-Null
$stage = Join-Path $distRoot ('stage-' + $Version)
New-Item -ItemType Directory -Path (Join-Path $stage 'scripts') -Force | Out-Null
New-Item -ItemType Directory -Path (Join-Path $stage 'assets') -Force | Out-Null

$copyMap = @{
    (Join-Path $repoRoot 'bin\BetterDiscordAutoRepairLauncher.exe') = (Join-Path $stage 'BetterDiscordAutoRepairLauncher.exe')
    (Join-Path $repoRoot 'Install.cmd') = (Join-Path $stage 'Install.cmd')
    (Join-Path $repoRoot 'Install-PTB.cmd') = (Join-Path $stage 'Install-PTB.cmd')
    (Join-Path $repoRoot 'Install-Canary.cmd') = (Join-Path $stage 'Install-Canary.cmd')
    (Join-Path $repoRoot 'Uninstall.cmd') = (Join-Path $stage 'Uninstall.cmd')
    (Join-Path $repoRoot 'scripts\install.ps1') = (Join-Path $stage 'scripts\install.ps1')
    (Join-Path $repoRoot 'scripts\uninstall.ps1') = (Join-Path $stage 'scripts\uninstall.ps1')
    (Join-Path $repoRoot 'QUICKSTART.txt') = (Join-Path $stage 'QUICKSTART.txt')
    (Join-Path $repoRoot 'README.md') = (Join-Path $stage 'README.md')
    (Join-Path $repoRoot 'README.tr.md') = (Join-Path $stage 'README.tr.md')
    (Join-Path $repoRoot 'LICENSE') = (Join-Path $stage 'LICENSE')
    (Join-Path $repoRoot 'SECURITY.md') = (Join-Path $stage 'SECURITY.md')
    (Join-Path $repoRoot 'PRIVACY.md') = (Join-Path $stage 'PRIVACY.md')
    (Join-Path $repoRoot 'TROUBLESHOOTING.md') = (Join-Path $stage 'TROUBLESHOOTING.md')
    (Join-Path $repoRoot 'assets\social-preview.svg') = (Join-Path $stage 'assets\social-preview.svg')
}
foreach ($entry in $copyMap.GetEnumerator()) { Copy-Item -LiteralPath $entry.Key -Destination $entry.Value -Force }

$manifestFiles = Get-ChildItem -LiteralPath $stage -Recurse -File | Sort-Object FullName
$manifest = foreach ($file in $manifestFiles) {
    [pscustomobject]@{
        Path = $file.FullName.Substring($stage.Length + 1).Replace('\', '/')
        Size = $file.Length
        Sha256 = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash
    }
}
$manifest | ConvertTo-Json -Depth 3 | Set-Content -LiteralPath (Join-Path $stage 'manifest.json') -Encoding UTF8

$zipName = "BetterDiscord-Auto-Repair-Launcher-v$Version.zip"
$zipPath = Join-Path $distRoot $zipName
Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $zipPath -CompressionLevel Optimal
$zipHash = (Get-FileHash -LiteralPath $zipPath -Algorithm SHA256).Hash
"$zipHash  $zipName" | Set-Content -LiteralPath (Join-Path $distRoot 'SHA256SUMS.txt') -Encoding ascii
Remove-Item -LiteralPath $stage -Recurse -Force

Write-Host "PACKAGE=$zipPath"
Write-Host "SHA256=$zipHash"
