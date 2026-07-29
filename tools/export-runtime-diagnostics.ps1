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
$gameExe = Join-Path $GamePath 'Cult Of The Lamb.exe'
$pluginsPath = Join-Path $GamePath 'BepInEx\plugins'

if (-not (Test-Path -LiteralPath $logPath)) {
    throw "BepInEx log not found: $logPath"
}

if ([string]::IsNullOrWhiteSpace($OutputPath)) {
    $diagnosticsDirectory = Join-Path $repoRoot 'diagnostics-local'
    New-Item -ItemType Directory -Force -Path $diagnosticsDirectory | Out-Null
    $OutputPath = Join-Path $diagnosticsDirectory 'runtime-camera-diagnostics-latest.txt'
}

$outputDirectory = Split-Path -Parent $OutputPath
if (-not [string]::IsNullOrWhiteSpace($outputDirectory)) {
    New-Item -ItemType Directory -Force -Path $outputDirectory | Out-Null
}

$gameVersion = '<not available>'
if (Test-Path -LiteralPath $gameExe) {
    $gameVersion = (Get-Item -LiteralPath $gameExe).VersionInfo.FileVersion
}

$pluginDlls = @()
if (Test-Path -LiteralPath $pluginsPath) {
    $pluginDlls = Get-ChildItem -LiteralPath $pluginsPath -Recurse -File -Filter '*.dll' |
        Sort-Object FullName |
        ForEach-Object { $_.FullName.Substring($pluginsPath.Length).TrimStart('\') }
}

$diagnosticLines = Select-String `
    -LiteralPath $logPath `
    -Pattern '\[BF-DIAG\]|\[BF-FOCUS\]|\[BF-INPUT\]|\[BF-CAMERA\]|COTLMP Base Freedom|External COTLMP assemblies' |
    ForEach-Object { $_.Line }

$content = @(
    'COTLMP Base Freedom - runtime diagnostics',
    "GeneratedAt: $([DateTime]::Now.ToString('yyyy-MM-dd HH:mm:ss zzz'))",
    "GamePath: $GamePath",
    "GameFileVersion: $gameVersion",
    '',
    'Installed plugin DLLs:',
    ($pluginDlls | ForEach-Object { "- $_" }),
    '',
    'Relevant BepInEx log lines:',
    $diagnosticLines
)

$content | Set-Content -LiteralPath $OutputPath -Encoding UTF8

Write-Host "Diagnostic export created: $OutputPath"
Write-Host "Relevant lines: $($diagnosticLines.Count)"
