# Focused interaction diagnostic findings — 0.4.3

## Session scope

The session was executed with:

- Base Freedom `0.4.3`;
- `Runtime Diagnostics` disabled;
- `Interaction Recorder` enabled;
- interval of 0.5 second;
- target limit of 120 components;
- planting overlap and follower interactions exercised in one base session.

Raw logs remain local and must not be committed.

## Recorder validation

The focused recorder behaved within its configured budget:

- 31 target-set refreshes;
- 120 tracked components;
- 32 components inspected per capture batch;
- no Base Freedom exception in the session;
- no `BF-DIAG` snapshot was produced;
- dynamic target replacement occurred while menus and runtime objects were created.

The stable target distribution was approximately:

- 26 farming components;
- 52 follower components;
- 30 conversation/menu components;
- 12 camera components.

## Planting evidence

The recorder captured the relevant runtime types:

- `PlayerFarming`;
- `FarmPlot`;
- `CropController`;
- `Interaction_SiloSeeder`;
- `Interaction_SeedShop`.

During the overlap test, `FarmPlot.IndicatorPlayerFarmings` repeatedly changed between zero and one. Two farm plots were observed with alternating indicators, including a plot that already contained an active crop controller.

The recorded interaction flags included:

- `InputOnlyFromInteractingPlayer = true`;
- `FreezeCoopPlayersOnHoldToInteract = true`;
- `Player = null` on the observed `FarmPlot` snapshots.

This confirms that the game exposes per-interacting-player intent, but the object snapshots alone do not reveal which shared menu/controller replaces the other player's selection.

## Follower evidence

The generic `Follower` component dominated the change stream because movement positions and internal maintenance timers changed continuously.

The actual interaction component, `interaction_FollowerInteraction`, was present as a field reference on each follower but was not selected as an independent focal target. Consequently, the session did not capture its fields such as the interaction wheel instance, activation state and close behavior.

The Game Knowledge Pack confirms relevant declared methods on this class, including:

- `OnEnableInteraction`;
- `OnDisableInteraction`;
- `BlessRoutine`;
- `IntimidateRoutine`;
- `OnConversationEnd`;
- `Close`.

## Camera evidence

`CameraFollowTarget.IN_CONVERSATION` repeatedly changed between `false` and `true` during follower actions.

When conversation mode was active, the camera moved to close-up positions with a Z distance around 3.4 to 5.2. Outside conversation mode, the recorded Z distance was generally around 8.7 to 10.8.

This confirms that follower actions enter a global conversation-camera mode rather than preserving the normal shared multiplayer framing.

## Noise and unrelated shutdown messages

Most detailed changes came from generic follower movement/timer fields and are not useful for ownership analysis.

Three Unity messages about releasing a render texture assigned to `Camera.targetTexture` occurred during shutdown. No evidence in this session attributes them to Base Freedom.

## Required source review

No further gameplay repetition should be requested before reviewing the already generated local decompilation for:

- `Interaction.cs`;
- `FarmPlot.cs`;
- `PlayerFarming.cs`;
- `CropController.cs`;
- `Interaction_SiloSeeder.cs`;
- `Interaction_StructureMenu.cs`;
- `interaction_FollowerInteraction.cs`;
- `CameraFollowTarget.cs`;
- the discovered radial/dialog UI classes.

Use `tools/export-focused-decompiled-sources.ps1` to create an ignored ZIP containing only those focused files and a SHA-256 manifest.
