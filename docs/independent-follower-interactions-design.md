# Independent follower interactions — technical design

## Problem

The original follower interaction path is global:

- the initiating player can become the global `PlayerFarming.Instance`;
- the simulation may be paused;
- HUD, letterbox and camera targets may be changed globally;
- `MMConversation.isPlaying` makes `CameraFollowTarget.LateUpdate` enter conversation framing;
- conversation text waits for the shared camera to stop;
- one follower interaction interrupts the complete local multiplayer session.

## Product direction

Routine follower interactions should belong to the initiating player:

- only the initiator and selected follower are reserved;
- the shared Base Freedom camera continues framing all active players;
- the other player remains free to move and perform safe world interactions;
- the original command wheel is compact and follows the initiator;
- short localized text uses the original speech bubble without global camera control;
- original gameplay callbacks remain responsible for save mutations and effects.

## 0.8.0 classification model

The local path is no longer selected from broad exclusions such as unique follower, cursed state or trait.

Before creating a local session, the classifier reproduces the actual high-level branches of `interaction_FollowerInteraction.OnInteract` and builds the current `FollowerCommandGroups.DefaultCommands` tree.

The interaction is local only when every emitted command is present in the validated routine policy.

### Routine conditions supported

- awake, sleeping and bed-rest followers;
- children;
- zombies and mutated followers;
- dissenters;
- ill and old followers after their first explanatory dialogue;
- drunk, scared, terrified and existential-dread followers;
- snowman followers;
- Poet and FluteLover traits outside the Poet reward sequence;
- Spy trait outside the active leave-cult catch sequence;
- unique followers when their current command tree is routine;
- normal work, social, food, drink, gift, necklace, animal, punishment and contextual commands.

### Original path retained

- active `Objectives_TalkToFollower` and scripted `GetPlayerAttention` branches;
- tutorials;
- level-up;
- lightning protection;
- floating / collection of Sin;
- first injured and first old-age explanatory dialogue;
- active Spy catch;
- active Poet reward;
- unique-follower `GiveLeaderItem` progression;
- unknown commands or missing contracts.

This makes the fallback specific to the attempted interaction rather than permanent for the follower category.

## Ownership model

A local session stores:

- initiating `PlayerFarming`;
- selected follower;
- `interaction_FollowerInteraction`;
- wheel and local conversation state;
- command-execution lifetime.

Only one follower interaction is local at a time in the current milestone. A command session remains alive after the wheel closes and is released only when the original `Close` routine completes. This covers long Bless, Intimidate, Dance, Pet, Cuddle, Bully, Reassure, Surveillance and similar flows.

## Camera and conversation policy

Suppressing only `ControlCamera` is insufficient because the game also:

- waits in `MMConversation.WaitForCameraToStop`;
- reads `MMConversation.isPlaying` directly from `CameraFollowTarget.LateUpdate`.

For a local conversation, 0.8.0:

- bypasses only the camera-stop wait;
- temporarily exposes `isPlaying=false` only to the camera `LateUpdate` call;
- restores the field immediately after that camera frame;
- preserves text paging, localization, callbacks and conversation state;
- suppresses global camera target, offset and depth-of-field changes;
- suppresses local `ResetMainPlayer` calls;
- retains the shared Base Freedom camera.

## UI policy

### Command wheel

- original content and callbacks;
- complete contextual command tree validated before local use;
- input owner set to the initiating player;
- compact scale and position above the initiator;
- no global pause or camera zoom.

### Short dialogue

- original `MMConversation.SpeechBubble`;
- no letterbox;
- no global camera control;
- no camera-stop wait;
- initiating player owns dialogue input.

### Surveillance

`Surveillance` uses the game's follower summary menu rather than a normal conversation. It remains on the local session, with global camera offset and HUD hiding suppressed, until the original menu callback closes the interaction.

## Original methods retained

The mod does not reproduce gameplay effects. Original callbacks continue to perform:

- work and role assignment;
- loyalty and adoration changes;
- gifts, food, drinks and necklaces;
- Bless, Intimidate, Dance, Romance, Pet, Cuddle, Bully and Reassure;
- imprisonment, reeducation and daycare;
- follower summary and objective completion;
- murder and other confirmed routine actions;
- all associated save and inventory mutations.

If a local action causes level-up, the local session ends before `LevelUpRoutine` so the dedicated sequence remains original.

## Fail-safe behavior

- feature disabled by default;
- unknown command means original path;
- missing quest, follower or command-tree contracts mean original path;
- each optional runtime patch fails independently;
- no Unity work on a background thread;
- no direct save writes by Base Freedom;
- quest, tutorial and cinematic progression remains owned by the game.

## Static review result

The review covered the interaction entry point, contextual command generation, all current follower command items, conversation lifecycle, camera lifecycle, summary-menu flow, command completion and cleanup.

The 0.8.0 implementation therefore represents the consolidated static scope. Additional categories should not be added by repeated trial and error; future fallback expansion should occur only when the game introduces a new command or a runtime test exposes a concrete missed branch.

## Evidence and validation

The complete scope analysis is documented in:

```text
docs/follower-interaction-scope-matrix-0.8.0.md
```

The consolidated gameplay checkpoint is documented in:

```text
docs/independent-follower-interactions-validation.md
```
