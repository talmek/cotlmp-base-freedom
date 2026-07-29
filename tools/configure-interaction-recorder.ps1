[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$GamePath,

    [bool]$Enabled = $true,

    [ValidateRange(0.10, 10.0)]
    [double]$IntervalSeconds = 0.25,

    [ValidateNotNullOrEmpty()]
    [string]$Keywords = 'seed,plant,farm,follower,interaction,dialog,conversation,menu,camera,zoom,bless,thought,mind',

    [ValidateRange(10, 2000)]
    [int]$MaximumObjects = 250,

    [bool]$LogMemberValues = $true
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
$intervalValue = $IntervalSeconds.ToString('0.###', $culture)
$maximumObjectsValue = $MaximumObjects.ToString($culture)
$logMemberValuesValue = $LogMemberValues.ToString().ToLowerInvariant()
$cleanKeywords = ($Keywords -replace '[\r\n]', ' ').Trim()

$backupPath = "$configPath.interaction-recorder.bak"
Copy-Item -LiteralPath $configPath -Destination $backupPath -Force

Remove-ConfigSection -Section 'Interaction Recorder'

while ($script:configLines.Count -gt 0 -and [string]::IsNullOrWhiteSpace($script:configLines[$script:configLines.Count - 1])) {
    $script:configLines.RemoveAt($script:configLines.Count - 1)
}

if ($script:configLines.Count -gt 0) {
    [void]$script:configLines.Add('')
}

[void]$script:configLines.Add('[Interaction Recorder]')
[void]$script:configLines.Add("Enabled = $enabledValue")
[void]$script:configLines.Add("IntervalSeconds = $intervalValue")
[void]$script:configLines.Add("Keywords = $cleanKeywords")
[void]$script:configLines.Add("MaximumObjects = $maximumObjectsValue")
[void]$script:configLines.Add("LogMemberValues = $logMemberValuesValue")

$utf8WithoutBom = [System.Text.UTF8Encoding]::new($false)
[System.IO.File]::WriteAllLines($configPath, $script:configLines, $utf8WithoutBom)

Write-Host "Interaction recorder configured: $configPath"
Write-Host "Backup: $backupPath"
Write-Host "Enabled: $enabledValue"
Write-Host "IntervalSeconds: $intervalValue"
Write-Host "Keywords: $cleanKeywords"
Write-Host "MaximumObjects: $maximumObjectsValue"
Write-Host "LogMemberValues: $logMemberValuesValue"
