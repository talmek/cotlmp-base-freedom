[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$GamePath,

    [switch]$RefreshReferences
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$setupReferencesScript = Join-Path $PSScriptRoot 'setup-references.ps1'
$extractorProject = Join-Path $PSScriptRoot 'GameKnowledgeExtractor\GameKnowledgeExtractor.csproj'
$assemblyCSharp = Join-Path $repoRoot 'references-local\Managed\Assembly-CSharp.dll'
$cotlmpDirectory = Join-Path $repoRoot 'references-local\COTLMP'
$localOutputDirectory = Join-Path $repoRoot 'analysis-local'
$safeOutputDirectory = Join-Path $repoRoot 'game-knowledge\generated'
$fullOutput = Join-Path $localOutputDirectory 'game-knowledge-full.json'
$filteredOutput = Join-Path $safeOutputDirectory 'targeted-index.json'
$markdownOutput = Join-Path $safeOutputDirectory 'targeted-index.md'

if ($RefreshReferences -or -not (Test-Path -LiteralPath $assemblyCSharp)) {
    & $setupReferencesScript -GamePath $GamePath
}

if (-not (Test-Path -LiteralPath $assemblyCSharp)) {
    throw "Assembly-CSharp reference not found after setup: $assemblyCSharp"
}

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'dotnet SDK was not found in PATH.'
}

New-Item -ItemType Directory -Force -Path $localOutputDirectory, $safeOutputDirectory | Out-Null

$assemblies = [System.Collections.Generic.List[string]]::new()
[void]$assemblies.Add($assemblyCSharp)

if (Test-Path -LiteralPath $cotlmpDirectory) {
    Get-ChildItem -LiteralPath $cotlmpDirectory -File -Filter '*.dll' |
        Sort-Object Name |
        ForEach-Object { [void]$assemblies.Add($_.FullName) }
}

$extractorArguments = [System.Collections.Generic.List[string]]::new()
[void]$extractorArguments.Add('run')
[void]$extractorArguments.Add('--project')
[void]$extractorArguments.Add($extractorProject)
[void]$extractorArguments.Add('--configuration')
[void]$extractorArguments.Add('Release')
[void]$extractorArguments.Add('--')
[void]$extractorArguments.Add('--output-full')
[void]$extractorArguments.Add($fullOutput)
[void]$extractorArguments.Add('--output-filtered')
[void]$extractorArguments.Add($filteredOutput)
[void]$extractorArguments.Add('--output-markdown')
[void]$extractorArguments.Add($markdownOutput)

foreach ($assembly in $assemblies) {
    [void]$extractorArguments.Add('--assembly')
    [void]$extractorArguments.Add($assembly)
}

Write-Host "Generating metadata index from $($assemblies.Count) assemblies..."
& dotnet $extractorArguments
if ($LASTEXITCODE -ne 0) {
    throw "Game knowledge extractor failed with exit code $LASTEXITCODE."
}

Write-Host ''
Write-Host 'Game Knowledge Pack generated.'
Write-Host "Full local metadata (ignored by Git): $fullOutput"
Write-Host "Sanitized JSON: $filteredOutput"
Write-Host "Sanitized Markdown: $markdownOutput"
Write-Host ''
Write-Host 'Keep generated reports local; do not commit metadata derived from third-party assemblies.'
