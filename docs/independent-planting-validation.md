# Independent planting validation

## Scope

This protocol validates version `0.5.1` of the experimental independent planting flow.

The feature is restricted to item selectors whose context is:

- `Plant`;
- `AddFertiliser`.

It does not alter follower interactions, generic menus, inventory storage, saves or the dynamic base camera.

## Technical checkpoint

The implementation now covers:

1. independent selector creation;
2. ownership by initiating `PlayerFarming`;
3. suppression of global close only for planting/fertiliser construction;
4. one active selector per owner;
5. owner-specific hide callbacks and state restoration;
6. independent selector positioning;
7. independent selection index and navigation delay per owner;
8. owner-specific accept and cancel input;
9. restoration of the original `UINavigatorNew` when fewer than two planting selectors remain;
10. fallback to the original navigator when reflected contracts or input methods are unavailable.

The feature remains disabled by default.

## Preconditions

- Game closed before configuration or installation.
- Branch `agent/independent-planting` checked out.
- Runtime Diagnostics disabled.
- Interaction Recorder disabled.
- Two local players active with separate controllers.
- A save with at least two empty farm plots and more than one available seed type.

## Build and installation

```powershell
git switch agent/independent-planting
git pull

.\tools\configure-runtime-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false

.\tools\configure-interaction-recorder.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false

.\tools\configure-independent-planting.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $true

.\tools\build-release.ps1

.\tools\install-local.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

Expected plugin log:

```text
Carregando COTLMP Base Freedom v0.5.1.
[BF-PLANT] STARTED
[BF-PLANT-NAV] STARTED
```

## Test matrix

### A. Baseline with one selector

1. Player 1 opens one empty farm plot.
2. Navigate left and right.
3. Cancel.
4. Open again and choose a seed.

Pass criteria:

- behavior remains equivalent to the original game;
- only Player 1 becomes inactive while the selector is open;
- cancellation restores Player 1;
- confirmation plants the selected seed once;
- no duplicate inventory consumption.

### B. Simultaneous opening

1. Player 1 opens an empty farm plot and leaves the selector open.
2. Player 2 opens another empty farm plot.

Pass criteria:

- Player 1 selector remains visible;
- Player 2 receives a separate selector;
- each selector remains positioned over its owner;
- both players remain associated with their own selector;
- log contains `MULTIPLEX_ENTER owners=2`.

### C. Independent navigation

With both selectors open:

1. Player 1 moves its selection at least twice.
2. Player 2 remains idle.
3. Player 2 then moves its selection independently.
4. Alternate navigation rapidly between both controllers.

Pass criteria:

- Player 1 input never changes Player 2 selection;
- Player 2 input never changes Player 1 selection;
- both menus can show their own selected item simultaneously;
- no input repetition, skipped items or cross-menu navigation;
- logs identify selection changes with different owners.

### D. Independent confirmation

1. With both selectors open, choose different seed types.
2. Player 1 confirms first.
3. Player 2 leaves its selector open for several seconds.
4. Player 2 confirms afterward.

Pass criteria:

- confirming Player 1 does not hide Player 2 selector;
- Player 2 remains inactive until its own selector closes;
- each farm plot receives the seed selected by its owner;
- inventory quantities decrease exactly once per planting;
- after Player 1 closes, the original navigator is restored for the remaining Player 2 selector;
- log contains `MULTIPLEX_EXIT remainingOwners=1`.

### E. Independent cancellation

1. Reopen two selectors.
2. Player 1 cancels.
3. Player 2 continues navigating and confirms.
4. Repeat with the cancellation order reversed.

Pass criteria:

- cancellation closes only the owner's selector;
- the other player remains inactive and retains control of its selector;
- no seed is consumed by cancellation;
- the remaining selector continues to navigate and confirm normally.

### F. Same-owner replacement

1. Player 1 opens a selector.
2. Without using Player 2, attempt to initiate another planting selector for Player 1.

Pass criteria:

- at most one active planting selector remains for Player 1;
- the old same-owner selector closes cleanly;
- no selector becomes orphaned or permanently blocks Player 1.

### G. Fertiliser selector

When an applicable fertiliser interaction is available, repeat simultaneous opening, navigation, confirmation and cancellation.

Pass criteria are identical to planting, including single inventory consumption.

### H. Regression checks

After completing the scenarios:

- harvest wood, stone and berries with both players;
- open an unrelated normal menu;
- interact with a follower;
- separate the players and verify the dynamic camera;
- return to a single planting selector.

Pass criteria:

- unrelated interactions retain their previous behavior;
- the feature does not intercept non-planting item selectors;
- FPS and frame pacing remain stable;
- no periodic diagnostic pause returns;
- dynamic camera remains functional.

## Diagnostic export

After closing the game:

```powershell
.\tools\export-interaction-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

Expected file:

```text
diagnostics-local\interaction-session-latest.txt
```

The export includes:

- `[BF-PLANT]` lifecycle events;
- `[BF-PLANT-NAV]` owner, selection, confirmation, cancellation and fallback events;
- plugin version;
- installed DLL list;
- `[Independent Planting]` configuration;
- exceptions and warnings from the same game session.

## Immediate rollback

With the game closed:

```powershell
.\tools\configure-independent-planting.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false
```

The feature is runtime-configured and does not migrate or modify save data. Disabling it restores the original game selector behavior on the next launch.

## Stop conditions

Close the game and disable the feature immediately if any of these occurs:

- FPS collapse or repeated frame stalls;
- both selectors stop responding;
- one controller operates both selectors;
- confirmation consumes more than one item;
- the wrong plot receives the selected item;
- a player remains permanently inactive after every selector closes;
- an exception references `IndependentPlantingController` or `IndependentPlantingNavigationController`.
