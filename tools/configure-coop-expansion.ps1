<#
.SYNOPSIS
    Enables or disables the Base Freedom cooperative expansion modules.

.DESCRIPTION
    Edits only the keys belonging to the requested modules in
    BepInEx/config/com.kauay.cotlmp.basefreedom.cfg. Every other section and key, including the
    core follower, planting and camera settings, is left byte-for-byte untouched.

    A backup is written next to the config before the first change of each run.

.EXAMPLE
    .\tools\configure-coop-expansion.ps1 -GamePath "C:\Games\Instalados\Cult of the Lamb" -EnableAll

.EXAMPLE
    .\tools\configure-coop-expansion.ps1 -GamePath "C:\Games\Instalados\Cult of the Lamb" -Recovery -Ping

.EXAMPLE
    .\tools\configure-coop-expansion.ps1 -GamePath "C:\Games\Instalados\Cult of the Lamb" -DisableAll
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$GamePath,

    [switch]$EnableAll,
    [switch]$DisableAll,

    [switch]$IndependentPlanting,
    [switch]$IndependentFollowerInteractions,

    [switch]$Recovery,
    [switch]$RecoveryHotkey,
    [switch]$OwnershipIndicators,
    [switch]$IndependentPrompts,
    [switch]$CoopBuilding,
    [switch]$IndependentBaseWork,
    [switch]$EnhancedTransitions,
    [switch]$Ping,
    [switch]$SmartCamera,
    [switch]$VerboseLogging
)

$ErrorActionPreference = 'Stop'

$configPath = Join-Path $GamePath 'BepInEx\config\com.kauay.cotlmp.basefreedom.cfg'

if (-not (Test-Path -LiteralPath $configPath)) {
    throw @"
Configuration file not found: $configPath
Run the game once with COTLMP.BaseFreedom installed so BepInEx creates it.
"@
}

# section -> key, for every switch this script is allowed to touch.
$moduleKeys = @{
    'IndependentPlanting'             = @(@{ Section = 'Independent Planting';             Key = 'Enabled' })
    'IndependentFollowerInteractions' = @(@{ Section = 'Independent Follower Interactions'; Key = 'Enabled' })
    'Recovery'            = @(@{ Section = 'Recovery';            Key = 'AutomaticRecoveryEnabled' })
    'RecoveryHotkey'      = @(@{ Section = 'Recovery';            Key = 'EmergencyRecoveryHotkeyEnabled' })
    'OwnershipIndicators' = @(@{ Section = 'Ownership Indicators'; Key = 'Enabled' })
    'IndependentPrompts'  = @(@{ Section = 'Independent Prompts';  Key = 'Enabled' })
    'CoopBuilding'        = @(@{ Section = 'Coop Building';        Key = 'Enabled' })
    'IndependentBaseWork' = @(@{ Section = 'Independent Base Work'; Key = 'Enabled' })
    'EnhancedTransitions' = @(@{ Section = 'Area Transitions';     Key = 'EnhancedTransitionsEnabled' })
    'Ping'                = @(@{ Section = 'Coop Ping';            Key = 'Enabled' })
    'SmartCamera'         = @(@{ Section = 'Smart Camera';         Key = 'EnhancedCameraEnabled' })
    'VerboseLogging'      = @(@{ Section = 'Logging';              Key = 'VerboseOperationalLogging' })
}

# EnableAll deliberately leaves RecoveryHotkey and VerboseLogging alone: they are developer aids,
# not gameplay modules, and turning verbose logging on by accident is costly.
$bulkModules = @(
    'Recovery',
    'OwnershipIndicators',
    'IndependentPrompts',
    'CoopBuilding',
    'IndependentBaseWork',
    'EnhancedTransitions',
    'Ping',
    'SmartCamera'
)

# Core modules ship enabled and are not part of the cooperative expansion, so -EnableAll leaves them
# alone. -DisableAll, however, is what a player reaches for to rule the plugin out entirely, and it
# used to leave planting and follower interactions running.
$coreModules = @(
    'IndependentPlanting',
    'IndependentFollowerInteractions'
)

$requested = @{}

foreach ($module in $bulkModules) {
    if ($EnableAll) { $requested[$module] = $true }
    if ($DisableAll) { $requested[$module] = $false }
}

foreach ($module in $coreModules) {
    if ($DisableAll) { $requested[$module] = $false }
}

foreach ($module in $moduleKeys.Keys) {
    if ($PSBoundParameters.ContainsKey($module) -and $PSBoundParameters[$module]) {
        $requested[$module] = -not $DisableAll
    }
}

if ($requested.Count -eq 0) {
    Write-Host 'No module selected. Use -EnableAll, -DisableAll, or one or more module switches.'
    Write-Host ''
    Write-Host 'Available modules:'
    foreach ($module in ($moduleKeys.Keys | Sort-Object)) {
        Write-Host "  -$module"
    }
    return
}

$lines = @(Get-Content -LiteralPath $configPath)
$backupPath = "$configPath.coop-expansion.bak"
Copy-Item -LiteralPath $configPath -Destination $backupPath -Force

$currentSection = ''
$changes = [System.Collections.Generic.List[string]]::new()

for ($index = 0; $index -lt $lines.Count; $index++) {
    $line = $lines[$index]
    $trimmed = $line.Trim()

    if ($trimmed -match '^\[(.+)\]$') {
        $currentSection = $Matches[1]
        continue
    }

    if ($trimmed -notmatch '^([A-Za-z0-9_]+)\s*=\s*(.*)$') {
        continue
    }

    $key = $Matches[1]
    $value = $Matches[2].Trim()

    foreach ($module in $requested.Keys) {
        foreach ($target in $moduleKeys[$module]) {
            if ($target.Section -ne $currentSection -or $target.Key -ne $key) {
                continue
            }

            $desired = if ($requested[$module]) { 'true' } else { 'false' }
            if ($value -eq $desired) {
                continue
            }

            $lines[$index] = "$key = $desired"
            [void]$changes.Add("[$currentSection] $key : $value -> $desired")
        }
    }
}

if ($changes.Count -eq 0) {
    Remove-Item -LiteralPath $backupPath -Force
    Write-Host 'Nothing to change; the requested modules already have the desired values.'
    return
}

Set-Content -LiteralPath $configPath -Value $lines -Encoding UTF8

Write-Host "Config updated: $configPath"
Write-Host "Backup: $backupPath"
Write-Host ''
foreach ($change in $changes) {
    Write-Host "  $change"
}
Write-Host ''
Write-Host 'Experimental modules have not been validated in a real two-player session.'
