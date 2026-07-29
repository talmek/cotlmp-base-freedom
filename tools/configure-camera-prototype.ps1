[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$GamePath,

    [bool]$Enabled = $true,

    [ValidateRange(13.0, 60.0)]
    [double]$MaximumDistance = 25.0,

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

$lines = [System.Collections.Generic.List[string]]::new()
if ($configContent.Length -gt 0) {
    foreach ($line in [Regex]::Split($configContent, '\r\n|\n|\r')) {
        [void]$lines.Add([string]$line)
    }
}

function Remove-ConfigSection {
    param(
        [Parameter(Mandatory = $true)]
        [System.Collections.Generic.List[string]]$Lines,

        [Parameter(Mandatory = $true)]
        [ValidateNotNullOrEmpty()]
        [string]$Section
    )

    $sectionHeader = "[$Section]"

    while ($true) {
        $sectionStart = -1
        $sectionEnd = $Lines.Count

        for ($index = 0; $index -lt $Lines.Count; $index++) {
            if ($Lines[$index].Trim() -eq $sectionHeader) {
                $sectionStart = $index
                break
            }
        }

        if ($sectionStart -lt 0) {
            return
        }

        for ($index = $sectionStart + 1; $index -lt $Lines.Count; $index++) {
            if ($Lines[$index].Trim() -match '^\[.+\]$') {
                $sectionEnd = $index
                break
            }
        }

        $Lines.RemoveRange($sectionStart, $sectionEnd - $sectionStart)

        while ($sectionStart -lt $Lines.Count -and
               $sectionStart -gt 0 -and
               [string]::IsNullOrWhiteSpace($Lines[$sectionStart]) -and
               [string]::IsNullOrWhiteSpace($Lines[$sectionStart - 1])) {
            $Lines.RemoveAt($sectionStart)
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

Remove-ConfigSection -Lines $lines -Section 'Base Camera'

while ($lines.Count -gt 0 -and [string]::IsNullOrWhiteSpace($lines[$lines.Count - 1])) {
    $lines.RemoveAt($lines.Count - 1)
}

if ($lines.Count -gt 0) {
    [void]$lines.Add('')
}

[void]$lines.Add('[Base Camera]')
[void]$lines.Add("Enabled = $enabledValue")
[void]$lines.Add("MaximumDistance = $maximumDistanceValue")
[void]$lines.Add("SeparationDeadZone = $deadZoneValue")
[void]$lines.Add("ZoomPerUnit = $zoomPerUnitValue")
[void]$lines.Add("ZoomOutSpeed = $zoomOutSpeedValue")
[void]$lines.Add("ZoomInSpeed = $zoomInSpeedValue")

$utf8WithoutBom = [System.Text.UTF8Encoding]::new($false)
[System.IO.File]::WriteAllLines($configPath, $lines, $utf8WithoutBom)

Write-Host "Dynamic camera configured: $configPath"
Write-Host "Backup: $backupPath"
Write-Host "Enabled: $enabledValue"
Write-Host "MaximumDistance: $maximumDistanceValue"
Write-Host "SeparationDeadZone: $deadZoneValue"
Write-Host "ZoomPerUnit: $zoomPerUnitValue"
Write-Host "ZoomOutSpeed: $zoomOutSpeedValue"
Write-Host "ZoomInSpeed: $zoomInSpeedValue"
