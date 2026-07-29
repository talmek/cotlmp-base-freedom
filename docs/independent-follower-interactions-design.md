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

## 0.7.1 functional milestone

The first milestone covers normal adult followers in routine states:

- open and close the follower interaction wheel;
- worker commands;
- wake sleeping or bed-rest followers through the original `WakeUp` command;
- bless;
- intimidate when available;
- read thoughts / surveillance;
- compact speech-bubble presentation;
- movement and safe collection/harvest continuity for the non-owner player.

Only one follower interaction is local at a time in this checkpoint. Long scripted quest conversations, level-up interactions, cursed or unique followers, forced tutorials and story cinematics remain on the original global path.

## Ownership model

Each active local follower interaction stores:

- initiating `PlayerFarming` and instance ID;
- selected follower and instance ID;
- `interaction_FollowerInteraction` instance;
- command-wheel instance;
- local conversation state;
- original wheel scale;
- routine classification and cleanup timestamps.

A follower may have only one active owner. A second follower interaction is blocked while the first local interaction remains active. This constraint will be revisited only after the single-local-interaction path is validated.

## Conservative classification

The local path rejects:

- unique followers;
- followers with pending quests;
- followers ready to level up;
- followers that can give sin;
- cursed or special states;
- floating, leave-cult and player-attention tasks;
- Poet, FluteLover and Spy traits;
- lightning/special interaction events.

`Sleep` and `SleepBedRest` are routine states. Their original command list is preserved through the local path, including `WakeUp` and `Surveillance` when available.

Rejected interactions keep the original behavior.

## Camera policy

For local follower interactions:

- suppress conversation camera target replacement;
- suppress conversation offset and depth-of-field changes;
- do not pause the simulation;
- do not hide the HUD or show the letterbox;
- keep the existing Base Freedom dynamic camera responsible for framing both players;
- preserve the original cinematic path for classified story interactions.

## Player-state policy

During a local interaction:

- the original initiator/follower animation callbacks remain responsible for their states;
- do not call global `SetMainPlayer` or `SetStateForAllPlayers` effects;
- do not alter the other player's state machine;
- keep navigator input directed to the initiator;
- permit only conservative collect/harvest/resource interactions for the non-owner during local dialogue;
- restore session bookkeeping on close, cancel, follower removal or plugin disposal.

## UI policy

### Command wheel

The original follower command wheel and callbacks are reused:

- command items are filtered to the validated routine subset;
- input is directed to the initiating `PlayerFarming`;
- the wheel is scaled to a compact presentation;
- it follows the initiator's camera/head transform;
- placement falls back to the original position if reflection contracts are unavailable.

### Mini dialogue

The original `MMConversation.SpeechBubble` is reused:

- `ShowLetterBox=false`;
- `ControlCamera=false`;
- no global camera events;
- no forced player-inactive or idle-on-complete transitions;
- compact speech-bubble scale;
- initiating player remains the UI input owner.

This avoids introducing a parallel dialogue renderer while retaining the game's localization, text paging and callbacks.

## Original methods retained

Gameplay and save mutations remain in the original callbacks, including:

- follower task assignment;
- loyalty changes;
- Bless and Intimidate routines;
- Surveillance / thought text selection;
- follower animations;
- inventory and objective effects associated with original commands.

## Suppressed global side effects

Only while the call stack belongs to an active local follower interaction or its local conversation, the controller suppresses:

- `PlayerFarming.SetMainPlayer`;
- `PlayerFarming.SetStateForAllPlayers`;
- `SimulationManager.Pause` / `UnPause`;
- `HUD_Manager.Hide`;
- `LetterBox.Show`;
- conversation depth-of-field and camera offset/target operations;
- global conversation camera notifications.

The suppression is scoped by exact runtime stack origin and active session ownership. Outside the local path, original methods execute unchanged.

## Fallback and safety

- feature disabled by default;
- exact reflected contracts are required before the controller starts;
- story/tutorial/quest/level-up interactions preserve original behavior;
- unsafe command roots are removed from the local wheel;
- no save mutation is implemented by Base Freedom;
- no Unity operation runs on a background thread;
- missing layout/input contracts retain original UI behavior;
- diagnostics remain disabled during normal use.

## Validation

The consolidated checkpoint is documented in:

```text
docs/independent-follower-interactions-validation.md
```

The first gameplay session must validate camera continuity, non-owner movement, sleeping follower wake-up, worker commands, Bless, Intimidate, thought speech bubbles, cancel and conservative fallback before the PR can leave draft state.
