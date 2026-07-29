[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$project = Join-Path $repoRoot 'src\COTLMP.BaseFreedom\COTLMP.BaseFreedom.csproj'
$output = Join-Path $repoRoot "artifacts\$Configuration"

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'SDK do .NET não encontrado no PATH.'
}

if (-not (Test-Path -LiteralPath $project)) {
    throw "Projeto não encontrado: $project"
}

New-Item -ItemType Directory -Force -Path $output | Out-Null

dotnet build $project `
    --configuration $Configuration `
    --output $output `
    --nologo

if ($LASTEXITCODE -ne 0) {
    throw "Build falhou com código $LASTEXITCODE."
}

$dll = Join-Path $output 'COTLMP.BaseFreedom.dll'
if (-not (Test-Path -LiteralPath $dll)) {
    throw "Build finalizou, mas a DLL esperada não foi encontrada: $dll"
}

Write-Host "Build concluído: $dll"
