[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$GamePath,

    [bool]$Enabled = $true,

    [ValidateRange(0.1, 10.0)]
    [double]$MinimumZoom = 1.0,

    [ValidateRange(1.0, 10.0)]
    [double]$MaximumZoom = 2.4,

    [ValidateRange(0.0, 100.0)]
    [double]$ZoomMargin = 3.0
)

$ErrorActionPreference = 'Stop'

$configPath = Join-Path $GamePath 'BepInEx\config\com.kauay.cotlmp.basefreedom.cfg'
if (-not (Test-Path -LiteralPath $configPath)) {
    throw "Base Freedom config not found: $configPath. Run the game once with the plugin installed."
}

$lines = New-Object 'System.Collections.Generic.List[string]'
Get-Content -LiteralPath $configPath | ForEach-Object {
    [void]$lines.Add($_)
}

function Set-ConfigValue {
    param(
        [Parameter(Mandatory = $true)]
        [System.Collections.Generic.List[string]]$Lines,

        [Parameter(Mandatory = $true)]
        [string]$Section,

        [Parameter(Mandatory = $true)]
        [string]$Key,

        [Parameter(Mandatory = $true)]
        [string]$Value
    )

    $sectionHeader = "[$Section]"
    $sectionStart = -1
    $sectionEnd = $Lines.Count

    for ($index = 0; $index -lt $Lines.Count; $index++) {
        if ($Lines[$index].Trim() -eq $sectionHeader) {
            $sectionStart = $index
            break
        }
    }

    if ($sectionStart -lt 0) {
        if ($Lines.Count -gt 0 -and -not [string]::IsNullOrWhiteSpace($Lines[$Lines.Count - 1])) {
            [void]$Lines.Add('')
        }

        [void]$Lines.Add($sectionHeader)
        [void]$Lines.Add("$Key = $Value")
        return
    }

    for ($index = $sectionStart + 1; $index -lt $Lines.Count; $index++) {
        if ($Lines[$index].Trim() -match '^\[.+\]$') {
            $sectionEnd = $index
            break
        }
    }

    $keyPattern = '^\s*' + [Regex]::Escape($Key) + '\s*='
    for ($index = $sectionStart + 1; $index -lt $sectionEnd; $index++) {
        if ($Lines[$index] -match $keyPattern) {
            $Lines[$index] = "$Key = $Value"
            return
        }
    }

    $Lines.Insert($sectionEnd, "$Key = $Value")
}

$culture = [System.Globalization.CultureInfo]::InvariantCulture
$enabledValue = $Enabled.ToString().ToLowerInvariant()
$minimumValue = $MinimumZoom.ToString('0.###', $culture)
$maximumValue = $MaximumZoom.ToString('0.###', $culture)
$marginValue = $ZoomMargin.ToString('0.###', $culture)

Set-ConfigValue -Lines $lines -Section 'Base Camera' -Key 'Enabled' -Value $enabledValue
Set-ConfigValue -Lines $lines -Section 'Base Camera' -Key 'MinimumZoom' -Value $minimumValue
Set-ConfigValue -Lines $lines -Section 'Base Camera' -Key 'MaximumZoom' -Value $maximumValue
Set-ConfigValue -Lines $lines -Section 'Base Camera' -Key 'ZoomMargin' -Value $marginValue

$lines | Set-Content -LiteralPath $configPath -Encoding UTF8

Write-Host "Camera prototype configured: $configPath"
Write-Host "Enabled: $enabledValue"
Write-Host "MinimumZoom multiplier: $minimumValue"
Write-Host "MaximumZoom multiplier: $maximumValue"
Write-Host "ZoomMargin: $marginValue"
