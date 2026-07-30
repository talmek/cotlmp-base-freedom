# Independent follower interactions — 0.11.0 validation

## Scope

Validate the consolidated two-player local-follower implementation after replacing the experimental navigator/selectable layers with per-instance stock radial ownership.

This checkpoint covers:

- one local follower interaction;
- two simultaneous follower wheels;
- independent analog selection and confirmation;
- independent cancel;
- handoff back to the original single-wheel path;
- serialization of global follower summary/conversation UI;
- cleanup and reopening.

## Expected local behavior

For an eligible follower interaction:

- the original command callbacks remain responsible for gameplay and save mutations;
- the command wheel belongs to the initiating `PlayerFarming`;
- the wheel is scaled and follows the initiator's on-screen head position;
- camera pan or zoom caused by the other player also moves the wheel so it remains attached to the initiator;
- the wheel is clamped inside the canvas bounds;
- the normal interaction path does not pause the simulation;
- the HUD and letterbox remain visible/unchanged;
- cinematic camera offset, target replacement and depth-of-field changes are suppressed;
- the Base Freedom shared camera continues framing both players;
- the other player can continue moving and may use safe collect/harvest/resource interactions.

With two wheels:

- the original `UIRadialMenuBase` selection, eye, labels, submenus and callbacks remain active per wheel;
- each wheel temporarily scopes the singleton input owner only while its own `Update` or `DoWheelLoop.MoveNext` executes;
- the global `UINavigatorNew.Update` is suspended;
- cancel is polled and dispatched per initiating player;
- no replacement direct-selection model runs in parallel.

## Contextual command scope

The local wheel accepts every command in the current validated command matrix, including routine work, sleep, food, drink, gifts, necklaces, animals, Bless, Intimidate, Dance, Romance, Pet, Cuddle, Bully, Reassure and Surveillance.

The original path is preserved for concrete progression or scripted branches such as quests, directed follower conversations, level-up, `GiveLeaderItem`, Sin, lightning and unknown future commands.

`DataManager.InTutorial` is advisory only; concrete tutorial objectives and scripted branches remain protected.

## Safety setup

With the game closed:

```powershell
.\tools\configure-runtime-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false

.\tools\configure-interaction-recorder.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false

.\tools\configure-independent-planting.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $true

.\tools\configure-independent-follower-interactions.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $true
```

## Controlled checkpoint

### A. Single-wheel baseline

1. Player 1 opens an eligible follower wheel.
2. Confirm the camera remains shared and Player 2 remains free.
3. Move Player 1's analog stick through several directions.
4. Confirm the eye, highlighted item, title and description change normally.
5. Cancel with Player 1.
6. Repeat with Player 2.

### B. Two-wheel ownership

1. Player 1 opens a follower wheel.
2. Without closing it, Player 2 opens another follower wheel.
3. Confirm both wheels remain separated and attached to their initiators.
4. Move only Player 1's analog stick for several seconds.
5. Confirm only Player 1's eye, item highlight, title and description change.
6. Stop Player 1 completely.
7. Move only Player 2's analog stick.
8. Confirm only Player 2's wheel changes.
9. Alternate the two controls slowly, then rapidly.
10. Confirm there is no cross-wheel movement or loss of control.

### C. Independent confirmation

1. Open two wheels again.
2. Select a simple available command on Player 1's wheel.
3. Confirm with Player 1 only.
4. Verify exactly one command executes for Player 1's follower.
5. Verify Player 2's wheel remains open and controllable.
6. Repeat symmetrically with Player 2 after cleanup.

### D. Independent cancel and handoff

1. Open two wheels.
2. Cancel Player 2's wheel using only Player 2.
3. Confirm Player 1's wheel remains open.
4. Confirm Player 1 immediately controls the remaining wheel through the original single-wheel path.
5. Cancel the remaining wheel.
6. Repeat with the opposite order.

### E. Submenus and pagination

1. Open a wheel that has a category, submenu or multiple pages.
2. Navigate into the submenu while another wheel is open.
3. Confirm only the originating wheel changes category.
4. Use cancel/back on that owner.
5. Confirm the other wheel is unchanged.

### F. Global summary / Read Thoughts

1. Open two wheels.
2. Select Surveillance / Read Thoughts on one wheel.
3. Confirm the non-originating wheel closes before the global summary/conversation appears.
4. Confirm its player is released and can move.
5. Confirm the summary belongs to the selected follower and origin player.
6. Close the summary and verify cleanup.

### G. Reopening and cleanup

1. Complete or cancel both sessions.
2. Open two new follower interactions with different followers.
3. Repeat independent analog movement and cancel.
4. Confirm no old wheel, label, selection, owner or input subscription remains active.

### H. Progression fallback

Test one follower with an obvious quest, level-up or scripted indicator.

Expected result: only that specific interaction uses the original cinematic/global path.

## Stop conditions

Stop the session immediately if any of these occur:

- either wheel reacts to the other controller;
- one controller loses its own wheel;
- the wheel remains centered or does not follow its owner;
- the wheel exits the visible canvas;
- the shared camera loses one player or remains stuck after closing;
- the non-owner becomes permanently inactive;
- the follower remains in manual control after closing;
- cancel closes both wheels;
- a command is executed twice;
- the wrong follower or player receives a command;
- a menu or speech bubble remains orphaned;
- a `[BF-FOLLOWER-RADIAL]` failure marker is logged;
- a Base Freedom exception is logged.

## Expected log markers

Startup:

```text
Carregando COTLMP Base Freedom v0.11.0.
[BF-FOLLOWER] STARTED
[BF-FOLLOWER-RADIAL] BASE_OWNER_GUARD_STARTED
[BF-FOLLOWER-RADIAL] STARTED mode=stock-radial-per-instance-owner-scope
[BF-FOLLOWER-LAYOUT] STARTED
```

Two active wheels:

```text
[BF-FOLLOWER] LOCAL_BEGIN
[BF-FOLLOWER] WHEEL_LOCAL
[BF-FOLLOWER-LAYOUT] BOUND
[BF-FOLLOWER-RADIAL] BASE_OWNER_UPDATES_FILTERED mode=dual-wheel-instance-scope
[BF-FOLLOWER-RADIAL] DUAL_ENTER owners=2
[BF-FOLLOWER-RADIAL] INPUT_BOUND
```

Per-owner cancel:

```text
[BF-FOLLOWER-RADIAL] CANCEL owner=...
[BF-FOLLOWER-RADIAL] DUAL_EXIT remaining=1 owner=...
```

Global modal serialization:

```text
[BF-FOLLOWER-RADIAL] MODAL_SERIALIZED origin=... releasedOtherWheels=1
```

Cleanup:

```text
[BF-FOLLOWER] WHEEL_END
[BF-FOLLOWER] LOCAL_END
```

The following obsolete markers must not appear because their controllers were removed:

```text
[BF-FOLLOWER-CONCURRENCY]
[BF-FOLLOWER-DIRECT-NAV]
[BF-FOLLOWER-OWNER]
[BF-FOLLOWER-SELECTABLE]
[BF-FOLLOWER-MODAL]
```

Failure markers that must not appear:

```text
[BF-FOLLOWER-RADIAL] START_FAILED
[BF-FOLLOWER-RADIAL] PATCH_FAILED
[BF-FOLLOWER-RADIAL] OWNER_SCOPE_FAILED
[BF-FOLLOWER-RADIAL] INPUT_UNAVAILABLE
[BF-FOLLOWER-RADIAL] CANCEL_FAILED
[BF-FOLLOWER-RADIAL] BASE_OWNER_GUARD_FAILED
```

## Evidence export

After closing the game:

```powershell
.\tools\export-interaction-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

The output is:

```text
diagnostics-local\interaction-session-latest.txt
```

## Rollback

After the controlled session:

```powershell
.\tools\configure-independent-follower-interactions.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false
```

Independent planting can remain enabled.
