# Independent follower interactions — 0.7.0 validation

## Scope

Validate the first conservative local-follower milestone for two-player base gameplay.

This checkpoint applies only to normal adult followers in routine states. Quest followers, unique followers, level-up-ready followers, cursed/special states, tutorials and cinematic interactions remain on the original global path.

## Expected local behavior

For an eligible follower interaction:

- the original command callbacks remain responsible for gameplay and save mutations;
- the command wheel belongs to the initiating `PlayerFarming`;
- the wheel is scaled and positioned above the initiator;
- the normal interaction path does not pause the simulation;
- the HUD and letterbox remain visible/unchanged;
- cinematic camera offset, target replacement and depth-of-field changes are suppressed;
- the Base Freedom shared camera continues framing both players;
- only one follower interaction may be local at a time in this milestone;
- the other player can continue moving and may use safe collect/harvest/resource interactions;
- short follower dialogue uses the original speech bubble with no letterbox or camera control.

## Command scope

The local wheel keeps:

- worker commands;
- Bless;
- Intimidate;
- Surveillance / read thoughts.

Unsafe or cinematic commands are filtered from the local wheel. They remain available through the original path for followers that are classified outside the local milestone.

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

## Consolidated test

### A. Open and cancel

1. Place both players in the base and keep them separated enough to observe the shared camera.
2. Player 1 interacts with a normal adult follower.
3. Confirm that the wheel appears compactly above Player 1.
4. Move Player 2 while the wheel is open.
5. Cancel with Player 1.
6. Confirm that the follower and Player 1 return to normal control.

### B. Worker command

1. Open the same follower with Player 1.
2. Select a normal worker command.
3. Confirm that the follower receives the selected task.
4. Confirm that Player 2 remains free and the camera does not zoom.

### C. Bless and Intimidate

1. Run Bless on one eligible follower.
2. Run Intimidate on another eligible follower when available.
3. Confirm that loyalty/action results remain correct.
4. Confirm that the other player is not frozen during the routines.

### D. Read thoughts

1. Select Surveillance / read thoughts.
2. Confirm that dialogue appears as a compact speech bubble without letterbox.
3. Move Player 2 during the text.
4. With Player 2, collect or harvest a nearby safe resource while the text remains active.
5. Advance and close the text using only the initiating controller.

### E. Conservative fallback

Test one follower with an obvious special condition, such as a pending quest or level-up indicator.

Expected result: the original cinematic/global path remains active for that interaction.

## Stop conditions

Stop the session immediately if any of these occur:

- the shared camera loses one player or remains stuck after closing;
- Player 2 becomes permanently inactive;
- the follower remains in manual control after closing;
- the wheel receives input from the wrong controller;
- an unsafe command disappears from the original fallback path;
- a menu or speech bubble remains orphaned;
- the same follower can be owned by two interactions simultaneously;
- a Base Freedom exception is logged.

## Expected log markers

Startup:

```text
Carregando COTLMP Base Freedom v0.7.0.
[BF-FOLLOWER] STARTED
```

Eligible interaction:

```text
[BF-FOLLOWER] LOCAL_BEGIN
[BF-FOLLOWER] COMMAND_FILTER
[BF-FOLLOWER] WHEEL_LOCAL
```

Local dialogue:

```text
[BF-FOLLOWER] DIALOG_LOCAL_BEGIN
[BF-FOLLOWER] DIALOG_LOCAL_END
```

Global effects removed from the local path:

```text
[BF-FOLLOWER] SUPPRESS_GLOBAL
```

Fallback:

```text
[BF-FOLLOWER] ORIGINAL_PATH
```

Cleanup:

```text
[BF-FOLLOWER] LOCAL_END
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

A short gameplay video is useful for checking camera continuity, wheel placement and movement of the non-owner player.

## Rollback

After the controlled session:

```powershell
.\tools\configure-independent-follower-interactions.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false
```

Independent planting can remain enabled.
