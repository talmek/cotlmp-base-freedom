[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$GamePath,

    [string]$OutputPath
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$logPath = Join-Path $GamePath 'BepInEx\LogOutput.log'
$configPath = Join-Path $GamePath 'BepInEx\config\com.kauay.cotlmp.basefreedom.cfg'
$pluginsPath = Join-Path $GamePath 'BepInEx\plugins'
$gameExe = Join-Path $GamePath 'Cult Of The Lamb.exe'

if (-not (Test-Path -LiteralPath $logPath)) {
    throw "BepInEx log not found: $logPath"
}

if ([string]::IsNullOrWhiteSpace($OutputPath)) {
    $diagnosticsDirectory = Join-Path $repoRoot 'diagnostics-local'
    New-Item -ItemType Directory -Force -Path $diagnosticsDirectory | Out-Null
    $OutputPath = Join-Path $diagnosticsDirectory 'interaction-session-latest.txt'
}

$outputDirectory = Split-Path -Parent $OutputPath
if (-not [string]::IsNullOrWhiteSpace($outputDirectory)) {
    New-Item -ItemType Directory -Force -Path $outputDirectory | Out-Null
}

$allLogLines = @(Get-Content -LiteralPath $logPath)
$sessionStartIndex = 0
for ($index = $allLogLines.Count - 1; $index -ge 0; $index--) {
    if ($allLogLines[$index] -match 'Carregando COTLMP Base Freedom v0\.4\.0|Loading \[COTLMP Base Freedom 0\.4\.0\]') {
        $sessionStartIndex = $index
        break
    }
}

$sessionLines = if ($allLogLines.Count -gt 0) {
    @($allLogLines[$sessionStartIndex..($allLogLines.Count - 1)])
}
else {
    @()
}

$relevantLines = @($sessionLines | Where-Object {
    $_ -match '\[BF-INTERACT\]|\[BF-CAMERA\]|\[BF-INPUT\]|COTLMP Base Freedom|Exception|Error|Warning'
})

$configSection = [System.Collections.Generic.List[string]]::new()
if (Test-Path -LiteralPath $configPath) {
    $insideSection = $false
    foreach ($line in Get-Content -LiteralPath $configPath) {
        if ($line.Trim() -eq '[Interaction Recorder]') {
            $insideSection = $true
            [void]$configSection.Add($line)
            continue
        }

        if ($insideSection -and $line.Trim() -match '^\[.+\]$') {
            break
        }

        if ($insideSection) {
            [void]$configSection.Add($line)
        }
    }
}

$pluginDlls = @()
if (Test-Path -LiteralPath $pluginsPath) {
    $pluginDlls = @(Get-ChildItem -LiteralPath $pluginsPath -Recurse -File -Filter '*.dll' |
        Where-Object { $_.Name -like '*COTLMP*' -or $_.Name -eq 'COTLMP.BaseFreedom.dll' } |
        Sort-Object FullName |
        ForEach-Object { $_.FullName.Substring($pluginsPath.Length).TrimStart('\') })
}

$gameVersion = '<not available>'
if (Test-Path -LiteralPath $gameExe) {
    $gameVersion = (Get-Item -LiteralPath $gameExe).VersionInfo.FileVersion
}

$content = @(
    'COTLMP Base Freedom - interaction diagnostic session',
    "GeneratedAt: $([DateTime]::Now.ToString('yyyy-MM-dd HH:mm:ss zzz'))",
    "GamePath: $GamePath",
    "GameFileVersion: $gameVersion",
    "SessionStartLogIndex: $sessionStartIndex",
    '',
    'Installed relevant plugin DLLs:',
    ($pluginDlls | ForEach-Object { "- $_" }),
    '',
    'Interaction Recorder config:',
    $(if ($configSection.Count -gt 0) { $configSection } else { '<section not found>' }),
    '',
    'Relevant session log lines:',
    $relevantLines
)

$content | Set-Content -LiteralPath $OutputPath -Encoding UTF8

Write-Host "Interaction diagnostic export created: $OutputPath"
Write-Host "Relevant lines: $($relevantLines.Count)"
