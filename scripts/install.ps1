param(
    [ValidateSet('stable', 'ptb', 'canary')]
    [string] $Channel = 'stable'
)

$ErrorActionPreference = 'Stop'
$packageRoot = Split-Path $PSScriptRoot -Parent
$sourceExe = Join-Path $packageRoot 'BetterDiscordAutoRepairLauncher.exe'
$installRoot = Join-Path $env:LOCALAPPDATA 'Programs\BetterDiscordAutoRepairLauncher'
$installedExe = Join-Path $installRoot 'BetterDiscordAutoRepairLauncher.exe'
$dataRoot = Join-Path $env:LOCALAPPDATA 'BetterDiscordAutoRepairLauncher'
$backupRoot = Join-Path $dataRoot ('shortcut-backup-' + $Channel)
$manifestPath = Join-Path $dataRoot ('shortcuts-' + $Channel + '.json')

function Get-ChannelInfo {
    param([string] $Id)
    switch ($Id) {
        'stable' { [pscustomobject]@{ Name = 'Discord'; Root = 'Discord' } }
        'ptb'    { [pscustomobject]@{ Name = 'Discord PTB'; Root = 'DiscordPTB' } }
        'canary' { [pscustomobject]@{ Name = 'Discord Canary'; Root = 'DiscordCanary' } }
    }
}

function Get-ShortcutPaths {
    param([object] $Info)
    $programs = [Environment]::GetFolderPath('Programs')
    $taskbar = Join-Path $env:APPDATA 'Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar'
    @(
        (Join-Path $programs ($Info.Name + '.lnk')),
        (Join-Path $programs ('Discord Inc\' + $Info.Name + '.lnk')),
        (Join-Path $taskbar ($Info.Name + '.lnk'))
    )
}

function Save-ShortcutBackup {
    param([string[]] $Paths)
    if (Test-Path -LiteralPath $manifestPath) { return }
    New-Item -ItemType Directory -Path $backupRoot -Force | Out-Null
    $items = @()
    for ($index = 0; $index -lt $Paths.Count; $index++) {
        $path = $Paths[$index]
        $exists = Test-Path -LiteralPath $path
        $backup = Join-Path $backupRoot (('{0:D2}.lnk' -f $index))
        if ($exists) { Copy-Item -LiteralPath $path -Destination $backup -Force }
        $items += [pscustomobject]@{ Path = $path; Existed = $exists; Backup = $backup }
    }
    New-Item -ItemType Directory -Path $dataRoot -Force | Out-Null
    $temporary = $manifestPath + '.tmp'
    $items | ConvertTo-Json -Depth 3 | Set-Content -LiteralPath $temporary -Encoding UTF8
    Move-Item -LiteralPath $temporary -Destination $manifestPath -Force
}

function Restore-ShortcutBackup {
    if (-not (Test-Path -LiteralPath $manifestPath)) { return }
    $items = @(Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json)
    foreach ($item in $items) {
        if ($item.Existed -and (Test-Path -LiteralPath $item.Backup)) {
            New-Item -ItemType Directory -Path (Split-Path $item.Path -Parent) -Force | Out-Null
            Copy-Item -LiteralPath $item.Backup -Destination $item.Path -Force
        }
        elseif (-not $item.Existed -and (Test-Path -LiteralPath $item.Path)) {
            Remove-Item -LiteralPath $item.Path -Force
        }
    }
}

function Find-BdCli {
    $candidates = @(
        (Join-Path $env:LOCALAPPDATA 'Microsoft\WinGet\Links\bdcli.exe')
    )
    $packages = Join-Path $env:LOCALAPPDATA 'Microsoft\WinGet\Packages'
    if (Test-Path -LiteralPath $packages) {
        $candidates += Get-ChildItem -LiteralPath $packages -Directory -Filter 'betterdiscord.cli_Microsoft.Winget.Source_*' -ErrorAction SilentlyContinue |
            ForEach-Object { Join-Path $_.FullName 'bdcli.exe' }
    }
    $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
}

$info = Get-ChannelInfo -Id $Channel
$discordRoot = Join-Path $env:LOCALAPPDATA $info.Root
if (-not (Test-Path -LiteralPath (Join-Path $discordRoot 'Update.exe'))) {
    throw "$($info.Name) is not installed for this Windows user."
}
if (-not (Test-Path -LiteralPath $sourceExe)) {
    throw 'BetterDiscordAutoRepairLauncher.exe is missing from the extracted ZIP.'
}

if (-not (Find-BdCli)) {
    $winget = Get-Command winget.exe -ErrorAction SilentlyContinue
    if (-not $winget) { throw 'winget is unavailable. Install the official BetterDiscord CLI manually first.' }
    Write-Host 'Installing the official BetterDiscord CLI...'
    & $winget.Source install --id betterdiscord.cli --exact --silent --accept-package-agreements --accept-source-agreements --disable-interactivity
    if ($LASTEXITCODE -ne 0 -or -not (Find-BdCli)) { throw 'The official BetterDiscord CLI installation did not complete.' }
}

$shortcuts = @(Get-ShortcutPaths -Info $info)
Save-ShortcutBackup -Paths $shortcuts
New-Item -ItemType Directory -Path $installRoot -Force | Out-Null
$previous = $installedExe + '.previous'
if (Test-Path -LiteralPath $installedExe) { Copy-Item -LiteralPath $installedExe -Destination $previous -Force }

try {
    $temporaryExe = $installedExe + '.new'
    Copy-Item -LiteralPath $sourceExe -Destination $temporaryExe -Force
    Move-Item -LiteralPath $temporaryExe -Destination $installedExe -Force
    $configure = Start-Process -FilePath $installedExe -ArgumentList @('--configure-shortcuts', '--channel', $Channel) -Wait -PassThru -WindowStyle Hidden
    if ($configure.ExitCode -ne 0) { throw "Shortcut configuration failed with exit code $($configure.ExitCode)." }
    Remove-Item -LiteralPath $previous -Force -ErrorAction SilentlyContinue
}
catch {
    Restore-ShortcutBackup
    if (Test-Path -LiteralPath $previous) { Move-Item -LiteralPath $previous -Destination $installedExe -Force }
    throw
}

Write-Host ''
Write-Host "Installed for $($info.Name)."
Write-Host 'Use your normal Discord shortcut from now on.'
Write-Host 'No scheduled task, startup item, or background service was created.'
