[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'dotnet SDK was not found in PATH.'
}

$repoRoot = Split-Path -Parent $PSScriptRoot
$toolDirectory = Join-Path $repoRoot 'analysis-local\tools\ilspycmd'
$toolExecutable = Join-Path $toolDirectory 'ilspycmd.exe'

New-Item -ItemType Directory -Force -Path $toolDirectory | Out-Null

if (Test-Path -LiteralPath $toolExecutable) {
    Write-Host 'Updating local ilspycmd tool...'
    & dotnet tool update ilspycmd --tool-path $toolDirectory
}
else {
    Write-Host 'Installing local ilspycmd tool...'
    & dotnet tool install ilspycmd --tool-path $toolDirectory
}

if ($LASTEXITCODE -ne 0) {
    throw "ilspycmd setup failed with exit code $LASTEXITCODE."
}

Write-Host "ilspycmd ready: $toolExecutable"
Write-Host 'The tool and all decompiled output remain under analysis-local and are ignored by Git.'
