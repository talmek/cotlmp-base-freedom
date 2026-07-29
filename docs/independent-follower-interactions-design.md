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
- the other player keeps movement, harvesting and unrelated interactions;
- the command wheel is rendered as a compact local overlay above the initiating player;
- short text responses and thought-reading use a compact local dialogue bubble instead of the global cinematic window;
- closing one interaction does not close or overwrite another owner's local UI.

## First functional milestone

The first milestone will cover the recurring base actions that create the largest interruption:

- open and close the follower interaction wheel;
- bless;
- intimidate when available;
- read thoughts;
- simple follower command selection.

Long scripted quest conversations, sermons, confessions, forced tutorials, level-up cinematics and story interactions remain on the original global path until explicitly classified as safe.

## Confirmed original path

The focused decompiled export contained 39 source files and its manifest hashes were validated.

### `interaction_FollowerInteraction.OnInteract`

For the normal path, the original method currently:

1. invokes `Interaction.OnInteract`;
2. calls `PlayerFarming.SetMainPlayer` with the initiator;
3. enables snappy cinematic camera behavior and depth-of-field changes;
4. caches the selected follower and swaps it to manual control;
5. hides other followers;
6. moves the initiator beside the follower;
7. calls `SimulationManager.Pause()`;
8. opens either a global conversation or the shared follower command wheel;
9. hides the HUD.

This confirms that camera, simulation, visibility, player ownership and UI must be separated together. Suppressing only the zoom would not make the interaction multiplayer-safe.

### Command wheel

The real wheel type is:

`Lamb.UI.FollowerInteractionWheel.UIFollowerInteractionWheelOverlayController`

The Game Knowledge Pack confirms:

- `Show` with five parameters and optional call-site arguments;
- `MakeChoice`;
- `OnCancelButtonInput`;
- `OnChoiceFinalized`;
- `OnShowStarted` and `OnHideStarted`;
- `OnDestroy`;
- command/category navigation;
- follower, command-stack and command-history fields.

The command model is:

`Lamb.UI.FollowerInteractionWheel.CommandItem`

with `Command`, `SubCommand`, `SubCommands`, title, description, icon and availability methods.

The generic project decompilation did not emit these two wheel types as standalone files even though they are present in `Assembly-CSharp`. A dedicated type exporter was added to invoke `ilspycmd -t` by exact full name.

### Camera

`CameraFollowTarget.LateUpdate` uses `MMConversation.isPlaying` to switch to conversation zoom and movement rules. It also offsets the target position while a conversation is active. Therefore local follower UI must avoid starting a global `MMConversation` for routine command selection and short responses.

### Global conversation

`MMConversation.Play` creates one shared conversation instance, sets `isPlaying`, invokes global conversation events, binds input through the main Rewired player, displays a global coop indicator and waits for the shared camera to stop before showing text.

This path is unsuitable for independent routine follower responses. It remains reserved for story/tutorial conversations in the first milestone.

## Ownership model

Each active local follower interaction will store:

- initiating `PlayerFarming` and instance ID;
- selected follower and instance ID;
- `interaction_FollowerInteraction` instance;
- command-wheel instance;
- current local dialogue/bubble instance;
- previous initiator state;
- previous global main-player reference when temporary compatibility switching is required;
- whether the interaction is command selection, short dialogue or action execution.

A follower may have only one active owner at a time. Different players may interact with different followers concurrently after the single-owner path is stable.

## Camera policy

For local follower interactions:

- do not start a global `MMConversation` solely for command selection or short responses;
- do not set or retain `CameraFollowTarget.IN_CONVERSATION` solely for the local interaction;
- do not replace the shared camera target set with only the initiator and follower;
- do not force the conversation zoom distance or cinematic depth of field;
- keep the existing Base Freedom dynamic camera responsible for framing both players;
- preserve the original cinematic path for classified story interactions.

## Player-state policy

During a local interaction:

- lock only the initiating player when the original action requires a lock;
- do not call or retain global `SetStateForAllPlayers` effects;
- do not pause the shared simulation;
- do not switch `PlayerFarming.Instance` permanently;
- restore the initiator state on close, cancel, follower removal or scene transition;
- do not alter the other player's state machine;
- keep the selected follower reserved so two players cannot issue conflicting commands to the same follower.

## UI policy

### Command wheel

Reuse the original follower command-wheel content and callbacks where possible, but detach it from global ownership:

- one wheel instance per owner;
- input filtered by the owner `PlayerFarming`;
- anchored to the initiator's camera/head transform;
- left/right lane fallback when two local overlays overlap;
- original command callbacks preserved.

### Mini dialogue

Short follower responses should use a compact world-following overlay:

- anchor above the initiator or between initiator and follower;
- constrained width and short text paging;
- owner-specific confirm/cancel input;
- no letterbox;
- no global `MMUIDialogWindow` focus;
- no camera zoom.

The first implementation may use the original dialogue text source while replacing only presentation and input ownership.

## Static patch boundaries

Primary type:

- `interaction_FollowerInteraction`:
  - `OnInteract`;
  - `CacheAndSetFollower` and routine;
  - `BlessRoutine`;
  - `IntimidateRoutine`;
  - `OnFollowerCommandFinalized`;
  - `OnConversationEnd`;
  - `Close` overloads;
  - `HideOtherFollowers` and `ShowOtherFollowers`.

Shared systems:

- `PlayerFarming.SetMainPlayer` and `ResetMainPlayer`;
- `PlayerFarming.SetStateForAllPlayers`;
- `SimulationManager.Pause` and matching resume behavior;
- `GameManager.OnConversationNew`, `OnConversationNext`, camera target and offset helpers;
- `CameraFollowTarget` conversation zoom rules;
- `MMConversation` lifecycle;
- `HUD_Manager.Hide` and restore behavior;
- `LetterBox` lifecycle;
- `UIFollowerInteractionWheelOverlayController` ownership, position and navigation;
- `MMUIDialogWindow` only as a visual reference for the future compact bubble.

## Fallback and safety

- feature disabled by default;
- patch only routine base follower interactions identified by exact type and method contracts;
- special follower states, quests, tutorials, level-up and story conversations preserve original behavior;
- any missing reflected contract disables the corresponding local subfeature;
- no save mutation beyond actions already performed by the original callback;
- no Unity work on background threads;
- scene change, follower destruction and plugin disposal must close local overlays and restore owner state.

## Implementation sequence

1. Export the wheel controller and command model directly by exact type name.
2. Implement local interaction ownership, shared-camera preservation and simulation-pause suppression for routine command-wheel sessions.
3. Implement one owner-specific command wheel anchored above the initiator.
4. Implement compact dialogue/thought bubble for short interactions.
5. Extend to two simultaneous followers only after the single-local-interaction path is stable.
6. Request one consolidated gameplay checkpoint covering movement continuity, camera, bless, thoughts, cancel and cleanup.
