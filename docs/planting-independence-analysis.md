# Planting independence analysis

## Scope

This document records the static findings and implementation decisions used to create independent seed and fertiliser selectors for local multiplayer in the base.

Sources reviewed locally and kept outside Git include:

- `Interaction.cs`;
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
- `GenericInventoryItem.cs`;
- `UINavigatorNew.cs`;
- `MMButton.cs`;
- `IMMSelectable.cs`;
- `InputManager.cs`;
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

This proves that `FarmPlot` passes a player-specific owner into the menu API.

### Seeder silo

`Interaction_SiloSeeder.OnInteract` follows the same ownership pattern:

- common interaction state is assigned;
- the initiating player becomes inactive;
- `UIManager.ShowItemSelector` receives the interaction's `playerFarming`;
- the selector instance is captured by local callbacks;
- hiding the selector restores the initiating state and clears the silo reservation.

The same item-selector implementation is shared by farm plots and seed storage.

## Root cause

`UIManager.ShowItemSelector` creates a new `UIItemSelectorOverlayController` for each call. The selector is not reused from a single cached instance.

The destructive cross-player behavior originates in `UIItemSelectorOverlayController.Awake`:

1. the new selector initializes;
2. it checks the static `SelectorOverlays` collection;
3. when any previous selector exists, it calls `CloseAllOverLays`;
4. all existing selectors are hidden;
5. only afterward is the new selector added and later assigned its `playerFarming` owner by `Show`.

Therefore, Player 2 closes Player 1's selector before the new selector even knows who owns it.

## Additional shared-state defects

### Interaction-level owner

`Interaction` stores the most recent initiator in one `_playerFarming` field. This remains safe only while one owner controls each interaction instance. Enabling `allowMultipleInteractors` alone does not create independent ownership.

### Global main player

The common interaction implementation can call `PlayerFarming.SetMainPlayer(state)`, replacing the static `PlayerFarming.Instance`. Any UI path that reads this static instead of the owner passed into `ShowItemSelector` can observe the wrong player.

### Global state helpers

`PlayerFarming.SetStateForAllPlayers` writes to every player except an optional exclusion. Independent planting must not call this helper.

### Hide lifecycle

`UIItemSelectorOverlayController.OnHideStarted` loops through all players. Without protection, closing one selector can return another owner to `Idle` even though that owner's selector remains open.

### Selector positioning

`UpdateSelectorLocations` loops through every selector but writes to the current instance's `_itemSelectorRectTransform`. With multiple overlays, the same selector can be repositioned repeatedly using other owners.

### Global navigation

`UINavigatorNew` owns one global navigation state:

- `_currentSelectable`;
- `_allowInputOnlyFromPlayer`;
- `_selectionDelay`;
- `_buttonDownDelay`;
- `_navigationHold`;
- confirmation and cancellation dispatch.

Its `Update` chooses one `PlayerFarming`, preferring the current selectable's owner. Consequently, keeping two selectors alive is insufficient: only one menu can receive the stock navigator's input at a time.

Each `MMButton`, however, already exposes:

- `playerFarming`;
- `TryNavigateLeft/Right/Up/Down`;
- `TryPerformConfirmAction`;
- `OnSelect` and `OnDeselect` behavior;
- owner-specific navigation relationships.

This allows narrow multiplexing without replacing item population or planting callbacks.

## Implementation 0.5.0: lifecycle ownership

`IndependentPlantingController` applies only when `[Independent Planting] Enabled = true` and only for selector contexts `Plant` and `AddFertiliser`.

It:

- marks the nested `UIManager.ShowItemSelector` construction scope;
- suppresses `CloseAllOverLays` only inside that scope;
- registers selectors by the actual `PlayerFarming` passed to `Show`;
- replaces only an older selector owned by the same player;
- preserves original inventory, selection, consumption and planting callbacks;
- snapshots and restores other active owners around `OnHideStarted`;
- temporarily isolates `SelectorOverlays` during positioning;
- removes destroyed or stale registrations;
- falls back to the original game behavior when reflected contracts cannot be resolved.

## Implementation 0.5.1: navigation multiplexing

`IndependentPlantingNavigationController` patches only `UINavigatorNew.Update`.

The original update continues unchanged when:

- the feature is disabled;
- fewer than two independent planting/fertiliser owners are active;
- owner-specific input methods cannot be resolved;
- selector ownership is unavailable.

When two or more owners have active planting selectors, the controller:

1. suppresses the single global navigator update for that frame;
2. reads each selector's owner and populated inventory buttons;
3. maintains a separate selected index, navigation delay and button delay per owner;
4. reads accept, cancel and axes from the game's UI input source using each `PlayerFarming`;
5. filters navigation candidates so a button cannot cross into another owner's selector;
6. invokes the stock `MMButton` confirmation method, preserving original callbacks;
7. invokes cancellation only on the owner's selector;
8. restores `UINavigatorNew` to the remaining owner's selected button when multiplexing ends.

The implementation deliberately does not rewrite:

- `FarmPlot.OnInteract`;
- seed/fertiliser item population;
- quantity calculation;
- item consumption;
- plot mutation;
- save data;
- generic menu navigation.

## Safety constraints

The implementation must continue to satisfy:

1. one active planting selector per owner;
2. independent input per owner;
3. no cross-owner hide or callback;
4. owner-only state restoration;
5. exactly one inventory mutation per confirmation;
6. unchanged single-player behavior;
7. no follower-interaction changes in this PR;
8. feature disabled by default until local validation;
9. complete fallback to the stock navigator when the reflected contract is unavailable.

## Known validation focus

Static analysis cannot prove Unity EventSystem visual behavior when two `MMButton` instances receive direct `OnSelect` state simultaneously. The runtime checkpoint must explicitly verify that both menus can display independent highlights while controllers alternate input.

Mouse pointer behavior remains secondary to the initial two-controller validation because `MMButton.OnPointerEnter` still references the global navigator. Controller ownership, confirmation and cancellation are multiplexed; mouse coexistence will be evaluated only after the controller checkpoint passes.

## Validation protocol

The complete build, test matrix, diagnostic export and rollback procedure is documented in:

```text
docs/independent-planting-validation.md
```
