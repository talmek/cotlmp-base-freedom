[CmdletBinding()]
param(
    [string]$RepositoryPath = (Split-Path -Parent $PSScriptRoot),

    [string]$OutputDirectory
)

$ErrorActionPreference = 'Stop'

$repositoryRoot = [System.IO.Path]::GetFullPath($RepositoryPath)
$assemblyPath = Join-Path $repositoryRoot 'references-local\Managed\Assembly-CSharp.dll'
$toolExecutable = Join-Path $repositoryRoot 'analysis-local\tools\ilspycmd\ilspycmd.exe'

if (-not (Test-Path -LiteralPath $assemblyPath -PathType Leaf)) {
    throw "Assembly-CSharp reference was not found: $assemblyPath. Run tools\setup-references.ps1 first."
}

if (-not (Test-Path -LiteralPath $toolExecutable -PathType Leaf)) {
    throw "ilspycmd was not found: $toolExecutable. Run tools\setup-analysis-tools.ps1 first."
}

if ([string]::IsNullOrWhiteSpace($OutputDirectory)) {
    $OutputDirectory = Join-Path $repositoryRoot 'diagnostics-local\follower-interaction-types'
}
else {
    $OutputDirectory = [System.IO.Path]::GetFullPath($OutputDirectory)
}

$archivePath = "$OutputDirectory.zip"

$typeNames = @(
    'Lamb.UI.FollowerInteractionWheel.UIFollowerInteractionWheelOverlayController',
    'Lamb.UI.FollowerInteractionWheel.CommandItem',
    'Lamb.UI.UIManager',
    'Lamb.UI.UIItemSelectorOverlayController',
    'src.UINavigator.UINavigatorNew',
    'FollowerCommandItems',
    'FollowerCommandGroups',
    'interaction_FollowerInteraction',
    'MMTools.MMConversation'
)

if (Test-Path -LiteralPath $OutputDirectory) {
    Remove-Item -LiteralPath $OutputDirectory -Recurse -Force
}

if (Test-Path -LiteralPath $archivePath) {
    Remove-Item -LiteralPath $archivePath -Force
}

New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null

$manifestRows = [System.Collections.Generic.List[object]]::new()
$foundCount = 0
$utf8WithoutBom = [System.Text.UTF8Encoding]::new($false)

foreach ($typeName in $typeNames) {
    $safeName = [Regex]::Replace($typeName, '[^A-Za-z0-9._-]', '_')
    $destinationPath = Join-Path $OutputDirectory "$safeName.cs"

    $output = @(& $toolExecutable -t $typeName $assemblyPath 2>&1)
    $exitCode = $LASTEXITCODE
    $text = ($output | ForEach-Object { $_.ToString() }) -join [Environment]::NewLine

    if ($exitCode -ne 0 -or [string]::IsNullOrWhiteSpace($text)) {
        $manifestRows.Add([pscustomobject]@{
            TypeName = $typeName
            Status = 'missing'
            ExportFile = ''
            Sha256 = ''
            SizeBytes = 0
            ExitCode = $exitCode
            Message = $text
        })
        continue
    }

    [System.IO.File]::WriteAllText($destinationPath, $text, $utf8WithoutBom)
    $hash = (Get-FileHash -LiteralPath $destinationPath -Algorithm SHA256).Hash.ToLowerInvariant()
    $size = (Get-Item -LiteralPath $destinationPath).Length

    $manifestRows.Add([pscustomobject]@{
        TypeName = $typeName
        Status = 'found'
        ExportFile = [System.IO.Path]::GetFileName($destinationPath)
        Sha256 = $hash
        SizeBytes = $size
        ExitCode = $exitCode
        Message = ''
    })
    $foundCount++
}

$manifest = [ordered]@{
    GeneratedAt = [DateTimeOffset]::Now.ToString('o')
    AssemblyPath = $assemblyPath
    FoundTypes = $foundCount
    RequestedTypes = $typeNames.Count
    Types = $manifestRows
}

$manifestPath = Join-Path $OutputDirectory 'follower-interaction-type-manifest.json'
[System.IO.File]::WriteAllText(
    $manifestPath,
    ($manifest | ConvertTo-Json -Depth 5),
    $utf8WithoutBom)

if ($foundCount -eq 0) {
    throw 'None of the requested follower interaction types could be decompiled.'
}

Compress-Archive -Path (Join-Path $OutputDirectory '*') -DestinationPath $archivePath -CompressionLevel Optimal
Remove-Item -LiteralPath $OutputDirectory -Recurse -Force

Write-Host "Follower interaction type export created: $archivePath"
Write-Host "Types found: $foundCount / $($typeNames.Count)"

$missingTypes = @($manifestRows | Where-Object { $_.Status -eq 'missing' } | Select-Object -ExpandProperty TypeName)
if ($missingTypes.Count -gt 0) {
    Write-Warning "Types not found: $($missingTypes -join ', ')"
}

Write-Host 'The archive is local diagnostic material. Do not add it to Git.'
