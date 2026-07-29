[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'

$repoRoot = Split-Path -Parent $PSScriptRoot
$project = Join-Path $repoRoot 'src\COTLMP.BaseFreedom\COTLMP.BaseFreedom.csproj'
$output = Join-Path $repoRoot "artifacts\$Configuration"

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'The .NET SDK was not found in PATH.'
}

if (-not (Test-Path -LiteralPath $project)) {
    throw "Project not found: $project"
}

if (Test-Path -LiteralPath $output) {
    Remove-Item -LiteralPath $output -Recurse -Force
}

New-Item -ItemType Directory -Force -Path $output | Out-Null

Write-Host "Building COTLMP.BaseFreedom ($Configuration)..."

dotnet build $project `
    --configuration $Configuration `
    --output $output `
    --no-incremental `
    --nologo

if ($LASTEXITCODE -ne 0) {
    throw "Build failed with exit code $LASTEXITCODE."
}

$dll = Join-Path $output 'COTLMP.BaseFreedom.dll'
if (-not (Test-Path -LiteralPath $dll)) {
    throw "Build completed, but the expected DLL was not found: $dll"
}

Write-Host "Build completed: $dll"
