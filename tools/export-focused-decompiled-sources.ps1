[CmdletBinding()]
param(
    [string]$RepositoryPath = (Split-Path -Parent $PSScriptRoot),

    [string]$OutputDirectory,

    [switch]$KeepExpandedDirectory
)

$ErrorActionPreference = 'Stop'

function Get-RelativePathPortable {
    param(
        [Parameter(Mandatory = $true)]
        [string]$BasePath,

        [Parameter(Mandatory = $true)]
        [string]$ChildPath
    )

    $resolvedBasePath = [System.IO.Path]::GetFullPath($BasePath).TrimEnd('\', '/') + [System.IO.Path]::DirectorySeparatorChar
    $resolvedChildPath = [System.IO.Path]::GetFullPath($ChildPath)
    $baseUri = [Uri]$resolvedBasePath
    $childUri = [Uri]$resolvedChildPath
    $relativeUri = $baseUri.MakeRelativeUri($childUri).ToString()
    $relativePath = $relativeUri.Replace('/', [System.IO.Path]::DirectorySeparatorChar)

    return [Uri]::UnescapeDataString($relativePath)
}

$repositoryRoot = [System.IO.Path]::GetFullPath($RepositoryPath)
$decompiledRoot = Join-Path $repositoryRoot 'analysis-local\decompiled'

if (-not (Test-Path -LiteralPath $decompiledRoot -PathType Container)) {
    throw "Local decompilation directory was not found: $decompiledRoot. Run tools\decompile-game-local.ps1 first."
}

if ([string]::IsNullOrWhiteSpace($OutputDirectory)) {
    $OutputDirectory = Join-Path $repositoryRoot 'diagnostics-local\focused-decompiled-review'
}
else {
    $OutputDirectory = [System.IO.Path]::GetFullPath($OutputDirectory)
}

$archivePath = "$OutputDirectory.zip"

$targetFileNames = @(
    # Shared interaction and player ownership.
    'Interaction.cs',
    'Interactor.cs',
    'PlayerFarming.cs',
    'StateMachine.cs',
    'CoopManager.cs',
    'InputManager.cs',
    'RewiredUIInputSource.cs',
    'GeneralInputSource.cs',

    # Validated planting reference implementation.
    'FarmPlot.cs',
    'UIItemSelectorOverlayController.cs',
    'UIManager.cs',
    'UIMenuBase.cs',
    'UISubmenuBase.cs',
    'ItemSelector.cs',
    'GenericInventoryItem.cs',
    'UIInventoryItem.cs',
    'UIMenuControlPrompts.cs',
    'UINavigatorNew.cs',
    'UINavigator.cs',
    'IMMSelectable.cs',
    'MMButton.cs',
    'CoopIndicatorIcon.cs',

    # Primary follower interaction and follower state.
    'interaction_FollowerInteraction.cs',
    'Follower.cs',
    'FollowerBrain.cs',
    'FollowerInfo.cs',
    'FollowerTask.cs',
    'FollowerThought.cs',
    'FollowerThoughts.cs',
    'FollowerCommands.cs',
    'FollowerCommandGroup.cs',
    'FollowerCommandGroups.cs',
    'FollowerCommandFinal.cs',

    # Follower wheel and local command UI candidates.
    'FollowerInteractionWheel.cs',
    'FollowerInteractionWheelItem.cs',
    'UIFollowerInteractionWheelController.cs',
    'InteractionWheel.cs',
    'InteractionWheelItem.cs',
    'RadialControllerNonUI.cs',
    'MMRadialLayoutGroup.cs',
    'MMUIRadialGraphic.cs',

    # Conversation, dialogue and cinematic ownership.
    'MMConversation.cs',
    'Conversation.cs',
    'ConversationAction.cs',
    'LetterBox.cs',
    'MMUIDialogWindow.cs',
    'CameraFollowTarget.cs'
)

if (Test-Path -LiteralPath $OutputDirectory) {
    Remove-Item -LiteralPath $OutputDirectory -Recurse -Force
}

if (Test-Path -LiteralPath $archivePath) {
    Remove-Item -LiteralPath $archivePath -Force
}

New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null

$allSourceFiles = Get-ChildItem -LiteralPath $decompiledRoot -Recurse -File -Filter '*.cs'
$manifestRows = [System.Collections.Generic.List[object]]::new()
$foundCount = 0

foreach ($targetFileName in $targetFileNames) {
    $matches = @($allSourceFiles | Where-Object { $_.Name -ieq $targetFileName })

    if ($matches.Count -eq 0) {
        $manifestRows.Add([pscustomobject]@{
            RequestedFile = $targetFileName
            Status = 'missing'
            SourceRelativePath = ''
            ExportRelativePath = ''
            Sha256 = ''
            SizeBytes = 0
        })
        continue
    }

    foreach ($match in $matches) {
        $relativeSourcePath = Get-RelativePathPortable -BasePath $decompiledRoot -ChildPath $match.FullName
        $safeRelativePath = $relativeSourcePath.Replace(':', '_')
        $destinationPath = Join-Path $OutputDirectory $safeRelativePath
        $destinationDirectory = Split-Path -Parent $destinationPath

        New-Item -ItemType Directory -Force -Path $destinationDirectory | Out-Null
        Copy-Item -LiteralPath $match.FullName -Destination $destinationPath -Force

        $hash = (Get-FileHash -LiteralPath $destinationPath -Algorithm SHA256).Hash.ToLowerInvariant()
        $manifestRows.Add([pscustomobject]@{
            RequestedFile = $targetFileName
            Status = 'found'
            SourceRelativePath = $relativeSourcePath
            ExportRelativePath = Get-RelativePathPortable -BasePath $OutputDirectory -ChildPath $destinationPath
            Sha256 = $hash
            SizeBytes = $match.Length
        })
        $foundCount++
    }
}

$manifestPath = Join-Path $OutputDirectory 'focused-source-manifest.json'
$manifest = [ordered]@{
    GeneratedAt = [DateTimeOffset]::Now.ToString('o')
    DecompiledRoot = $decompiledRoot
    FoundFiles = $foundCount
    RequestedFiles = $targetFileNames.Count
    Files = $manifestRows
}

$utf8WithoutBom = [System.Text.UTF8Encoding]::new($false)
[System.IO.File]::WriteAllText(
    $manifestPath,
    ($manifest | ConvertTo-Json -Depth 5),
    $utf8WithoutBom)

if ($foundCount -eq 0) {
    throw 'None of the focused source files were found in the local decompilation output.'
}

Compress-Archive -Path (Join-Path $OutputDirectory '*') -DestinationPath $archivePath -CompressionLevel Optimal

Write-Host "Focused decompiled source export created: $archivePath"
Write-Host "Files found: $foundCount"

$missingFiles = @($manifestRows | Where-Object { $_.Status -eq 'missing' } | Select-Object -ExpandProperty RequestedFile)
if ($missingFiles.Count -gt 0) {
    Write-Warning "Files not found: $($missingFiles -join ', ')"
}

Write-Host 'The archive is local diagnostic material. Do not add it or the expanded directory to Git.'

if (-not $KeepExpandedDirectory) {
    Remove-Item -LiteralPath $OutputDirectory -Recurse -Force
    Write-Host 'Expanded directory removed; only the ignored ZIP remains.'
}
else {
    Write-Host "Expanded directory retained: $OutputDirectory"
}
