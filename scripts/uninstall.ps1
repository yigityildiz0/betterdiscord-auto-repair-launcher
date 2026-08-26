$ErrorActionPreference = 'Stop'
$installRoot = [IO.Path]::GetFullPath((Join-Path $env:LOCALAPPDATA 'Programs\BetterDiscordAutoRepairLauncher'))
$dataRoot = [IO.Path]::GetFullPath((Join-Path $env:LOCALAPPDATA 'BetterDiscordAutoRepairLauncher'))
$expectedInstallRoot = [IO.Path]::GetFullPath((Join-Path $env:LOCALAPPDATA 'Programs\BetterDiscordAutoRepairLauncher'))
$expectedDataRoot = [IO.Path]::GetFullPath((Join-Path $env:LOCALAPPDATA 'BetterDiscordAutoRepairLauncher'))

if ($installRoot -ne $expectedInstallRoot -or $dataRoot -ne $expectedDataRoot) {
    throw 'Safety check failed: unexpected uninstall path.'
}

$shell = New-Object -ComObject WScript.Shell
$manifests = @(Get-ChildItem -LiteralPath $dataRoot -Filter 'shortcuts-*.json' -File -ErrorAction SilentlyContinue)
foreach ($manifest in $manifests) {
    $items = @(Get-Content -LiteralPath $manifest.FullName -Raw | ConvertFrom-Json)
    foreach ($item in $items) {
        if ($item.Existed -and (Test-Path -LiteralPath $item.Backup)) {
            New-Item -ItemType Directory -Path (Split-Path $item.Path -Parent) -Force | Out-Null
            Copy-Item -LiteralPath $item.Backup -Destination $item.Path -Force
            continue
        }
        if (-not $item.Existed -and (Test-Path -LiteralPath $item.Path)) {
            try {
                $shortcut = $shell.CreateShortcut($item.Path)
                if ($shortcut.TargetPath -like "$installRoot\*") { Remove-Item -LiteralPath $item.Path -Force }
            }
            catch { }
        }
    }
}

Get-Process -Name 'BetterDiscordAutoRepairLauncher' -ErrorAction SilentlyContinue | Stop-Process -Force
if (Test-Path -LiteralPath $installRoot) { Remove-Item -LiteralPath $installRoot -Recurse -Force }
if (Test-Path -LiteralPath $dataRoot) { Remove-Item -LiteralPath $dataRoot -Recurse -Force }

Write-Host 'Launcher removed and original shortcuts restored.'
Write-Host 'BetterDiscord, plugins, and themes were left untouched.'
