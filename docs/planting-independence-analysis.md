# Planting independence analysis

## Scope

This document records the static findings used to design independent seed-selection flows for local multiplayer in the base.

Sources reviewed locally and kept outside Git:

- `Interaction.cs`;
- `Interactor.cs`;
- `FarmPlot.cs`;
- `PlayerFarming.cs`;
- `Interaction_SiloSeeder.cs`;
- `Interaction_StructureMenu.cs`;
- `CropController.cs`;
- `UIItemSelectorOverlayController.cs`;
- `UIManager.cs`;
- `UIMenuBase.cs`;
- `UISubmenuBase.cs`;
- `ItemSelector.cs`;
- `StateMachine.cs`;
- `CoopManager.cs`;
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

This proves that `FarmPlot` passes a player-specific owner into the menu API. The cross-player replacement occurs below the farm plot.

### Seeder silo

`Interaction_SiloSeeder.OnInteract` follows the same ownership pattern:

- common interaction state is assigned;
- the initiating player becomes inactive;
- `UIManager.ShowItemSelector` receives the interaction's `playerFarming`;
- the selector instance is captured by local callbacks;
- hiding the selector restores the initiating state and clears the silo reservation.

The same item-selector implementation is therefore shared by farm plots and seed storage.

## Root cause confirmed from expanded source

### New selector creation is not cached

Every `UIManager.ShowItemSelector` overload creates a new `UIItemSelectorOverlayController` from `ItemSelectorOverlayTemplate`, calls its matching `Show` overload and returns the new instance.

The conflict is not caused by `UIManager` reusing one cached selector.

### `Awake` globally closes existing selectors

`UIItemSelectorOverlayController.Awake` performs this sequence:

1. executes the base menu initialization;
2. captures the current location;
3. initializes its canvas group;
4. calls `CloseAllOverLays()` whenever `SelectorOverlays` is non-empty;
5. adds the new instance to `SelectorOverlays`.

This is the direct reason that opening the second player's selector hides the first player's selector before the new instance receives its `playerFarming` owner.

The safe interception point is therefore the `UIManager.ShowItemSelector` call scope combined with `UIItemSelectorOverlayController.CloseAllOverLays`, not a rewrite of `FarmPlot.OnInteract`.

### Same-player replacement still must be preserved

Suppressing the global close unconditionally would allow one player to create duplicate selectors. The independent flow must:

- suppress `CloseAllOverLays` only while a planting/fertiliser selector is being instantiated;
- keep one active selector per owner;
- explicitly hide an older selector belonging to the same owner;
- leave explicit global close calls and unrelated selector contexts unchanged.

### Item selector is outside `UIMenuBase.ActiveMenus`

`UIItemSelectorOverlayController` overrides `_addToActiveMenus` with `false`. Its replacement is therefore not caused by `UIMenuBase.ActiveMenus`, `CurrentMenu` or the normal active-menu stack.

### Selector buttons already receive the initiating player

During `OnShowStarted`, each generated inventory button receives the selector's `playerFarming`. Mouse prevention also uses that player's Rewired controller set. This existing ownership must be preserved rather than replaced.

### Hide lifecycle writes states for all players

`UIItemSelectorOverlayController.OnHideStarted` iterates every `PlayerFarming`. When a selector closes, it can move another player's state from `InActive` to `Idle` even while that other player still owns an active selector.

The patch must preserve the original owner restoration while snapshotting and restoring the states of other players that still have active selectors.

### Selector positioning assumes a single overlay

`UpdateSelectorLocations` iterates `SelectorOverlays`, but writes the current instance's `_itemSelectorRectTransform` for every owner encountered. With multiple overlays, each instance can end the loop positioned over the last selector owner.

The narrow compatibility fix is to execute the original method with a temporary view containing only the current registered selector, then restore the shared list immediately.

### Global navigation remains the final unresolved layer

The Game Knowledge Pack confirms that `UINavigatorNew` has one global `_currentSelectable` and one global `_allowInputOnlyFromPlayer`. It also owns global navigation delay/hold fields and the `OnCancelDown` event.

`MMButton` already exposes a `playerFarming` owner plus `TryNavigateUp`, `TryNavigateDown`, `TryNavigateLeft`, `TryNavigateRight` and `TryPerformConfirmAction` methods. This supports a narrow multiplexing strategy that reuses the game's own navigation logic instead of reproducing item selection.

The remaining source review must verify how `UINavigatorNew.Update` mutates its global state so that those fields can be snapshotted and restored per active planting owner.

## Shared-state risks

### Interaction-level player field

`Interaction` stores the most recent initiator in one `_playerFarming` field. This is safe only while a single player owns a given interaction instance. The base class also exposes:

- `allowMultipleInteractors`;
- `CanMultiplePlayersInteract`;
- `InputOnlyFromInteractingPlayer`;
- `SwitchMainPlayerOnInteract`;
- `IndicatorPlayerFarmings`.

The distinction between a list of highlighted players and one active `_playerFarming` is important. Enabling multiple interactors alone does not create independent menu ownership.

### Global main player

The common interaction implementation calls `PlayerFarming.SetMainPlayer(state)` when `SwitchMainPlayerOnInteract` is enabled. `SetMainPlayer` replaces the static `PlayerFarming.Instance` and refreshes the player list.

The independent selector controller therefore records the owner supplied to `ShowItemSelector` and does not infer ownership later from `PlayerFarming.Instance`.

### Global all-player state helpers

`PlayerFarming.SetStateForAllPlayers` writes the requested state to every player except an optional exclusion. It is not used by the independent planting implementation.

## Implementation in version 0.5.0

`IndependentPlantingController` currently implements the deterministic lifecycle fixes behind a disabled-by-default configuration:

- detects planting and fertiliser contexts at `UIManager.ShowItemSelector`;
- suppresses the implicit `CloseAllOverLays` call only during selector construction;
- registers selectors by their real initiating `PlayerFarming`;
- replaces only an older selector owned by the same player;
- preserves the original inventory, selection and planting callbacks;
- restores other active owners' state after one selector begins hiding;
- isolates selector positioning per registered instance;
- clears registrations on destroy and stale Unity objects;
- falls back to original behavior when types, fields or ownership cannot be resolved.

No source body from the game is copied into the plugin.

## Remaining implementation constraint

Before enabling the feature for a game test, the branch must complete player-specific navigation and cancellation routing. The next static export is limited to navigation/input classes and does not require a gameplay session.
