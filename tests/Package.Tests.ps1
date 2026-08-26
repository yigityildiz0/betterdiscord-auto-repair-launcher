$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
$errors = @()

$tokens = $null
$parseErrors = $null
Get-ChildItem -LiteralPath $repoRoot -Recurse -Filter '*.ps1' -File |
    Where-Object { $_.FullName -notmatch '\\(bin|dist)\\' } |
    ForEach-Object {
        [Management.Automation.Language.Parser]::ParseFile($_.FullName, [ref] $tokens, [ref] $parseErrors) | Out-Null
        if ($parseErrors.Count) { $errors += "PowerShell parse error: $($_.FullName): $($parseErrors.Message -join '; ')" }
    }

$publicFiles = Get-ChildItem -LiteralPath $repoRoot -Recurse -File |
    Where-Object { $_.FullName -notmatch '\\(bin|dist|\.git)\\' -and $_.FullName -notmatch '\\assets\\\.edge-preview-profile[^\\]*\\' }
$personalPattern = 'C:\\Users\\Gaming|1923|DiscordBetterLauncher-Yigit'
foreach ($file in $publicFiles) {
    if ($file.FullName -eq $PSCommandPath) { continue }
    if ($file.Extension -in @('.exe', '.dll', '.zip')) { continue }
    if (Select-String -LiteralPath $file.FullName -Pattern $personalPattern -Quiet) {
        $errors += "Personal data marker: $($file.FullName)"
    }
}

$launcher = Join-Path $repoRoot 'bin\BetterDiscordAutoRepairLauncher.exe'
if (-not (Test-Path -LiteralPath $launcher)) { $errors += 'Built launcher is missing.' }
else {
    $version = (Get-Item -LiteralPath $launcher).VersionInfo
    if ($version.FileVersion -ne '1.0.1.0') { $errors += "Unexpected FileVersion: $($version.FileVersion)" }
    $binaryText = [Text.Encoding]::Unicode.GetString([IO.File]::ReadAllBytes($launcher))
    if ($binaryText -match 'Yigit|Gaming|1923') { $errors += 'Personal marker embedded in binary.' }
}

$programSource = Get-Content -LiteralPath (Join-Path $repoRoot 'src\Program.cs') -Raw
$infrastructureSource = Get-Content -LiteralPath (Join-Path $repoRoot 'src\Infrastructure.cs') -Raw
if ($programSource -match 'powershell\.exe|wscript\.exe|schtasks|Register-ScheduledTask') { $errors += 'Launcher contains a forbidden background-script/task dependency.' }
if ($programSource -match '(Move|Delete|Replace).*Update\.exe') { $errors += 'Launcher appears to modify Discord Update.exe.' }
if ($infrastructureSource -match 'GetEnvironmentVariable\("PATH"\)') { $errors += 'bdcli discovery trusts the general executable PATH.' }

if ($errors.Count) { throw ($errors -join [Environment]::NewLine) }
'PASS: package and privacy checks'
