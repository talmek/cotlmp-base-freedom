# Independent follower interactions — 0.8.2 validation

## Scope

Validate the comprehensive local-follower milestone for two-player base gameplay after the camera, tutorial eligibility and wheel-layout corrections.

This checkpoint covers one local follower interaction at a time. A second simultaneous follower interaction remains deliberately blocked until per-owner radial navigation is implemented.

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
- the other player can continue moving and may use safe collect/harvest/resource interactions;
- short follower dialogue uses the original speech bubble with no letterbox or camera control.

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

## Focused checkpoint

### A. Wheel ownership and tracking

1. Place both players in the base.
2. Player 1 interacts with an eligible follower.
3. Confirm that the wheel appears above Player 1 instead of at the screen center.
4. Keep Player 1 stationary and move Player 2 far enough to pan or zoom the shared camera.
5. Confirm that the wheel continues following Player 1's on-screen position.
6. Move Player 2 in the opposite direction and repeat.
7. Cancel using Player 1.
8. Confirm that the wheel disappears and both player/follower states recover.

### B. Symmetry

1. Repeat the same test with Player 2 as initiator.
2. Confirm that the wheel follows Player 2 and only Player 2 operates it.
3. Move Player 1 to force camera reframing.

### C. Command lifecycle

1. Execute one normal worker command.
2. Execute one longer action such as Bless, Intimidate, Dance, Pet or Cuddle.
3. Keep the non-owner player moving throughout the action.
4. Confirm that the follower result and cleanup remain correct.

### D. Read thoughts

1. Select Surveillance / read thoughts.
2. Confirm that dialogue appears without cinematic camera control.
3. Move the non-owner player during the text.
4. Advance and close the text using only the initiating controller.

### E. Progression fallback

Test one follower with an obvious quest, level-up or scripted indicator.

Expected result: only that specific interaction uses the original cinematic/global path.

## Simultaneous follower interactions

Do not treat simultaneous follower wheels as supported in 0.8.2. The existing ownership guard blocks the second interaction intentionally.

Reason: the game exposes one global radial navigator. Supporting two wheels requires a dedicated per-owner radial navigation layer analogous to independent planting. Removing the guard without that navigator would cause input crossover or an inaccessible wheel.

## Stop conditions

Stop the session immediately if any of these occur:

- the wheel remains centered or does not follow its owner;
- the wheel exits the visible canvas;
- the shared camera loses one player or remains stuck after closing;
- the non-owner becomes permanently inactive;
- the follower remains in manual control after closing;
- the wheel receives input from the wrong controller;
- a menu or speech bubble remains orphaned;
- a Base Freedom exception is logged.

## Expected log markers

Startup:

```text
Carregando COTLMP Base Freedom v0.8.2.
[BF-FOLLOWER] TUTORIAL_SCOPE globalFlag=advisory
[BF-FOLLOWER] STARTED
[BF-FOLLOWER-LAYOUT] STARTED mode=owner-head-screen-to-canvas phase=late-update
```

Eligible interaction:

```text
[BF-FOLLOWER] LOCAL_BEGIN
[BF-FOLLOWER] WHEEL_LOCAL
[BF-FOLLOWER-LAYOUT] BOUND owner=... wheel=... mode=screen-to-parent-local
```

Local dialogue:

```text
[BF-FOLLOWER] DIALOG_LOCAL_BEGIN
[BF-FOLLOWER] DIALOG_LOCAL_END
```

Fallback:

```text
[BF-FOLLOWER] ORIGINAL_PATH ... reason=...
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

Export only after the gameplay test; the previously attached file still contained the older 0.8.0 session.

## Rollback

After the controlled session:

```powershell
.\tools\configure-independent-follower-interactions.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false
```

Independent planting can remain enabled.
