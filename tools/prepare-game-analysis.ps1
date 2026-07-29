[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$GamePath,

    [bool]$IncludeLocalDecompilation = $true,

    [bool]$EnableRuntimeDiagnostics = $false,

    [bool]$EnableInteractionRecorder = $false
)

$ErrorActionPreference = 'Stop'

Write-Host 'Step 1/5 - Refreshing local references...'
& (Join-Path $PSScriptRoot 'setup-references.ps1') -GamePath $GamePath

Write-Host ''
Write-Host 'Step 2/5 - Generating sanitized Game Knowledge Pack...'
& (Join-Path $PSScriptRoot 'generate-game-knowledge.ps1') -GamePath $GamePath

Write-Host ''
if ($IncludeLocalDecompilation) {
    Write-Host 'Step 3/5 - Preparing ignored local decompilation...'
    try {
        & (Join-Path $PSScriptRoot 'decompile-game-local.ps1') -GamePath $GamePath
    }
    catch {
        Write-Warning "Local decompilation was not completed: $($_.Exception.Message)"
        Write-Warning 'The sanitized metadata index remains valid and the preparation will continue.'
    }
}
else {
    Write-Host 'Step 3/5 - Local decompilation skipped.'
}

Write-Host ''
Write-Host 'Step 4/5 - Building and installing diagnostic plugin...'
& (Join-Path $PSScriptRoot 'build-release.ps1')
& (Join-Path $PSScriptRoot 'install-local.ps1') -GamePath $GamePath

Write-Host ''
Write-Host 'Step 5/5 - Applying safe diagnostic configuration...'

& (Join-Path $PSScriptRoot 'configure-runtime-diagnostics.ps1') `
    -GamePath $GamePath `
    -Enabled $EnableRuntimeDiagnostics

& (Join-Path $PSScriptRoot 'configure-interaction-recorder.ps1') `
    -GamePath $GamePath `
    -Enabled $EnableInteractionRecorder

Write-Host ''
Write-Host 'Game analysis environment prepared.'
Write-Host 'Safe reports to review/version: game-knowledge\generated'
Write-Host 'Private local metadata/decompilation: analysis-local'
Write-Host "Runtime diagnostics enabled: $($EnableRuntimeDiagnostics.ToString().ToLowerInvariant())"
Write-Host "Interaction recorder enabled: $($EnableInteractionRecorder.ToString().ToLowerInvariant())"

if ($EnableInteractionRecorder) {
    Write-Host 'Next runtime session: planting overlap, follower dialogue, blessing and mind reading.'
    Write-Host 'After the session, run tools\export-interaction-diagnostics.ps1.'
}
else {
    Write-Host 'Diagnostic collectors are disabled unless explicitly enabled for a controlled session.'
}
