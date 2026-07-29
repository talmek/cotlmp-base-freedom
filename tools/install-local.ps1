[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$GamePath,

    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',

    [switch]$Build
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$buildScript = Join-Path $PSScriptRoot 'build-release.ps1'
$artifact = Join-Path $repoRoot "artifacts\$Configuration\COTLMP.BaseFreedom.dll"
$pluginDirectory = Join-Path $GamePath 'BepInEx\plugins\COTLMP.BaseFreedom'

if ($Build) {
    & $buildScript -Configuration $Configuration
}

if (-not (Test-Path -LiteralPath $artifact)) {
    throw "DLL não encontrada: $artifact. Execute tools/build-release.ps1 ou use -Build."
}

if (-not (Test-Path -LiteralPath (Join-Path $GamePath 'BepInEx'))) {
    throw "Instalação do BepInEx não encontrada em: $GamePath"
}

New-Item -ItemType Directory -Force -Path $pluginDirectory | Out-Null
Copy-Item -LiteralPath $artifact -Destination $pluginDirectory -Force

Write-Host "Plugin instalado em: $pluginDirectory"
Write-Host 'Abra o jogo e verifique BepInEx\LogOutput.log.'
