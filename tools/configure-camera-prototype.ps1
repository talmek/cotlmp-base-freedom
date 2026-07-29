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

$configContent = Get-Content -LiteralPath $configPath -Raw
if ($null -eq $configContent) {
    $configContent = ''
}

$script:configLines = [System.Collections.Generic.List[string]]::new()
if ($configContent.Length -gt 0) {
    foreach ($line in [Regex]::Split($configContent, '\r\n|\n|\r')) {
        [void]$script:configLines.Add([string]$line)
    }
}

function Set-ConfigValue {
    param(
        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$Section,

        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$Key,

        [Parameter(Mandatory = $true)]
        [AllowEmptyString()]
        [string]$Value
    )

    $sectionHeader = "[$Section]"
    $sectionStart = -1
    $sectionEnd = $script:configLines.Count

    for ($index = 0; $index -lt $script:configLines.Count; $index++) {
        if ($script:configLines[$index].Trim() -eq $sectionHeader) {
            $sectionStart = $index
            break
        }
    }

    if ($sectionStart -lt 0) {
        if ($script:configLines.Count -gt 0 -and
            -not [string]::IsNullOrWhiteSpace($script:configLines[$script:configLines.Count - 1])) {
            [void]$script:configLines.Add('')
        }

        [void]$script:configLines.Add($sectionHeader)
        [void]$script:configLines.Add("$Key = $Value")
        return
    }

    for ($index = $sectionStart + 1; $index -lt $script:configLines.Count; $index++) {
        if ($script:configLines[$index].Trim() -match '^\[.+\]$') {
            $sectionEnd = $index
            break
        }
    }

    $keyPattern = '^\s*' + [Regex]::Escape($Key) + '\s*='
    for ($index = $sectionStart + 1; $index -lt $sectionEnd; $index++) {
        if ($script:configLines[$index] -match $keyPattern) {
            $script:configLines[$index] = "$Key = $Value"
            return
        }
    }

    $script:configLines.Insert($sectionEnd, "$Key = $Value")
}

$culture = [System.Globalization.CultureInfo]::InvariantCulture
$enabledValue = $Enabled.ToString().ToLowerInvariant()
$minimumValue = $MinimumZoom.ToString('0.###', $culture)
$maximumValue = $MaximumZoom.ToString('0.###', $culture)
$marginValue = $ZoomMargin.ToString('0.###', $culture)

Set-ConfigValue -Section 'Base Camera' -Key 'Enabled' -Value $enabledValue
Set-ConfigValue -Section 'Base Camera' -Key 'MinimumZoom' -Value $minimumValue
Set-ConfigValue -Section 'Base Camera' -Key 'MaximumZoom' -Value $maximumValue
Set-ConfigValue -Section 'Base Camera' -Key 'ZoomMargin' -Value $marginValue

$backupPath = "$configPath.bak"
Copy-Item -LiteralPath $configPath -Destination $backupPath -Force

$utf8WithoutBom = [System.Text.UTF8Encoding]::new($false)
[System.IO.File]::WriteAllLines($configPath, $script:configLines, $utf8WithoutBom)

Write-Host "Camera prototype configured: $configPath"
Write-Host "Backup: $backupPath"
Write-Host "Enabled: $enabledValue"
Write-Host "MinimumZoom multiplier: $minimumValue"
Write-Host "MaximumZoom multiplier: $maximumValue"
Write-Host "ZoomMargin: $marginValue"
