# Independent follower interactions — technical design

## Problem

The original follower interaction path is global:

- entering a conversation sets or relies on global conversation camera state;
- camera targets and distance are replaced by a close cinematic framing;
- the initiating player can become the global `PlayerFarming.Instance`;
- `SimulationManager.Pause()` freezes the shared simulation;
- other followers are hidden;
- the HUD is hidden globally;
- the interaction wheel and dialogue window are managed as shared UI;
- the entire local session becomes subordinate to the initiating dialogue.

This is disruptive in local multiplayer because a routine action by one player interrupts the other player and changes the shared camera.

## Product direction

Follower interactions should behave like the independent planting selector:

- the interaction belongs to the initiating `PlayerFarming`;
- only the initiator and selected follower are reserved;
- the shared base camera continues tracking all active players;
- the other player keeps movement, harvesting and unrelated safe interactions;
- the command wheel is rendered as a compact local overlay above the initiating player;
- short text responses and thought-reading use the original speech bubble instead of the global cinematic window;
- closing one interaction does not overwrite unrelated player state.

## 0.8.2 functional milestone

The consolidated milestone covers routine follower command trees rather than broad follower categories:

- awake, sleeping and bed-rest followers;
- children, sick, old, dissenting, zombie and mutated followers;
- drunk, scared, terrified and snowman states;
- Poet, FluteLover and Spy traits when no progression sequence is active;
- unique followers when their current command tree is routine;
- worker commands, sleep, food, drink, gifts, necklaces, animals and punishments;
- Bless, Intimidate, Dance, Romance, Pet, Cuddle, Bully, Reassure and Surveillance;
- compact speech-bubble presentation;
- movement and safe collection/harvest continuity for the non-owner player.

Only one follower interaction is local at a time in this checkpoint. Long scripted quest conversations, level-up, `GiveLeaderItem`, Sin collection, lightning, directed tutorial objectives and unknown future commands remain on the original global path.

## Eligibility model

The local path is selected from the exact branch that `interaction_FollowerInteraction.OnInteract` will execute.

Before a session is created, the implementation:

1. checks concrete story/progression conditions;
2. treats the save-wide `DataManager.InTutorial` flag as advisory, not as a blanket rejection;
3. obtains the follower's contextual `FollowerCommandGroups.DefaultCommands` tree;
4. recursively validates every command and subcommand against the known local policy;
5. falls back to the original game path when a progression command or unknown contract is found.

The fallback belongs to the current attempt, not permanently to the follower's identity, trait or condition.

## Ownership model

Each active local follower interaction stores:

- initiating `PlayerFarming` and instance ID;
- selected follower and instance ID;
- `interaction_FollowerInteraction` instance;
- command-wheel instance;
- local conversation state;
- original wheel scale;
- contextual task classification and cleanup timestamps.

A follower may have only one active owner. The current checkpoint permits only one local follower interaction because the game exposes one global radial navigator. A second follower interaction remains blocked until per-owner radial navigation is implemented.

## Camera policy

For local follower interactions:

- suppress conversation camera target replacement;
- suppress conversation offset and depth-of-field changes;
- bypass the conversation coroutine that waits for the camera to stop;
- temporarily hide `MMConversation.isPlaying` only while `CameraFollowTarget.LateUpdate` executes, restoring it immediately afterward;
- do not pause the simulation;
- do not hide the HUD or show the letterbox;
- keep the existing Base Freedom dynamic camera responsible for framing both players;
- preserve the original cinematic path for classified story interactions.

## Player-state policy

During a local interaction:

- the original initiator/follower animation callbacks remain responsible for their states;
- do not call global `SetMainPlayer`, `ResetMainPlayer` or `SetStateForAllPlayers` effects from the local stack;
- do not alter the other player's state machine;
- keep navigator input directed to the initiator;
- permit only conservative collect/harvest/resource interactions for the non-owner during local dialogue;
- retain the session through long command animations until the original interaction `Close` executes;
- restore session bookkeeping on close, cancel, follower removal or plugin disposal.

## UI policy

### Command wheel

The original follower command wheel and callbacks are reused:

- command items are validated against the contextual command tree;
- input is directed to the initiating `PlayerFarming`;
- the wheel uses a compact scale;
- placement follows the initiator's `CameraBone` in screen space;
- the position is recalculated in `LateUpdate`, after the shared camera;
- screen coordinates are converted into the wheel parent's local canvas coordinates;
- the wheel is clamped inside the canvas bounds;
- placement falls back to the original position if UI or camera contracts are unavailable.

The previous direct assignment of screen pixels to `Transform.position` was invalid for scaled screen-space canvases and caused the wheel to remain centered. `FollowerInteractionWheelLayoutController` owns the corrected layout path.

### Mini dialogue

The original `MMConversation.SpeechBubble` is reused:

- `ShowLetterBox=false`;
- `ControlCamera=false`;
- no global camera events;
- no forced global player-inactive transition;
- compact speech-bubble scale;
- initiating player remains the UI input owner.

This avoids introducing a parallel dialogue renderer while retaining localization, text paging and callbacks.

## Original methods retained

Gameplay and save mutations remain in the original callbacks, including:

- follower task assignment;
- loyalty changes;
- routine interaction effects;
- follower animations;
- inventory and objective effects associated with original commands.

## Fallback and safety

- feature disabled by default;
- exact reflected contracts are required before controllers start;
- story/tutorial/quest/level-up interactions preserve original behavior when concrete progression signals are present;
- unknown command roots use fail-closed fallback;
- no save mutation is implemented by Base Freedom;
- no Unity operation runs on a background thread;
- missing layout/input contracts retain original UI behavior;
- diagnostics remain disabled during normal use.

## Validation

The current checkpoint is documented in:

```text
docs/independent-follower-interactions-validation.md
```

The next gameplay session must validate owner-following wheel layout for both players, camera continuity, command lifecycle, thought dialogue, cleanup and explicit progression fallback before the PR can leave draft state.
