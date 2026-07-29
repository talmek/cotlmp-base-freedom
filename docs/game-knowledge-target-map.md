# Game Knowledge target map

Generated from the sanitized metadata index for `Assembly-CSharp.dll` SHA-256:

```text
c1cfeb774dfec40055f8162279955e1582a0f9d697041a01a559681a79f9adf8
```

This document records verified type, method and field names only. It does not infer method bodies.

## Shared interaction foundation

`Interaction` is the common base for farm plots, seed silos and follower interactions.

Relevant virtual methods:

- `OnInteract(PlayerFarming)`;
- `OnBecomeCurrent(PlayerFarming)`;
- `OnBecomeNotCurrent(PlayerFarming)`;
- `OnEndInteraction()`;
- `OnEnableInteraction()`;
- `OnDisableInteraction()`;
- `get_CanMultiplePlayersInteract()`.

Relevant ownership and locking fields:

- `allowMultipleInteractors`;
- `IndicatorPlayerFarmings`;
- `InputOnlyFromInteractingPlayer`;
- `SwitchMainPlayerOnInteract`;
- `FreezeCoopPlayersOnHoldToInteract`;
- `_playerFarming`;
- static `interactions`.

These fields are primary candidates for explaining why a second player replaces the first player's current interaction or receives input from a shared UI.

## Player ownership

`PlayerFarming` exposes per-player state and several global helpers.

Relevant instance fields:

- `playerID`;
- `rewiredPlayer`;
- `interactor`;
- `currentInteraction`;
- `previousInteraction`;
- `InventoryMenu`;
- `wasInConversation`;
- `playerCanvas`.

Relevant static/global members:

- `players`;
- `playersCount`;
- `SetMainPlayer(...)` overloads;
- `ResetMainPlayer()`;
- `SetStateForAllPlayers(...)`;
- `AnyPlayerInConversation()`.

The existence of both per-player interaction fields and global main-player/state helpers means each affected flow must be checked for an unnecessary global transition.

## Planting

### `FarmPlot`

Base type: `Interaction`.

Relevant methods:

- `OnInteract(PlayerFarming)`;
- `OnBecomeCurrent(PlayerFarming)`;
- `OnBecomeNotCurrent(PlayerFarming)`;
- private `PlantSeed()`;
- `OnEnableInteraction()`;
- `OnDisableInteraction()`.

Relevant fields:

- inherited `IndicatorPlayerFarmings`;
- private `Player`;
- `_isCurrentInteraction`;
- `AllowedItemTypesToPlant`;
- `SeedIndicatorPrefab`;
- static `FarmPlots`.

The existing diagnostic session observed `IndicatorPlayerFarmings` changing between zero and one during overlapping attempts. The source body is still required to determine whether the list is being cleared globally or whether only one `PlayerFarming` can own the selector.

### `Interaction_SiloSeeder`

Base type: `Interaction`.

Relevant methods:

- `OnInteract(PlayerFarming)`;
- `OnSecondaryInteract(PlayerFarming)`;
- `OnBecomeCurrent(PlayerFarming)`;
- `OnBecomeNotCurrent(PlayerFarming)`;
- `OnEnableInteraction()`;
- `OnDisableInteraction()`.

Compiler-generated display classes contain fields named `itemSelector`, `state` and `item`, indicating that selector callbacks capture shared interaction state. The source body must determine whether the selector instance or callback state is global.

## Followers

### `interaction_FollowerInteraction`

Base type: `Interaction`.

Relevant lifecycle methods:

- `OnEnableInteraction()`;
- `OnDisableInteraction()`;
- `CacheAndSetFollower(...)`;
- `Close()` and `Close(...)`;
- `OnConversationEnd(...)`;
- `HideOtherFollowers()`;
- `ShowOtherFollowers()`.

Relevant actions:

- `BlessRoutine(...)`;
- `IntimidateRoutine(...)`;
- follower command finalization methods.

Relevant fields:

- `Activated`;
- `follower`;
- `followerInteractionWheelInstance`;
- `preventCloseOnRemovingPlayer`.

The exact component is more useful than the generic `Follower` behaviour. Generic follower position and timer changes must not dominate future diagnostics.

## Dialogue and menus

### `Lamb.UI.MMUIDialogWindow`

The type exposes `OnEnable()` and visual layout fields but no explicit player ownership field in metadata. Ownership is therefore likely held by a parent controller, the creator or a captured callback.

### Radial UI

`RadialControllerNonUI` exposes `OnEnable()`, `SetBarSize(...)` and `ShrinkBarToEmpty(...)`. Additional radial types must be reviewed together with the follower interaction wheel creator to identify whether instances are reused globally.

## Camera

`CameraFollowTarget` contains explicit global conversation and target-camera state.

Relevant methods:

- `SetTargetCamera(...)`;
- `ResetTargetCamera(...)`;
- `AddTarget(...)`;
- `RemoveTarget(...)`;
- `ClearAllTargets()`.

Relevant fields:

- `IN_CONVERSATION`;
- `distance`;
- `targetDistance`;
- `MaxZoom`;
- `MaxZoomInConversation`;
- `TargetCamera`;
- `targets`;
- static `Instance`.

The diagnostic session confirmed that follower interactions toggle `IN_CONVERSATION` and reduce camera distance. A follower fix must avoid suppressing required dialogue state while preventing global close-up and global player locking.

## Current implementation strategy

1. Export only the decompiled classes listed in `tools/export-focused-decompiled-sources.ps1`.
2. Review bodies locally; never version them.
3. Use `TargetedMethodTracer` to verify exact entry/exit order only at the final checkpoint.
4. Implement planting in a dedicated functional PR first.
5. Implement follower interaction ownership and camera behavior in a separate functional PR.
6. Keep runtime diagnostics and interaction diagnostics disabled during normal play.
