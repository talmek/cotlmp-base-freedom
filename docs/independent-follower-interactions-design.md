# Independent follower interactions — technical design

## Problem

The original follower interaction path is global:

- entering a conversation sets `CameraFollowTarget.IN_CONVERSATION`;
- camera targets and distance are replaced by a close cinematic framing;
- player helpers can switch the global main player;
- cooperative state helpers can freeze every player;
- other followers may be hidden;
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

Long scripted quest conversations, sermons, confessions, forced tutorials and story cinematics remain on the original global path until explicitly classified as safe.

## Ownership model

Each active local follower interaction will store:

- initiating `PlayerFarming` and instance ID;
- selected follower and instance ID;
- `interaction_FollowerInteraction` instance;
- command-wheel instance;
- current local dialogue/bubble instance;
- previous initiator state;
- whether the interaction is command selection, short dialogue or action execution.

A follower may have only one active owner at a time. Different players may interact with different followers concurrently after the single-owner path is stable.

## Camera policy

For local follower interactions:

- do not set or retain `CameraFollowTarget.IN_CONVERSATION` solely for the local interaction;
- do not replace the shared camera target set with only the initiator and follower;
- do not force the conversation zoom distance;
- keep the existing Base Freedom dynamic camera responsible for framing both players;
- preserve the original cinematic path for classified story interactions.

## Player-state policy

During a local interaction:

- lock only the initiating player when the original action requires a lock;
- do not call or retain global `SetStateForAllPlayers` effects;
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

## Static patch boundaries to review

Primary type:

- `interaction_FollowerInteraction`:
  - `OnEnableInteraction`;
  - `OnDisableInteraction`;
  - `CacheAndSetFollower` and routine;
  - `BlessRoutine`;
  - `IntimidateRoutine`;
  - `OnFollowerCommandFinalized`;
  - `OnConversationEnd`;
  - `Close` overloads;
  - `HideOtherFollowers` and `ShowOtherFollowers`.

Shared systems:

- `PlayerFarming.SetMainPlayer`;
- `PlayerFarming.ResetMainPlayer`;
- `PlayerFarming.SetStateForAllPlayers`;
- `CameraFollowTarget.IN_CONVERSATION` and conversation target selection;
- `MMConversation` lifecycle;
- `LetterBox` lifecycle;
- command-wheel controller and button ownership;
- `MMUIDialogWindow` creation and close callbacks.

## Fallback and safety

- feature disabled by default;
- patch only base follower interactions identified by exact type and method contracts;
- story/tutorial conversations preserve original behavior;
- any missing reflected contract disables the corresponding local subfeature;
- no save mutation beyond actions already performed by the original callback;
- no Unity work on background threads;
- scene change, follower destruction and plugin disposal must close local overlays and restore owner state.

## Implementation sequence

1. Export and review the exact follower, conversation, wheel, player-state and camera method bodies.
2. Implement local interaction ownership and camera suppression without changing UI presentation.
3. Implement one owner-specific command wheel anchored above the initiator.
4. Implement compact dialogue/thought bubble for short interactions.
5. Extend to two simultaneous followers only after the single-local-interaction path is stable.
6. Request one consolidated gameplay checkpoint covering movement continuity, camera, bless, thoughts, cancel and cleanup.
