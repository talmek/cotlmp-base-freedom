# Planting independence analysis

## Scope

This document records the static findings used to design independent seed-selection flows for local multiplayer in the base.

Sources reviewed locally and kept outside Git:

- `Interaction.cs`;
- `FarmPlot.cs`;
- `PlayerFarming.cs`;
- `Interaction_SiloSeeder.cs`;
- `Interaction_StructureMenu.cs`;
- `CropController.cs`;
- the sanitized Game Knowledge Pack.

No decompiled source is included in this repository.

## Confirmed execution path

### Farm plot

When an empty farm plot is interacted with:

1. `FarmPlot.OnInteract(StateMachine)` resolves the initiating `PlayerFarming` from the supplied state.
2. The common `Interaction.OnInteract` stores that player in the interaction-level `_playerFarming` field.
3. The initiating player's state changes to `InActive`.
4. `UIManager.ShowItemSelector` is called with the initiating `PlayerFarming` and a planting context.
5. Selection and hidden callbacks capture the initiating player, state and returned selector instance.
6. The hidden callback restores control only when `UIItemSelectorOverlayController.CanRegainControl(playerFarming)` permits it.

This proves that `FarmPlot` passes a player-specific owner into the menu API. The cross-player replacement therefore occurs below the farm plot, inside the UI manager/menu lifecycle or a shared active-menu registry.

### Seeder silo

`Interaction_SiloSeeder.OnInteract` follows the same ownership pattern:

- common interaction state is assigned;
- the initiating player becomes inactive;
- `UIManager.ShowItemSelector` receives the interaction's `playerFarming`;
- the selector instance is captured by local callbacks;
- hiding the selector restores the initiating state and clears the silo reservation.

The same item-selector implementation is therefore shared by farm plots and seed storage.

## Shared-state risks already confirmed

### Interaction-level player field

`Interaction` stores the most recent initiator in one `_playerFarming` field. This is safe only while a single player owns a given interaction instance. The base class also exposes:

- `allowMultipleInteractors`;
- `CanMultiplePlayersInteract`;
- `InputOnlyFromInteractingPlayer`;
- `SwitchMainPlayerOnInteract`;
- `IndicatorPlayerFarmings`.

The distinction between a list of highlighted players and one active `_playerFarming` is important. A patch must not assume that enabling multiple interactors alone creates independent ownership.

### Global main player

The common interaction implementation calls `PlayerFarming.SetMainPlayer(state)` when `SwitchMainPlayerOnInteract` is enabled. `SetMainPlayer` replaces the static `PlayerFarming.Instance` and refreshes the player list.

This global promotion can affect any UI routine that reads `PlayerFarming.Instance` instead of the owner passed into `ShowItemSelector`.

### Global all-player state helpers

`PlayerFarming.SetStateForAllPlayers` writes the requested state to every player except an optional exclusion. It is used by common interaction/hold paths and must not be invoked by the independent planting patch.

### Shared menu registries

The Game Knowledge Pack confirms that `UIItemSelectorOverlayController` contains:

- a public `playerFarming` owner field;
- a static `SelectorOverlays` collection;
- `CloseAllOverLays`;
- `CanRegainControl`;
- `Show` overloads;
- hide/show lifecycle methods;
- cancel and item-selection handlers.

`UIManager` exposes one item-selector template and generic active-menu helpers. Source bodies are required to determine whether a new selector:

- reuses one cached instance;
- closes every selector in `SelectorOverlays`;
- replaces `CurrentMenu`;
- or is closed by the base `UIMenuBase` active-menu policy.

## Implementation constraints

The first functional patch must satisfy all of the following:

1. Preserve one selector instance per initiating player.
2. Route input through each selector's `playerFarming`/Rewired owner.
3. Prevent one player's show/hide lifecycle from firing another player's callbacks.
4. Restore only the state of the player whose selector closed.
5. Avoid changing inventory semantics or planting callbacks.
6. Preserve current single-player behavior.
7. Avoid altering follower interactions in the planting PR.
8. Remain disabled by default until local validation.

## Patch strategy under evaluation

The preferred strategy, subject to the expanded source review, is:

- intercept item-selector creation rather than rewriting `FarmPlot.OnInteract`;
- keep the game's original selector population, selection and hide callbacks;
- replace only global close/cache/active-menu behavior for planting contexts;
- maintain a weak registry keyed by initiating `PlayerFarming`;
- clean registry entries on hide, destroy, scene transition and player removal;
- permit the original behavior whenever multiplayer ownership cannot be resolved.

This is deliberately narrower than cloning the entire planting routine.

## Required expanded source review

The second focused export must include:

- `UIItemSelectorOverlayController.cs`;
- `UIManager.cs`;
- `UIMenuBase.cs`;
- `UISubmenuBase.cs`;
- `ItemSelector.cs`;
- `Interactor.cs`;
- `StateMachine.cs`;
- `CoopManager.cs`.

Once those bodies are reviewed, the branch can implement the exact interception point without another gameplay diagnostic session.
