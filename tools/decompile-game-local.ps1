[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$GamePath,

    [switch]$RefreshReferences,

    [bool]$IncludeCOTLMP = $true
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$assemblyCSharp = Join-Path $repoRoot 'references-local\Managed\Assembly-CSharp.dll'
$cotlmpDirectory = Join-Path $repoRoot 'references-local\COTLMP'
$toolExecutable = Join-Path $repoRoot 'analysis-local\tools\ilspycmd\ilspycmd.exe'
$outputRoot = Join-Path $repoRoot 'analysis-local\decompiled'

if ($RefreshReferences -or -not (Test-Path -LiteralPath $assemblyCSharp)) {
    & (Join-Path $PSScriptRoot 'setup-references.ps1') -GamePath $GamePath
}

if (-not (Test-Path -LiteralPath $toolExecutable)) {
    & (Join-Path $PSScriptRoot 'setup-analysis-tools.ps1')
}

$assemblies = [System.Collections.Generic.List[System.IO.FileInfo]]::new()
[void]$assemblies.Add((Get-Item -LiteralPath $assemblyCSharp))

if ($IncludeCOTLMP -and (Test-Path -LiteralPath $cotlmpDirectory)) {
    Get-ChildItem -LiteralPath $cotlmpDirectory -File -Filter '*.dll' |
        Sort-Object Name |
        ForEach-Object { [void]$assemblies.Add($_) }
}

New-Item -ItemType Directory -Force -Path $outputRoot | Out-Null

foreach ($assembly in $assemblies) {
    $safeName = [Regex]::Replace($assembly.BaseName, '[^A-Za-z0-9._-]', '_')
    $targetDirectory = Join-Path $outputRoot $safeName

    if (Test-Path -LiteralPath $targetDirectory) {
        Remove-Item -LiteralPath $targetDirectory -Recurse -Force
    }

    New-Item -ItemType Directory -Force -Path $targetDirectory | Out-Null
    Write-Host "Decompiling locally: $($assembly.Name)"

    & $toolExecutable -p -o $targetDirectory $assembly.FullName
    if ($LASTEXITCODE -ne 0) {
        throw "Local decompilation failed for $($assembly.FullName) with exit code $LASTEXITCODE."
    }
}

Write-Host ''
Write-Host "Local decompilation completed: $outputRoot"
Write-Host 'Do not add analysis-local to Git. The directory is intentionally ignored.'
