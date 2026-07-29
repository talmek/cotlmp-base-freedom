[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$GamePath,

    [bool]$Enabled = $true,

    [ValidateRange(13.0, 60.0)]
    [double]$MaximumDistance = 26.5,

    [ValidateRange(0.0, 30.0)]
    [double]$SeparationDeadZone = 6.0,

    [ValidateRange(0.0, 2.0)]
    [double]$ZoomPerUnit = 0.30,

    [ValidateRange(0.1, 50.0)]
    [double]$ZoomOutSpeed = 8.0,

    [ValidateRange(0.1, 50.0)]
    [double]$ZoomInSpeed = 10.0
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

function Remove-ConfigSection {
    param(
        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$Section
    )

    $sectionHeader = "[$Section]"

    while ($true) {
        $sectionStart = -1
        $sectionEnd = $script:configLines.Count

        for ($index = 0; $index -lt $script:configLines.Count; $index++) {
            if ($script:configLines[$index].Trim() -eq $sectionHeader) {
                $sectionStart = $index
                break
            }
        }

        if ($sectionStart -lt 0) {
            return
        }

        for ($index = $sectionStart + 1; $index -lt $script:configLines.Count; $index++) {
            if ($script:configLines[$index].Trim() -match '^\[.+\]$') {
                $sectionEnd = $index
                break
            }
        }

        $script:configLines.RemoveRange($sectionStart, $sectionEnd - $sectionStart)

        while ($sectionStart -lt $script:configLines.Count -and
               $sectionStart -gt 0 -and
               [string]::IsNullOrWhiteSpace($script:configLines[$sectionStart]) -and
               [string]::IsNullOrWhiteSpace($script:configLines[$sectionStart - 1])) {
            $script:configLines.RemoveAt($sectionStart)
        }
    }
}

$culture = [System.Globalization.CultureInfo]::InvariantCulture
$enabledValue = $Enabled.ToString().ToLowerInvariant()
$maximumDistanceValue = $MaximumDistance.ToString('0.###', $culture)
$deadZoneValue = $SeparationDeadZone.ToString('0.###', $culture)
$zoomPerUnitValue = $ZoomPerUnit.ToString('0.###', $culture)
$zoomOutSpeedValue = $ZoomOutSpeed.ToString('0.###', $culture)
$zoomInSpeedValue = $ZoomInSpeed.ToString('0.###', $culture)

$backupPath = "$configPath.bak"
Copy-Item -LiteralPath $configPath -Destination $backupPath -Force

Remove-ConfigSection -Section 'Base Camera'

while ($script:configLines.Count -gt 0 -and [string]::IsNullOrWhiteSpace($script:configLines[$script:configLines.Count - 1])) {
    $script:configLines.RemoveAt($script:configLines.Count - 1)
}

if ($script:configLines.Count -gt 0) {
    [void]$script:configLines.Add('')
}

[void]$script:configLines.Add('[Base Camera]')
[void]$script:configLines.Add("Enabled = $enabledValue")
[void]$script:configLines.Add("MaximumDistance = $maximumDistanceValue")
[void]$script:configLines.Add("SeparationDeadZone = $deadZoneValue")
[void]$script:configLines.Add("ZoomPerUnit = $zoomPerUnitValue")
[void]$script:configLines.Add("ZoomOutSpeed = $zoomOutSpeedValue")
[void]$script:configLines.Add("ZoomInSpeed = $zoomInSpeedValue")

$utf8WithoutBom = [System.Text.UTF8Encoding]::new($false)
[System.IO.File]::WriteAllLines($configPath, $script:configLines, $utf8WithoutBom)

Write-Host "Dynamic camera configured: $configPath"
Write-Host "Backup: $backupPath"
Write-Host "Enabled: $enabledValue"
Write-Host "MaximumDistance: $maximumDistanceValue"
Write-Host "SeparationDeadZone: $deadZoneValue"
Write-Host "ZoomPerUnit: $zoomPerUnitValue"
Write-Host "ZoomOutSpeed: $zoomOutSpeedValue"
Write-Host "ZoomInSpeed: $zoomInSpeedValue"
