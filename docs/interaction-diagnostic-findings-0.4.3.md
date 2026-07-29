# Focused interaction diagnostic findings — 0.4.3

## Session status

The focused session was executed with:

- Base Freedom `0.4.3`;
- `Runtime Diagnostics` disabled;
- `Interaction Recorder` enabled;
- stable FPS;
- no Base Freedom exception;
- dynamic base camera still functional.

Raw logs remain local and must not be committed.

## Recorder validation

The recorder stayed within its configured budget:

- 120 tracked components;
- 32 components inspected per capture batch;
- no `BF-DIAG` snapshot;
- dynamic target replacement while menus and runtime objects were created.

## Planting evidence

The session captured `PlayerFarming`, `FarmPlot`, `CropController`, `Interaction_SiloSeeder` and seed-related interactions.

`FarmPlot.IndicatorPlayerFarmings` changed between zero and one during overlapping interaction attempts.

The Game Knowledge Pack confirms that:

- `FarmPlot` derives from `Interaction`;
- `FarmPlot` overrides `OnInteract`, `OnBecomeCurrent` and `OnBecomeNotCurrent`;
- `Interaction` contains `allowMultipleInteractors`, `InputOnlyFromInteractingPlayer`, `SwitchMainPlayerOnInteract`, `_playerFarming` and `IndicatorPlayerFarmings`;
- `PlayerFarming` contains per-player `currentInteraction`, `previousInteraction`, `playerID`, `rewiredPlayer`, `interactor` and `InventoryMenu` fields;
- `PlayerFarming` also exposes global `SetMainPlayer`, `ResetMainPlayer` and `SetStateForAllPlayers` helpers.

The source bodies are required to identify the shared transition that closes or replaces the first player's selector.

## Follower evidence

The generic `Follower` behaviour dominated snapshot changes due to movement and maintenance timers.

The relevant component `interaction_FollowerInteraction` appeared as a reference but was not independently observable through the original snapshot-only strategy.

The Game Knowledge Pack confirms relevant declared methods:

- `OnEnableInteraction`;
- `OnDisableInteraction`;
- `CacheAndSetFollower`;
- `BlessRoutine`;
- `OnConversationEnd`;
- `Close` overloads;
- `HideOtherFollowers`;
- `ShowOtherFollowers`.

## Camera evidence

`CameraFollowTarget.IN_CONVERSATION` changed from false to true during follower actions and returned to false afterward.

Conversation mode sharply reduced the observed camera distance. The Game Knowledge Pack confirms the related global members:

- `SetTargetCamera` and `ResetTargetCamera`;
- `AddTarget`, `RemoveTarget` and `ClearAllTargets`;
- `IN_CONVERSATION`;
- `MaxZoomInConversation`;
- `distance` and `targetDistance`;
- `TargetCamera` and `targets`;
- static `Instance`.

The close-up is part of a global conversation camera path, not the dynamic base zoom controller.

## UI evidence

`MMUIDialogWindow` and radial components were discovered, but snapshot discovery often established their initial state after activation.

Metadata does not expose a direct player-owner field on `MMUIDialogWindow`. Ownership is therefore likely held by its creator, parent controller or captured callback.

## Diagnostic response in 0.4.4

Version `0.4.4` adds `TargetedMethodTracer`, which instruments only methods identified by the Game Knowledge Pack:

- `FarmPlot` interaction and planting lifecycle;
- `Interaction_SiloSeeder` selector lifecycle;
- `PlayerFarming` global ownership transitions;
- `interaction_FollowerInteraction` lifecycle and conversation actions;
- `CameraFollowTarget` target-camera and target-list mutations;
- dialog and radial `OnEnable` methods.

The tracer records safe arguments and selected before/after fields without changing arguments, return values or gameplay fields.

## Required source review

No further gameplay repetition should be requested before reviewing the already generated local decompilation for:

- `Interaction.cs`;
- `FarmPlot.cs`;
- `PlayerFarming.cs`;
- `CropController.cs`;
- `Interaction_SiloSeeder.cs`;
- `Interaction_StructureMenu.cs`;
- `interaction_FollowerInteraction.cs`;
- `CameraFollowTarget.cs`;
- the discovered radial and dialog UI classes.

Use `tools/export-focused-decompiled-sources.ps1` to create an ignored ZIP containing only those files and a SHA-256 manifest.

## Functional sequence

1. Review source bodies outside Git.
2. Create a dedicated planting-independence PR.
3. Defer the next game run until that PR reaches a functional checkpoint.
4. Implement follower ownership and camera behavior in a separate PR.
