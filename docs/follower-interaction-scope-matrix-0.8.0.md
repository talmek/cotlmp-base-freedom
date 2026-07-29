# Follower interaction scope matrix — 0.8.0

## Purpose

This matrix replaces broad exclusions by follower identity, trait or condition with classification based on the exact branch that `interaction_FollowerInteraction.OnInteract` will execute.

The guiding rule is:

- routine command tree: local multiplayer path;
- active progression or scripted sequence: original game path;
- unknown command or missing runtime contract: original game path.

## Routine states now eligible for the local path

The following conditions no longer force fallback by themselves:

- awake followers;
- `Sleep` and `SleepBedRest`, including `WakeUp`;
- children and daycare commands;
- zombies;
- dissenters;
- illness and bed rest;
- old age;
- drunk followers;
- scared, terrified and existential-dread followers;
- mutated followers;
- snowman followers;
- Poet and FluteLover traits;
- Spy trait when the follower is not actively leaving the cult;
- unique followers when their current command tree is routine;
- ordinary cursed-state command trees after their first scripted introduction has already occurred.

This is safe because the game builds a contextual `FollowerCommandGroups.DefaultCommands` tree for each of these states. The 0.8.0 classifier validates that complete tree before opening the local wheel.

## Routine commands included

The validated local command set covers all commands currently emitted by `FollowerCommandItems` except commands explicitly tied to progression.

Functional groups include:

- work and role assignment;
- sleep, wake-up and bed rest;
- food and drink selection;
- gifts, necklaces and animal gifts;
- Bless, Intimidate, Dance, Romance, Pet, Cuddle, Bully and Reassure;
- Surveillance / follower summary;
- tax collection, bribery and extortion;
- imprisonment, reeducation and daycare;
- murder confirmation and other ordinary command confirmations;
- contextual child, dissenter, elderly, sick, scared, drunk, mutated, snowman, Poet, FluteLover, Spy and unique-follower menus.

Gameplay effects and save mutations continue to run through the original callbacks.

The local session remains owned after the wheel closes and is released only when the original interaction `Close` executes. This prevents long animations and the Surveillance summary menu from losing camera, input and cleanup protection partway through the command.

## Exact conditions that retain the original path

### Progression and scripted dialogue

- an active `Objectives_TalkToFollower` targeting that follower;
- a `GetPlayerAttention` task other than `ShowTwitchMessage`;
- an active tutorial;
- a follower already ready to level up;
- `GiveLeaderItem`, used by unique-follower secret-item progression;
- any unknown command introduced by a future game update.

### Explicit cinematic or special sequences

- lightning protection;
- floating / collecting Sin through `GiveSinToPlayer`;
- the first injured-follower explanatory dialogue;
- the first old-age explanatory dialogue;
- catching a Spy while it is leaving the cult;
- the Poet reward sequence after its progress threshold;
- level-up triggered after a routine action.

For these cases, the local session is not created, or it is ended before the dedicated sequence begins. Camera, pause, HUD and progression behavior remain original.

## Camera and dialogue corrections

The original conversation system has two independent global-camera mechanisms:

1. `MMConversation.WaitForCameraToStop` waits while the shared camera is moving;
2. `CameraFollowTarget.LateUpdate` changes zoom, movement and vertical framing whenever `MMConversation.isPlaying` is true.

Setting only `ControlCamera=false` was therefore insufficient.

For a validated local follower conversation, 0.8.0 now:

- bypasses only the camera-stop wait;
- temporarily hides `MMConversation.isPlaying` only from `CameraFollowTarget.LateUpdate` and restores it immediately afterward;
- keeps conversation paging, callbacks and localization active;
- suppresses local calls to `ResetMainPlayer`;
- suppresses `HideOtherFollowers` and `ShowOtherFollowers` for the owned interaction;
- retains the Base Freedom shared camera for both players.

## Fail-safe behavior

The local path is fail-closed:

- failure to inspect the follower, quest state or command tree returns to the original path;
- a command not present in the validated policy returns to the original path;
- missing game methods disable only their corresponding runtime patch;
- the feature remains disabled by default;
- no background-thread Unity work is introduced;
- no save data is written directly by Base Freedom.

## Static review conclusion

The review covered the interaction entry point, every contextual command group, all current command items, conversation and camera lifecycle, follower summary flow, long command lifetime and cleanup.

The resulting scope is intentionally comprehensive for the current game build. Further expansion should be driven by a concrete new game command or a runtime branch that the matrix reports as unknown, not by repeated category-by-category trial and error.

## Test scope after static consolidation

One consolidated gameplay checkpoint is sufficient for this implementation:

- sleeping and awake followers;
- a condition-specific follower, such as child, ill, old, dissenter or scared;
- a Poet, FluteLover, Spy or unique follower in a routine state when available;
- movement and resource collection by the non-owner;
- shared camera during wheel and short dialogue;
- one long routine animation command;
- Surveillance / follower summary;
- one explicit fallback, such as level-up, quest or tutorial.
