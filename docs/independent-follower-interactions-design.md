# Independent follower interactions — technical design

## Problem

The original follower interaction path is global:

- entering a conversation sets or relies on global conversation camera state;
- camera targets and distance are replaced by a close cinematic framing;
- the initiating player can become the global `PlayerFarming.Instance`;
- `SimulationManager.Pause()` freezes the shared simulation;
- other followers are hidden;
- the HUD is hidden globally;
- the entire local session becomes subordinate to the initiating dialogue.

The follower command wheel has a second global dependency. Although every wheel instance owns its own items, target vector, labels, eye, material and coroutine selection state, `UIRadialMenuBase.Update` and `DoWheelLoop.MoveNext` read input from the singleton `UINavigatorNew.AllowInputOnlyFromPlayer`.

This is disruptive in local multiplayer because a routine action by one player interrupts the other player and two visible wheel instances still follow one global input owner.

## Product direction

Follower interactions should behave like the independent planting selector:

- the interaction belongs to the initiating `PlayerFarming`;
- only the initiator and selected follower are reserved;
- the shared base camera continues tracking all active players;
- the other player keeps movement, harvesting and unrelated safe interactions;
- up to two command wheels may be open simultaneously;
- each wheel is rendered as a compact local overlay above its initiator;
- each wheel keeps the original radial behavior and callbacks but reads only its owner's input;
- short text responses use the original local presentation where safe;
- closing one interaction does not overwrite unrelated player state.

## Functional scope

The consolidated milestone covers routine follower command trees rather than broad follower categories:

- awake, sleeping and bed-rest followers when their concrete command tree is routine;
- children, sick, old, dissenting, zombie and mutated followers where eligible;
- drunk, scared, terrified and snowman states where eligible;
- Poet, FluteLover, Spy and unique followers only when no progression sequence is active;
- worker commands, sleep, food, drink, gifts, necklaces, animals and punishments;
- Bless, Intimidate, Dance, Romance, Pet, Cuddle, Bully, Reassure and Surveillance;
- movement and safe collection/harvest continuity for the non-owner player.

Long scripted quest conversations, level-up, `GiveLeaderItem`, Sin collection, lightning, directed tutorial objectives and unknown future commands remain on the original global path.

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

A follower may have only one active owner. This milestone permits at most two simultaneous local follower sessions.

## Camera policy

For local follower interactions:

- suppress conversation camera target replacement;
- suppress conversation offset and depth-of-field changes;
- bypass the conversation coroutine that waits for the camera to stop;
- temporarily hide `MMConversation.isPlaying` only while `CameraFollowTarget.LateUpdate` executes, restoring it immediately afterward;
- do not pause the simulation;
- do not hide the HUD or show the letterbox;
- keep the existing Base Freedom dynamic camera responsible for framing all players;
- preserve the original cinematic path for classified story interactions.

## Player-state policy

During a local interaction:

- the original initiator/follower animation callbacks remain responsible for their states;
- do not call global `SetMainPlayer`, `ResetMainPlayer` or `SetStateForAllPlayers` effects from the local stack;
- do not alter the other player's state machine;
- preserve the origin session through delayed command callbacks;
- permit only conservative collect/harvest/resource interactions for the non-owner during local dialogue;
- retain the session through long command animations until the original interaction `Close` executes;
- restore session bookkeeping on close, cancel, follower removal or plugin disposal.

## Radial input architecture

### Stock behavior retained

The original `UIFollowerInteractionWheelOverlayController` and inherited `UIRadialMenuBase` remain authoritative for:

- `_targetVector` and analog radial selection;
- wheel-item visibility and availability;
- selected/deselected visual transitions;
- eye, pupil and radial material movement;
- item title and description;
- categories, pagination and subcommands;
- accept handling;
- `MakeChoice`, `OnItemChosen` and original gameplay callbacks.

No parallel replacement selection model is maintained.

### Per-instance owner scope

`FollowerInteractionRadialIsolationController` patches the stock radial execution boundary:

- before each follower-wheel `Update`, set the singleton navigator owner to that wheel's session owner;
- restore the previous singleton owner after that instance finishes;
- apply the same scope to each generated `MoveNext` of that wheel's `DoWheelLoop` coroutine;
- resolve the iterator method through Harmony's enumerator helper rather than depending on compiler-generated type names.

This works because the original radial menu already maintains all selection and visual state per instance; only the owner lookup was global.

### Global navigator policy

While two follower wheels are active:

- suppress `UINavigatorNew.Update`;
- clear its global selectable;
- do not invoke its shared `OnCancelDown`, because every active `UIMenuBase` subscribes to that delegate;
- poll `InputManager.UI.GetCancelButtonDown(owner)` once per owner and dispatch cancel only to the corresponding wheel.

When one wheel remains, restore the original single-wheel navigator behavior with that wheel's owner.

### Base owner maintenance guard

`IndependentFollowerInteractionController.Tick` normally maintains the singleton owner for every active local session. During overlap this would alternate the owner each frame.

`FollowerInteractionBaseOwnerGuardPatch` therefore allows owner maintenance only when appropriate:

- one local session: preserve original behavior;
- two active wheels: suppress global owner writes because each wheel scopes its own execution;
- one active wheel plus another command session cleaning up: only the session with the visible wheel may maintain ownership;
- no wheel plus overlapping sessions: only the active local conversation may maintain ownership.

## UI layout policy

The wheel remains the original game object:

- compact scale;
- placement follows the initiator's `CameraBone` in screen space;
- position recalculated after the shared camera;
- screen coordinates converted into the wheel canvas coordinate space;
- clamped inside canvas bounds;
- adaptive horizontal separation when two wheels would overlap;
- original placement retained if camera or canvas contracts are unavailable.

## Dialogues and global modals

The game exposes one global conversation/summary stack. These paths are serialized rather than duplicated.

When a command opens Read Thoughts, View Traits or another global conversation/summary:

- retain the originating session;
- close the other follower wheel first;
- release the other player;
- continue through the original callback and UI path;
- preserve localization, objectives and save effects.

## Original methods retained

Gameplay and save mutations remain in the original callbacks, including:

- follower task assignment;
- loyalty changes;
- routine interaction effects;
- follower animations;
- inventory and objective effects associated with original commands.

## Removed experimental layers

The consolidated architecture removes the overlapping prototypes that attempted to solve ownership outside the stock radial instance:

- global navigator time slicing;
- direct replacement radial navigation;
- selectable-owner rewriting as the primary input model;
- separate selectable bridge;
- separate modal serialization controller.

## Fallback and safety

- feature disabled by default;
- exact reflected contracts are required before concurrent radial mode starts;
- story/tutorial/quest/level-up interactions preserve original behavior when concrete progression signals are present;
- unknown command roots use fail-closed fallback;
- maximum of two follower wheels in this milestone;
- no save mutation is implemented by Base Freedom;
- no Unity operation runs on a background thread;
- diagnostics remain disabled during normal use;
- PR remains draft until the complete 0.11.0 runtime checkpoint passes.

## Validation

The gameplay checklist is documented in:

```text
docs/independent-follower-interactions-validation.md
```

The 0.10.1 failure analysis and 0.11.0 replacement boundary are documented in:

```text
docs/follower-interaction-validation-result-0.10.1.md
```
