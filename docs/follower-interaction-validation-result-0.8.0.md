# Independent follower interactions — validation result 0.8.0

## Result

The 0.8.0 runtime loaded successfully, with independent follower interactions enabled, the command scope configured, the eligibility matrix patched, and the runtime camera/conversation patches active.

No local follower session was created during the test. Every attempted interaction was routed to the original game path with:

```text
[BF-FOLLOWER] ORIGINAL_PATH ... reason=tutorial-active
```

The tested followers included Mya and Gusion. The visible result therefore remained identical to the original game: cinematic camera focus and global player blocking.

## Root cause

`DataManager.InTutorial` was treated as a blanket exclusion before the classifier inspected the concrete follower interaction.

That flag is broader than an active follower tutorial branch and may remain true while ordinary follower command wheels are already available. Using it as a global rejection condition prevented all routine interactions from reaching the local path in an early-game save.

## 0.8.1 correction

The global tutorial flag is now advisory rather than a blanket fallback.

Concrete tutorial and progression paths remain on the original game flow through the existing checks for:

- targeted `Objectives_TalkToFollower` objectives;
- incomplete follower quests with immediate scripted responses;
- `GetPlayerAttention` scripted tasks;
- `LevelUp` and `GiveLeaderItem` progression commands;
- level-up readiness, Sin collection, lightning, first injury/old-age dialogue, Spy capture, and Poet reward sequences;
- unknown future command types.

The expected startup marker is:

```text
[BF-FOLLOWER] TUTORIAL_SCOPE globalFlag=advisory scriptedObjectives=true attentionTasks=true progressionCommands=true
```

Routine interactions in the same save should now reach:

```text
[BF-FOLLOWER] LOCAL_BEGIN
[BF-FOLLOWER] WHEEL_LOCAL
```

## Safety

The correction does not change save data, command callbacks, quest completion, tutorial objectives, or cinematic routines. It only prevents the broad `InTutorial` session flag from rejecting an otherwise validated routine command tree.
