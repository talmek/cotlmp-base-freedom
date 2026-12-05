[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$GamePath,

    [bool]$Enabled = $false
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
    }
}

$enabledValue = $Enabled.ToString().ToLowerInvariant()
$backupPath = "$configPath.independent-follower-interactions.bak"
Copy-Item -LiteralPath $configPath -Destination $backupPath -Force

Remove-ConfigSection -Section 'Independent Follower Interactions'

while ($script:configLines.Count -gt 0 -and [string]::IsNullOrWhiteSpace($script:configLines[$script:configLines.Count - 1])) {
    $script:configLines.RemoveAt($script:configLines.Count - 1)
}

if ($script:configLines.Count -gt 0) {
    [void]$script:configLines.Add('')
}

[void]$script:configLines.Add('[Independent Follower Interactions]')
[void]$script:configLines.Add("Enabled = $enabledValue")

$utf8WithoutBom = [System.Text.UTF8Encoding]::new($false)
[System.IO.File]::WriteAllLines($configPath, $script:configLines, $utf8WithoutBom)

Write-Host "Independent follower interactions configured: $configPath"
Write-Host "Backup: $backupPath"
Write-Host "Enabled: $enabledValue"
