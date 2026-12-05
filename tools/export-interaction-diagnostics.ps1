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
    if ($allLogLines[$index] -match 'Carregando COTLMP Base Freedom v\d+\.\d+\.\d+|Loading \[COTLMP Base Freedom \d+\.\d+\.\d+\]') {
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

# Marker set kept in sync with the operational logs. BF-FOLLOWER-TRANSITION, BF-FOLLOWER-NAVIGATOR
# and BF-PLANT-PERF were added in 0.14.0; the failure markers are listed explicitly so a rename of a
# BF prefix cannot silently drop them from the export.
$relevantLines = @($sessionLines | Where-Object {
    $_ -match '\[BF-INTERACT\]|\[BF-METHOD\]|\[BF-CAMERA\]|\[BF-INPUT\]|\[BF-PLANT(?:-[A-Z-]+)?\]|\[BF-FOLLOWER(?:-[A-Z-]+)?\]|COTLMP Base Freedom' -or
    $_ -match '\[BF-COOP\]|\[BF-RECOVERY\]|\[BF-OWNER\]|\[BF-PROMPT\]|\[BF-BUILD\]|\[BF-WORK\]|\[BF-PING\]|\[BF-RESERVATION\]' -or
    $_ -match 'START_FAILED|PATCH_FAILED|HIDE_FAILED|CANCEL_FAILED|OWNER_SCOPE_FAILED|SERIALIZE_FAILED|PIN_FAILED|PIN_SKIPPED|ABORT_FAILED|STOCK_CLOSE_FAILED|RECOVERY_FAILED|RESERVATION_FAILED|TICK_FAILED|SCENE_RELEASE_FAILED|MARKER_FAILED' -or
    $_ -match 'NAVIGATOR|SESSION_ABORT|SLOW_CONFIRM|BLOCK_SECOND_FOLLOWER|RECOVERY_TELEPORT' -or
    $_ -match 'NullReferenceException|Exception|Error|Warning'
})

# Cheap state summary derived from the log lines already collected. No live scanning is performed.
function Get-LastMarkerValue {
    param(
        [Parameter(Mandatory = $true)] [string]$Pattern,
        [string]$Fallback = '<not observed>'
    )

    for ($index = $relevantLines.Count - 1; $index -ge 0; $index--) {
        if ($relevantLines[$index] -match $Pattern) {
            return $Matches[1]
        }
    }

    return $Fallback
}

$summary = @(
    'Session summary:',
    "- Active features: $(Get-LastMarkerValue -Pattern 'EXPANSION_STARTED active=(\S+)' -Fallback '<expansion inactive>')",
    "- Detected players: $(Get-LastMarkerValue -Pattern 'EXPANSION_STARTED .*players=(\d+)' -Fallback '<unknown>')",
    "- Scene generation: $(Get-LastMarkerValue -Pattern 'COMPLETE generation=(\d+)' -Fallback '1')",
    "- Transitions observed: $(@($relevantLines | Where-Object { $_ -match 'BF-FOLLOWER-TRANSITION\] BEGIN' }).Count)",
    "- Recoveries applied: $(@($relevantLines | Where-Object { $_ -match 'BF-RECOVERY\] APPLIED' }).Count)",
    "- Pings placed: $(@($relevantLines | Where-Object { $_ -match 'BF-PING\] PLACED' }).Count)",
    "- Reservation sweeps: $(@($relevantLines | Where-Object { $_ -match 'BF-RESERVATION\] SWEPT' }).Count)",
    "- Camera state: $(Get-LastMarkerValue -Pattern 'DYNAMIC_ZOOM .*appliedMaxZoom=(\S+)' -Fallback '<not applied>')",
    "- Last navigator event: $(Get-LastMarkerValue -Pattern '(NAVIGATOR_RELEASE.*|SELECTABLE_DROPPED.*)$' -Fallback '<none>')",
    ''
)

function Read-ConfigSection {
    param(
        [Parameter(Mandatory = $true)]
        [string]$SectionName
    )

    $sectionLines = [System.Collections.Generic.List[string]]::new()
    if (-not (Test-Path -LiteralPath $configPath)) {
        return $sectionLines
    }

    $insideSection = $false
    foreach ($line in Get-Content -LiteralPath $configPath) {
        if ($line.Trim() -eq "[$SectionName]") {
            $insideSection = $true
            [void]$sectionLines.Add($line)
            continue
        }

        if ($insideSection -and $line.Trim() -match '^\[.+\]$') {
            break
        }

        if ($insideSection) {
            [void]$sectionLines.Add($line)
        }
    }

    return $sectionLines
}

$diagnosticsConfigSection = Read-ConfigSection -SectionName 'Diagnostics'
$interactionConfigSection = Read-ConfigSection -SectionName 'Interaction Recorder'
$plantingConfigSection = Read-ConfigSection -SectionName 'Independent Planting'
$followerConfigSection = Read-ConfigSection -SectionName 'Independent Follower Interactions'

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
    $summary,
    'Installed relevant plugin DLLs:',
    ($pluginDlls | ForEach-Object { "- $_" }),
    '',
    'Runtime Diagnostics config:',
    $(if ($diagnosticsConfigSection.Count -gt 0) { $diagnosticsConfigSection } else { '<section not found>' }),
    '',
    'Interaction Recorder config:',
    $(if ($interactionConfigSection.Count -gt 0) { $interactionConfigSection } else { '<section not found>' }),
    '',
    'Independent Planting config:',
    $(if ($plantingConfigSection.Count -gt 0) { $plantingConfigSection } else { '<section not found>' }),
    '',
    'Independent Follower Interactions config:',
    $(if ($followerConfigSection.Count -gt 0) { $followerConfigSection } else { '<section not found>' }),
    '',
    'Relevant session log lines:',
    $relevantLines
)

$content | Set-Content -LiteralPath $OutputPath -Encoding UTF8

Write-Host "Interaction diagnostic export created: $OutputPath"
Write-Host "Relevant lines: $($relevantLines.Count)"