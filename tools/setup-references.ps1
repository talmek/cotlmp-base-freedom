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
        throw "Caminho obrigatório não encontrado: $requiredPath"
    }
}

New-Item -ItemType Directory -Force -Path $managedTarget, $bepInExTarget, $cotlmpTarget | Out-Null

$managedFiles = @(
    'Assembly-CSharp.dll',
    'UnityEngine.dll',
    'UnityEngine.CoreModule.dll',
    'UnityEngine.UI.dll',
    'Unity.TextMeshPro.dll',
    'Rewired_Core.dll',
    'DOTween.dll',
    'spine-unity.dll'
)

$bepInExFiles = @(
    'BepInEx.Core.dll',
    'BepInEx.Unity.Mono.dll',
    '0Harmony.dll'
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
            Write-Warning "Referência opcional não encontrada: $source"
            return
        }

        throw "Referência obrigatória não encontrada: $source"
    }

    Copy-Item -LiteralPath $source -Destination $TargetDirectory -Force
    Write-Host "Copiado: $FileName"
}

foreach ($file in $managedFiles) {
    $optional = $file -notin @('Assembly-CSharp.dll', 'UnityEngine.CoreModule.dll')
    Copy-ReferenceFile -SourceDirectory $managedSource -TargetDirectory $managedTarget -FileName $file -Optional:$optional
}

foreach ($file in $bepInExFiles) {
    Copy-ReferenceFile -SourceDirectory $bepInExSource -TargetDirectory $bepInExTarget -FileName $file
}

Get-ChildItem -LiteralPath $pluginsSource -Recurse -File -Filter '*.dll' |
    Where-Object { $_.Name -like '*COTLMP*' } |
    ForEach-Object {
        Copy-Item -LiteralPath $_.FullName -Destination $cotlmpTarget -Force
        Write-Host "Copiado COTLMP: $($_.Name)"
    }

Write-Host ''
Write-Host 'Referências locais preparadas com sucesso.'
Write-Host "Managed: $managedTarget"
Write-Host "BepInEx: $bepInExTarget"
Write-Host "COTLMP: $cotlmpTarget"
