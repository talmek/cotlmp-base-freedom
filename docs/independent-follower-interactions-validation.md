# Independent follower interactions — 0.8.0 validation

## Scope

Validate the consolidated local-follower implementation for two-player base gameplay.

The local path is now selected from the exact command tree and active branch, not from broad exclusions by follower trait, cursed state or unique identity.

Routine states covered include sleeping, child, zombie, dissenter, ill, old, drunk, scared, mutated, snowman, Poet, FluteLover, Spy and unique followers when their current interaction is not a progression sequence.

This is the first meaningful gameplay checkpoint after the complete static scope review. No additional decompiled-source export is required before this test.

## Expected local behavior

For an eligible interaction:

- the original gameplay and save callbacks remain intact;
- the wheel belongs to the initiating `PlayerFarming`;
- the wheel is compact and follows the initiator;
- simulation pause, global player-state changes, HUD hiding and cinematic camera operations are suppressed;
- the shared Base Freedom camera keeps both players framed;
- the non-owner can move and perform safe collection/harvest interactions;
- short text uses the original localized speech bubble without waiting for the camera;
- long routine commands remain locally owned until their original `Close` finishes;
- only one follower interaction is local at a time in this checkpoint.

## Expected original fallback

The original global path must remain active for:

- active follower quests and `GetPlayerAttention` story/onboarding complaints;
- tutorials;
- level-up;
- lightning protection;
- floating / collection of Sin;
- first injured or first old-age explanatory dialogue;
- Spy catch while leaving the cult;
- Poet reward sequence;
- unique-follower `GiveLeaderItem` progression;
- any command unknown to the validated policy.

## Installation

With the game closed:

```powershell
git switch agent/independent-follower-interactions
git pull

.\tools\configure-independent-follower-interactions.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false

.\tools\build-release.ps1

.\tools\install-local.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"

.\tools\configure-independent-follower-interactions.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $true
```

Keep runtime diagnostics and the interaction recorder disabled. Independent planting may remain enabled.

## Consolidated checkpoint

### A. Sleeping and awake

1. Interact with a sleeping follower.
2. Confirm that `WakeUp` appears in the local wheel.
3. Move Player 2 while the wheel is open.
4. Cancel once, then reopen and execute `WakeUp`.
5. Repeat open/cancel with an awake follower.

### B. Routine command and long animation

1. Execute a work assignment.
2. Execute one available animation command such as Bless, Intimidate, Dance, Pet, Cuddle, Bully or Reassure.
3. During the full animation, move Player 2 and separate the players enough to exercise shared-camera framing.
4. Confirm that the local session remains active until the command finishes and that both actors are released afterward.

### C. Contextual follower

Test at least one available contextual follower:

- child;
- ill or old;
- dissenter;
- scared or terrified;
- zombie or mutated;
- snowman;
- Poet or FluteLover;
- Spy not currently leaving the cult;
- unique follower without an active secret-item command.

Expected: its contextual command tree opens locally without zooming or freezing Player 2.

### D. Surveillance / follower summary

1. Select Surveillance.
2. Confirm that camera offset and HUD hiding are not applied globally.
3. Keep Player 2 moving while the summary is open.
4. Close the summary and confirm that the initiating player and follower are released correctly.

### E. Short dialogue

Trigger one routine command that displays a short refusal or status response, such as no available work, illness, hunger or weather restriction.

Expected:

- localized speech bubble appears without letterbox;
- the text does not wait for the shared camera to stop;
- Player 2 remains free;
- the shared camera does not enter conversation zoom.

### F. Explicit fallback

Test one available quest, tutorial or level-up interaction.

Expected: `[BF-FOLLOWER] ORIGINAL_PATH` is logged and the original cinematic/global behavior is preserved for that interaction.

## Stop conditions

Stop immediately if:

- the camera remains stuck after closing;
- Player 2 permanently loses movement;
- a follower remains in manual control;
- a wheel, summary or speech bubble remains orphaned;
- the wrong controller owns the UI;
- a routine command changes the wrong follower;
- a quest, tutorial or level-up is incorrectly routed to the local path;
- a Base Freedom exception is logged.

## Expected markers

Startup:

```text
Carregando COTLMP Base Freedom v0.8.0.
[BF-FOLLOWER] ROUTINE_SCOPE safeCommands=...
[BF-FOLLOWER] ELIGIBILITY_PATCHED mode=exact-original-branch-matrix
[BF-FOLLOWER] RUNTIME_SCOPE_STARTED patched=...
[BF-FOLLOWER] STARTED
```

Local path:

```text
[BF-FOLLOWER] LOCAL_BEGIN
[BF-FOLLOWER] COMMAND_FILTER
[BF-FOLLOWER] WHEEL_LOCAL
[BF-FOLLOWER] SUPPRESS_GLOBAL
[BF-FOLLOWER] LOCAL_END
```

Short dialogue:

```text
[BF-FOLLOWER] DIALOG_LOCAL_BEGIN
[BF-FOLLOWER] DIALOG_LOCAL_END
```

Fallback:

```text
[BF-FOLLOWER] ORIGINAL_PATH ... reason=...
```

## Export and rollback

After closing the game:

```powershell
.\tools\export-interaction-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"

.\tools\configure-independent-follower-interactions.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false
```

Attach `diagnostics-local\interaction-session-latest.txt` and one short video covering the wheel, a long command and Player 2 movement.
