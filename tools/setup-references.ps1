[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$GamePath
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$managedSource = Join-Path $GamePath 'Cult Of The Lamb_Data\Managed'
$bepInExSource = Join-Path $GamePath 'BepInEx\core'
$pluginsSource = Join-Path $GamePath 'BepInEx\plugins'

$managedTarget = Join-Path $repoRoot 'references-local\Managed'
$bepInExTarget = Join-Path $repoRoot 'references-local\BepInEx\core'
$cotlmpTarget = Join-Path $repoRoot 'references-local\COTLMP'

foreach ($requiredPath in @($managedSource, $bepInExSource, $pluginsSource)) {
    if (-not (Test-Path -LiteralPath $requiredPath)) {
        throw "Required path not found: $requiredPath"
    }
}

New-Item -ItemType Directory -Force -Path $managedTarget, $bepInExTarget, $cotlmpTarget | Out-Null

# Remove stale local references so switching BepInEx versions cannot leave an invalid mix.
Get-ChildItem -LiteralPath $bepInExTarget -File -ErrorAction SilentlyContinue |
    Remove-Item -Force

$managedFiles = @(
    'Assembly-CSharp.dll',
    'UnityEngine.dll',
    'UnityEngine.CoreModule.dll',
    'UnityEngine.UIModule.dll',
    'UnityEngine.UI.dll',
    'UnityEngine.TextRenderingModule.dll',
    'UnityEngine.Physics2DModule.dll',
    'Unity.TextMeshPro.dll',
    'Rewired_Core.dll',
    'DOTween.dll',
    'spine-unity.dll'
)

$requiredManagedFiles = @(
    'Assembly-CSharp.dll',
    'UnityEngine.CoreModule.dll',
    'UnityEngine.UIModule.dll'
)

function Copy-ReferenceFile {
    param(
        [Parameter(Mandatory = $true)] [string]$SourceDirectory,
        [Parameter(Mandatory = $true)] [string]$TargetDirectory,
        [Parameter(Mandatory = $true)] [string]$FileName,
        [switch]$Optional
    )

    $source = Join-Path $SourceDirectory $FileName
    if (-not (Test-Path -LiteralPath $source)) {
        if ($Optional) {
            Write-Warning "Optional reference not found: $source"
            return $false
        }

        throw "Required reference not found: $source"
    }

    Copy-Item -LiteralPath $source -Destination $TargetDirectory -Force
    Write-Host "Copied: $FileName"
    return $true
}

foreach ($file in $managedFiles) {
    $optional = $file -notin $requiredManagedFiles
    $null = Copy-ReferenceFile -SourceDirectory $managedSource -TargetDirectory $managedTarget -FileName $file -Optional:$optional
}

$null = Copy-ReferenceFile `
    -SourceDirectory $bepInExSource `
    -TargetDirectory $bepInExTarget `
    -FileName '0Harmony.dll'

$bepInEx5Path = Join-Path $bepInExSource 'BepInEx.dll'
$bepInEx6CorePath = Join-Path $bepInExSource 'BepInEx.Core.dll'
$bepInEx6UnityPath = Join-Path $bepInExSource 'BepInEx.Unity.Mono.dll'

if (Test-Path -LiteralPath $bepInEx5Path) {
    $null = Copy-ReferenceFile -SourceDirectory $bepInExSource -TargetDirectory $bepInExTarget -FileName 'BepInEx.dll'
    $detectedBepInEx = 'BepInEx 5 / monolithic assembly'
}
elseif ((Test-Path -LiteralPath $bepInEx6CorePath) -and (Test-Path -LiteralPath $bepInEx6UnityPath)) {
    $null = Copy-ReferenceFile -SourceDirectory $bepInExSource -TargetDirectory $bepInExTarget -FileName 'BepInEx.Core.dll'
    $null = Copy-ReferenceFile -SourceDirectory $bepInExSource -TargetDirectory $bepInExTarget -FileName 'BepInEx.Unity.Mono.dll'
    $detectedBepInEx = 'BepInEx 6 / split assemblies'
}
else {
    $availableDlls = Get-ChildItem -LiteralPath $bepInExSource -File -Filter '*.dll' |
        Sort-Object Name |
        Select-Object -ExpandProperty Name

    throw @"
Unsupported BepInEx core layout.
Expected either:
- BepInEx.dll (BepInEx 5), or
- BepInEx.Core.dll + BepInEx.Unity.Mono.dll (BepInEx 6).
Available DLLs: $($availableDlls -join ', ')
"@
}

$cotlmpDlls = Get-ChildItem -LiteralPath $pluginsSource -Recurse -File -Filter '*.dll' |
    Where-Object { $_.Name -like '*COTLMP*' }

if (-not $cotlmpDlls) {
    Write-Warning "No COTLMP DLL was found under: $pluginsSource"
}
else {
    foreach ($dll in $cotlmpDlls) {
        Copy-Item -LiteralPath $dll.FullName -Destination $cotlmpTarget -Force
        Write-Host "Copied COTLMP: $($dll.Name)"
    }
}

Write-Host ''
Write-Host "Detected: $detectedBepInEx"
Write-Host 'Local references prepared successfully.'
Write-Host "Managed: $managedTarget"
Write-Host "BepInEx: $bepInExTarget"
Write-Host "COTLMP: $cotlmpTarget"