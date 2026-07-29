[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$GamePath,

    [bool]$Enabled = $false,

    [ValidateRange(1.0, 60.0)]
    [double]$SnapshotIntervalSeconds = 5.0,

    [ValidateRange(1, 200)]
    [int]$MaximumSnapshotsPerScene = 36,

    [bool]$LogFocusedRuntimeState = $true
)

$ErrorActionPreference = 'Stop'

$configPath = Join-Path $GamePath 'BepInEx\config\com.kauay.cotlmp.basefreedom.cfg'
$configDirectory = Split-Path -Parent $configPath
New-Item -ItemType Directory -Force -Path $configDirectory | Out-Null

if (-not (Test-Path -LiteralPath $configPath)) {
    $utf8WithoutBom = [System.Text.UTF8Encoding]::new($false)
    [System.IO.File]::WriteAllText($configPath, '', $utf8WithoutBom)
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
$intervalValue = $SnapshotIntervalSeconds.ToString('0.###', $culture)
$maximumSnapshotsValue = $MaximumSnapshotsPerScene.ToString($culture)
$focusedValue = $LogFocusedRuntimeState.ToString().ToLowerInvariant()

$backupPath = "$configPath.runtime-diagnostics.bak"
Copy-Item -LiteralPath $configPath -Destination $backupPath -Force

Remove-ConfigSection -Section 'Diagnostics'

while ($script:configLines.Count -gt 0 -and [string]::IsNullOrWhiteSpace($script:configLines[$script:configLines.Count - 1])) {
    $script:configLines.RemoveAt($script:configLines.Count - 1)
}

if ($script:configLines.Count -gt 0) {
    [void]$script:configLines.Add('')
}

[void]$script:configLines.Add('[Diagnostics]')
[void]$script:configLines.Add("Enabled = $enabledValue")
[void]$script:configLines.Add("SnapshotIntervalSeconds = $intervalValue")
[void]$script:configLines.Add("MaximumSnapshotsPerScene = $maximumSnapshotsValue")
[void]$script:configLines.Add('LogTypeInventoryOnStartup = false')
[void]$script:configLines.Add('LogAllCamerasEverySnapshot = false')
[void]$script:configLines.Add('LogGenericPlayerCandidates = false')
[void]$script:configLines.Add("LogFocusedRuntimeState = $focusedValue")

$utf8WithoutBom = [System.Text.UTF8Encoding]::new($false)
[System.IO.File]::WriteAllLines($configPath, $script:configLines, $utf8WithoutBom)

Write-Host "Runtime diagnostics configured: $configPath"
Write-Host "Backup: $backupPath"
Write-Host "Enabled: $enabledValue"
Write-Host "SnapshotIntervalSeconds: $intervalValue"
Write-Host "MaximumSnapshotsPerScene: $maximumSnapshotsValue"
Write-Host "LogFocusedRuntimeState: $focusedValue"
