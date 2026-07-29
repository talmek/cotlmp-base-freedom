# Game Knowledge Pack — índice sanitizado

Gerado em UTC: `2026-07-29T12:30:38.6997456+00:00`

Este relatório contém somente metadados: nomes de assemblies, tipos, métodos, campos e relações de herança. Não contém corpos de métodos nem código decompilado.

## Assemblies

- `Assembly-CSharp.dll` — assembly `Assembly-CSharp`, versão `0.0.0.0`, SHA-256 `c1cfeb774dfec40055f8162279955e1582a0f9d697041a01a559681a79f9adf8`, tipos relevantes `8901`.
- `COTLMP - Enemy Spawn Scaling.dll` — assembly `ClassLibrary3`, versão `1.0.0.0`, SHA-256 `9641eaf9d3058851fd4af8b845ce0b3174dc5a99fda133419fe96e0c6aaaec68`, tipos relevantes `4`.
- `COTLMP - Multiplayer Expansion.dll` — assembly `ClassLibrary1`, versão `1.0.0.0`, SHA-256 `fdb17698efe068580c3dac6a231f07a7d41800c7070b236aa44040ad70e55761`, tipos relevantes `21`.
- `COTLMP - Room Size Scaling.dll` — assembly `ClassLibrary4`, versão `1.0.0.0`, SHA-256 `8e5cdc661db110e353b89a06fc1f111b4255092b0cbc274ed7c7131e35f2a6b9`, tipos relevantes `2`.
- `COTLMP - Tarot Addon.dll` — assembly `ClassLibrary2`, versão `1.0.0.0`, SHA-256 `2dc8f47447569982a9a527afa4b2bbb412caf78c7990a9c50f85ee372572f804`, tipos relevantes `5`.
- `COTLMP.BaseFreedom.dll` — assembly `COTLMP.BaseFreedom`, versão `0.3.1.0`, SHA-256 `8a879746ff48bd903796a69c57e69ba57f921be3b8944d9fc33edae8de481a11`, tipos relevantes `11`.

## dialogue-ui-camera

Termos: `dialog`, `conversation`, `menu`, `popup`, `selector`, `choice`, `camera`, `zoom`, `closeup`, `close-up`, `inputlock`, `freeze`, `modal`

### `AccessibilityManager`

Assembly: `Assembly-CSharp.dll`  
Base: `<type-specification>`  
Modificadores: `public`

Campos relevantes:
- `private <ColorblindMode>k__BackingField`
- `private static const kDitheringFadeDistance`
- `public static const kMaxDitheringFadeDistance`
- `public static const kMinDitheringFadeDistance`
- `public static const KTextScaleMax`
- `public static const kTextScaleMin`
- `public static const kWorldTimeScaleMax`
- `public static const kWorldTimeScaleMin`
- `public OnAutoCookChanged`
- `public OnAutoCraftChanged`
- `public OnBuildModeFilterChanged`
- `public OnCameraParticlesChanged`
- `public OnColorblindModeChanged`
- `public OnDyslexicFontValueChanged`
- `public OnHighContrastTextChanged`
- `public OnHoldActionToggleChanged`
- `public OnRemoveTextStylingChanged`
- `public OnRomanNumeralsChanged`
- `public OnStopTimeInCrusadeChanged`
- `public OnTextScaleChanged`
- `public OnWeatherScreenTintChanged`
- `public OnWorldTimeScaleChanged`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public DispatchAll(parâmetros: 0)`
- `public special-name get_AllColorblindModes(parâmetros: 0)`
- `public special-name get_ColorblindMode(parâmetros: 0)`
- `public SetCameraParticles(parâmetros: 1)`
- `public SetColorblindMode(parâmetros: 1)`
- `public SetHighContrastText(parâmetros: 1)`
- `public SetWeatherScreenTint(parâmetros: 1)`
- `private special-name set_ColorblindMode(parâmetros: 1)`
- `public UpdateAutoCook(parâmetros: 1)`
- `public UpdateAutoCraft(parâmetros: 1)`
- `public UpdateBuildModeFilter(parâmetros: 1)`
- `public static UpdateDitheringFadeDistance(parâmetros: 1)`
- `public UpdateDyslexicFontSetting(parâmetros: 1)`
- `public UpdateHoldActionsToggle(parâmetros: 1)`
- `public UpdateLightingEffectsSetting(parâmetros: 1)`
- `public UpdateRemoveTextStyling(parâmetros: 1)`
- `public UpdateRomanNumerals(parâmetros: 1)`
- `public UpdateStopTimeInCrusades(parâmetros: 1)`
- `public UpdateTextScale(parâmetros: 1)`
- `public static UpdateTextStyling(parâmetros: 0)`
- `public UpdateWorldTimeScale(parâmetros: 1)`

### `AnimalMarketplaceManager`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private animalSpines`
- `private barks`
- `private barkSet1`
- `private barkSet2`
- `private choiceOption`
- `private convoSpent`
- `private introConversation`
- `private purchaseBark`
- `private rancher`
- `private rancherNameTerm`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <SetupBarksAndConvos>b__14_0(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `public static GetUnlockedAnimalsWeightedList(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private SetupBarksAndConvos(parâmetros: 0)`

### `AudioManager`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private activeLoops`
- `private AtmosInstance`
- `private buildMenuSnapshot`
- `private cachedLoops`
- `private cachedLoopsCounter`
- `private currentMusicInstance`
- `private fmodBanksLoaded`
- `public footstepOverride`
- `private FreezeTimeSFXBus`
- `private gameManager`
- `private InstanceList`
- `private invalidEventInstance`
- `private listener`
- `private listenerPosBetweenCameraAndTarget`
- `private masterBusVolumeSnapshot`
- `private musicBusVolumeSnapshot`
- `public OnCreateLoop`
- `private oneShotCleanupCallback`
- `private oneShotEventInstances`
- `public OnReleaseLoop`
- `public playerFootstepOverride`
- `private queuedMusicPath`
- `private SetFilter`
- `private sfxBusVolumeSnapshot`
- `private SFXPauseBus`
- `private StingersPauseBus`
- `private voBusVolumeSnapshot`
- `private VOPauseBus`
- `private static _instance`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public AdjustAtmosParameter(parâmetros: 2)`
- `private Awake(parâmetros: 0)`
- `public CreateLoop(parâmetros: 3)`
- `public CreateLoop(parâmetros: 4)`
- `private CreateLoopInternal(parâmetros: 2)`
- `public CurrentEventInstanceIsPlaying(parâmetros: 1)`
- `public CurrentEventInstanceIsPlayingPath(parâmetros: 2)`
- `public CurrentEventIsPlaying(parâmetros: 1)`
- `public GetEventInstanceParameter(parâmetros: 2)`
- `public GetGroundType(parâmetros: 1)`
- `public GetVOBusVolume(parâmetros: 0)`
- `public special-name get_CurrentMusicInstance(parâmetros: 0)`
- `public static special-name get_Instance(parâmetros: 0)`
- `public special-name get_Listener(parâmetros: 0)`
- `public IsEventInstancePlaying(parâmetros: 1)`
- `public IsInstanceInActiveLoops(parâmetros: 1)`
- `public IsSoundPathValid(parâmetros: 1)`
- `private OnDisable(parâmetros: 0)`
- `private OneShotDelayed(parâmetros: 2)`
- `private OneShotDelayedTransform(parâmetros: 3)`
- `private static OneShotInstanceCleanup(parâmetros: 3)`
- `public PauseActiveLoops(parâmetros: 0)`
- `public PauseActiveLoopsAndSFX(parâmetros: 0)`
- `public PauseForFreezeTime(parâmetros: 0)`
- `private PauseSFXVOBusses(parâmetros: 0)`
- `public PlayAtmos(parâmetros: 1)`
- `public PlayCurrentAtmos(parâmetros: 0)`
- `public PlayFootstep(parâmetros: 1)`
- `public PlayFootstepPlayer(parâmetros: 1)`
- `public PlayLoop(parâmetros: 1)`
- `public PlayMusic(parâmetros: 2)`
- `public PlayOneShot(parâmetros: 1)`
- `public PlayOneShot(parâmetros: 2)`
- `public PlayOneShotAndSetParametersValue(parâmetros: 6)`
- `public PlayOneShotAndSetParametersValue(parâmetros: 7)`
- `public PlayOneShotAndSetParametersValue(parâmetros: 9)`
- `public PlayOneShotAndSetParameterValue(parâmetros: 4)`
- `public ResumeForFreezeTime(parâmetros: 0)`
- `public SetFollowersDance(parâmetros: 1)`
- `public SetFollowersSing(parâmetros: 1)`

### `AutoFlip`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public AnimationFramesCount`
- `public AutoStartFlip`
- `private cachedKeyIndex`
- `private comicMenu`
- `public ControledBook`
- `public DelayBeforeStarting`
- `private isFlipping`
- `public Mode`
- `public OnPageFlipLeft`
- `public OnPageFlipRight`
- `public PageFlipTime`
- `private pressDelay`
- `public TimeBetweenPages`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public FlipLeftPage(parâmetros: 0)`
- `private FlipLTR(parâmetros: 6)`
- `public FlipRightPage(parâmetros: 0)`
- `private FlipRTL(parâmetros: 5)`
- `private FlipToEnd(parâmetros: 1)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private PageFlipped(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `public StartFlipping(parâmetros: 1)`
- `private Update(parâmetros: 0)`

### `BaseBiomeAreaCulling`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private disabled`
- `private static isPaused`
- `private readonly maxBoundsBuffer`
- `private readonly minBoundsBuffer`
- `private static readonly right`
- `private static const TeleportAreaName`
- `private static readonly up`
- `private _area`
- `private _areaList`
- `private _camera`
- `private _cameraBounds`
- `private _cameraPosition`
- `private _cameraTransform`
- `private _halfHeight`
- `private _halfWidth`
- `private _lodadingBounds`
- `private _shouldLoad`
- `private _teleportAreaReference`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private AddCullableAreasToList(parâmetros: 0)`
- `private CacheCameraReferences(parâmetros: 0)`
- `private CreateBuckets(parâmetros: 1)`
- `private CreateSceneryBuckets(parâmetros: 0)`
- `private GetTeleportAreaReference(parâmetros: 0)`
- `private GetViewportBounds(parâmetros: 3)`
- `private OnDrawGizmos(parâmetros: 0)`
- `private RemoveUnusedBuckets(parâmetros: 0)`
- `public static SetPauseState(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `BaseGoopDoor`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `private static <LockDoor>k__BackingField`
- `public Animator`
- `public BlockingCollider`
- `public static DLCDoor`
- `private doorLockedLabel`
- `private static doors`
- `private static doorUpContributors`
- `public IsDLCDoor`
- `public IsMainDoor`
- `public static IsOpen`
- `public IsWoolhavenDoor`
- `public static MainDoor`
- `private revealed`
- `public SimpleSetCamera`
- `private sIndoctrinateFollower`
- `private unlocked`
- `public static WoolhavenDoor`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `public static BlockGoopDoor(parâmetros: 1)`
- `public CanWoolhavenDoorOpen(parâmetros: 0)`
- `public CheckWoolhavenDoor(parâmetros: 0)`
- `public static DoorDown(parâmetros: 1)`
- `public static DoorUp(parâmetros: 2)`
- `public virtual EndIndicateHighlighted(parâmetros: 1)`
- `public virtual GetLabel(parâmetros: 0)`
- `public static special-name get_LockDoor(parâmetros: 0)`
- `public special-name get_woolhavenFollowerCountRequirement(parâmetros: 0)`
- `public virtual IndicateHighlighted(parâmetros: 1)`
- `private IsPlayerGameObject(parâmetros: 1)`
- `protected virtual OnDestroy(parâmetros: 0)`
- `protected virtual OnDisable(parâmetros: 0)`
- `public virtual OnDisableInteraction(parâmetros: 0)`
- `protected virtual OnEnable(parâmetros: 0)`
- `public virtual OnEnableInteraction(parâmetros: 0)`
- `private OnNewRecruit(parâmetros: 0)`
- `private OnTriggerEnter2D(parâmetros: 1)`
- `public PlayOpenDoorSequence(parâmetros: 1)`
- `private PlayOpenDoorSequenceRoutine(parâmetros: 1)`
- `public SetDoorUp(parâmetros: 1)`
- `public SetReveal(parâmetros: 1)`
- `public static special-name set_LockDoor(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `public static UnblockGoopDoor(parâmetros: 0)`
- `public virtual UpdateLocalisation(parâmetros: 0)`

### `BasicMonologueBossIntro`

Assembly: `Assembly-CSharp.dll`  
Base: `BossIntro`  
Modificadores: `public`

Campos relevantes:
- `public BossHealth`
- `public BossName`
- `public BossUnitObject`
- `public IdleAnimation`
- `public IntroAnimation`
- `public IntroConversation`
- `public IntroSFX`
- `private skipIntroVariableName`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <PlayIntroConversation>b__10_0(parâmetros: 0)`
- `public LookAtPosition(parâmetros: 1)`
- `private PlayIntroConversation(parâmetros: 0)`
- `public virtual PlayRoutine(parâmetros: 1)`
- `private ShouldSkipIntro(parâmetros: 0)`

### `BasicMonologueBossIntro+<PlayIntroConversation>d__10`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BillboardFacingCamera`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private m_Camera`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `BiomeBaseManager`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <SpawnExistingRecruits>k__BackingField`
- `private animals`
- `private baseAtmosPath`
- `private baseNightAtmosPath`
- `private biomeAtmosInstance`
- `private cachedColliderPoints`
- `public Church`
- `private createdLoop`
- `private static readonly DepthThreshold`
- `public DLC_ShrineRoom`
- `public DLC_ShrineRoomEntrance`
- `public DLC_ShrineRoomPosition`
- `public DoorRoom`
- `public static EnterTemple`
- `public static HasLoadedData`
- `private iceOverlayLoopingSFX`
- `private iceShown`
- `private iceTween`
- `public LightingSettings`
- `public LoadData`
- `public Lumberjack`
- `public NorthBase`
- `public OnNewRecruitRevealed`
- `public overrideLightingProperties`
- `public PlayerGreetLocation`
- `public PlayerReturnFromDoorRoomLocation`
- `public PlayerReturnFromEndlessLocation`
- `public PlayerSpawnLocation`
- `public recruitParticles`
- `public RecruitSpawnLocation`
- `public Room`
- `public RunResults`
- `public SouthBase`
- `public static SpawnedAnimalIDs`
- `public SpiderShop`
- `public static Testing`
- `private tweening`
- `public static WalkedBack`
- `private wasNight`
- `private wolvesSucceeded`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <Update>b__62_11(parâmetros: 0)`
- `private <Update>b__62_15(parâmetros: 0)`
- `private <Update>b__62_3(parâmetros: 0)`
- `private <Update>b__62_7(parâmetros: 0)`
- `public ActivateChurch(parâmetros: 0)`
- `public ActivateChurch(parâmetros: 1)`
- `public ActivateDLCShrineRoom(parâmetros: 0)`
- `public ActivateDoorRoom(parâmetros: 0)`
- `public ActivateRoom(parâmetros: 1)`
- `public AddSpyFollower(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private BeatenLeaderIE(parâmetros: 0)`
- `public BeatenLeaderRoutine(parâmetros: 0)`
- `public BtnCreateFollower(parâmetros: 0)`
- `public BtnCreateRecruit(parâmetros: 0)`
- `public BtnFakeRunBerries(parâmetros: 0)`
- `public BtnFakeRunLog(parâmetros: 0)`
- `public BtnNextDay(parâmetros: 0)`
- `public BtnReset(parâmetros: 0)`
- `private CheckMusic(parâmetros: 0)`
- `public CombineDLCRoomColliders(parâmetros: 0)`
- `private EndConversationZoom(parâmetros: 0)`
- `private FrameDelayCallback(parâmetros: 1)`
- `private GetAddressable(parâmetros: 1)`
- `public GetCirclePosition(parâmetros: 2)`
- `private static GetEvenlyDistributedPositions(parâmetros: 3)`
- `private GetNextSpawnPosition(parâmetros: 2)`
- `private GetRandomSpawnPosition(parâmetros: 1)`
- `public special-name get_BiomeAtmosPath(parâmetros: 0)`
- `public special-name get_CachedColliderPoints(parâmetros: 0)`
- `public static special-name get_Instance(parâmetros: 0)`
- `public special-name get_IsInTemple(parâmetros: 0)`
- `public special-name get_NightBiomeAtmosPath(parâmetros: 0)`
- `public special-name get_SpawnExistingRecruits(parâmetros: 0)`
- `public InitMusic(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private PlacePlayer(parâmetros: 0)`
- `private RefreshCoopBlockers(parâmetros: 0)`
- `private WaitForPlayerToBeReady(parâmetros: 1)`

### `BiomeBaseManager+<EndConversationZoom>d__68`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BiomeConstants`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private amp`
- `public amplifyPostEffect`
- `public BlackHeartDamageIcon`
- `public blackSoulPrefab`
- `public BlockImpact`
- `public BlockImpactElectric`
- `public BlockImpactShield`
- `public BloodImpactPrefab`
- `public BloodSplatterGround`
- `private BloodSplatterGroundParticlesInitSize`
- `public bloom`
- `public burnAllSequenceData`
- `private burnVFX`
- `public charmAllSequenceData`
- `public chromaticAbberration`
- `public ChromaticAberrationDefaultValue`
- `public ColorBlindLUT`
- `public ConfettiVFX`
- `private coOpSpawnScreenEffect`
- `public craterVFX`
- `public DamageTextIcon`
- `public dawnColor`
- `public dayColor`
- `public DeadBodyExplodeVFX`
- `public defaultScale`
- `public depthoffield`
- `public DepthOfFieldDefaultLength`
- `private depthOfFieldRoutine`
- `public desaturateStencil`
- `public DisplacementPrefab`
- `public DungeonChallengeRatoo`
- `public duskColor`
- `private dustCloudParticles`
- `private dustCloudParticlesInitLifetime`
- `private dustCloudParticlesInitSize`
- `private DustCloudParticlesParams`
- `public EmitGroundSmashVFX`
- `private EmitGroundSmashVFXInitSize`
- `private emitParams`
- `public EmitRotRubbleHitFX`
- `public freezeAllSequenceData`
- `public freezeTimeSequenceData`
- `public interactionSmokeVFX`
- `private lastPlayerPosition`
- `public PlayerHitCritical`
- `public PlayerHitImpactPrefabDown`
- `public PlayerHitImpactPrefabDownRight`
- `public PlayerHitImpactPrefabUp`
- `public PlayerHitImpactPrefab_Ice`
- `public PlayerHitImpactPrefab_Poison`
- `public steppingInWaterParticles`
- `public UIDisplayCoop`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private BiomeGenerator_OnBiomeChangeRoom(parâmetros: 0)`
- `public BurnAllEnemies(parâmetros: 2)`
- `public CharmAllEnemies(parâmetros: 0)`
- `private ChromaticAbberationRoutine(parâmetros: 3)`
- `public ChromaticAbberationTween(parâmetros: 3)`
- `public CoOpScreenEffect(parâmetros: 0)`
- `public CreateBossPools(parâmetros: 0)`
- `public CreatePools(parâmetros: 0)`
- `private DelayedCallback(parâmetros: 2)`
- `private DepthOfFieldRoutine(parâmetros: 3)`
- `public DepthOfFieldTween(parâmetros: 5)`
- `public DesaturationStencil(parâmetros: 5)`
- `private DesaturationStencilRoutine(parâmetros: 5)`
- `public DesaturationStencilTween(parâmetros: 5)`
- `public DisableIndicators(parâmetros: 0)`
- `public EmitBlockElectricImpact(parâmetros: 4)`
- `public EmitBlockImpact(parâmetros: 4)`
- `public EmitBloodDieEffect(parâmetros: 3)`
- `public EmitBloodImpact(parâmetros: 5)`
- `public EmitBloodSplatter(parâmetros: 3)`
- `public EmitBloodSplatterGroundParticles(parâmetros: 5)`
- `public EmitBurnVFX(parâmetros: 1)`
- `public EmitConfettiVFX(parâmetros: 1)`
- `public EmitDeadBodyExplodeVFX(parâmetros: 1)`
- `public EmitDisplacementEffect(parâmetros: 1)`
- `public EmitDisplacementEffectScale(parâmetros: 2)`
- `public EmitDustCloudParticles(parâmetros: 4)`
- `public EmitFootprintsParticles(parâmetros: 3)`
- `public EmitGhostTwirlAttack(parâmetros: 2)`
- `public EmitGroundSmashVFXParticles(parâmetros: 2)`
- `public EmitHammerEffects(parâmetros: 3)`
- `public EmitHammerEffects(parâmetros: 7)`
- `public EmitHammerEffectsInstantiated(parâmetros: 8)`
- `public EmitHeartPickUpVFX(parâmetros: 5)`
- `public EmitHitFX_BlockedRedSmall(parâmetros: 3)`
- `public EmitHitImpactEffect(parâmetros: 3)`
- `public EmitHitVFX(parâmetros: 3)`
- `public EmitHitVFXSoul(parâmetros: 2)`
- `public EmitLightningStrike(parâmetros: 1)`
- `public EmitSmokeInteractionVFX(parâmetros: 2)`
- `public EmitSmokeInteractionVFXForDuration(parâmetros: 4)`
- `public EmitSteppingInWaterParticles(parâmetros: 2)`
- `public FreezeAllEnemies(parâmetros: 1)`
- `public FreezeAllEnemiesInstant(parâmetros: 1)`
- `public FreezeTime(parâmetros: 0)`
- `public PlayerEmitHitCriticalImpactEffect(parâmetros: 5)`
- `public PlayerEmitHitImpactEffect(parâmetros: 7)`
- `public ShakeCamera(parâmetros: 0)`
- `private SmokeInteractionVFXRoutine(parâmetros: 4)`

### `BiomeConstants+<>c__DisplayClass236_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public duration`
- `public freezePoisonAllSequence`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <FreezeAllEnemies>g__DoFreezePoisonAll|0(parâmetros: 2)`

### `BiomeConstants+<>c__DisplayClass237_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public duration`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <FreezeAllEnemiesInstant>b__0(parâmetros: 0)`

### `BiomeConstants+<>c__DisplayClass239_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public freezePoisonAllSequence`
- `public maxDuration`
- `public minDuration`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <BurnAllEnemies>b__1(parâmetros: 0)`
- `internal <BurnAllEnemies>g__DoBurnAll|0(parâmetros: 2)`

### `BlizzardMonster+<>c__DisplayClass8_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public dir`
- `public duration`
- `public targetOffset`
- `public time`
- `public zoom`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <PerformSequence>b__0(parâmetros: 0)`
- `internal <PerformSequence>b__1(parâmetros: 1)`
- `internal <PerformSequence>b__2(parâmetros: 0)`

### `BonusStatueDevotionDamage`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Activated`
- `public cameraInclude`
- `public DealDamage`
- `public DevotionPosition`
- `public DevotionToGivePerSoul`
- `private health`
- `private HP`
- `private Shake`
- `public ShakeTransforms`
- `public SoulsToGive`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <GiveDevotionRoutine>b__17_0(parâmetros: 0)`
- `private GiveDevotionRoutine(parâmetros: 3)`
- `private Health_OnHit(parâmetros: 4)`
- `private HideImages(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public ShakeImages(parâmetros: 0)`
- `private TestImages(parâmetros: 1)`
- `private Update(parâmetros: 0)`

### `Book`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <IsMouse>k__BackingField`
- `public Animate`
- `public background`
- `public backgroundParent`
- `public bookPages`
- `public bookPagesMaterials`
- `private BookPanel`
- `public bookParentPanel`
- `private bookParentPanelStartPosition`
- `private bookParentPanelStartRotation`
- `private bookParentPanelStartScale`
- `private c`
- `public canvas`
- `public ClippingPlane`
- `private comicMenu`
- `private currentCoroutine`
- `public currentPage`
- `private delay`
- `public depthEffect`
- `public DoIntro`
- `public doneIntro`
- `private ebl`
- `private ebr`
- `public enableShadowEffect`
- `private f`
- `private flippingPage`
- `private horizontalInput`
- `public inputVector`
- `public interactable`
- `private lastInput`
- `public Left`
- `public LeftNext`
- `private loadedSprites`
- `private LoadingComic`
- `private mode`
- `public NextPageClip`
- `public OnFlip`
- `public OnIntroComplete`
- `public OnIntroStart`
- `public pageDragging`
- `private player`
- `private verticalInput`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <TweenBack>b__112_0(parâmetros: 0)`
- `private <TweenBack>b__112_1(parâmetros: 0)`
- `private <Update>b__80_3(parâmetros: 0)`
- `private <Update>b__80_4(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private CalcClipAngle(parâmetros: 3)`
- `private CalcCurlCriticalPoints(parâmetros: 0)`
- `private Calc_C_Position(parâmetros: 1)`
- `public DragLeftPageToPoint(parâmetros: 2)`
- `public DragRightPageToPoint(parâmetros: 1)`
- `public Flip(parâmetros: 1)`
- `private FlipLTR(parâmetros: 6)`
- `public FlipRightPage(parâmetros: 0)`
- `private FlipRTL(parâmetros: 5)`
- `public FlipToEnd(parâmetros: 1)`
- `private FlipToEndIE(parâmetros: 1)`
- `public GetBookPage(parâmetros: 1)`
- `public special-name get_EndBottomLeft(parâmetros: 0)`
- `public special-name get_EndBottomRight(parâmetros: 0)`
- `public special-name get_Height(parâmetros: 0)`
- `public special-name get_IsMouse(parâmetros: 0)`
- `public special-name get_TotalPageCount(parâmetros: 0)`
- `private Intro(parâmetros: 0)`
- `public IntroDone(parâmetros: 0)`
- `private LoadBookPages(parâmetros: 0)`
- `private LoadSprite(parâmetros: 1)`
- `private normalizeT1X(parâmetros: 3)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public OnMouseDragLeftPage(parâmetros: 0)`
- `public OnMouseRelease(parâmetros: 0)`
- `private OnSpriteLoaded(parâmetros: 3)`
- `private PerformTransformations(parâmetros: 2)`
- `public ReleasePage(parâmetros: 1)`
- `public ResetPosition(parâmetros: 1)`
- `public RotateBook(parâmetros: 0)`
- `public special-name set_IsMouse(parâmetros: 1)`
- `private Start(parâmetros: 0)`

### `BossEntranceDoor`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public LimitCameraBounds`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`

### `BossIntro`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public BossSpine`
- `public Callback`
- `public CameraTarget`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual PlayRoutine(parâmetros: 1)`
- `private Start(parâmetros: 0)`

### `BreakableDoor`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public CameraShake`
- `public doorAnimation`
- `public gameObjectsToDisable`
- `public maxParticles`
- `public particles`
- `private Velocity`
- `public zSpawn`
- `public _collider`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private BreakDoor(parâmetros: 0)`
- `private OnCollisionEnter2D(parâmetros: 1)`
- `private PauseParticles(parâmetros: 0)`
- `private Start(parâmetros: 0)`

### `BreakableObject`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Activated`
- `private ActivatedHit`
- `public static BreakableObjects`
- `public CameraShake`
- `private CheckDistance`
- `public customDestroySFX`
- `public customHitSFX`
- `public destroyOnAttack`
- `public destroyOnRoll`
- `public destroyOnWalk`
- `public emitGroundSmashDecal`
- `public emitSmokeExplosion`
- `public gameObjectsToDisable`
- `public hasHealth`
- `public HP`
- `public maxParticles`
- `public ParticleMultiplyer`
- `public Radius`
- `public RadiusOffset`
- `public randomness`
- `private RandomVariation`
- `public Seperate`
- `private SeperatorVelocity`
- `public shakeCamera`
- `public shakeDuration`
- `public ShakeObject`
- `public shakeStrength`
- `public ShowGizmos`
- `public soundMaterial`
- `public TESTDEBUG`
- `public TotalHP`
- `public Type`
- `private Velocity`
- `public VelocityMultiplyer`
- `public vibrato`
- `public zSpawn`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private Collide(parâmetros: 1)`
- `private CollideRoutine(parâmetros: 1)`
- `private HitRoutine(parâmetros: 1)`
- `private OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private SeperateObject(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `BuildMenuTutorial`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private list`
- `public mmControlPrompt`
- `public Offset`
- `private rectTransform`
- `public Target`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private special-name get_player(parâmetros: 0)`
- `private SetPosition(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `BuildSitePlotProgressUI`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public static BuildSiteProgressUI`
- `private camera`
- `private canvas`
- `public canvasGroup`
- `private cFadeOutRoutine`
- `public image`
- `public Offset`
- `private Scale`
- `private ScaleSpeed`
- `private TargetScale`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private FadeOutRoutine(parâmetros: 0)`
- `private FixedUpdate(parâmetros: 0)`
- `public Hide(parâmetros: 0)`
- `public static HideAll(parâmetros: 0)`
- `private LateUpdate(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public SetPosition(parâmetros: 1)`
- `public Show(parâmetros: 0)`
- `public UpdateProgress(parâmetros: 1)`

### `buttons`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const HorizontalSelector`
- `public static const InputField`
- `public static const Null`
- `public static const Slider`
- `public static const Toggle`
- `public value__`

### `cameraAspectFix`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public copyMainCameraSettings`
- `private _referenceCamera`
- `private _thisCamera`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `CameraControls`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public addDepth`
- `public AddDepthMaterial`
- `public invertTexture`
- `public lightingColor`
- `public material`
- `public renderTexture1`
- `public renderTexture2`
- `public shadowColor`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private FindPlayer(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnPreRender(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `CameraControls+<FindPlayer>d__13`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CameraDepthTexture`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`

### `CameraDistanceAlpha`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private color`
- `public Multiplier`
- `public Renderers`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `CameraFollowTarget`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <CurrentPosition>k__BackingField`
- `private <CurrentTargetCameraPosition>k__BackingField`
- `private <IsMoving>k__BackingField`
- `private <TargetCameraAnimationCurve>k__BackingField`
- `public angle`
- `public bounds`
- `public CameraLimitBounds`
- `private CamWobble`
- `private CamWobbleIntensity`
- `public CamWobbleSettings`
- `public ContainsMainPlayer`
- `private cResetTargetCamera`
- `private cSetTargetCamera`
- `public CurrentOffset`
- `private CurrentPositionMaxSpeed`
- `private CurrentPositionVelocity`
- `public DisablePlayerLook`
- `public distance`
- `private init`
- `public static Instance`
- `public IN_CONVERSATION`
- `private static const kIsMovingThreshold`
- `public Look`
- `public LookDistance`
- `private LookSpeed`
- `public MaxZoom`
- `public MaxZoomInConversation`
- `public MinZoom`
- `public MoveSpeed`
- `private PlayerState`
- `private SmoothZoom`
- `public SnappyMovement`
- `public target`
- `public TargetCamera`
- `private TargetCameraTransitionDuration`
- `public targetDistance`
- `public TargetOffset`
- `public targetPosition`
- `public targets`
- `public UseCameraLimit`
- `public ZoomLimiter`
- `public ZoomSpeed`
- `public ZoomSpeedConversation`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public AddTarget(parâmetros: 2)`
- `private Awake(parâmetros: 0)`
- `public CleanTargets(parâmetros: 0)`
- `public ClearAllTargets(parâmetros: 0)`
- `public Contains(parâmetros: 1)`
- `public ContainsAnyPlayer(parâmetros: 0)`
- `public DisableCameraLimits(parâmetros: 0)`
- `public ForceSnapTo(parâmetros: 1)`
- `public GetCameraTargetWorldPosition(parâmetros: 0)`
- `public GetCentrePoint(parâmetros: 0)`
- `public special-name get_CurrentPosition(parâmetros: 0)`
- `public special-name get_CurrentTargetCameraPosition(parâmetros: 0)`
- `public special-name get_IsMoving(parâmetros: 0)`
- `public special-name get_TargetCameraAnimationCurve(parâmetros: 0)`
- `private LateUpdate(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `private OnPostRender(parâmetros: 0)`
- `private OnPreRender(parâmetros: 0)`
- `public RemoveTarget(parâmetros: 1)`
- `public ResetTargetCamera(parâmetros: 1)`
- `private ResetTargetCameraRoutine(parâmetros: 0)`
- `public SetCameraLimits(parâmetros: 1)`
- `public SetOffset(parâmetros: 1)`
- `public SetTargetCamera(parâmetros: 3)`
- `private SetTargetCameraRoutine(parâmetros: 0)`
- `public special-name set_CurrentPosition(parâmetros: 1)`
- `public special-name set_CurrentTargetCameraPosition(parâmetros: 1)`
- `private special-name set_IsMoving(parâmetros: 1)`
- `private special-name set_TargetCameraAnimationCurve(parâmetros: 1)`
- `public SnapTo(parâmetros: 1)`
- `private Start(parâmetros: 0)`

### `CameraFollowTarget+<>c`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__12_0`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <CleanTargets>b__12_0(parâmetros: 1)`

### `CameraFollowTarget+<ResetTargetCameraRoutine>d__77`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <Progress>5__2`
- `private <StartingAngle>5__4`
- `private <StartingPosition>5__3`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CameraFollowTarget+<SetTargetCameraRoutine>d__75`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <Duration>5__5`
- `private <Progress>5__2`
- `private <StartingAngle>5__4`
- `private <StartingPosition>5__3`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CameraFollowTarget+Target`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public gameObject`
- `public Weight`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 2)`

### `CameraInclude`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public ActivateOffset`
- `public DisableInCoop`
- `public Distance`
- `public MaxZoom`
- `public MinZoom`
- `public TargetZoom`
- `public Weight`
- `private _Player`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private special-name get_OnCam(parâmetros: 0)`
- `private special-name get_Player(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `private special-name set_Player(parâmetros: 1)`
- `private Update(parâmetros: 0)`

### `CameraLimiter`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public LimitBounds`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `private OnTriggerEnter2D(parâmetros: 1)`
- `private OnTriggerExit2D(parâmetros: 1)`

### `CameraManager`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private cameraRef`
- `public DropOff`
- `public EZDuration`
- `public EZModifier`
- `public EZRoughness`
- `public static instance`
- `private IsShakingForDuration`
- `private Lerp`
- `public Modifier`
- `public MyShakeMode`
- `private static const overlayMuteMultiplier`
- `private prevEZShakeIntensity`
- `private prevEZShakeTimestamp`
- `private static settings_ScreenShakeIntensity`
- `private static shakeAmount`
- `private static ShakeSpeedX`
- `private static ShakeSpeedY`
- `private static ShakeX`
- `private static ShakeY`
- `private static ShakeZ`
- `public TestShakeAmount`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private DoShake(parâmetros: 0)`
- `private DoShakeCameraForDuration(parâmetros: 4)`
- `public EZShake(parâmetros: 2)`
- `public static getScreenshakeSettings(parâmetros: 0)`
- `public special-name get_CameraRef(parâmetros: 0)`
- `public static HitStop(parâmetros: 0)`
- `public HitstopCoroutine(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public static shakeCamera(parâmetros: 2)`
- `public static shakeCamera(parâmetros: 3)`
- `public shakeCamera1(parâmetros: 2)`
- `public ShakeCameraForDuration(parâmetros: 4)`
- `private Start(parâmetros: 0)`
- `public Stopshake(parâmetros: 0)`
- `private TestShake(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `CameraManager+<DoShakeCameraForDuration>d__37`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public duration`
- `public intensityMax`
- `public intensityMin`
- `public StackShakes`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CameraManager+<HitstopCoroutine>d__39`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <lengthOfTimestop>5__3`
- `private <RealTimeOfTimestopStart>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CameraManager+ShakeMode`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const EZCamShake`
- `public static const Shake`
- `public value__`
- `public static const Wobble`

### `CameraParticles`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private currentCameraParticles`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private OnCameraParticlesChanged(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `private UpdateObjectState(parâmetros: 0)`

### `CameraSubtleMovementOnInput`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public blockMovement`
- `public maxMovement`
- `public moveSpeed`
- `public springiness`
- `private startPosition`
- `private targetPosition`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private GetInput(parâmetros: 0)`
- `private GetPadID(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public Reset(parâmetros: 1)`
- `private Update(parâmetros: 0)`

### `CameraTrackedFloorRT_Manager`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private static <Instance>k__BackingField`
- `private static readonly CameraTrackedFloorRT`
- `public currentEffectIntensity`
- `private static readonly EffectIntensity`
- `public frustumCenter`
- `public frustumSize`
- `private static readonly GlobalCamSize`
- `private static readonly GlobalCenterPos`
- `public isActive`
- `private _cameraTrackedFloorRT`
- `private _currentRenderTextureResolution`
- `private _enableInDungeons`
- `private _floorCamera`
- `private _lastCameraFOV`
- `private _lastCameraPosition`
- `private _lastCameraRotation`
- `private _lastCameraSize`
- `private _minSnowIntensity`
- `private _movementThreshold`
- `private _planeZDepthOffset`
- `private _runtimeRenderTexture`
- `private _sourceCamera`
- `private _wasCameraPerspective`
- `private _worldPadding`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private CalculateFrustumIntersection(parâmetros: 2)`
- `private ClearRenderTexture(parâmetros: 0)`
- `private ClearRuntimeRenderTexture(parâmetros: 0)`
- `private DisableEffect(parâmetros: 0)`
- `public EnableEffect(parâmetros: 0)`
- `private GetRenderTextureResolution(parâmetros: 0)`
- `public static special-name get_Instance(parâmetros: 0)`
- `public special-name get_MinSnowIntensity(parâmetros: 0)`
- `private HasCameraMoved(parâmetros: 0)`
- `private IsInDungeon(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnDrawGizmosSelected(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private static special-name set_Instance(parâmetros: 1)`
- `private ShouldRunEffect(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`
- `private UpdateFloorCameraFromSource(parâmetros: 0)`
- `private UpdateRenderTextureResolution(parâmetros: 0)`

### `CameraTrackedFloorRT_ParticleController`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public currentEffectIntensity`
- `private static readonly EffectIntensity`
- `private emission`
- `public emissionEnabled`
- `public movementSpeed`
- `private _lastPosition`
- `private _manager`
- `private _movementSpeedThreshold`
- `private _particles`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private ShouldEmitParticles(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`
- `private UpdateMovementSpeed(parâmetros: 0)`
- `private UpdateParticleEmission(parâmetros: 0)`

### `CameraWeatherVFX`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private enableFollowEffect`
- `private followerTarget`
- `private weatherSlots`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private AutoPopulateFromChildren(parâmetros: 0)`
- `private ForceUpdateMaterialProperties(parâmetros: 0)`
- `public ForceUpdateMaterialProperties(parâmetros: 1)`
- `private InitializeSlots(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`
- `private UpdateAllSlotMaterials(parâmetros: 0)`
- `private UpdateFollowerTarget(parâmetros: 0)`
- `private UpdateFollowPosition(parâmetros: 0)`
- `private UpdateParticleSystemShape(parâmetros: 2)`
- `private UpdateSlotMaterialProperties(parâmetros: 1)`

### `CameraWeatherVFX+WeatherVFXSlot`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public particleMaterialInstance`
- `public particleRenderer`
- `public particleSystem`
- `public propertyBlock`
- `public useFrustumScale`
- `public warpParticles`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`

### `CameraWeatherVFX_Follower`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private frustumDepth`
- `private targetCamera`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private CalculateFrustumBounds(parâmetros: 0)`
- `public special-name get_CurrentLocation(parâmetros: 0)`
- `public special-name get_FrustumBounds(parâmetros: 0)`
- `public special-name get_FrustumSize(parâmetros: 0)`
- `private OnDrawGizmosSelected(parâmetros: 0)`

### `CameraWobble`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private initPos`
- `public speedMulti`
- `public updateInitPos`
- `public wobbleAmount`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `CanvasMenuList`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public BuildingMenu`
- `public CharacterNames`
- `public Conversation`
- `public DwellingAssignMenu`
- `public JobAssignMenu`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`

### `ChainDoor`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public static Instance`
- `public Spine`
- `private Zoom`
- `private ZoomToAdd`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private AnimationState_Event(parâmetros: 2)`
- `private OnEnable(parâmetros: 0)`
- `public Play(parâmetros: 1)`
- `private PlayRoutine(parâmetros: 1)`
- `private ShowOpenDoor(parâmetros: 0)`
- `private Start(parâmetros: 0)`

### `ChestLoader`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public CameraBone`
- `public DamageCollider`
- `public static Instance`
- `public Item`
- `public Lighting`
- `public PlayerPosition`
- `public Shadow`
- `public Spine`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`

### `ChoiceIndicator`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private static activeChoiceIndicators`
- `public Offset`
- `private playConfirmSfx`
- `private playSelectSfx`
- `public _arrowRectTransform`
- `private _canvasGroup`
- `private _choice1`
- `private _choice2`
- `private _currentMain`
- `private _informationBox`
- `private _informationDescription`
- `private _informationTitle`
- `private _objectivesData`
- `private _position`
- `private _prompt`
- `private _promptBox`
- `private _rectTransform`
- `private _selectable`
- `private _yLerpSpeed`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <OnEnable>b__21_0(parâmetros: 0)`
- `private <OnEnable>b__21_1(parâmetros: 0)`
- `private <OnEnable>b__21_2(parâmetros: 0)`
- `private <OnEnable>b__21_3(parâmetros: 0)`
- `private <OnEnable>b__21_4(parâmetros: 0)`
- `private <OnEnable>b__21_5(parâmetros: 0)`
- `private DoHide(parâmetros: 0)`
- `private DoShow(parâmetros: 0)`
- `private special-name get__offsetResolutionYMultiplier(parâmetros: 0)`
- `private Hide(parâmetros: 0)`
- `private LateUpdate(parâmetros: 0)`
- `private LocalizeObjective(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnFinalMenuHide(parâmetros: 0)`
- `private OnFirstMenuShow(parâmetros: 0)`
- `private OnOptionClicked(parâmetros: 1)`
- `private OnOptionDeselected(parâmetros: 1)`
- `private OnOptionSelected(parâmetros: 1)`
- `protected virtual SetActiveStateForMenu(parâmetros: 1)`
- `private Show(parâmetros: 2)`
- `public Show(parâmetros: 8)`
- `public Show(parâmetros: 10)`
- `public ShowObjectivesBox(parâmetros: 1)`
- `public ShowPrompt(parâmetros: 1)`
- `private Update(parâmetros: 0)`
- `public UpdatePosition(parâmetros: 1)`

### `ChoiceIndicator+<DoHide>d__37`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `ChoiceIndicator+<DoShow>d__36`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <duration>5__3`
- `private <progress>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `ChoiceIndicator+ChoiceOption`

Assembly: `Assembly-CSharp.dll`  
Base: `System.ValueType`  
Modificadores: `public sealed`

Campos relevantes:
- `public Button`
- `public Callback`
- `public SubtitleLocalize`
- `public SubtitleText`
- `public Text`
- `public TextLocalize`

### `ChoiceReward`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public Cost`
- `public CrownAbility`
- `public Currency`
- `public FollowerInfo`
- `public FollowerRole`
- `public ItemType`
- `public Locked`
- `public Paid`
- `public Quantity`
- `public SubTitle`
- `public Title`
- `public Type`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 3)`
- `public special-name .ctor(parâmetros: 4)`
- `public special-name .ctor(parâmetros: 5)`

### `ChoiceReward+RewardType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const CrownAbility`
- `public static const Follower`
- `public static const FollowerRole`
- `public static const Resource`
- `public value__`

### `ChurchFollowerManager`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public Altar`
- `public AltarPosition`
- `public ColorGradient`
- `public devotionCounterOverlay`
- `public DoorPosition`
- `public DrinkTable`
- `public FarmMud`
- `public FeastTable`
- `public FireOverlay`
- `public FirePit`
- `public GodRays`
- `public Goop`
- `public static Instance`
- `public Light`
- `public Mushrooms`
- `public NormalLightingVolume`
- `public PortalEffect`
- `public RanchableAnimal`
- `private randomNumber`
- `public RedLightingVolume`
- `public RedOverlay`
- `public Ring`
- `public RitualCameraPosition`
- `public RitualCenterPosition`
- `public RitualEffect`
- `public RitualOverlay`
- `public SacrificeOverlay`
- `public SacrificeTentacles`
- `public SermonEffect`
- `public SermonOverlay`
- `public Snow`
- `public Sparkles`
- `private studySlots`
- `public WatchSermonPosition`
- `public Water`
- `private _audienceMemberBrainIDs`
- `private _audiencePositions`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <EndFireOverlay>b__44_0(parâmetros: 0)`
- `public AddBrainToAudience(parâmetros: 1)`
- `private Awake(parâmetros: 0)`
- `public ClearAudienceBrains(parâmetros: 0)`
- `private DisableAllEffects(parâmetros: 0)`
- `public DisableAllOverlays(parâmetros: 0)`
- `public DoSacrificeRoutine(parâmetros: 3)`
- `private EffectComplete(parâmetros: 1)`
- `public EndFireOverlay(parâmetros: 0)`
- `public EndRitualOverlay(parâmetros: 0)`
- `public EndSermonEffect(parâmetros: 0)`
- `public EndSermonEffectClean(parâmetros: 0)`
- `public EndSermonOverlay(parâmetros: 0)`
- `public ExitAllFollowers(parâmetros: 0)`
- `public GetAudienceMemberPosition(parâmetros: 1)`
- `public GetCirclePosition(parâmetros: 1)`
- `public GetClosestSlotIndex(parâmetros: 1)`
- `public GetSlotPosition(parâmetros: 1)`
- `public special-name get_StudySlots(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OverlayComplete(parâmetros: 1)`
- `public PlayEffect(parâmetros: 2)`
- `public PlayOverlay(parâmetros: 4)`
- `public PlayPortalEffect(parâmetros: 0)`
- `public PlaySacrificePortalEffect(parâmetros: 0)`
- `private PortalEffectComplete(parâmetros: 1)`
- `public RemoveBrainFromAudience(parâmetros: 1)`
- `public SetOverlayCanvasOrder(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `public StartFireOverlay(parâmetros: 0)`
- `public StartRitualOverlay(parâmetros: 0)`
- `public StartSermonEffect(parâmetros: 0)`
- `public StartSermonEffectClean(parâmetros: 0)`
- `public StartSermonOverlay(parâmetros: 0)`
- `public StopPortalEffect(parâmetros: 0)`
- `public StopSacrificePortalEffect(parâmetros: 0)`
- `public UpdateChurch(parâmetros: 0)`

### `ClothingData`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.ScriptableObject`  
Modificadores: `public`

Campos relevantes:
- `public CanBeCrafted`
- `public ClothingType`
- `public Effects`
- `public ForSale`
- `public HideOnTailorMenu`
- `public IsCultist`
- `public IsDLC`
- `public IsHeretic`
- `public IsMajorDLC`
- `public IsPilgrim`
- `public IsSecret`
- `public IsSinful`
- `public ProtectionType`
- `public SkeletonData`
- `public SlotAndColours`
- `public SpecialClothing`
- `public Variants`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public ExportData(parâmetros: 0)`
- `public special-name get_Cost(parâmetros: 0)`

### `ConversationManager`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Angle`
- `private AngleApprox`
- `public Arrow`
- `private ArrowAngle`
- `private CurrentGameObject`
- `public static CURRENT_ANSWER`
- `public static instance`
- `private IN_CONVERSATION`
- `public OptionWheel`
- `public Pointer`
- `private PointerAngle`
- `public PointerDistance`
- `public Responses`
- `public ResponseText`
- `private Speaker`
- `public SpeechBubble`
- `private SpeechBubbleRT`
- `public SpeechText`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private CheckDistance(parâmetros: 0)`
- `private EndConversation(parâmetros: 0)`
- `public static GetInstance(parâmetros: 0)`
- `private HideAll(parâmetros: 0)`
- `private MoveOptionWheel(parâmetros: 0)`
- `public NewConversation(parâmetros: 3)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private ShowAll(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `CoopAssignInputOption`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public arrowDisplayObject`
- `private distanceFromCenterX`
- `public IconContainer`
- `public inputLock`
- `public padNumDisplay`
- `public selection`
- `public title`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private IsSelected(parâmetros: 0)`
- `private IsUnSelected(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnMouseClick(parâmetros: 0)`
- `public SetpadNumDisplay(parâmetros: 1)`
- `public SetSelection(parâmetros: 2)`
- `private Start(parâmetros: 0)`

### `CoopManager`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <LockedAddRemoveCoopPlayer>k__BackingField`
- `public static AddtionalUser`
- `public static AllPlayerGameObjects`
- `private AutoReviveBuffer`
- `public static CoopActive`
- `private static CoopBlockersEnabled`
- `public currentlyRemovingPlayer`
- `public despawnAnimationFx`
- `public disableCoopSpawnWhileButtonHeld`
- `private frameCount`
- `public static GoatController`
- `public static Instance`
- `public static LambController`
- `public static MainPlayerResetOnConversationEnd`
- `public OnKnockedPlayerAwoken`
- `public OnPlayerJoined`
- `public OnPlayerLeft`
- `public static Player2RewiredId`
- `public playerCount`
- `public playerPrefab`
- `public static PreventRecycleInCurrentRoom`
- `public static PreventWeaponSpawn`
- `public spawnAnimationFx`
- `public spawnSfxVolume`
- `public temporaryDisableRemoval`
- `public transferRelicOnRemovePlayer`
- `private WakeAllPlayersRoutine`
- `private WakeAllPlayersRoutineBackup`
- `public WakeUpKnockedOnRoomCompleteDelay`
- `private _isSpawningPlayer`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public static AddPlayerFromMenu(parâmetros: 0)`
- `public AnimateRemoveCoopPlayer(parâmetros: 2)`
- `private Awake(parâmetros: 0)`
- `private CheckClearDirection(parâmetros: 3)`
- `private static CleanKnockedPlayer(parâmetros: 0)`
- `public static ClearCoopMode(parâmetros: 0)`
- `public CoopHideEffects(parâmetros: 1)`
- `public CoopSpawnEffects(parâmetros: 1)`
- `public CreateCoopPlayer(parâmetros: 1)`
- `public static EnableCoopBlockers(parâmetros: 2)`
- `public ForceCoopWeapons(parâmetros: 0)`
- `public special-name get_IsSpawningOrRemovingPlayer(parâmetros: 0)`
- `public special-name get_IsSpawningPlayer(parâmetros: 0)`
- `public special-name get_LockedAddRemoveCoopPlayer(parâmetros: 0)`
- `private GiveCoopCards(parâmetros: 1)`
- `private GiveTarotCardsSequance(parâmetros: 2)`
- `private static HandleCoopCreation(parâmetros: 0)`
- `public static HandleSignOutDuringTransistions(parâmetros: 0)`
- `public static HideCoopPlayerTemporarily(parâmetros: 0)`
- `public static KnockOutPlayer(parâmetros: 1)`
- `public LockAddRemovePlayer(parâmetros: 0)`
- `private OnControllerConnected(parâmetros: 1)`
- `private OnConversationNew(parâmetros: 4)`
- `public OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private static OnPlayerGamePadChanged(parâmetros: 2)`
- `private static OnPlayerUserChanged(parâmetros: 3)`
- `public static RefreshCoopPlayerRewired(parâmetros: 0)`
- `public RemoveCoopPlayer(parâmetros: 4)`
- `public static RemoveCoopPlayerStatic(parâmetros: 4)`
- `public static RemovePlayerFromMenu(parâmetros: 0)`
- `public ResetCoopWeapons(parâmetros: 0)`
- `private ResetMainPlayerOnConversationEnd(parâmetros: 2)`
- `private RespawnInBase(parâmetros: 0)`
- `public ReviveSpawnEffects(parâmetros: 4)`
- `public SetWakeValues(parâmetros: 2)`
- `private special-name set_LockedAddRemoveCoopPlayer(parâmetros: 1)`
- `public SpawnCoopPlayer(parâmetros: 3)`
- `public SpawnCoopWeapons(parâmetros: 3)`
- `public static UnHideCoopPlayerTemporarily(parâmetros: 0)`
- `public UnlockAddRemovePlayer(parâmetros: 0)`
- `private WaitTillPlayersRady(parâmetros: 1)`
- `private WaitUntilPlayerIsInitialised(parâmetros: 2)`
- `public WakeAllKnockedOutPlayers(parâmetros: 0)`
- `private WakeAllKnockedOutPlayersRoutine(parâmetros: 1)`
- `public WakeAllKnockedOutPlayersWithHealth(parâmetros: 1)`
- `public static WakeKnockedOutPlayer(parâmetros: 5)`

### `CoopManager+<>c`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__42_1`
- `public static <>9__42_2`
- `public static <>9__57_0`
- `public static <>9__57_1`
- `public static <>9__59_4`
- `public static <>9__59_5`
- `public static <>9__63_0`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <AddPlayerFromMenu>b__63_0(parâmetros: 0)`
- `internal <CoopSpawnEffects>b__57_0(parâmetros: 0)`
- `internal <CoopSpawnEffects>b__57_1(parâmetros: 0)`
- `internal <ReviveSpawnEffects>b__59_4(parâmetros: 0)`
- `internal <ReviveSpawnEffects>b__59_5(parâmetros: 1)`
- `internal <WakeKnockedOutPlayer>b__42_1(parâmetros: 0)`
- `internal <WakeKnockedOutPlayer>b__42_2(parâmetros: 1)`

### `CoopManager+<>c__DisplayClass63_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public coopAssignMenu`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <AddPlayerFromMenu>b__1(parâmetros: 0)`

### `COTLMP.BaseFreedom.Camera.BaseCameraZoomController`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `System.Object`  
Modificadores: `internal sealed`

Campos relevantes:
- `private static const BaseScenePrefix`
- `private static const CameraControllerTypeName`
- `private static const CoopPlayerPrefix`
- `private static readonly InstanceFlags`
- `private static const MainPlayerName`
- `private static const MaximumCoopPlayerIndex`
- `private static const PollIntervalSeconds`
- `private static const StatusLogIntervalSeconds`
- `private static const VerticalSpreadWeight`
- `private _cameraController`
- `private readonly _config`
- `private _disablePlayerLookField`
- `private _lastLoggedPlayerCount`
- `private _lastLoggedTargetZoom`
- `private _lastPollAt`
- `private readonly _log`
- `private _maximumZoomField`
- `private _minimumZoomField`
- `private _nextPollAt`
- `private _nextStatusLogAt`
- `private _originalMaximumZoom`
- `private _originalMinimumZoom`
- `private _originalValuesCaptured`
- `private _overrideApplied`
- `private _targetCameraField`
- `private _targetField`
- `private _warnedControllerMissing`
- `private _warnedFieldsMissing`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `internal special-name .ctor(parâmetros: 2)`
- `private static AddPlayerIfActive(parâmetros: 3)`
- `private Apply(parâmetros: 3)`
- `private static CalculateSpread(parâmetros: 3)`
- `private ClearBinding(parâmetros: 0)`
- `private static CollectActivePlayers(parâmetros: 1)`
- `public virtual Dispose(parâmetros: 0)`
- `private EnsureCameraBinding(parâmetros: 1)`
- `private static Format(parâmetros: 1)`
- `private static HasNonNullValue(parâmetros: 2)`
- `private static IsBaseScene(parâmetros: 1)`
- `private IsSpecialCameraStateActive(parâmetros: 0)`
- `private Restore(parâmetros: 1)`
- `private static Sanitize(parâmetros: 1)`
- `internal Tick(parâmetros: 0)`
- `private static TryReadBool(parâmetros: 3)`
- `private static TryReadFloat(parâmetros: 3)`
- `private static TryWriteFloat(parâmetros: 3)`

### `COTLMP.BaseFreedom.Diagnostics.FocusedRuntimeDiagnostics`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `System.Object`  
Modificadores: `internal abstract sealed`

Campos relevantes:
- `private static readonly InterestingMemberTerms`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `private static DescribeInterestingMembers(parâmetros: 4)`
- `private static DescribeValue(parâmetros: 1)`
- `private static FindLoadedType(parâmetros: 1)`
- `private static Format(parâmetros: 1)`
- `private static FormatVector(parâmetros: 1)`
- `private static GetEnumerableMember(parâmetros: 2)`
- `private static GetHierarchyPath(parâmetros: 1)`
- `private static GetPlayerSortKey(parâmetros: 1)`
- `private static InvokeEnumerableMethod(parâmetros: 2)`
- `private static IsCameraControllerType(parâmetros: 1)`
- `private static IsLoadedRuntimeObject(parâmetros: 1)`
- `private static IsPlayerRootName(parâmetros: 1)`
- `private static LogCoopAssignOptions(parâmetros: 1)`
- `private static LogCoopManagerState(parâmetros: 2)`
- `private static LogCotlmpState(parâmetros: 2)`
- `private static LogPlayerRoots(parâmetros: 1)`
- `private static LogPrimaryCameraControllerState(parâmetros: 2)`
- `private static LogRewiredState(parâmetros: 2)`
- `internal static LogSnapshot(parâmetros: 2)`
- `private static MatchesInterestingTerm(parâmetros: 1)`
- `private static ReadMember(parâmetros: 4)`
- `private static Sanitize(parâmetros: 1)`
- `private static ToObjectList(parâmetros: 1)`

### `COTLMP.BaseFreedom.Diagnostics.FocusedRuntimeDiagnostics+<>c`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__12_0`
- `public static <>9__12_1`
- `public static <>9__12_2`
- `public static <>9__2_0`
- `public static <>9__2_1`
- `public static <>9__2_2`
- `public static <>9__2_3`
- `public static <>9__2_4`
- `public static <>9__2_5`
- `public static <>9__2_6`
- `public static <>9__2_7`
- `public static <>9__2_8`
- `public static <>9__3_0`
- `public static <>9__3_1`
- `public static <>9__3_2`
- `public static <>9__3_3`
- `public static <>9__5_0`
- `public static <>9__5_1`
- `public static <>9__5_2`
- `public static <>9__7_0`
- `public static <>9__7_1`
- `public static <>9__7_10`
- `public static <>9__7_2`
- `public static <>9__7_3`
- `public static <>9__7_4`
- `public static <>9__7_5`
- `public static <>9__7_6`
- `public static <>9__7_7`
- `public static <>9__7_8`
- `public static <>9__7_9`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <DescribeInterestingMembers>b__12_0(parâmetros: 1)`
- `internal <DescribeInterestingMembers>b__12_1(parâmetros: 1)`
- `internal <DescribeInterestingMembers>b__12_2(parâmetros: 1)`
- `internal <LogCoopAssignOptions>b__3_0(parâmetros: 1)`
- `internal <LogCoopAssignOptions>b__3_1(parâmetros: 1)`
- `internal <LogCoopAssignOptions>b__3_2(parâmetros: 1)`
- `internal <LogCoopAssignOptions>b__3_3(parâmetros: 1)`
- `internal <LogCoopManagerState>b__5_0(parâmetros: 1)`
- `internal <LogCoopManagerState>b__5_1(parâmetros: 1)`
- `internal <LogCoopManagerState>b__5_2(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_0(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_1(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_2(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_3(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_4(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_5(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_6(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_7(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_8(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_0(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_1(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_10(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_2(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_3(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_4(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_5(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_6(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_7(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_8(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_9(parâmetros: 1)`

### `COTLMP.BaseFreedom.Diagnostics.RuntimeDiagnostics`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `System.Object`  
Modificadores: `internal sealed`

Campos relevantes:
- `private static const MaximumLoggedPlayerCandidates`
- `private static readonly PlayerTerms`
- `private _cameraInventoryLoggedInCurrentScene`
- `private readonly _config`
- `private readonly _log`
- `private _nextSnapshotAt`
- `private _snapshotsInCurrentScene`
- `private _started`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `internal special-name .ctor(parâmetros: 2)`
- `private CaptureSnapshot(parâmetros: 1)`
- `public virtual Dispose(parâmetros: 0)`
- `private static Format(parâmetros: 1)`
- `private static FormatRect(parâmetros: 1)`
- `private static FormatVector(parâmetros: 1)`
- `private static GetHierarchyPath(parâmetros: 1)`
- `private static IsRuntimeCamera(parâmetros: 1)`
- `private LogCamera(parâmetros: 1)`
- `private LogCameras(parâmetros: 1)`
- `private LogPlayerCandidates(parâmetros: 0)`
- `private static MatchesPlayerTerm(parâmetros: 1)`
- `private OnActiveSceneChanged(parâmetros: 2)`
- `private static Sanitize(parâmetros: 1)`
- `internal Start(parâmetros: 0)`
- `internal Tick(parâmetros: 0)`

### `COTLMP.BaseFreedom.Diagnostics.RuntimeDiagnostics+<>c`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__14_1`
- `public static <>9__14_2`
- `public static <>9__14_3`
- `public static <>9__15_0`
- `public static <>9__15_1`
- `public static <>9__15_2`
- `public static <>9__16_0`
- `public static <>9__16_1`
- `public static <>9__16_2`
- `public static <>9__16_3`
- `public static <>9__16_4`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <LogCamera>b__15_0(parâmetros: 1)`
- `internal <LogCamera>b__15_1(parâmetros: 1)`
- `internal <LogCamera>b__15_2(parâmetros: 1)`
- `internal <LogCameras>b__14_1(parâmetros: 1)`
- `internal <LogCameras>b__14_2(parâmetros: 1)`
- `internal <LogCameras>b__14_3(parâmetros: 1)`
- `internal <LogPlayerCandidates>b__16_0(parâmetros: 1)`
- `internal <LogPlayerCandidates>b__16_1(parâmetros: 1)`
- `internal <LogPlayerCandidates>b__16_2(parâmetros: 1)`
- `internal <LogPlayerCandidates>b__16_3(parâmetros: 1)`
- `internal <LogPlayerCandidates>b__16_4(parâmetros: 1)`

### `COTLMP.BaseFreedom.Diagnostics.RuntimeDiagnostics+<>c__DisplayClass14_0`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public activeOnly`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <LogCameras>b__0(parâmetros: 1)`

### `COTLMP.BaseFreedom.Diagnostics.RuntimeDiagnostics+<>O`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `System.Object`  
Modificadores: `private abstract sealed`

Campos relevantes:
- `public static <0>__IsRuntimeCamera`
- `public static <1>__Sanitize`

### `COTLMP.BaseFreedom.Plugin`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `BepInEx.BaseUnityPlugin`  
Modificadores: `public sealed`

Campos relevantes:
- `private static <Log>k__BackingField`
- `private static <Settings>k__BackingField`
- `public static const PluginGuid`
- `public static const PluginName`
- `public static const PluginVersion`
- `private _baseCameraZoomController`
- `private _harmony`
- `private _runtimeDiagnostics`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `internal static special-name get_Log(parâmetros: 0)`
- `internal static special-name get_Settings(parâmetros: 0)`
- `private LateUpdate(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private static special-name set_Log(parâmetros: 1)`
- `private static special-name set_Settings(parâmetros: 1)`
- `private Update(parâmetros: 0)`

### `COTLMP.BaseFreedom.PluginConfig`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `System.Object`  
Modificadores: `internal sealed`

Campos relevantes:
- `private readonly <CameraEnabled>k__BackingField`
- `private readonly <CameraMaximumDistance>k__BackingField`
- `private readonly <CameraSeparationDeadZone>k__BackingField`
- `private readonly <CameraZoomInSpeed>k__BackingField`
- `private readonly <CameraZoomOutSpeed>k__BackingField`
- `private readonly <CameraZoomPerUnit>k__BackingField`
- `private readonly <DiagnosticsEnabled>k__BackingField`
- `private readonly <LogAllCamerasEverySnapshot>k__BackingField`
- `private readonly <LogFocusedRuntimeState>k__BackingField`
- `private readonly <LogGenericPlayerCandidates>k__BackingField`
- `private readonly <LogTypeInventory>k__BackingField`
- `private readonly <MaximumSnapshotsPerScene>k__BackingField`
- `private readonly <SnapshotIntervalSeconds>k__BackingField`

Métodos relevantes:
- `private special-name .ctor(parâmetros: 13)`
- `internal static Bind(parâmetros: 1)`
- `internal special-name get_CameraEnabled(parâmetros: 0)`
- `internal special-name get_CameraMaximumDistance(parâmetros: 0)`
- `internal special-name get_CameraSeparationDeadZone(parâmetros: 0)`
- `internal special-name get_CameraZoomInSpeed(parâmetros: 0)`
- `internal special-name get_CameraZoomOutSpeed(parâmetros: 0)`
- `internal special-name get_CameraZoomPerUnit(parâmetros: 0)`
- `internal special-name get_DiagnosticsEnabled(parâmetros: 0)`
- `internal special-name get_LogAllCamerasEverySnapshot(parâmetros: 0)`
- `internal special-name get_LogFocusedRuntimeState(parâmetros: 0)`
- `internal special-name get_LogGenericPlayerCandidates(parâmetros: 0)`
- `internal special-name get_LogTypeInventory(parâmetros: 0)`
- `internal special-name get_MaximumSnapshotsPerScene(parâmetros: 0)`
- `internal special-name get_SnapshotIntervalSeconds(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Campos relevantes:
- `private static const AutoRemoveSuppressSeconds`
- `private static const BoostedWakeHealthThreshold`
- `private static const DelayedReviveRespawnInitialDelay`
- `private static const DelayedReviveRespawnMaxDuration`
- `private static const DelayedReviveRespawnPollInterval`
- `private static const PostReviveRaceGuardPollInterval`
- `private static const PostReviveRaceGuardSeconds`
- `private static const SacrificialReviveWindowSeconds`
- `private static readonly SpawnOffsets`
- `private static _autoRemoveSuppressedUntil`
- `private static _autoRespawnRoutineRunning`
- `private static readonly _cachedHaloSprites`
- `private static readonly _cachedHaloSR`
- `private static _cachedHealthReflectionType`
- `private static readonly _cachedSprites`
- `private static readonly _cachedTextImages`
- `private static readonly _clearRubbleActivatingPlayersField`
- `private static readonly _clearRubbleButtonDownField`
- `private static readonly _coopIndicatorAnimateOnDamagedField`
- `private static _delayedRespawnAfterReviveQueued`
- `private static readonly _desiredExtraSlots`
- `private static readonly _digitBitmaps`
- `private static _dungeonIntroProtectUntil`
- `private static _dungeonRoomStabilizeRunning`
- `private static readonly _extraHeartBars`
- `private static _faithAmmoDumped`
- `private static readonly _faithAmmoUpdateBar`
- `private static readonly _haloLogged`
- `private static readonly _haloSpriteNames`
- `private static _healthClearAllStasisEffectsMethod`
- `private static _healthIgnoreProjectilesField`
- `private static _healthIgnoreProjectilesProperty`
- `private static _healthInvincibleField`
- `private static _healthMaxHpField`
- `private static _healthMaxHpProperty`
- `private static _healthTotalHpField`
- `private static _healthTotalHpProperty`
- `private static _healthUntouchableField`
- `private static readonly _hudHeartsClearHealthEvents`
- `private static _lastLoggedDungeonRoomPath`
- `private static _nextControllerHealHeartbeatAt`
- `private static readonly _pendingSpawnSlots`
- `private static readonly _playerControllerImmuneToProjectilesTimerField`
- `private static readonly _playerControllerInvincibleTimerField`
- `private static readonly _playerControllerUntouchableTimerField`
- `private static readonly _playerControllerUntouchableTimerFlashField`
- `private static readonly _podiumOwnerSlotByInstanceId`
- `private static readonly _postReviveHardResetSlots`
- `private static _removingPlayer`
- `private static _savedExtraSlotCount`
- `private static readonly _templeAltarCoopPlayerFrozenField`
- `private static readonly _twoPlayerListScopes`
- `private static readonly _warnedOrphanSlotObjects`

Métodos relevantes:
- `public static AddPlayerFromMenu(parâmetros: 0)`
- `private static AggressiveControllerOwnershipHeartbeat(parâmetros: 1)`
- `private static AnyNonLambPlayerNeedsWakeRecovery(parâmetros: 0)`
- `private static AutoRespawnMissingSlotsRoutine(parâmetros: 2)`
- `private static BeginTwoPlayerListScope(parâmetros: 1)`
- `public static CoopAssign_OnShowStarted(parâmetros: 1)`
- `public static CoopIndicatorIcon_AnimateDamageOnIcons_Prefix(parâmetros: 1)`
- `public static CoopManager_Awake(parâmetros: 0)`
- `public static CoopManager_ResetMainPlayerOnConversationEnd_Postfix(parâmetros: 2)`
- `public static CoopManager_Start_Postfix(parâmetros: 0)`
- `public static CoopManager_Start_Postfix_Inner(parâmetros: 0)`
- `public static CoopManager_WakeAllKnockedOutPlayersWithHealth_Postfix(parâmetros: 1)`
- `public static CoopManager_WakeAllKnockedOutPlayers_Postfix(parâmetros: 0)`
- `public static CoopManager_WakeKnockedOutPlayer_Postfix(parâmetros: 3)`
- `private static DeferredEnsurePodiumOwner(parâmetros: 2)`
- `private static DeferredPositionAllPlayers(parâmetros: 3)`
- `private static EndTwoPlayerListScope(parâmetros: 0)`
- `private static EnforceKeyboardOwnership(parâmetros: 0)`
- `private static EnsureAllExtraPlayersUnlocked(parâmetros: 1)`
- `private static EnsureAllPlayersAwake(parâmetros: 1)`
- `private static EnsurePlayerAwakeAfterRespawn(parâmetros: 2)`
- `private static EnsurePlayerClearRubbleCapacity(parâmetros: 2)`
- `private static EnsurePlayerWorkButtonCapacity(parâmetros: 2)`
- `private static EnsurePodiumCloneOwner(parâmetros: 4)`
- `private static FindActivePlayerBySlot(parâmetros: 1)`
- `private static FindJoystickOwnerSlot(parâmetros: 1)`
- `public static FishingTwoPlayerCount_Transpiler(parâmetros: 1)`
- `public static FishingTwoPlayerScope_Finalizer(parâmetros: 1)`
- `public static FishingTwoPlayerScope_Prefix(parâmetros: 0)`
- `private static GetActiveExtraSlotsForPodiums(parâmetros: 0)`
- `public static GetClearRubblePlayerIndex(parâmetros: 2)`
- `private static GetMissingSpawnableExtraSlots(parâmetros: 0)`
- `private static GetPlayerListIndex(parâmetros: 1)`
- `private static HasExtraTemplePlayers(parâmetros: 0)`
- `private static HasLockedExtraTemplePlayer(parâmetros: 0)`
- `public static HUDActiveTrinketsCoOp_OnRomanNumeralSettingChanged_Prefix(parâmetros: 2)`
- `public static HUDActiveTrinketsCoOp_OnTrinketsChanged_Prefix(parâmetros: 2)`
- `public static InteractionFishing_BlockExtraPlayers_Prefix(parâmetros: 1)`
- `private static IsExtraTemplePlayer(parâmetros: 1)`
- `private static IsLiveFaithAmmoForOwner(parâmetros: 1)`
- `private static IsSlotExpectedToKeepJoystick(parâmetros: 2)`
- `private static IsTempleSinOrConversationFlowActive(parâmetros: 0)`
- `private static MarkDesiredExtraSlot(parâmetros: 2)`
- `public static OnControllerConnected(parâmetros: 1)`
- `public static OnCoopButtonPressed(parâmetros: 1)`
- `public static PlayerClearRubblePlayerIndex_Transpiler(parâmetros: 1)`
- `public static PlayerClearRubble_DoBuildMoveNext_Prefix(parâmetros: 1)`
- `public static PlayerClearRubble_DoBuild_Prefix(parâmetros: 2)`
- `public static PlayerClearRubble_Finalizer(parâmetros: 2)`
- `public static PlayerClearRubble_OnInteract_Prefix(parâmetros: 2)`
- `public static PlayerClearRubble_Update_Prefix(parâmetros: 1)`
- `public static PlayerFarming_OnEnable_Prefix(parâmetros: 1)`
- `public static PlayerFarming_Update_Camera(parâmetros: 1)`
- `public static PlayerWork_Finalizer(parâmetros: 2)`
- `public static PlayerWork_MoveNext_Prefix(parâmetros: 1)`
- `public static PlayerWork_OnInteract_Prefix(parâmetros: 2)`
- `public static PlayerWork_Update_Prefix(parâmetros: 1)`
- `public static PositionAllPlayers_Prefix(parâmetros: 2)`
- `private static PruneClearRubbleActivatingPlayers(parâmetros: 1)`
- `private static PrunePendingSpawnSlots(parâmetros: 0)`
- `private static PrunePlayerWorkActivatingPlayers(parâmetros: 1)`
- `private static RecoverClearRubblePlayer(parâmetros: 1)`
- `private static RecoverPlayerWorkPlayer(parâmetros: 1)`
- `private static RecoverTeleporterPlayerState(parâmetros: 1)`
- `public static RefreshCoopPlayerRewired(parâmetros: 0)`
- `public static RefreshCoopText(parâmetros: 1)`
- `private static RefreshDesiredExtraSlotsFromActivePlayers(parâmetros: 0)`
- `public static RefreshPlayersCount_Postfix(parâmetros: 0)`
- `private static RelaxPodiumAffinityFor3PlusPlayers(parâmetros: 1)`
- `private static ReleaseTempleExtraPlayers(parâmetros: 1)`
- `public static RemovePlayerFromMenu(parâmetros: 0)`
- `private static ResolveClearRubblePlayerFromStateMachine(parâmetros: 1)`
- `private static ResolveCoroutineOwner(parâmetros: 1)`
- `private static ResolveCoroutinePlayer(parâmetros: 1)`
- `private static ResolveTeleporterSlot(parâmetros: 1)`
- `private static RespawnExtraSlots(parâmetros: 1)`
- `private static ShouldUseCoopSafeSinOnboarding(parâmetros: 0)`
- `private static SlotHasJoystick(parâmetros: 1)`
- `private static SnapSpawnedPlayerToAwakeIdle(parâmetros: 2)`
- `public static SpawnCoopPlayer_Postfix(parâmetros: 1)`

### `COTLMultiplayerExpansion.Patches+<>c`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__102_0`
- `public static <>9__105_0`
- `public static <>9__107_0`
- `public static <>9__162_0`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <AddPlayerFromMenu>b__102_0(parâmetros: 0)`
- `internal <ConfirmSpawnButtonPress>b__105_0(parâmetros: 0)`
- `internal <PrunePendingSpawnSlots>b__162_0(parâmetros: 1)`
- `internal <RemovePlayerFromMenu>b__107_0(parâmetros: 0)`

### `Credits`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public static GoToMainMenu`
- `private loopedSound`
- `private _canvasGroup`
- `private _canvasRectTransform`
- `private _contentTransform`
- `private _skipSpeed`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private LoadOverworld(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private Start(parâmetros: 0)`

### `CrownStatueController`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public CameraPosition`
- `public Container`
- `public CrownStatue`
- `public EnterEndlessMode`
- `private static readonly FillAlpha`
- `public static Instance`
- `private LightingObject`
- `private LoopedSound`
- `public Portal`
- `private UberShaderRef`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public EndlessModeOnboarded(parâmetros: 1)`
- `private EndlessModeOnboardRoutine(parâmetros: 1)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private ShakeCameraWithRampUp(parâmetros: 0)`

### `CrownStatueController+<ShakeCameraWithRampUp>d__14`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <t>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DataManager`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public AssignedFollowersOutfits`
- `public CanReadMinds`
- `public ChoreXPLevel_Coop`
- `public ChoreXP_Coop`
- `public ChoreXP_Coop_Temp_Gained`
- `public CompletedMidasFollowerQuest`
- `public CompletedQuestFollowerIDs`
- `public COOP_PLAYER_BLACK_HEARTS`
- `public COOP_PLAYER_BLUE_HEARTS`
- `public COOP_PLAYER_FIRE_HEARTS`
- `public COOP_PLAYER_ICE_HEARTS`
- `public COOP_PLAYER_REMOVED_HEARTS`
- `public COOP_PLAYER_SPIRIT_HEARTS`
- `public COOP_PLAYER_SPIRIT_TOTAL_HEARTS`
- `public static CultistDLCSkins`
- `public static CultistDLCStructures`
- `public Cultist_DLC_Clothing`
- `public CurrentOnboardingFollowerID`
- `public CurrentOnboardingFollowerTerm`
- `public CurrentOnboardingFollowerType`
- `public CurrentPlayerUpgradeTreeTier`
- `public damnedConversation`
- `public damnedFightConversation`
- `public DaySinseLastMutatedFollower`
- `public DeathCatConversationLastRun`
- `public DepositedFollowerRewardsClaimed`
- `public DepositedFollowers`
- `public DepositFinalFollowerNPC`
- `public DepositFollowerTargetTraits`
- `public DessentingFollowerChoiceQuestionIndex`
- `public DifficultyReminded`
- `public DLC_Cultist_Pack`
- `public Doctrine_PlayerUpgrade_Level`
- `public Doctrine_PlayerUpgrade_XP`
- `public ExecutionerFollowerNoteGiverID`
- `public FirstFollowerRescue`
- `public FirstFollowerSpawnInteraction`
- `public FirstRotFollowerAilmentAvoided`
- `public FirstTimeFertilizing`
- `public FirstTimeSeedMarketplace`
- `public FollowerForSale`
- `public FollowerID`
- `public FollowerKnucklebonesMatch`
- `public FollowerOnboardedAutumnComing`
- `public FollowerOnboardedBlizzard`
- `public FollowerOnboardedFreezing`
- `public FollowerOnboardedOverheating`
- `public FollowerOnboardedRanchChoppingBlock`
- `public FollowerOnboardedTyphoon`
- `public FollowerOnboardedWinterAlmostHere`
- `public FollowerOnboardedWinterComing`
- `public FollowerOnboardedWinterHere`
- `public FollowerOnboardedWoolyShack`
- `public followerRecruitWaiting`
- `public Followers`
- `public FollowerShopUses`
- `public FollowerSkinsBlacklist`
- `public FollowerSkinsUnlocked`
- `public FollowersPlayedKnucklebonesToday`
- `public FollowersRecruitedInNodes`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public static ActivateCultistDLC(parâmetros: 0)`
- `public static ActivateHereticDLC(parâmetros: 0)`
- `public static ActivateMajorDLC(parâmetros: 0)`
- `public static ActivatePAXDLC(parâmetros: 0)`
- `public static ActivatePilgrimDLC(parâmetros: 0)`
- `public static ActivatePlushBonusDLC(parâmetros: 0)`
- `public static ActivatePrePurchaseDLC(parâmetros: 0)`
- `public static ActivateSinfulDLC(parâmetros: 0)`
- `public static ActivateSupportStreamer(parâmetros: 0)`
- `public static ActivateTwitchDrop1(parâmetros: 0)`
- `public static ActivateTwitchDrop10(parâmetros: 0)`
- `public static ActivateTwitchDrop11(parâmetros: 0)`
- `public static ActivateTwitchDrop12(parâmetros: 0)`
- `public static ActivateTwitchDrop13(parâmetros: 0)`
- `public static ActivateTwitchDrop14(parâmetros: 0)`
- `public static ActivateTwitchDrop15(parâmetros: 0)`
- `public static ActivateTwitchDrop16(parâmetros: 0)`
- `public static ActivateTwitchDrop17(parâmetros: 0)`
- `public static ActivateTwitchDrop18(parâmetros: 0)`
- `public static ActivateTwitchDrop19(parâmetros: 0)`
- `public static ActivateTwitchDrop2(parâmetros: 0)`
- `public static ActivateTwitchDrop20(parâmetros: 0)`
- `public static ActivateTwitchDrop3(parâmetros: 0)`
- `public static ActivateTwitchDrop4(parâmetros: 0)`
- `public static ActivateTwitchDrop5(parâmetros: 0)`
- `public static ActivateTwitchDrop6(parâmetros: 0)`
- `public static ActivateTwitchDrop7(parâmetros: 0)`
- `public static ActivateTwitchDrop8(parâmetros: 0)`
- `public static ActivateTwitchDrop9(parâmetros: 0)`
- `public AddCurse(parâmetros: 1)`
- `public AddDungeonLayer(parâmetros: 1)`
- `public AddEncounteredEnemy(parâmetros: 1)`
- `public AddEnemyKilled(parâmetros: 1)`
- `public AddKilledBoss(parâmetros: 1)`
- `public AddLegendaryWeaponToUnlockQueue(parâmetros: 1)`
- `public AddNewClothes(parâmetros: 1)`
- `public AddNewDungeonSeed(parâmetros: 1)`
- `public AddToCompletedQuestHistory(parâmetros: 1)`
- `public static DeactivateCultistDLC(parâmetros: 0)`
- `public static GetFollowerSkinUnlocked(parâmetros: 1)`
- `public GetItemSelectorCategory(parâmetros: 1)`
- `public GetRottingFollowers(parâmetros: 0)`
- `public special-name get_PlayerDamageDealt(parâmetros: 0)`
- `public special-name get_PlayerDamageReceived(parâmetros: 0)`
- `public special-name get_PLAYER_STARTING_HEALTH(parâmetros: 0)`
- `public HasDeathCatFollower(parâmetros: 0)`
- `public PlayerFoundTrinketsAdd(parâmetros: 2)`
- `public PlayerFoundTrinketsContains(parâmetros: 2)`
- `public PlayerRunTrinketsAdd(parâmetros: 2)`
- `public PlayerRunTrinketsContains(parâmetros: 2)`
- `public PlayerTrinketsRemove(parâmetros: 2)`
- `public static RemoveUnlockedFollowerSkin(parâmetros: 1)`
- `public static SetFollowerSkinUnlocked(parâmetros: 1)`
- `public special-name set_PlayerDamageDealt(parâmetros: 1)`
- `public special-name set_PlayerDamageReceived(parâmetros: 1)`
- `public static TryGetFollowerInfoByID(parâmetros: 2)`

### `DataManager+Variables`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const AssignedFollowersOutfits`
- `public static const BaalAndAymSpecialEncounterd`
- `public static const BaalNeedsRescue`
- `public static const BaalRescued`
- `public static const BeatenDeathCat`
- `public static const BeatenDungeon1`
- `public static const BeatenDungeon2`
- `public static const BeatenDungeon3`
- `public static const BeatenDungeon4`
- `public static const BeatenDungeon5`
- `public static const BeatenDungeon6`
- `public static const BeatenExecutioner`
- `public static const BeatenFirstMiniBoss`
- `public static const BeatenFourDungeons`
- `public static const BeatenOneDungeons`
- `public static const BeatenThreeDungeons`
- `public static const BeatenTwoDungeons`
- `public static const BeatenWitnessDungeon1`
- `public static const BeatenWitnessDungeon2`
- `public static const BeatenWitnessDungeon3`
- `public static const BeatenWitnessDungeon4`
- `public static const BeatenWolf`
- `public static const BeatenYngya`
- `public static const BirdConvo`
- `public static const BlacksmithShopFixed`
- `public static const BlacksmithSpokeAboutBrokenShop`
- `public static const BlizzardOfferedThisWinter`
- `public static const BlizzardOfferingsCompleted`
- `public static const BlizzardOfferingsGiven`
- `public static const CanBuildShrine`
- `public static const CanFindLeaderRelic`
- `public static const CanFindTarotCards`
- `public static const CanShowExecutionerRoom1`
- `public static const CanShowExecutionerRoom2`
- `public static const CanUnlockRelics`
- `public static const ChefShopDoublePrices`
- `public static const ChemachOnboardedSin`
- `public static const CompletedBlacksmithJobBoard`
- `public static const CompletedDecoJobBoard`
- `public static const CompletedFlockadeJobBoard`
- `public static const DepositFinalFollowerNPC`
- `public static const FirstFollowerRescue`
- `public static const FirstTimeSeedMarketplace`
- `public static const FollowerShopUses`
- `public static const GetFirstFollower`
- `public static const GivenFreeDungeonFollower`
- `public static const HaroConversationCompleted`
- `public static const OnboardedDepositFollowerNPC`
- `public static const OnboardedRotHelobFollowers`
- `public static const PlayerHasFollowers`
- `public static const PromoteFollowerExplained`
- `public static const RatauExplainsFollowers`
- `public static const SeedMarketPlacePostGame`
- `public static const ShowLoyaltyBars`

### `DeathCatController`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <DroppingFervour>k__BackingField`
- `private backgroundBreak1Animation`
- `private backgroundBreak2Animation`
- `private backgroundBreak3Animation`
- `private backgroundBreak4Animation`
- `public BChain1Spine`
- `public BChain2Spine`
- `public BChain3Spine`
- `public BChain4Spine`
- `private blackFade`
- `private breakAnimation`
- `private brokenAnimation`
- `private cagedFollowers`
- `private cages`
- `public Chain1Spine`
- `public Chain2Spine`
- `public Chain3Spine`
- `private chainedFollowers`
- `public conversation0`
- `public conversation0_B`
- `public conversation0_C`
- `public conversation1`
- `public conversation2`
- `public conversation3`
- `public conversation4`
- `public conversation5`
- `public conversation6_A`
- `public conversation6_B`
- `private static count`
- `private deathCatBig`
- `private deathCatClone`
- `private deathCatCloneCamera`
- `private deathCatLighting`
- `private distortionObject`
- `private eyeBones`
- `private eyes`
- `private eyesManager`
- `private fervourTimeDropInterval`
- `private followerChains`
- `private followerChainsParent`
- `private followerSpawn`
- `private followerToSpawn`
- `private static const MAX_FOLLOWERS`
- `private playerBehind`
- `private playerBehindTargetPosition`
- `private playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <DeathCatBigTransformIE>b__90_0(parâmetros: 0)`
- `private <DeathCatBigTransformIE>b__90_1(parâmetros: 0)`
- `private <DeathCatBigTransformIE>b__90_2(parâmetros: 0)`
- `private <DeathCatBigTransformIE>g__SpawnChainedFollower|90_3(parâmetros: 2)`
- `private <IKneelCallback>b__73_3(parâmetros: 0)`
- `private <OnSpineEvent>b__76_0(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `public DeathCatBigTransform(parâmetros: 0)`
- `private DeathCatBigTransformIE(parâmetros: 0)`
- `public DeathCatCloneTransform(parâmetros: 0)`
- `private DeathCatCloneTransformIE(parâmetros: 0)`
- `public DeathCatKilled(parâmetros: 0)`
- `private DeathCatKilledIE(parâmetros: 0)`
- `private DelayCallback(parâmetros: 2)`
- `private DoSlowMo(parâmetros: 0)`
- `private DropFollower(parâmetros: 2)`
- `private GetFollowerPosition(parâmetros: 1)`
- `public special-name get_DroppingFervour(parâmetros: 0)`
- `private Guardian1_OnDie(parâmetros: 5)`
- `private IKneelCallback(parâmetros: 0)`
- `private InitializeFollowers(parâmetros: 0)`
- `public InitPlayerWalking(parâmetros: 0)`
- `private IntroIE(parâmetros: 0)`
- `public KneelCallback(parâmetros: 0)`
- `private LateUpdate(parâmetros: 0)`
- `private MurderDeathCat(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnLanguageChanged(parâmetros: 0)`
- `private OnSpineEvent(parâmetros: 1)`
- `public Play(parâmetros: 0)`
- `public RefuseToKneel(parâmetros: 0)`
- `private RefuseToKneelRoutine(parâmetros: 0)`
- `private ResetPlayerWalking(parâmetros: 0)`
- `private Save(parâmetros: 0)`
- `public special-name set_DroppingFervour(parâmetros: 1)`
- `private SkipIntro(parâmetros: 0)`
- `public SoundTrigger1(parâmetros: 0)`
- `private SpawnFollowersInCage(parâmetros: 0)`
- `private SpawnFollowersInCageIE(parâmetros: 0)`

### `DeathCatController+<DeathCatKilledIE>d__93`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`
- `private <>8__2`
- `private <choice>5__4`
- `private <Follower>5__2`
- `private <g>5__3`
- `private <i>5__5`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DeathCatRoomManager`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private AnimationList`
- `private Animations`
- `private animator`
- `private biomeGenerator`
- `private cameraStylizer`
- `public CharacterName`
- `public ConversationEntries`
- `public ConversationObject`
- `public static ConversationType`
- `public DeathCatObject`
- `private generateRoom`
- `private goop`
- `public static Instance`
- `private Player`
- `public PlayerPosition`
- `public PlayerPrefab`
- `public SimpleSetCamera`
- `private skeletonAnimation`
- `private Sounds`
- `public Spine`
- `private static Testing`
- `private static TestingResult`
- `private Translate`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <PlayRoutine>b__61_0(parâmetros: 0)`
- `private AddFinalConversation(parâmetros: 0)`
- `public ConversationCompleted(parâmetros: 0)`
- `public GetConversation(parâmetros: 0)`
- `private static GetConversationCount(parâmetros: 1)`
- `private GetConversationEntry(parâmetros: 1)`
- `public static GetConversationType(parâmetros: 0)`
- `private GetQuoteType(parâmetros: 0)`
- `public static special-name get_Boss1(parâmetros: 0)`
- `public static special-name get_Boss2(parâmetros: 0)`
- `public static special-name get_Boss3(parâmetros: 0)`
- `public static special-name get_Boss4(parâmetros: 0)`
- `public static special-name get_Dead(parâmetros: 0)`
- `public static special-name get_RatauKilled(parâmetros: 0)`
- `public static special-name get_Story(parâmetros: 0)`
- `public static special-name get_Won(parâmetros: 0)`
- `private GiveDoctrine(parâmetros: 1)`
- `private GoViaQuote(parâmetros: 0)`
- `private HandleAnimationStateEvent(parâmetros: 2)`
- `public Init(parâmetros: 1)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public static Play(parâmetros: 0)`
- `private PlayRoutine(parâmetros: 0)`
- `public static special-name set_Boss1(parâmetros: 1)`
- `public static special-name set_Boss2(parâmetros: 1)`
- `public static special-name set_Boss3(parâmetros: 1)`
- `public static special-name set_Boss4(parâmetros: 1)`
- `public static special-name set_Dead(parâmetros: 1)`
- `public static special-name set_RatauKilled(parâmetros: 1)`
- `public static special-name set_Story(parâmetros: 1)`
- `public static special-name set_Won(parâmetros: 1)`
- `private Test(parâmetros: 1)`

### `DeathCatRoomManager+<>c`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__24_0`
- `public static <>9__54_0`
- `public static <>9__54_1`
- `public static <>9__54_2`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <ConversationCompleted>b__54_0(parâmetros: 0)`
- `internal <ConversationCompleted>b__54_1(parâmetros: 0)`
- `internal <ConversationCompleted>b__54_2(parâmetros: 0)`
- `internal <Play>b__24_0(parâmetros: 0)`

### `DeathCatRoomManager+<ConversationCompleted>d__54`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <Delay>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DeathCatRoomManager+<GiveDoctrine>d__55`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <doctrineChoicesInstance>5__2`
- `private <TutorialOverlay>5__3`
- `public Level`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DeathCatRoomManager+ConversationTypes`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const BeatBoss1`
- `public static const BeatBoss2`
- `public static const BeatBoss3`
- `public static const BeatBoss4`
- `public static const GenericDied`
- `public static const GenericWon`
- `public static const None`
- `public static const RatauKilled`
- `public static const Story`
- `public value__`

### `DecorationCustomTarget`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Activating`
- `private c`
- `private Callback`
- `public DecorationType`
- `private static const Path`
- `private pFarming`
- `public SpriteRenderer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Play>b__10_0(parâmetros: 0)`
- `private BackToIdle(parâmetros: 0)`
- `private BackToIdleRoutine(parâmetros: 0)`
- `public static Create(parâmetros: 5)`
- `public static Create(parâmetros: 6)`
- `private DelayEffectsRoutine(parâmetros: 0)`
- `private special-name get_state(parâmetros: 0)`
- `private OpenMenu(parâmetros: 0)`
- `public Play(parâmetros: 4)`

### `DecorationPercentageSelector`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private targetObjects`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private EnableDecorations(parâmetros: 0)`
- `public GetChildren(parâmetros: 0)`
- `private Start(parâmetros: 0)`

### `DeleteIfBossCompleted`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public CameraPosition`
- `public Location`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Start(parâmetros: 0)`

### `DLCFurnanceSequences+<>c__DisplayClass3_1`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public buildMenuController`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <PlayUpgradeSequenceIE>b__1(parâmetros: 0)`

### `DLCFurnanceSequences+<PlayUpgradeSequenceIE>d__3`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <>8__1`
- `private <>8__2`
- `private <fromPos>5__2`
- `private <tempCameraTarget>5__3`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DLCMapParallax`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public clampedPos`
- `public movePos`
- `public rawPos`
- `private _bottom`
- `private _debugMode`
- `private _editorTestPosition`
- `private _editorTestTargetRect`
- `private _forcePivot`
- `public _globalIntensity`
- `private _horizon`
- `public _horizontalIntensity`
- `private _isTweening`
- `private _layers`
- `private _left`
- `private _mapContainer`
- `private _pivotOverride`
- `private _rectTransform`
- `private _right`
- `public _scaleStrength`
- `private _specialLayer`
- `private _specialLayerOffset`
- `private _specialParallaxStrength`
- `private _specialXRange`
- `private _targetMapPosition`
- `private _top`
- `public _verticalIntensity`
- `private _xOffset`
- `public _yOffset`
- `private _zoom`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <SetParallaxTween>b__43_0(parâmetros: 1)`
- `private <TweenParallaxToNode>b__44_0(parâmetros: 1)`
- `private <TweenParallaxToNode>b__44_1(parâmetros: 1)`
- `private <TweenZoom>b__33_0(parâmetros: 1)`
- `private ApplyEditorTest(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `public ClampPosition(parâmetros: 1)`
- `public GetDepthNormalized(parâmetros: 1)`
- `public special-name get_TargetMapPosition(parâmetros: 0)`
- `public special-name get_Zoom(parâmetros: 0)`
- `public RefreshLayers(parâmetros: 0)`
- `public SetParallax(parâmetros: 1)`
- `public SetParallaxTween(parâmetros: 3)`
- `public SetZoom(parâmetros: 1)`
- `public TweenParallaxToNode(parâmetros: 4)`
- `public TweenZoom(parâmetros: 3)`
- `private Update(parâmetros: 0)`
- `private UpdateParallaxLayers(parâmetros: 1)`

### `DLCMapParallax+<TweenZoom>d__33`

Assembly: `Assembly-CSharp.dll`  
Base: `System.ValueType`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>1__state`
- `public <>4__this`
- `public <>t__builder`
- `private <>u__1`
- `public duration`
- `public ease`
- `public targetZoom`

Métodos relevantes:
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual SetStateMachine(parâmetros: 1)`

### `DoctrineChoice`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private static const kLockedLayer`
- `private static const kUnchosenLayer`
- `private static const kUnlockedLayer`
- `private _animator`
- `private _button`
- `private _icon`
- `private _notification`
- `private _outline`
- `private _state`
- `private _type`
- `private _unlockedWithCrystal`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public Configure(parâmetros: 2)`
- `public special-name get_CurrentState(parâmetros: 0)`
- `public special-name get_Type(parâmetros: 0)`
- `public special-name get_UnlockedWithCrystal(parâmetros: 0)`
- `public OnDisable(parâmetros: 0)`
- `public OnEnable(parâmetros: 0)`
- `private TryRemoveAlert(parâmetros: 0)`

### `DoctrineChoice+State`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Locked`
- `public static const Unchosen`
- `public static const Unlocked`
- `public value__`

### `DoctrineChoiceInfoBox`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public containerRectTransform`
- `public DoctrineUnlocked`
- `public HoldToUnlock`
- `public Icon`
- `public RadialProgress`
- `public rectTransform`
- `public RedOutline`
- `public ResponseText`
- `public Selectable`
- `public SelectedSymbol`
- `public SelectedSymbolSprite`
- `public UnlockDescription`
- `public UnlockName`
- `public UnlockType`
- `public UnlockTypeDescription`
- `public UnlockTypeIcon`
- `public UnselectedOverlay`
- `public UnSelectedSymbolSprite`
- `public WhiteFlash`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public Init(parâmetros: 1)`
- `public virtual OnDeselect(parâmetros: 1)`
- `private OnEnable(parâmetros: 0)`
- `public virtual OnSelect(parâmetros: 1)`
- `public ResetTweens(parâmetros: 0)`

### `DoctrineController+<>c__DisplayClass9_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public ritualsMenu`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <DeclareDoctrine>b__0(parâmetros: 0)`

### `DoubleMinibossController`

Assembly: `Assembly-CSharp.dll`  
Base: `MiniBossController`  
Modificadores: `public`

Campos relevantes:
- `private bossDead`
- `public bossName1`
- `public bossName2`
- `public lastMinibossName`
- `private minibossDeathCount`
- `private modifier`
- `private PlayerHit`
- `private shown`
- `private WaitingForAnimationToComplete`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `protected virtual Awake(parâmetros: 0)`
- `private BeatenPostGameLeader(parâmetros: 0)`
- `private special-name get_BossName1(parâmetros: 0)`
- `private special-name get_BossName2(parâmetros: 0)`
- `public special-name get_cameraTarget(parâmetros: 0)`
- `private special-name get_Name(parâmetros: 0)`
- `public virtual IntroRoutine(parâmetros: 1)`
- `private KillEnemiesDelay(parâmetros: 0)`
- `private MiniBossController_OnDie(parâmetros: 5)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `protected virtual OnEnable(parâmetros: 0)`
- `private OnLanguageChanged(parâmetros: 0)`
- `private OnPlayerHit(parâmetros: 0)`
- `public OutroRoutine(parâmetros: 0)`
- `public Play(parâmetros: 1)`
- `private SetMusic(parâmetros: 0)`
- `private TrackPlayerHealth(parâmetros: 0)`

### `DropLootOnDeath`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <GiveXP>k__BackingField`
- `public AllowTarotExtraItems`
- `public AllowTwitchExtraItems`
- `public DropLootDataSource`
- `private health`
- `private hp`
- `public IsNaturalResource`
- `public LootToDrop`
- `public MaxLoot`
- `public NumToDrop`
- `public OnlyPlayer`
- `public OverrideBlackSoulsNumToDrop`
- `private rotateSpeedY`
- `private rotateY`
- `public RotationToCamera`
- `public ShakeOnHit`
- `public Structure`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public special-name get_GiveXP(parâmetros: 0)`
- `private OnDie(parâmetros: 5)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public Play(parâmetros: 1)`
- `public SetAllowExtraItems(parâmetros: 1)`
- `public SetHealth(parâmetros: 0)`
- `public special-name set_GiveXP(parâmetros: 1)`
- `private TryApplyTwitchManipulation(parâmetros: 0)`
- `private TrySpawnTarotDrops(parâmetros: 0)`

### `DungeonLeaderMechanics`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private addedFakeHealth`
- `private alternateConversation`
- `private awakeCallback`
- `private callback`
- `private cameraTarget`
- `private completed`
- `private conditionalVariables`
- `private controllerRumbleCurve`
- `private conversation`
- `private distortionObject`
- `private dungeonNumber`
- `private enemyRounds`
- `private enter`
- `private fadedRed`
- `private followerMaterial`
- `private followersDead`
- `private followerSpawnOffset`
- `private goopFloorParticle`
- `private hasEnemyRounds`
- `private hasQuestion`
- `private hasTraps`
- `private idle`
- `private insideAtmosParam`
- `public static Instance`
- `private introStarted`
- `private introType`
- `private isCombatFollower`
- `private isExecutioner`
- `private isInside`
- `private isRottingFollower`
- `private static readonly LeaderEncounterColorBoost`
- `private leaderNewMaterial`
- `private leaderOldMaterial`
- `private leaderSpine`
- `private lightOverride`
- `private maxScreenShake`
- `private midCombatTimestamp`
- `private middleCollider`
- `private modifiedMaterials`
- `private music`
- `private playerAnimsPlayed`
- `private spawnedFollowers`
- `private spawnsFollower`
- `private startedInteraction`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <AskQuestionIE>b__109_0(parâmetros: 0)`
- `private <AskQuestionIE>b__109_1(parâmetros: 0)`
- `private <BeginEnemyRoundsIE>b__92_0(parâmetros: 0)`
- `private <BeginEnemyRoundsIE>b__92_1(parâmetros: 1)`
- `private <DrawnOutIntroIE>b__79_0(parâmetros: 0)`
- `private <GiveHealthIE>b__106_0(parâmetros: 0)`
- `private <InstantSpawnIntroIE>b__80_0(parâmetros: 0)`
- `private <PodiumIntroIE>b__82_0(parâmetros: 0)`
- `private <SpawnDistortionObject>b__89_0(parâmetros: 0)`
- `private ACallbackIE(parâmetros: 0)`
- `public AlternateDungeon1Leader3(parâmetros: 0)`
- `public AlternateDungeon2Leader1(parâmetros: 0)`
- `public AlternateDungeon2Leader2(parâmetros: 0)`
- `public AlternateDungeon2Leader4(parâmetros: 0)`
- `public AlternateDungeon2Leader5(parâmetros: 0)`
- `public AlternateDungeon3Leader3(parâmetros: 0)`
- `public AlternateDungeon3Leader4(parâmetros: 0)`
- `public AskQuestion(parâmetros: 0)`
- `private AskQuestionIE(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private BCallbackIE(parâmetros: 0)`
- `public BeginEnemyRounds(parâmetros: 0)`
- `private BeginEnemyRoundsIE(parâmetros: 0)`
- `public Bow(parâmetros: 0)`
- `private BowIE(parâmetros: 0)`
- `private CanMutateFollower(parâmetros: 1)`
- `public CompleteRoom(parâmetros: 0)`
- `public ConvertAllMapNodes(parâmetros: 0)`
- `private ConvertAllMapNodesIE(parâmetros: 0)`
- `public ConvertMiniBossNodeToBossNode(parâmetros: 0)`
- `private ConvertMiniBossNodeToBossNodeIE(parâmetros: 0)`
- `private DamageEnemies(parâmetros: 1)`
- `private DrawnOutIntroIE(parâmetros: 0)`
- `public Dungeon2Encounter1(parâmetros: 0)`
- `public Dungeon2Encounter3(parâmetros: 0)`
- `public Dungeon3Encounter1(parâmetros: 0)`
- `public Dungeon3Encounter2(parâmetros: 0)`
- `public Dungeon4Encounter1(parâmetros: 0)`
- `public EndConversation(parâmetros: 0)`
- `private FollowerDied(parâmetros: 5)`
- `public LightningStrikePlayer(parâmetros: 0)`
- `private Make3FollowersMutatedIE(parâmetros: 1)`
- `public MakeAllFollowersIll(parâmetros: 0)`
- `private MakeAllFollowersIllIE(parâmetros: 0)`
- `public MakeAllFollowersStarving(parâmetros: 0)`
- `private MakeAllFollowersStarvingIE(parâmetros: 0)`
- `private MakeFollowerIll(parâmetros: 2)`
- `private MakeFollowerMutated(parâmetros: 2)`
- `public MakeFollowerMutatedAndBeginCombat(parâmetros: 0)`
- `private MakeFollowerStarving(parâmetros: 2)`
- `public MakeRandomFollowerIll(parâmetros: 0)`
- `private MakeRandomFollowerIllIE(parâmetros: 0)`
- `public MakeRandomFollowerMutated(parâmetros: 0)`
- `private MakeRandomFollowerMutatedIE(parâmetros: 0)`
- `public MakeRandomFollowerStarving(parâmetros: 0)`
- `private MakeRandomFollowerStarvingIE(parâmetros: 0)`
- `private OnInteraction(parâmetros: 1)`
- `private SetFollowerOutfit(parâmetros: 2)`
- `private SetPlayerAnimations(parâmetros: 1)`
- `public SetRottingCombatFollower(parâmetros: 1)`
- `private SpawnFollower(parâmetros: 2)`
- `public SpawnInCombatFollower(parâmetros: 0)`
- `private SpawnInCombatFollowerIE(parâmetros: 0)`

### `DungeonLeaderMechanics+<DrawnOutIntroIE>d__79`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <breakables>5__2`
- `private <conversationActive>5__3`
- `private <lastBreakTime>5__4`
- `private <t>5__5`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonLeaderMechanics+Conversation`

Assembly: `Assembly-CSharp.dll`  
Base: `System.ValueType`  
Modificadores: `private sealed`

Campos relevantes:
- `public Line`
- `public SpawnedCharacterIndex`

### `DungeonObjectSelector`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public DecorationsAndLocations`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnLoaded(parâmetros: 0)`
- `private Start(parâmetros: 0)`

### `DungeonObjectSelector+DecorationAndLocation`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public Decoration`
- `public Location`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`

### `DungeonWorldMapIcon`

Assembly: `Assembly-CSharp.dll`  
Base: `Lamb.UI.WorldMapIcon`  
Modificadores: `public`

Campos relevantes:
- `private <CurrentState>k__BackingField`
- `private <IsTemporary>k__BackingField`
- `private completeInstantly`
- `public DungeonSide`
- `public ForceState`
- `public ForceStateValue`
- `private isEndGameNode`
- `public IsHidden`
- `private isWolfNode`
- `private miniBossNodes`
- `private miniBossNodesCompletedText`
- `private m_GoopRadiusScale`
- `private nodeType`
- `public OnDungeonLocationSelected`
- `public OnNodeChosen`
- `public OnNodeDeselected`
- `public OnNodeSelected`
- `private rewards`
- `public startingScale`
- `private static const StateBasedGameplayScaleModifier`
- `public UnlocksLockCount`
- `private variant`
- `private _arcSize`
- `public _canvasGroup`
- `private readonly _childConnections`
- `public _childNodes`
- `private _content`
- `private _dlcMapMenu`
- `private _doorwayDestination`
- `private _dungeonLayer`
- `private _enableIfVariable`
- `private readonly _eventListeners`
- `private _generationDirection`
- `private _generationDistance`
- `private _initialState`
- `private _isHighlighted`
- `private _isLocked`
- `private _lockName`
- `private _maxNodesGenerated`
- `private _minNodesGenerated`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <RevealPath>b__191_0(parâmetros: 0)`
- `private <RevealPath>b__191_1(parâmetros: 0)`
- `public AddChildConnection(parâmetros: 1)`
- `public AddParentConnection(parâmetros: 1)`
- `protected virtual Awake(parâmetros: 0)`
- `private BroadcastStateInitialise(parâmetros: 0)`
- `public ClearChildConnections(parâmetros: 1)`
- `public CompleteNode(parâmetros: 0)`
- `private CompleteRecursively(parâmetros: 2)`
- `public Configure(parâmetros: 2)`
- `public Configure(parâmetros: 4)`
- `private CopySerializedFields(parâmetros: 2)`
- `public FixDuplicateComponents(parâmetros: 0)`
- `public GatherActiveNeighbours(parâmetros: 1)`
- `public GetParentConnection(parâmetros: 0)`
- `private GetPriority(parâmetros: 1)`
- `private special-name get_AnyParentsCompleted(parâmetros: 0)`
- `public special-name get_ArcSize(parâmetros: 0)`
- `public special-name get_ChildConnections(parâmetros: 0)`
- `public special-name get_ChildNodes(parâmetros: 0)`
- `public special-name get_CompleteInstantly(parâmetros: 0)`
- `public special-name get_Content(parâmetros: 0)`
- `public special-name get_CurrentState(parâmetros: 0)`
- `public special-name get_DesiredIconScale(parâmetros: 0)`
- `private special-name get_dlcMapMenu(parâmetros: 0)`
- `public special-name get_DoorwayDestination(parâmetros: 0)`
- `public special-name get_DungeonLayer(parâmetros: 0)`
- `public special-name get_GenerationDirection(parâmetros: 0)`
- `public special-name get_GenerationDistance(parâmetros: 0)`
- `public special-name get_GoopRadiusScale(parâmetros: 0)`
- `public special-name get_HasChildConnections(parâmetros: 0)`
- `public special-name get_HasParentConnections(parâmetros: 0)`
- `private special-name get_HasParentNodes(parâmetros: 0)`
- `public special-name get_HiddenWeight(parâmetros: 0)`
- `public special-name get_ID(parâmetros: 0)`
- `public special-name get_IsBeaten(parâmetros: 0)`
- `public special-name get_IsBigBoss(parâmetros: 0)`
- `public special-name get_IsBoss(parâmetros: 0)`
- `public special-name get_IsComplete(parâmetros: 0)`

### `DwellingAssignMenu`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private CurrentWorkerIcon`
- `private current_selection`
- `public Description`
- `private dwelling`
- `private icons`
- `public ImagePrefab`
- `public LeftArrow`
- `public Name`
- `private PlayerState`
- `public RightArrow`
- `private selectionDelay`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private AddCurrentWorshipperIcon(parâmetros: 0)`
- `public AssignWorshipper(parâmetros: 0)`
- `private special-name get_CURRENT_SELECTION(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private special-name set_CURRENT_SELECTION(parâmetros: 1)`
- `public Show(parâmetros: 3)`
- `private Update(parâmetros: 0)`

### `DynamicResolutionManager`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private frameTimings`
- `private static const kNumFrameTimings`
- `private m_cpuFrameTime`
- `private m_frameCount`
- `public static m_gpuFrameTime`
- `private timerBetweenChecks`
- `private static const TIME_BETWEEN_CHECKS`
- `private static _active`
- `private static _aggressiveness`
- `private _attenuation`
- `public static _fps`
- `private _intensity`
- `private _maxResScale`
- `private static _minResScale`
- `public static _previousInterp`
- `private _previousTime`
- `private static _targetFPS`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private DetermineFPS(parâmetros: 0)`
- `private DetermineTimings(parâmetros: 0)`
- `private IsCameraMoving(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private static OnPerformanceModeChange(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `public static Toggle(parâmetros: 1)`
- `private Update(parâmetros: 0)`
- `private UpdateMaxScale(parâmetros: 0)`
- `public static UpdateTargetFPS(parâmetros: 1)`

### `EnemyBruteBoss`

Assembly: `Assembly-CSharp.dll`  
Base: `EnemyBrute`  
Modificadores: `public`

Campos relevantes:
- `private angularVelocity`
- `public AttackAxeThrowCatchSFX`
- `public AttackAxeThrowCatchVO`
- `public AttackAxeThrowStartSFX`
- `public AttackAxeThrowStartVO`
- `public AttackBoneWallChasingSFX`
- `public AttackBoneWallChasingVO`
- `public AttackBoneWallMultiBurstSFX`
- `public AttackBoneWallMultiBurstVO`
- `public AttackBoneWallMultiStartSFX`
- `public AttackBoneWallMultiStartVO`
- `public AttackBoneWallSingleSFX`
- `public AttackBoneWallSingleVO`
- `private attackDictionary`
- `public AttackHammerSlamDoubleReturnSFX`
- `public AttackHammerSlamDoubleStartSFX`
- `public AttackHammerSlamDoubleStartVO`
- `public AttackHammerSlamDoubleSwingSFX`
- `public AttackHammerSlamDoubleSwingVO`
- `public AttackHammerSlamSingleReturnSFX`
- `public AttackHammerSlamSingleStartSFX`
- `public AttackHammerSlamSingleStartVO`
- `public AttackHammerSlamSingleSwingSFX`
- `public AttackHammerSlamSingleSwingVO`
- `public AttackHammerSlamTripleReturnSFX`
- `public AttackHammerSlamTripleStartSFX`
- `public AttackHammerSlamTripleStartVO`
- `public AttackHammerSlamTripleSwingSFX`
- `public AttackHammerSlamTripleSwingVO`
- `private attacking`
- `public AttackJumpLandSFX`
- `public AttackJumpStartSFX`
- `public AttackJumpStartVO`
- `public AttackSkeletonThrowExplodeSFX`
- `public AttackSkeletonThrowLiftSFX`
- `public AttackSkeletonThrowLiftVO`
- `public AttackSkeletonThrowTossSFX`
- `public AttackSkeletonThrowTossVO`
- `public AttackSkeltonSummonBasicSFX`
- `public AttackSkeltonSummonBasicVO`
- `private checkPlayerInterval`
- `private checkPlayerTimer`
- `public OutroCameraWhooshSFX`
- `private weaponSlot`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <LoadAssets>b__207_0(parâmetros: 1)`
- `private <LoadAssets>b__207_1(parâmetros: 1)`
- `private <LoadAssets>b__207_2(parâmetros: 1)`
- `private <LoadAssets>b__207_3(parâmetros: 1)`
- `private <OnDie>b__226_0(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `private BeginPhase(parâmetros: 1)`
- `private BeginPhase2IE(parâmetros: 0)`
- `private BeginPhase3IE(parâmetros: 0)`
- `public ChangeConvoTitle(parâmetros: 0)`
- `private ChangeConvoTitleIE(parâmetros: 0)`
- `public virtual ChasePlayer(parâmetros: 0)`
- `private CleanupEventInstances(parâmetros: 0)`
- `private CleanupLava(parâmetros: 0)`
- `private CleanupSkeleThrowIndicators(parâmetros: 0)`
- `private ClearStatusOnDeath(parâmetros: 0)`
- `private DieIE(parâmetros: 0)`
- `private DisableMinionForThrowing(parâmetros: 2)`
- `private DoBoneWalls(parâmetros: 1)`
- `private DoDefensiveBoneWall(parâmetros: 1)`
- `private DoEndOfPathAction(parâmetros: 0)`
- `private DoMultiHammerAttack(parâmetros: 0)`
- `private DoMultipleTargetedBoneCircle(parâmetros: 0)`
- `private DoNextAttack(parâmetros: 0)`
- `private DoNextAttack(parâmetros: 2)`
- `private DoSingleTargetedBoneCircle(parâmetros: 0)`
- `private DoSlashAttack(parâmetros: 0)`
- `private DoSpawnEnemyRoutine(parâmetros: 0)`
- `private DoThrowMinionsAttack(parâmetros: 0)`
- `private GetAliveMinions(parâmetros: 0)`
- `private GetHeavyUnitSpawnCount(parâmetros: 0)`
- `private GetPositionAwayFromPlayer(parâmetros: 0)`
- `private GetThrowableMinions(parâmetros: 0)`
- `private GetThrowableSpawnCount(parâmetros: 0)`
- `private HammerAttack(parâmetros: 0)`
- `private HammerAttackIE(parâmetros: 1)`
- `private HammerJumpAttack(parâmetros: 0)`
- `private InitializeTraps(parâmetros: 0)`
- `public PardonExecuteChoice(parâmetros: 0)`
- `private PardonExecuteChoiceIE(parâmetros: 0)`
- `private PlayerPickUpLegendaryAxe(parâmetros: 0)`
- `private PlayerPickUpTrophyDeco(parâmetros: 0)`
- `private RemoveBurningFromPlayer(parâmetros: 0)`

### `EnemyBruteBoss+<>c__DisplayClass269_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public pardoned`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <PardonExecuteChoiceIE>b__0(parâmetros: 0)`
- `internal <PardonExecuteChoiceIE>b__1(parâmetros: 0)`

### `EnemyBruteBoss+<>c__DisplayClass289_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public buildMenuController`
- `public wait`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <PlayerPickUpTrophyDeco>b__0(parâmetros: 0)`
- `internal <PlayerPickUpTrophyDeco>b__1(parâmetros: 0)`

### `EnemyBruteBoss+<PardonExecuteChoiceIE>d__269`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`
- `private <choice>5__3`
- `private <g>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyConversation`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private currentSpeech`
- `private gm`
- `private lastSpeech`
- `private static minDelayBetweenSpeechesCalm`
- `private static minDelayBetweenSpeechesStressed`
- `private nextSpeechTimestamp`
- `private static speechDurationCalm`
- `private static speechDurationStressed`
- `private speechEffectCalm`
- `private speechEffectStressed`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private OnBiomeChangeRoom(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private Speak(parâmetros: 2)`
- `private StopSpeech(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `EnemyConversation+EnemySpeech`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private`

Campos relevantes:
- `public Speaker`
- `public SpeechType`
- `public Timestamp`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 3)`

### `EnemyConversation+SpeechType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `private sealed`

Campos relevantes:
- `public static const Calm`
- `public static const Stressed`
- `public value__`

### `EnemyDeathCatBoss`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private <CanAttack>k__BackingField`
- `private <CurrentActiveClones>k__BackingField`
- `private appearAnimation`
- `private attackTimestamp`
- `public BaseFormSpine`
- `private blockingCollider`
- `private bombAmount`
- `private bombDelayBetween`
- `private bombMoveDuration`
- `private bombPrefab`
- `private cameraBone`
- `private cinematicBone`
- `private cloneAttack1`
- `private cloneAttack2`
- `private cloneAttack3`
- `private cloneAttack4`
- `private cloneAttack5`
- `private clonePrefab`
- `private currentDeadClones`
- `private currentMainAttackRoutine`
- `private deadHeartAnimation`
- `private deadNoHeartAnimation`
- `private dieHeartAnimation`
- `private dieNoHeartAnimation`
- `private disappearAnimation`
- `private downAttackAnimation`
- `private downAttackAnticipateAnimation`
- `private downEndAnimation`
- `private downIdleAnimation`
- `private downStartAnimation`
- `private enemyDeathCatEyesManager`
- `private enemyRounds1`
- `private enemyRounds2`
- `private enemyRounds3`
- `private enemyRounds4`
- `private handEndAnimation`
- `private handLoopAnimation`
- `private handSlamAnimation`
- `private handStartAnimation`
- `private hurtAnimation`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <AnimationState_Event>b__100_0(parâmetros: 0)`
- `private <HurtIE>b__151_0(parâmetros: 0)`
- `private <HurtIE>b__151_1(parâmetros: 0)`
- `private <HurtIE>b__151_2(parâmetros: 0)`
- `private <ShootProjectileRingsMultiIE>b__149_0(parâmetros: 0)`
- `private AddToCamera(parâmetros: 0)`
- `private AnimationState_Event(parâmetros: 2)`
- `private Attack(parâmetros: 1)`
- `public virtual Awake(parâmetros: 0)`
- `public BeginPhase1(parâmetros: 0)`
- `private DelayCallback(parâmetros: 2)`
- `private Die(parâmetros: 0)`
- `public EnemyRounds1(parâmetros: 0)`
- `private EnemyRounds1IE(parâmetros: 0)`
- `public EnemyRounds2(parâmetros: 0)`
- `private EnemyRounds2IE(parâmetros: 0)`
- `public EnemyRounds3(parâmetros: 0)`
- `private EnemyRounds3IE(parâmetros: 0)`
- `public EnemyRounds4(parâmetros: 0)`
- `private EnemyRounds4IE(parâmetros: 0)`
- `public EyeDestroyed(parâmetros: 0)`
- `private GetAngleToPlayer(parâmetros: 0)`
- `private GetRandomPosition(parâmetros: 2)`
- `public special-name get_CameraBone(parâmetros: 0)`
- `public special-name get_CanAttack(parâmetros: 0)`
- `public special-name get_CinematicBone(parâmetros: 0)`
- `public special-name get_CurrentActiveClones(parâmetros: 0)`
- `private HurtIE(parâmetros: 0)`
- `private InitializeMortarStrikes(parâmetros: 0)`
- `private InitializeProjectileLines(parâmetros: 0)`
- `private InitializeProjectilePatternRings(parâmetros: 0)`
- `private InitializeTraps(parâmetros: 0)`
- `public MainAttack(parâmetros: 1)`
- `public MeleeAttack(parâmetros: 0)`
- `private MeleeAttackIE(parâmetros: 0)`
- `private MeleeColliderHit(parâmetros: 1)`
- `private MonsterHeart_OnHeartTaken(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`

### `EnemyDeathCatBoss+<AddToCamera>d__163`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFrogBoss`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private active`
- `private anticipating`
- `private anticipationDuration`
- `private anticipationTimer`
- `private aoeDuration`
- `private aoeParticles`
- `private attacking`
- `private baseProjectile`
- `private bounceAnimation`
- `private bounceAnticipation`
- `private bounces`
- `private burpAnimation`
- `private burpAnticipation`
- `private burpPosition`
- `private cameraTarget`
- `private collider`
- `private currentAttackRoutine`
- `private currentPhaseNumber`
- `private currentPhaseRoutine`
- `private currentTarget`
- `private damageColliderEvents`
- `private damageColliderRoutine`
- `private distortionObject`
- `private eggPrefab`
- `private eggsKnockback`
- `private eggsMultipleAnticipation`
- `private eggsMultipleSpawnDelay`
- `private eggsMultipleToSpawn`
- `private eggSpawnAnimation`
- `private eggSpawnDelay`
- `private eggsToSpawn`
- `private enemiesAlive`
- `private enemyHopperTarget`
- `private enemyHopperTargetHandle`
- `private enemyRare`
- `private enragedAnimation`
- `private enragedDuration`
- `private facePlayer`
- `private followerToSpawn`
- `private hasCollidedWithObstacle`
- `private interaction_MonsterHeart`
- `private static const PHASE3_SPAWN_MULTIPLAYER`
- `private playerBlocker`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Preload>b__123_0(parâmetros: 1)`
- `private <Preload>b__123_1(parâmetros: 1)`
- `private <Preload>b__123_2(parâmetros: 1)`
- `private <Preload>b__123_3(parâmetros: 1)`
- `private AllMiniBossesKilled(parâmetros: 0)`
- `private AnimationEvent(parâmetros: 2)`
- `public virtual Awake(parâmetros: 0)`
- `public BeginPhase1(parâmetros: 0)`
- `private BeginPhase2(parâmetros: 0)`
- `private BeginPhase3(parâmetros: 0)`
- `private BounceAOE(parâmetros: 0)`
- `private BounceAOEIE(parâmetros: 0)`
- `private BurpProjectiles(parâmetros: 0)`
- `private BurpProjectilesIE(parâmetros: 1)`
- `private DelayAddCamera(parâmetros: 0)`
- `private Die(parâmetros: 0)`
- `private DoAOE(parâmetros: 0)`
- `private Enemy_OnDie(parâmetros: 5)`
- `public EnragedIE(parâmetros: 0)`
- `private GetAngleToTarget(parâmetros: 0)`
- `private GetRandomAngle(parâmetros: 0)`
- `private GetTongue(parâmetros: 0)`
- `public special-name get_TonguePosition(parâmetros: 0)`
- `private Hop(parâmetros: 0)`
- `private HopAOE(parâmetros: 0)`
- `private HopDown(parâmetros: 0)`
- `private HopDownIE(parâmetros: 0)`
- `private HopIE(parâmetros: 2)`
- `private HopToBack(parâmetros: 0)`
- `private HopToPositionIE(parâmetros: 1)`
- `private HopUp(parâmetros: 0)`
- `private HopUpIE(parâmetros: 1)`
- `private IgnoreCollision(parâmetros: 1)`
- `private IncrementPhase(parâmetros: 0)`
- `private InitializeBurpingProjectiles(parâmetros: 0)`
- `private InitializeMortarStrikes(parâmetros: 0)`
- `private KillAllSpawnedEnemies(parâmetros: 0)`
- `private LookAt(parâmetros: 1)`
- `private MiniBossKilled(parâmetros: 5)`

### `EnemyFrogBoss+<DelayAddCamera>d__129`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyGuardian1`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private Active`
- `private active`
- `public attackSoundPath`
- `public CameraBone`
- `public CenterOfLevelObject`
- `private CentreOfLevel`
- `private collider2DList`
- `public damageColliderEvents`
- `public DashParticles`
- `public deadBodySliding`
- `public DisplayName`
- `public Enemies`
- `private EnemyHealth`
- `public Guardian2`
- `private HealthCollider`
- `public lineRenderer`
- `public onHitSoundPath`
- `public Particles`
- `private PlayCoughing`
- `private simpleSpineAnimator`
- `private simpleSpineEventListener`
- `private spawnedEnemies`
- `private TargetBats`
- `private TargetObject`
- `public Trap`
- `private TrapPattern`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Activate(parâmetros: 0)`
- `private ActivateTheNextPhase(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `private Coughing(parâmetros: 0)`
- `private Die(parâmetros: 0)`
- `private EnableCollider(parâmetros: 0)`
- `private FightPlayer(parâmetros: 0)`
- `private special-name get_TargetPosition(parâmetros: 0)`
- `private InitializeTraps(parâmetros: 0)`
- `private OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private OnLanguageChanged(parâmetros: 0)`
- `private OnSpineEvent(parâmetros: 1)`
- `public Play(parâmetros: 0)`
- `private ShowLineRenderer(parâmetros: 0)`
- `private SpawnEnemies(parâmetros: 0)`
- `private SpawnTraps(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private TrapPattern0(parâmetros: 0)`
- `private TrapPattern1(parâmetros: 0)`
- `private TrapPattern2(parâmetros: 0)`
- `private TrapPatternChasePlayer(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`

### `EnemyGuardian2`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private active`
- `public attackSoundPath`
- `public BreakTempleChain`
- `public CameraBone`
- `public CenterOfLevelObject`
- `private CentreOfLevel`
- `public CombatMusic`
- `public damageColliderEvents`
- `public deadBodySliding`
- `public DisplayName`
- `private enemies`
- `private enemiesAlive`
- `private EnemyHealth`
- `public EnemyToSpawn`
- `public Goat_GuardianDoor`
- `private HealthCollider`
- `public interaction_MonsterHeart`
- `public lineRenderer`
- `private static const maxEnemies`
- `private NumWaves`
- `public onHitSoundPath`
- `public Particles`
- `private projectilePatternRings`
- `private projectilePatternRingsAcceleration`
- `private projectilePatternRingsAmount`
- `private projectilePatternRingsRadius`
- `private projectilePatternRingsSpeed`
- `private projectilePatternRingsTimeBetween`
- `private projectilePatternScattedAcceleration`
- `private projectilePatternScattedSpeed`
- `private projectilePatternScatteredAmount`
- `private projectilePatternScatteredDelay`
- `private projectilePatternShootDelay`
- `private projectileScatteredRadius`
- `private simpleSpineAnimator`
- `private simpleSpineEventListener`
- `private TargetEnemies`
- `private TargetObject`
- `public Trap`
- `private TrapPattern`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <ShootRingsScattered>b__52_0(parâmetros: 0)`
- `private <ShootRingsTargeted>b__51_0(parâmetros: 0)`
- `public Activate(parâmetros: 0)`
- `private ActivateIE(parâmetros: 0)`
- `private ActivateTheNextPhase(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `private Die(parâmetros: 0)`
- `private DoHurt(parâmetros: 0)`
- `private EnemyDied(parâmetros: 5)`
- `private GetAngleToPlayer(parâmetros: 0)`
- `private special-name get_TargetPosition(parâmetros: 0)`
- `private InitializeProjectilePatternRings(parâmetros: 0)`
- `private InitializeTraps(parâmetros: 0)`
- `private OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private OnLanguageChanged(parâmetros: 0)`
- `private OnSpineEvent(parâmetros: 1)`
- `private ShootRingsScattered(parâmetros: 0)`
- `private ShootRingsTargeted(parâmetros: 0)`
- `private ShowLineRenderer(parâmetros: 1)`
- `private SpawnEnemies(parâmetros: 0)`
- `private SpawnTraps(parâmetros: 1)`
- `private Teleport(parâmetros: 1)`
- `private TeleportAndShoot(parâmetros: 0)`
- `private TeleportAway(parâmetros: 0)`
- `private TrapPattern0(parâmetros: 0)`
- `private TrapPatternChasePlayer(parâmetros: 1)`

### `EnemyHasShield`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public allowBeforeGotHeavyAttack`
- `public CameraShake`
- `public dropBlackSoulsWhileShielded`
- `public forceShieldChance`
- `private health`
- `public layer1ShieldChanceOverride`
- `public layer2ShieldChanceOverride`
- `private lootDropper`
- `public maxParticles`
- `public OnDestroyShield`
- `public static OnTutorialShown`
- `public ParticleChunks`
- `public SkinNoShield`
- `public SkinWithShield`
- `public Spine`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <WaitForEndOfFrame>b__23_0(parâmetros: 0)`
- `public AddShield(parâmetros: 0)`
- `private DestroyShieldFX(parâmetros: 1)`
- `private Health_OnHit(parâmetros: 4)`
- `private Health_OnPenetrationHit(parâmetros: 4)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public SetNoShieldSkin(parâmetros: 0)`
- `public SetShieldSkin(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private WaitForEndOfFrame(parâmetros: 0)`

### `EnemyMiniGuardian1`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private Active`
- `private active`
- `public attackSoundPath`
- `public CameraBone`
- `public CenterOfLevelObject`
- `private CentreOfLevel`
- `private collider2DList`
- `public damageColliderEvents`
- `public DashParticles`
- `public deadBodySliding`
- `public DisplayName`
- `public Enemies`
- `private EnemyHealth`
- `public Guardian2`
- `private HealthCollider`
- `public lineRenderer`
- `public onHitSoundPath`
- `public Particles`
- `private PlayCoughing`
- `public Range`
- `private simpleSpineAnimator`
- `private simpleSpineEventListener`
- `private spawnedEnemies`
- `private TargetBats`
- `private TargetObject`
- `public Trap`
- `private TrapPattern`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `private Coughing(parâmetros: 0)`
- `private Die(parâmetros: 0)`
- `private EnableCollider(parâmetros: 0)`
- `private FightPlayer(parâmetros: 0)`
- `private special-name get_TargetPosition(parâmetros: 0)`
- `private InitializeTraps(parâmetros: 0)`
- `private OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDie(parâmetros: 5)`
- `private OnDrawGizmos(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private OnSpineEvent(parâmetros: 1)`
- `private ShowLineRenderer(parâmetros: 0)`
- `private SpawnEnemies(parâmetros: 0)`
- `private SpawnTraps(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private TrapPattern0(parâmetros: 0)`
- `private TrapPattern1(parâmetros: 0)`
- `private TrapPattern2(parâmetros: 0)`
- `private TrapPatternChasePlayer(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`
- `private WaitForTarget(parâmetros: 0)`

### `EnemyOnboarding+<<SpawnPossessedFollower>g__SlowMo|14_10>d`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <Progress>5__2`
- `public setZoom`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemySpiderJumpMiniboss`

Assembly: `Assembly-CSharp.dll`  
Base: `EnemySpider`  
Modificadores: `public`

Campos relevantes:
- `private attackCounter`
- `private attacksBeforeSlam`
- `private canTargetJump`
- `private curFrame`
- `private delayBetweenJumps`
- `private indicatorColor`
- `private indicatorIcon`
- `private jumpAnimation`
- `private jumpAnticipateAnimation`
- `private jumpDuration`
- `private jumpMaxDistance`
- `private jumpQuickAnimation`
- `private landAnimation`
- `private projectileAnticipation`
- `private projectilePattern`
- `private projectileTimer`
- `private randomOffsetRadius`
- `private screenShake`
- `private shootAnimation`
- `private shootAnticipationAnimation`
- `private slamAttackMinRange`
- `private slamCooldown`
- `private slamInAirDuration`
- `private slamLandDuration`
- `private slamParticlePrefab`
- `private slamProjectilePattern`
- `private SlamTimer`
- `private spawnForce`
- `private spawnSets`
- `private StuckAnimation`
- `private swinAwayAnimation`
- `private swinInAnimation`
- `private targetJumpAmount`
- `private timeBetweenProjectileAttacks`
- `private timeBetweenSlams`
- `private UnstuckAnimation`
- `private UpdateEveryFrameNum`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `protected virtual ActiveRoutine(parâmetros: 0)`
- `private DelayedEnemyHealthEnable(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnEnable(parâmetros: 0)`
- `public Preload(parâmetros: 0)`
- `private ProjectileAttack(parâmetros: 0)`
- `protected virtual ShouldAttack(parâmetros: 0)`
- `private ShouldProjectileAttack(parâmetros: 0)`
- `private ShouldSlam(parâmetros: 0)`
- `private ShouldTargetJump(parâmetros: 0)`
- `private Slam(parâmetros: 0)`
- `private SlamRoutine(parâmetros: 0)`
- `private SpawnEnemies(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private TargetJumpRoutine(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`

### `EnemySpiderMonster`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private active`
- `private Ammo`
- `private arc`
- `private AttackDashSpeed`
- `private AttackSpeedValue`
- `public BombPoint`
- `private bulletPrefab`
- `public CameraTarget`
- `private ChargeDelay`
- `private CloseRangeAttackDelay`
- `public Collider`
- `private cShrinkShadow`
- `private CurrentBombType`
- `private damageColliderCoroutine`
- `public damageColliderEvents`
- `private DontPlayHurtAnimation`
- `private EnemyHealth`
- `private FireWebsDelay`
- `private followerToSpawn`
- `private gravSpeed`
- `public interaction_MonsterHeart`
- `private juicedForm`
- `private JumpAroundAttacking`
- `private JumpAttacking`
- `public KnockbackSpeed`
- `public LandProjectilePattern`
- `public Mutated`
- `public numberOfShotsToFire`
- `public poisonBomb`
- `private randomArcOffset`
- `public Range`
- `private Roared`
- `public SeperationRadius`
- `public Shadow`
- `private ShadowSize`
- `private ShootBone`
- `private shootDistanceRange`
- `public simpleSpineAnimator`
- `private simpleSpineEventListener`
- `public simpleSpineFlash`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `private ChasePlayer(parâmetros: 0)`
- `private CloseRangeAttack(parâmetros: 0)`
- `private DelayAddCamera(parâmetros: 0)`
- `private Die(parâmetros: 0)`
- `private DoDamageAttack(parâmetros: 1)`
- `private DoDamageAttackTimed(parâmetros: 2)`
- `private FireWebs(parâmetros: 0)`
- `private GrowShadow(parâmetros: 0)`
- `private InitializeGrenadeBullets(parâmetros: 0)`
- `private InitializeMortarStrikes(parâmetros: 0)`
- `private JumpAround(parâmetros: 0)`
- `private JumpAttack(parâmetros: 0)`
- `private KillAllSpawnedEnemies(parâmetros: 0)`
- `private OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private OnSpineEvent(parâmetros: 1)`
- `public Play(parâmetros: 0)`
- `private Roar(parâmetros: 0)`
- `private ShrinkShadow(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private WaitForTarget(parâmetros: 0)`
- `private ZipAway(parâmetros: 0)`

### `EnemySpiderMonster+<DelayAddCamera>d__35`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemySwordsman`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private <Damage>k__BackingField`
- `private <FollowPlayer>k__BackingField`
- `public Angle`
- `private AttackDelay`
- `public AttackDelayRandomRange`
- `private static attackParryWindow`
- `public attackSoundPath`
- `public AttackVO`
- `public AttackWithinRange`
- `private canBeParried`
- `private canDodgeOnHit`
- `public ChargeAndAttack`
- `public CircleCastOffset`
- `public CircleCastRadius`
- `public damageColliderEvents`
- `public DashSFX`
- `public DeathVO`
- `private dodgeCooldown`
- `private dodgeCooldownTimer`
- `private dodgeDuration`
- `private dodgeGhost`
- `private dodgeMultiplier`
- `public DodgeOnHit`
- `public DoubleAttack`
- `public DrawBackBladeSFX`
- `public EndPoints`
- `public EndPointsLink`
- `private EnemyHealth`
- `protected Force`
- `public GetHitVO`
- `private isSnowman`
- `public KnockbackModifier`
- `public MaintainTargetDistance`
- `private MaxAttackDelay`
- `public MaxAttackDelayRandomRange`
- `public MoveCloserDistance`
- `private MyState`
- `public NewPositionDistance`
- `private obstacleMask`
- `private ObstacleRaycastDelay`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <>n__0(parâmetros: 5)`
- `protected virtual ApplyForceRoutine(parâmetros: 1)`
- `public virtual Awake(parâmetros: 0)`
- `public virtual BeAlarmed(parâmetros: 1)`
- `private BiomeGenerator_OnBiomeChangeRoom(parâmetros: 0)`
- `public ChaseTarget(parâmetros: 0)`
- `public virtual CustomAttackLogic(parâmetros: 0)`
- `private DoCustomBoneWallCheck(parâmetros: 0)`
- `private DodgeIE(parâmetros: 1)`
- `private EnableDamageCollider(parâmetros: 1)`
- `private FightPlayer(parâmetros: 3)`
- `private FindPath(parâmetros: 1)`
- `public special-name get_Damage(parâmetros: 0)`
- `public special-name get_FollowPlayer(parâmetros: 0)`
- `public GraveSpawn(parâmetros: 2)`
- `private GraveSpawnRoutine(parâmetros: 2)`
- `private HurtRoutine(parâmetros: 0)`
- `private LookAtTarget(parâmetros: 0)`
- `private OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `public virtual OnHitEarly(parâmetros: 4)`
- `private PlaceIE(parâmetros: 0)`
- `public virtual ResetResilience(parâmetros: 0)`
- `private ResetState(parâmetros: 0)`
- `public special-name set_Damage(parâmetros: 1)`
- `public special-name set_FollowPlayer(parâmetros: 1)`
- `private SnowmanConversationIE(parâmetros: 1)`
- `public virtual StopResilience(parâmetros: 0)`
- `private Teleport(parâmetros: 0)`
- `private TeleportRoutine(parâmetros: 1)`
- `public virtual Update(parâmetros: 0)`
- `protected WaitForTarget(parâmetros: 0)`

### `EnemySwordsman+<SnowmanConversationIE>d__87`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public callback`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyTentacleMonster`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private activated`
- `private attacking`
- `private blockingCollider`
- `private currentAttackRoutine`
- `private currentPhaseNumber`
- `private currentTarget`
- `private daggerAttackAnimation`
- `private daggerCollider`
- `private daggerOverrideIntervals`
- `private daggerOverrideMaxRadius`
- `private daggerOverrideMinRadius`
- `private enragedDuration`
- `private facePlayer`
- `private followerToSpawn`
- `private grenadeLoopingSoundInstance`
- `private hhgAnticipation`
- `private hhgEnemiesList`
- `private hhgMinDistance`
- `private hhgSpawnAmount`
- `private hhgSpawnDelay`
- `private hhgSpawnOffset`
- `private highestRoomPoint`
- `private holyHandGrenadeAnimation`
- `private holyHandGrenadeAnticipationAnimation`
- `private idleAnimation`
- `private interaction_MonsterHeart`
- `private isDead`
- `private isOptimizationsInitialized`
- `private juicedForm`
- `private loadedhhgEnemies`
- `private loadedrsEnemies`
- `private loadedssEnemies`
- `private lowestRoomPoint`
- `private lungeSpeed`
- `private m`
- `private p2HealthThreshold`
- `private physicsCollider`
- `private projectilePatternBeam`
- `private projectilePatternBeamAnticipation`
- `private projectilePatternBeamDuration`
- `private swordRetargetPlayerInterval`
- `private teleportMinDistanceToPlayer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <BeginPhase1>b__100_0(parâmetros: 0)`
- `private <Preload>b__93_0(parâmetros: 1)`
- `private <Preload>b__93_1(parâmetros: 1)`
- `private <Preload>b__93_2(parâmetros: 1)`
- `private <ShootProjectileRingsIE>b__128_0(parâmetros: 0)`
- `private <ShootProjectileRingsTripleIE>b__130_0(parâmetros: 0)`
- `private <SwordAttackIE>b__135_0(parâmetros: 0)`
- `private <SwordAttackIE>b__135_1(parâmetros: 1)`
- `public virtual Awake(parâmetros: 0)`
- `public BeginPhase1(parâmetros: 0)`
- `public BeginPhase2(parâmetros: 0)`
- `private CanSpawnEnemies(parâmetros: 0)`
- `private CombatAttack_OnTriggerEnterEvent(parâmetros: 1)`
- `public DaggerAttack(parâmetros: 0)`
- `private DaggerAttackIE(parâmetros: 1)`
- `private DaggerRapidAttackIE(parâmetros: 0)`
- `private DelayAddCamera(parâmetros: 0)`
- `private DelayCallback(parâmetros: 2)`
- `private Die(parâmetros: 0)`
- `private EnableCollider(parâmetros: 2)`
- `private EnragedIE(parâmetros: 0)`
- `private GetAngleToPlayer(parâmetros: 0)`
- `private GetAngleToTarget(parâmetros: 0)`
- `private GetPosition(parâmetros: 3)`
- `private GetPositionAwayFromPlayer(parâmetros: 0)`
- `private GetRandomPosition(parâmetros: 4)`
- `private special-name get_moving(parâmetros: 0)`
- `public HolyHandGrenade(parâmetros: 0)`
- `private HolyHandGrenadeIE(parâmetros: 0)`
- `private IncrementPhase(parâmetros: 0)`
- `private InitializeOptimizations(parâmetros: 0)`
- `private InitializeProjectilePatternRings(parâmetros: 0)`
- `private InitializeRoomBounds(parâmetros: 1)`
- `private KillAllSpawnedEnemies(parâmetros: 0)`
- `private LookAt(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public TeleportAwayFromPlayer(parâmetros: 0)`
- `private TeleportAwayFromPlayerIE(parâmetros: 2)`
- `public TeleportNearPlayer(parâmetros: 0)`
- `private TeleportNearPlayerIE(parâmetros: 1)`

### `EnemyTentacleMonster+<DelayAddCamera>d__98`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyWolfBoss`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private acceleration`
- `private activated`
- `private activeBeams`
- `private activeBeamsVisuals`
- `private areSidesGrabbed`
- `private armBreakLeftParticle`
- `private armBreakRightParticle`
- `private armParasites`
- `private armRevealLeftParticle`
- `private armRevealRightParticle`
- `private armRippedOffSFX`
- `private armRippedOffVO`
- `private arms`
- `private arrowIndicator`
- `private attackBigArmSlamDoubleStartSFX`
- `private attackBigArmSlamDoubleStartVO`
- `private attackBigArmSlamImpactSFX`
- `private attackBigArmSlamMultiLiftSFX`
- `private attackBigArmSlamMultiLiftVO`
- `private attackBigArmSlamMultiStartSFX`
- `private attackBigArmSlamMultiStartVO`
- `private attackBigArmSlamSingleStartSFX`
- `private attackBigArmSlamSingleStartVO`
- `private attackBigArmSpikesSFX`
- `private attackBigArmSpikesVO`
- `private attackFollowingLaserSingleShotSFX`
- `private attackFollowingLaserStartVO`
- `private attackGroundSlamImpactSFX`
- `private attackGroundSlamStartSFX`
- `private attackGroundSlamStartVO`
- `private attackMultiBombLaunchSFX`
- `private attackMultiBombStartVO`
- `private attackMultiLaserLoopSFX`
- `private attackMultiLaserStartVO`
- `private attackSlashStartSFX`
- `private attackSlashStartVO`
- `private attackTentacleStartSFX`
- `private attackTentacleStartVO`
- `private avalancheAmount`
- `private avalancheDropDelay`
- `private cameraTarget`
- `public DISABLE_PUSH_PLAYER`
- `private phaseElectrocutedArmsCameraWhooshSFX`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <ArmAttackPlayerIE>b__200_0(parâmetros: 0)`
- `private <ArmAttackPlayerIE>b__200_1(parâmetros: 0)`
- `private <ArmCombo1IE>b__206_0(parâmetros: 0)`
- `private <ArmCombo1IE>b__206_1(parâmetros: 0)`
- `private <ArmCombo2IE>b__208_0(parâmetros: 0)`
- `private <ArmProjectileAttackLeftIE>b__218_0(parâmetros: 0)`
- `private <ArmProjectileAttackRightIE>b__216_0(parâmetros: 0)`
- `internal static <ArmSpikesMovementIE>g__GetPosition|195_0(parâmetros: 2)`
- `private <ArmSweepAttackIE>b__202_0(parâmetros: 0)`
- `private <ArmSweepAttackIE>b__202_1(parâmetros: 0)`
- `private <ArmSweepLeftIE>b__203_0(parâmetros: 0)`
- `private <ArmSweepRightIE>b__204_0(parâmetros: 0)`
- `private <BeamShootIE>b__236_0(parâmetros: 1)`
- `private <BreakLeftArm>b__222_0(parâmetros: 0)`
- `private <BreakRightArm>b__223_0(parâmetros: 0)`
- `private <DieIE>b__170_0(parâmetros: 1)`
- `private <DieIE>b__170_2(parâmetros: 0)`
- `private <LoadAssets>b__159_0(parâmetros: 1)`
- `private <RetractArms>b__193_0(parâmetros: 0)`
- `private ArmAttackMultiIE(parâmetros: 4)`
- `public ArmAttackPlayer(parâmetros: 0)`
- `private ArmAttackPlayerIE(parâmetros: 0)`
- `private ArmBroken(parâmetros: 0)`
- `public ArmCombo1(parâmetros: 0)`
- `private ArmCombo1IE(parâmetros: 0)`
- `public ArmCombo2(parâmetros: 0)`
- `private ArmCombo2IE(parâmetros: 0)`
- `public ArmLightningRingsAttack(parâmetros: 0)`
- `private ArmLightningRingsAttackIE(parâmetros: 0)`
- `private ArmProjectileAttackIE(parâmetros: 3)`
- `private ArmProjectileAttackLeftIE(parâmetros: 0)`
- `private ArmProjectileAttackRightIE(parâmetros: 0)`
- `public ArmProjectilesAttackLeft(parâmetros: 0)`
- `public ArmProjectilesAttackRight(parâmetros: 0)`
- `public ArmSpikesMovement(parâmetros: 0)`
- `private ArmSpikesMovementIE(parâmetros: 0)`
- `public ArmSweepAttack(parâmetros: 0)`
- `private ArmSweepAttackIE(parâmetros: 0)`
- `private RoarPlayerKnocbackSequence(parâmetros: 1)`
- `private RoarPlayerSequence(parâmetros: 0)`
- `private ShakeCameraWithRampUp(parâmetros: 3)`
- `private WaitForChoice(parâmetros: 1)`

### `EnemyWolfBoss+<>c__DisplayClass172_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public callback`
- `public g`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <WaitForChoice>b__0(parâmetros: 0)`
- `internal <WaitForChoice>b__1(parâmetros: 0)`

### `EnemyWolfBoss+<>c__DisplayClass173_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public buildMenuController`
- `public wait`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <GiveRewardSequence>b__0(parâmetros: 0)`
- `internal <GiveRewardSequence>b__1(parâmetros: 0)`

### `EnemyWolfBoss+<ShakeCameraWithRampUp>d__256`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <t>5__2`
- `public buildUp`
- `public maxShake`
- `public totalDuration`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyWolfBoss+<WaitForChoice>d__172`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`
- `private <choice>5__2`
- `public callback`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyWormBoss`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private active`
- `private anticipating`
- `private anticipationDuration`
- `private anticipationTimer`
- `private arc`
- `private bulletPrefab`
- `private bulletsTargetPlayer`
- `private cameraTarget`
- `private circleDelayBetweenSpikes`
- `private circleDistanceBetweenSpikes`
- `private circleSpikeAmount`
- `private currentAttackRoutine`
- `private currentPhaseNumber`
- `private currentPhaseRoutine`
- `private currentSpawnEnemiesRoutine`
- `private damageCollider`
- `protected deadAnimation`
- `private deathParticlePrefabs`
- `private delayBetweenShots`
- `private delayBetweenTrailSpike`
- `protected dieAnimation`
- `private directionalDelayBetweenSpikes`
- `private directionalDistanceBetweenSpikes`
- `protected diveAnimation`
- `protected enragedAnimation`
- `private enragedDuration`
- `private followerToSpawn`
- `private gravSpeed`
- `private groundImpactVFX`
- `protected headSmashAnimation`
- `private headSmashAnticipation`
- `private headSmashPositions`
- `protected hitAnimation`
- `protected idleAnimation`
- `private inAirDuration`
- `private interaction_MonsterHeart`
- `private isDead`
- `private juicedForm`
- `protected jumpAnimation`
- `private loadedAddressableAssets`
- `private targetingPlayer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <HeadSmashIE>b__127_0(parâmetros: 0)`
- `private <HeadSmashIE>b__127_1(parâmetros: 1)`
- `private <Preload>b__86_0(parâmetros: 1)`
- `public BeginPhase1(parâmetros: 0)`
- `private BeginPhase2(parâmetros: 0)`
- `private BeginPhase3(parâmetros: 0)`
- `private BulletDelay(parâmetros: 3)`
- `private DelayAddCamera(parâmetros: 0)`
- `private Die(parâmetros: 0)`
- `private EnableDamageCollider(parâmetros: 2)`
- `public EnragedIE(parâmetros: 0)`
- `private GetRandomPosition(parâmetros: 1)`
- `private GetSpawnSpike(parâmetros: 0)`
- `private GetTrailSpike(parâmetros: 0)`
- `public special-name get_CameraTarget(parâmetros: 0)`
- `private HandleEvent(parâmetros: 2)`
- `private HeadSmash(parâmetros: 0)`
- `private HeadSmashIE(parâmetros: 0)`
- `private IncrementPhase(parâmetros: 0)`
- `private InitializeGranadeBullets(parâmetros: 0)`
- `private InitializeSpawnedSpikes(parâmetros: 0)`
- `private InitializeTrailSpikes(parâmetros: 0)`
- `private JumpDive(parâmetros: 0)`
- `private JumpDiveIE(parâmetros: 0)`
- `private KillAllSpawnedEnemies(parâmetros: 0)`
- `protected virtual OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `private OnDrawGizmosSelected(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private Phase1IE(parâmetros: 1)`
- `private Phase2IE(parâmetros: 1)`
- `private Phase3IE(parâmetros: 1)`
- `public Preload(parâmetros: 0)`
- `private Shoot(parâmetros: 0)`
- `private ShootIE(parâmetros: 0)`
- `public ShootSpikesInDirectionIE(parâmetros: 4)`

### `EnemyWormBoss+<DelayAddCamera>d__97`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyYngyaBoss`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private <SKIP_INTRO>k__BackingField`
- `private ambientIntroLoopInstance`
- `private arenaLighting`
- `private arrowFire`
- `private arrowFireSpeed`
- `private arrowTurningSpeed`
- `private attackFireShootSFX`
- `private attackFireStartSFX`
- `private attackFireStartVO`
- `private attackMultiChunkFourPartBSFX`
- `private attackMultiChunkFourPartBVO`
- `private attackMultiChunkFourPartCSFX`
- `private attackMultiChunkFourPartCVO`
- `private attackMultiChunkFourStartSFX`
- `private attackMultiChunkFourStartVO`
- `private attackMultiChunkOneStartSFX`
- `private attackMultiChunkOneStartVO`
- `private attackMultiChunkThreePartBSFX`
- `private attackMultiChunkThreePartBVO`
- `private attackMultiChunkThreeStartSFX`
- `private attackMultiChunkThreeStartVO`
- `private attackMultiChunkTwoStartSFX`
- `private attackMultiChunkTwoStartVO`
- `private attackProjectileArcFourStartSFX`
- `private attackProjectileArcFourStartVO`
- `private attackProjectileArcOneSingleWindupSFX`
- `private attackProjectileArcOneSingleWindupVO`
- `private attackProjectileArcOneStartSFX`
- `private attackProjectileArcThreeStartSFX`
- `private attackProjectileArcThreeStartVO`
- `private attackProjectileArcTwoStartSFX`
- `private attackProjectileArcTwoStartVO`
- `private attackProjectileCircleTwoSingleWindupSFX`
- `private attackProjectileCircleTwoSingleWindupVO`
- `private attackProjectileCircleTwoStartSFX`
- `private attackProjectileSpiralFourStartSFX`
- `private attackProjectileSpiralFourStartVO`
- `private attackProjectileSpiralOneStartSFX`
- `private attackProjectileSpiralOneStartVO`
- `private attackProjectileSpiralStopSFX`
- `private cameraTarget`
- `private cameraZoom`
- `private conversation`
- `private followerToSpawn`
- `private kickOffInteraction`
- `private lockController`
- `private outroTransformIntoFollowerSFX`
- `private simpleSetCameras`
- `private standaloneLockController`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <OnDieIE>b__171_0(parâmetros: 0)`
- `private <OnDieIE>b__171_1(parâmetros: 0)`
- `private <OnDieIE>b__171_2(parâmetros: 1)`
- `private <OnDieIE>b__171_3(parâmetros: 0)`
- `private <OnDieIE>b__171_4(parâmetros: 1)`
- `private <PulseDisplacementObject>b__226_0(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `private BossIntroIE(parâmetros: 1)`
- `private DamageSelf(parâmetros: 1)`
- `private DelayedProjectilePattern2(parâmetros: 1)`
- `private DelayedProjectilePattern3(parâmetros: 1)`
- `private DelayedProjectilePattern4(parâmetros: 1)`
- `private DelayedProjectilePatternPulse1(parâmetros: 2)`
- `private Flicker(parâmetros: 0)`
- `private special-name get_isPostDLC(parâmetros: 0)`
- `public special-name get_SKIP_INTRO(parâmetros: 0)`
- `private GhostsFlyInIE(parâmetros: 0)`
- `public Initialise(parâmetros: 0)`
- `public Intro(parâmetros: 0)`
- `private IntroIE(parâmetros: 0)`
- `public MultiChunkBig(parâmetros: 0)`
- `private MultiChunkBigIE(parâmetros: 0)`
- `public MultiChunkHuge(parâmetros: 0)`
- `private MultiChunkHugeIE(parâmetros: 0)`
- `public MultiChunkMedium(parâmetros: 0)`
- `private MultiChunkMediumIE(parâmetros: 0)`
- `private MultiChunkMiniIE(parâmetros: 0)`
- `public MultiSpawnChunkMini(parâmetros: 0)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `private OnDieIE(parâmetros: 0)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private OnSpineEvent(parâmetros: 1)`
- `private Phase1IE(parâmetros: 0)`
- `private Phase2IE(parâmetros: 0)`
- `private Phase3IE(parâmetros: 0)`
- `private Phase4IE(parâmetros: 0)`
- `private PlayerPickUpThrophyDeco(parâmetros: 1)`
- `private PlayYngyaCallPlayerAnimation(parâmetros: 0)`
- `private ReplaceYngyaFollowerDefaultSFX(parâmetros: 1)`
- `private ShakeCameraWithRampUp(parâmetros: 3)`

### `EnemyYngyaBoss+<>c__DisplayClass222_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public buildMenuController`
- `public wait`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <PlayerPickUpThrophyDeco>b__0(parâmetros: 0)`
- `internal <PlayerPickUpThrophyDeco>b__1(parâmetros: 0)`

### `EnemyYngyaBoss+<ShakeCameraWithRampUp>d__201`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <t>5__2`
- `public buildUp`
- `public maxShake`
- `public totalDuration`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyYngyaBoss+<StruggleIE>d__206`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`
- `private <accepted>5__3`
- `private <c>5__9`
- `private <fadeDuration>5__10`
- `private <maxZoom>5__6`
- `private <minZoom>5__5`
- `private <Progress>5__4`
- `private <progressSpeedMutliplier>5__8`
- `private <shakeMaxIntenstity>5__7`
- `private <struggleMaxCount>5__2`
- `private <targetCamera>5__11`
- `private <x>5__12`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `ErrorMessage`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private InMenuHolder`
- `private TimeHolder`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public OnDisable(parâmetros: 0)`
- `public OnEnable(parâmetros: 0)`

### `ExecutionerBossIntroRitual`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private absorbSoulCurve`
- `private amplifyColorEffect`
- `public bloodColor`
- `public BloodPortalEffect`
- `private cameraTarget`
- `private camZoom`
- `private cultLeader`
- `private cultLeaderSpine`
- `private distortionObject`
- `private executionerBoss`
- `private executionerBossHealth`
- `private introConvo`
- `public IntroTransformationSFX`
- `public IntroTransformationSkippedSFX`
- `private longIntroInstanceSFX`
- `private lutTexture`
- `private mainCamera`
- `public offsetObject`
- `private originalHighlightLut`
- `private originalLut`
- `private skippable`
- `private skipped`
- `private surroundingGrass`
- `private symbols`
- `private triggered`
- `private tweens`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <RitualRoutine>b__31_2(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private IntroDone(parâmetros: 0)`
- `private OnTriggerEnter2D(parâmetros: 1)`
- `private RitualRoutine(parâmetros: 0)`
- `private SpawnSouls(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `private StopAllActiveSFX(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `Familiar`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <DamageMultiplier>k__BackingField`
- `private baseVariable`
- `private bobbing`
- `private colliderEvents`
- `private combatType`
- `private container`
- `private destroyingSelf`
- `private direction`
- `public static Familiars`
- `private familiarType`
- `private hardMaxSpeed`
- `private health`
- `private hitEffectsRoutine`
- `private lifetime`
- `private master`
- `private minDistance`
- `private originalScale`
- `private renderers`
- `private seperatorVX`
- `private seperatorVY`
- `private shadow`
- `private speed`
- `private spine`
- `private spineVY`
- `private spineVZ`
- `private sprite`
- `private squashDuration`
- `private squashScale`
- `private state`
- `private stretchDuration`
- `private stretchScale`
- `private targetAngle`
- `public testPos`
- `private timeBetween`
- `private timestamp`
- `private vx`
- `private vy`
- `private wanderDirection`
- `private wanderPos`
- `private wanderTimestamp`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private BiomeGenerator_OnBiomeChangeRoom(parâmetros: 0)`
- `private Delay(parâmetros: 2)`
- `private DoHitVisualEffects(parâmetros: 0)`
- `private FixedUpdate(parâmetros: 0)`
- `public FreezeForCutscene(parâmetros: 0)`
- `public special-name get_Container(parâmetros: 0)`
- `public special-name get_DamageMultiplier(parâmetros: 0)`
- `private special-name get_maxSpeed(parâmetros: 0)`
- `public special-name get_team(parâmetros: 0)`
- `private lineOfSightPlayers(parâmetros: 2)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnTriggerEnterEvent(parâmetros: 1)`
- `private Seperate(parâmetros: 1)`
- `public SetDirection(parâmetros: 1)`
- `public SetMaster(parâmetros: 2)`
- `public special-name set_DamageMultiplier(parâmetros: 1)`
- `private ShootCurse(parâmetros: 1)`
- `public TryGetRelicType(parâmetros: 1)`
- `public UnFreezeForCutscene(parâmetros: 0)`
- `protected virtual Update(parâmetros: 0)`
- `protected virtual UpdateBetweenState(parâmetros: 0)`
- `protected virtual UpdateFollowState(parâmetros: 0)`
- `public virtual UpdateSpinState(parâmetros: 0)`

### `Familiar+CombatType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const DamageOnTouch`
- `public static const Decoy`
- `public static const FreezeOnTouch`
- `public static const IgniteOnTouch`
- `public static const PoisonOnTouch`
- `public static const ShootCurrentCurse`
- `public value__`

### `FarmPlot+<>c__DisplayClass75_1`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public CS$<>8__locals1`
- `public itemSelector`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <OnInteract>b__1(parâmetros: 0)`

### `FarmPlot+<>c__DisplayClass75_2`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public CS$<>8__locals2`
- `public itemSelector`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <OnInteract>b__3(parâmetros: 0)`

### `FinalBossIntroManager`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private backgroundCameraColor`
- `private blockingDoor`
- `private camera`
- `private cursePodiums`
- `private curseSelected`
- `private weaponPodiums`
- `private weaponSelected`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public CameraFocusOnDeathCat(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private Play(parâmetros: 0)`
- `public ResetCameraFocus(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `FirstMiniBossIntro`

Assembly: `Assembly-CSharp.dll`  
Base: `BossIntro`  
Modificadores: `public`

Campos relevantes:
- `public BossSpines`
- `public Conversation`
- `public DisplayName`
- `private enemy`
- `public Follower`
- `public FollowerSpine`
- `private goopFloorParticle`
- `private goopSkeletonAnimation`
- `public IdleAnimation`
- `public IntroAnimation`
- `private leaderNewMaterial`
- `private leaderOldMaterial`
- `public Leshy`
- `public LeshySpine`
- `private lightOverride`
- `private LoopedSound`
- `private playerPosition`
- `private roarInstance`
- `public RoarSfx`
- `public SpawnEffect`
- `public SpawnEffectSpine`
- `private triggered`
- `private WaitingForAnimationToComplete`
- `private WaitingForConversationToComplete`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private AnimationState_Complete(parâmetros: 1)`
- `public ConversationComplete(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public virtual PlayRoutine(parâmetros: 1)`

### `FirstMiniBossIntro+<PlayRoutine>d__26`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`
- `private <Duration>5__3`
- `private <Progress>5__2`
- `private <StartingZoom>5__4`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `FleeceMenuIcon`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public bwMaterial`
- `public Container`
- `public FleeceEquipped`
- `public FleeceIcon`
- `public FleeceNumber`
- `public FleeceOutline`
- `public LockedIcon`
- `public normalMaterial`
- `public State`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public Init(parâmetros: 0)`
- `public virtual OnDeselect(parâmetros: 1)`
- `public virtual OnSelect(parâmetros: 1)`

### `FleeceMenuIcon+States`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Available`
- `public static const Equipped`
- `public static const Locked`
- `public static const Unlocked`
- `public value__`

### `FleeceSelectionMenu`

Assembly: `Assembly-CSharp.dll`  
Base: `Lamb.UI.UISubmenuBase`  
Modificadores: `public`

Campos relevantes:
- `private PlayGrowAndFade`
- `private _descriptionText`
- `private _equippedText`
- `private _fleeceButtons`
- `private _hasInitialised`
- `private _keyText`
- `private _titleText`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Equip(parâmetros: 1)`
- `public static LocalisedDescription(parâmetros: 1)`
- `public static LocalisedName(parâmetros: 1)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `protected virtual OnHideCompleted(parâmetros: 0)`
- `private OnSelection(parâmetros: 1)`
- `private OnSelectionChanged(parâmetros: 2)`
- `protected virtual OnShowStarted(parâmetros: 0)`
- `private SetFleece(parâmetros: 2)`

### `FleeceSelectionMenu+<>c__DisplayClass7_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public b`
- `public f`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <OnShowStarted>b__0(parâmetros: 0)`

### `Flockade.FlockadeBettingSelectionUIController`

Assembly: `Assembly-CSharp.dll`  
Base: `Lamb.UI.UIMenuBase`  
Modificadores: `public`

Campos relevantes:
- `private BetConfirmed`
- `public static const kBetIncrement`
- `private static readonly _BET_FORMAT`
- `private _horizontalSelectable`
- `private _noCoins`
- `private _opponent`
- `private _winningsText`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public special-name add_BetConfirmed(parâmetros: 1)`
- `public virtual Awake(parâmetros: 0)`
- `private ConfirmBet(parâmetros: 0)`
- `protected virtual DoHideAnimation(parâmetros: 0)`
- `protected virtual DoShowAnimation(parâmetros: 0)`
- `private special-name get_MaxBet(parâmetros: 0)`
- `public virtual OnCancelButtonInput(parâmetros: 0)`
- `protected virtual OnHideCompleted(parâmetros: 0)`
- `public special-name remove_BetConfirmed(parâmetros: 1)`
- `public Show(parâmetros: 2)`
- `protected virtual Start(parâmetros: 0)`
- `private UpdateBetting(parâmetros: 1)`

### `Flockade.FlockadeConstants`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Campos relevantes:
- `public static const CLOSE_MENU_SOUND`
- `public static const DELAY_BETWEEN_GAME_BOARD_TILES_DUELLING`
- `public static const GAME_PIECE_MOVEMENT_SOUND`
- `public static const GAME_PIECE_REPLACEMENT_SOUND`
- `public static const INTRO_ELEMENTS_ENTRY_DURATION`
- `public static const INTRO_ELEMENTS_ENTRY_EASING`
- `public static const INTRO_OUTRO_DURATION`
- `public static const INTRO_OUTRO_EASING`
- `public static const MENU_ENTRY_EASING`
- `public static const MENU_EXIT_EASING`
- `public static const MENU_TRANSITION_DURATION`
- `public static const OPEN_MENU_SOUND`
- `public static const TURN_BOUND_ELEMENTS_ENTRY_EASING`
- `public static const TURN_BOUND_ELEMENTS_ENTRY_EXIT_DURATION`
- `public static const TURN_BOUND_ELEMENTS_EXIT_EASING`

### `Flockade.FlockadeControlPrompts`

Assembly: `Assembly-CSharp.dll`  
Base: `UIMenuControlPrompts`  
Modificadores: `public`

Campos relevantes:
- `private <IsAccepting>k__BackingField`
- `private <IsBacking>k__BackingField`
- `private <IsCancelling>k__BackingField`
- `private <IsFastForwarding>k__BackingField`
- `private <IsSkipping>k__BackingField`
- `private _accept`
- `private _acceptPrompt`
- `private _acceptPromptText`
- `private _back`
- `private _backPrompt`
- `private _backPromptText`
- `private _cancel`
- `private _fastForward`
- `private _skip`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `protected virtual Awake(parâmetros: 0)`
- `public special-name get_IsAccepting(parâmetros: 0)`
- `public special-name get_IsBacking(parâmetros: 0)`
- `public special-name get_IsCancelling(parâmetros: 0)`
- `public special-name get_IsFastForwarding(parâmetros: 0)`
- `public special-name get_IsSkipping(parâmetros: 0)`
- `public HideAcceptButton(parâmetros: 0)`
- `public HideBackButton(parâmetros: 0)`
- `public HideCancelButton(parâmetros: 0)`
- `public HideFastForwardButton(parâmetros: 0)`
- `public HideSkipButton(parâmetros: 0)`
- `protected virtual OnDisable(parâmetros: 0)`
- `protected virtual OnEnable(parâmetros: 0)`
- `private special-name set_IsAccepting(parâmetros: 1)`
- `private special-name set_IsBacking(parâmetros: 1)`
- `private special-name set_IsCancelling(parâmetros: 1)`
- `private special-name set_IsFastForwarding(parâmetros: 1)`
- `private special-name set_IsSkipping(parâmetros: 1)`
- `public ShowAcceptButton(parâmetros: 0)`
- `public ShowBackButton(parâmetros: 0)`
- `public ShowCancelButton(parâmetros: 0)`
- `public ShowFastForwardButton(parâmetros: 0)`
- `public ShowSkipButton(parâmetros: 0)`
- `private UpdateForCurrentPlayer(parâmetros: 1)`

### `Flockade.FlockadeGamePieceBag`

Assembly: `Assembly-CSharp.dll`  
Base: `Flockade.FlockadeSelectableBase`  
Modificadores: `public`

Campos relevantes:
- `private _allGamePieces`
- `private static const _AVAILABLE_GAME_PIECES_APPEARANCE_SOUND`
- `private static const _BETWEEN_CHOICES_APPEARANCE_DISAPPEARANCE_DELAY`
- `private _canvasGroup`
- `private _closestMargin`
- `private _container`
- `private _currentPlayer`
- `private _debugOverridePieces`
- `private readonly _debugOverridePiecesBag`
- `private _entryOrExit`
- `private _gamePieceChoices`
- `private _horizontalShiftToUnselect`
- `private _menuPrefab`
- `private _originAnchoredPosition`
- `private _originScale`
- `private _parent`
- `private _passiveManager`
- `private _rectTransform`
- `private readonly _remainingGamePieces`
- `private _useDebugOverridePieces`
- `private _width`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `protected virtual Awake(parâmetros: 0)`
- `public Configure(parâmetros: 4)`
- `public Draw(parâmetros: 1)`
- `public Enter(parâmetros: 0)`
- `public Exit(parâmetros: 0)`
- `public special-name get_Choices(parâmetros: 0)`
- `public special-name get_Content(parâmetros: 0)`
- `public special-name get_Count(parâmetros: 0)`
- `private special-name get_DebugMode(parâmetros: 0)`
- `public special-name get_Total(parâmetros: 0)`
- `protected virtual OnDeselect(parâmetros: 0)`
- `protected virtual OnDisable(parâmetros: 0)`
- `protected virtual OnEnable(parâmetros: 0)`
- `protected virtual OnLateConfigure(parâmetros: 0)`
- `protected virtual OnSelect(parâmetros: 0)`
- `private Reconfigure(parâmetros: 1)`
- `public Refill(parâmetros: 0)`
- `public ReturnUnpicked(parâmetros: 0)`
- `private ShowRemainingGamePieces(parâmetros: 0)`

### `Flockade.FlockadeGamePieceBagMenu`

Assembly: `Assembly-CSharp.dll`  
Base: `Lamb.UI.UIMenuBase`  
Modificadores: `public`

Campos relevantes:
- `private static const _CLOSE_BAG_SOUND`
- `private _contentContainer`
- `private _controlPrompts`
- `private static const _COUNT_PARAMETER_NAME`
- `private readonly _items`
- `private static const _OPEN_BAG_SOUND`
- `private _remainingParameters`
- `private static const _TOTAL_PARAMETER_NAME`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual OnCancelButtonInput(parâmetros: 0)`
- `protected virtual OnHideCompleted(parâmetros: 0)`
- `protected virtual OnHideStarted(parâmetros: 0)`
- `protected virtual OnShowStarted(parâmetros: 0)`
- `public Show(parâmetros: 2)`

### `Flockade.FlockadeGamePieceBagMenu+<>c`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__8_0`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <Show>b__8_0(parâmetros: 1)`

### `Flockade.FlockadeGamePieceChoice`

Assembly: `Assembly-CSharp.dll`  
Base: `Flockade.FlockadeGamePieceHolder`  
Modificadores: `public`

Campos relevantes:
- `private <Picked>k__BackingField`
- `private static const _AVAILABLE_GAME_PIECES_DISAPPEARANCE_SOUND`
- `private _container`
- `private _entered`
- `private _entryOrExit`
- `private static const _ENTRY_EASING`
- `private static const _ENTRY_OR_EXIT_DURATION`
- `private static const _EXIT_EASING`
- `private _gamePieceHighlight`
- `private _hiddenVerticalRatio`
- `private _originGamePieceScale`
- `private _rectTransform`
- `private _selected`
- `private _selectedVerticalRatio`
- `private static const _SELECTION_CHANGE_DURATION`
- `private _unselectedVerticalRatio`
- `private _withBlessing`
- `private _withoutBlessing`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Enter>b__28_0(parâmetros: 0)`
- `private <Enter>b__28_1(parâmetros: 0)`
- `protected virtual Awake(parâmetros: 0)`
- `public Configure(parâmetros: 1)`
- `public virtual Enter(parâmetros: 1)`
- `public virtual Exit(parâmetros: 1)`
- `protected virtual special-name get_GamePieceContainer(parâmetros: 0)`
- `public special-name get_Picked(parâmetros: 0)`
- `protected virtual OnDeselect(parâmetros: 0)`
- `protected virtual OnDisable(parâmetros: 0)`
- `protected virtual OnEnable(parâmetros: 0)`
- `protected virtual OnSelect(parâmetros: 0)`
- `private Reconfigure(parâmetros: 1)`
- `private special-name set_Picked(parâmetros: 1)`

### `Flockade.FlockadeGamePieceChoice+<>c`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__29_0`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <Exit>b__29_0(parâmetros: 0)`

### `Flockade.FlockadeGameScreen`

Assembly: `Assembly-CSharp.dll`  
Base: `Lamb.UI.UISubmenuBase`  
Modificadores: `public`

Campos relevantes:
- `private MatchCompleted`
- `private MatchQuit`
- `private static OnMatchCompleted`
- `private _activeCancellationSource`
- `private _announcement`
- `private _bag`
- `private _bet`
- `private _bigGameBoard`
- `private _bottomContainer`
- `private _controlPrompts`
- `private _coopPlayer`
- `private _endGameAnnouncement`
- `private _gameBoard`
- `private _goatPlayer`
- `private _identifier`
- `private _information`
- `private _lambPlayer`
- `private _matchCompleted`
- `private _npc`
- `private _passiveManager`
- `private _player`
- `private _roundCounter`
- `private _smallGameBoard`
- `private static const _TRANSITION_SOUND`
- `private _twitch`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <EndGame>b__41_0(parâmetros: 0)`
- `private <OnCancelButtonInput>b__48_1(parâmetros: 0)`
- `public special-name add_MatchCompleted(parâmetros: 1)`
- `public special-name add_MatchQuit(parâmetros: 1)`
- `public static special-name add_OnMatchCompleted(parâmetros: 1)`
- `public static CompleteFlockadeMatch(parâmetros: 2)`
- `public Configure(parâmetros: 4)`
- `private DeactivateAllSelectables(parâmetros: 0)`
- `protected virtual DoHideAnimation(parâmetros: 0)`
- `protected virtual DoShowAnimation(parâmetros: 0)`
- `private EndGame(parâmetros: 0)`
- `public FakeEnd(parâmetros: 1)`
- `private virtual Flockade.IFlockadeTwitchMetadataProvider.GetTileFromRegionID(parâmetros: 1)`
- `private virtual Flockade.IFlockadeTwitchMetadataProvider.GetTwitchMetadata(parâmetros: 0)`
- `private ForceEndGame(parâmetros: 0)`
- `private GetAvailablePiecesForTwitch(parâmetros: 0)`
- `private GetAvailableRegionsForTwitch(parâmetros: 0)`
- `public LateConfigure(parâmetros: 1)`
- `protected virtual LateUpdate(parâmetros: 0)`
- `public virtual OnCancelButtonInput(parâmetros: 0)`
- `protected virtual OnShowCompleted(parâmetros: 0)`
- `protected virtual OnShowStarted(parâmetros: 0)`
- `private PerformTurn(parâmetros: 1)`
- `private PlayGame(parâmetros: 0)`
- `public special-name remove_MatchCompleted(parâmetros: 1)`
- `public special-name remove_MatchQuit(parâmetros: 1)`
- `public static special-name remove_OnMatchCompleted(parâmetros: 1)`
- `private SelectFirstPlayer(parâmetros: 0)`
- `private TryDisposeActiveCancellationSource(parâmetros: 0)`

### `Flockade.FlockadeInstructionsScreen`

Assembly: `Assembly-CSharp.dll`  
Base: `Lamb.UI.UISubmenuBase`  
Modificadores: `public`

Campos relevantes:
- `private <ShowOnlyShepherdTutorialNextTime>k__BackingField`
- `private BackButtonPressed`
- `private ContinueButtonPressed`
- `private _buttonHighlight`
- `private _contentCanvasGroup`
- `private _continueButton`
- `private _currentPageIndex`
- `private _currentPages`
- `private _description`
- `private _descriptionText`
- `private static const _FADE_IN_EASING`
- `private static const _FADE_IN_OUT_DURATION`
- `private static const _FADE_OUT_EASING`
- `private _isAnyShepherdUnlocked`
- `private _numberedPagesTotal`
- `private _pageCounter`
- `private _pageCounterFormatter`
- `private _pages`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <OnContinueButtonInput>b__32_0(parâmetros: 0)`
- `private <OnShowStarted>b__27_0(parâmetros: 1)`
- `public special-name add_BackButtonPressed(parâmetros: 1)`
- `public special-name add_ContinueButtonPressed(parâmetros: 1)`
- `public virtual Awake(parâmetros: 0)`
- `protected virtual DoHideAnimation(parâmetros: 0)`
- `protected virtual DoShowAnimation(parâmetros: 0)`
- `public special-name get_ShowOnlyShepherdTutorialNextTime(parâmetros: 0)`
- `public virtual OnCancelButtonInput(parâmetros: 0)`
- `private OnContinueButtonInput(parâmetros: 0)`
- `protected virtual OnShowStarted(parâmetros: 0)`
- `public special-name remove_BackButtonPressed(parâmetros: 1)`
- `public special-name remove_ContinueButtonPressed(parâmetros: 1)`
- `protected virtual SetActiveStateForMenu(parâmetros: 1)`
- `public special-name set_ShowOnlyShepherdTutorialNextTime(parâmetros: 1)`
- `private ShowNextPage(parâmetros: 0)`
- `protected virtual Start(parâmetros: 0)`

### `Flockade.FlockadeMainMenu`

Assembly: `Assembly-CSharp.dll`  
Base: `Lamb.UI.UISubmenuBase`  
Modificadores: `public`

Campos relevantes:
- `private hardModeDisabled`
- `private InstructionsButtonPressed`
- `private PlayButtonPressed`
- `private PlayHardModeButtonPressed`
- `private QuitButtonPressed`
- `private _buttonHighlight`
- `private _creditsTermLine1_0`
- `private _creditsTermLine1_1`
- `private _creditsTermLine2_0`
- `private _creditsTermLine2_1`
- `private _creditsTermLine3_0`
- `private _creditsText2Line_0`
- `private _creditsText2Line_1`
- `private _creditsTextLine1_0`
- `private _creditsTextLine1_1`
- `private _creditsTextLine2_0`
- `private _creditsTextLine2_1`
- `private _creditsTextLine3_0`
- `private _instructionsButton`
- `private _playButton`
- `private _playButtonText`
- `private _playButtonTextWhenHardModeIsUnlocked`
- `private _playHardModeButton`
- `private _quitButton`
- `private _shepherdIcon`
- `private _variablesToUnlockHardMode`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <EmitQuitButtonPressed>b__40_1(parâmetros: 0)`
- `private <EmitQuitButtonPressed>b__40_2(parâmetros: 0)`
- `public special-name add_InstructionsButtonPressed(parâmetros: 1)`
- `public special-name add_PlayButtonPressed(parâmetros: 1)`
- `public special-name add_PlayHardModeButtonPressed(parâmetros: 1)`
- `public special-name add_QuitButtonPressed(parâmetros: 1)`
- `protected virtual DoHideAnimation(parâmetros: 0)`
- `protected virtual DoShowAnimation(parâmetros: 0)`
- `private EmitInstructionsButtonPressed(parâmetros: 0)`
- `private EmitPlayButtonPressed(parâmetros: 0)`
- `private EmitPlayHardModeButtonPressed(parâmetros: 0)`
- `private EmitQuitButtonPressed(parâmetros: 0)`
- `public HideHardMode(parâmetros: 0)`
- `public virtual OnCancelButtonInput(parâmetros: 0)`
- `public special-name remove_InstructionsButtonPressed(parâmetros: 1)`
- `public special-name remove_PlayButtonPressed(parâmetros: 1)`
- `public special-name remove_PlayHardModeButtonPressed(parâmetros: 1)`
- `public special-name remove_QuitButtonPressed(parâmetros: 1)`
- `private SetCreditsLocalisation(parâmetros: 0)`
- `protected virtual Start(parâmetros: 0)`

### `Flockade.FlockadeMainMenu+<>c`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__35_0`
- `public static <>9__40_0`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <EmitQuitButtonPressed>b__40_0(parâmetros: 0)`
- `internal <Start>b__35_0(parâmetros: 1)`

### `Flockade.FlockadeMainMenu+<DoHideAnimation>d__42`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `Flockade.FlockadeMainMenu+<DoShowAnimation>d__34`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `Flockade.FlockadeNpc+<Select>d__20`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public choices`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `Flockade.FlockadeNpcAI+<>c__DisplayClass4_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public choices`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <Select>b__0(parâmetros: 1)`
- `internal <Select>b__1(parâmetros: 1)`

### `Flockade.FlockadeNpcBase`

Assembly: `Assembly-CSharp.dll`  
Base: `Flockade.FlockadePlayerBase`  
Modificadores: `public abstract`

Campos relevantes:
- `private static const _CHANGE_SELECTION_SOUND`
- `private static const _CONFIRM_ACTION_SIMULATION_PACING`
- `private static const _SELECT_ACTION_SIMULATION_PACING`

Métodos relevantes:
- `protected special-name .ctor(parâmetros: 0)`
- `protected virtual special-name get_TurnSkipped(parâmetros: 0)`
- `protected abstract Place(parâmetros: 1)`
- `protected virtual PlaceGamePiece(parâmetros: 2)`
- `public virtual PrefocusChoice(parâmetros: 1)`
- `protected abstract Select(parâmetros: 1)`
- `protected virtual SelectGamePiece(parâmetros: 1)`
- `private WaitForSeconds(parâmetros: 1)`

### `Flockade.FlockadeNpcBase+<SelectGamePiece>d__6`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <choice>5__3`
- `private <coroutine>5__2`
- `public availableChoices`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `Flockade.FlockadeOpponentSelectionUIController`

Assembly: `Assembly-CSharp.dll`  
Base: `Lamb.UI.UIMenuBase`  
Modificadores: `public`

Campos relevantes:
- `private OpponentConfirmed`
- `private SelectedOpponentChanged`
- `private _difficultyBarFill`
- `private _horizontalSelectable`
- `private _maxBetContainer`
- `private _maxBetText`
- `private _opponents`
- `private _pageIndicators`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public special-name add_OpponentConfirmed(parâmetros: 1)`
- `public special-name add_SelectedOpponentChanged(parâmetros: 1)`
- `public virtual Awake(parâmetros: 0)`
- `private ConfirmOpponent(parâmetros: 0)`
- `protected virtual DoHideAnimation(parâmetros: 0)`
- `protected virtual DoShowAnimation(parâmetros: 0)`
- `public virtual OnCancelButtonInput(parâmetros: 0)`
- `protected virtual OnHideCompleted(parâmetros: 0)`
- `public special-name remove_OpponentConfirmed(parâmetros: 1)`
- `public special-name remove_SelectedOpponentChanged(parâmetros: 1)`
- `public Show(parâmetros: 2)`
- `protected virtual Start(parâmetros: 0)`
- `private UpdateSelectedOpponent(parâmetros: 1)`

### `Flockade.FlockadePassivelyBonifyChoiceAmountBlessing`

Assembly: `Assembly-CSharp.dll`  
Base: `Flockade.FlockadeBlessingBase`  
Modificadores: `public`

Campos relevantes:
- `private _bonus`
- `private static const _CHOICE_AMOUNT_MALUS_SOUND`
- `private _side`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private virtual Flockade.IFlockadeBlessing.OnPlaced(parâmetros: 1)`
- `private virtual Flockade.IFlockadeBlessing.OnRemoved(parâmetros: 3)`

### `Flockade.FlockadePassivelyBonifyChoiceAmountBlessing+<>c__DisplayClass4_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public side`
- `public uiTarget`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <Flockade.IFlockadeBlessing.OnPlaced>b__0(parâmetros: 0)`
- `internal <Flockade.IFlockadeBlessing.OnPlaced>b__1(parâmetros: 0)`

### `Flockade.FlockadePassivelyBonifyChoiceAmountBlessing+Side`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Current`
- `public static const Opposing`
- `public value__`

### `Flockade.FlockadePassiveManager`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `private readonly _choiceAmountBonus`
- `private readonly _choiceAmountBonusQueried`
- `private _isOrderOfDuelsAndBlessingsApplicationReversed`
- `private readonly _orderOfDuelsAndBlessingsApplicationQueried`
- `private readonly _pointsWonInDuelMultiplier`
- `private readonly _pointsWonInDuelMultiplierQueried`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public ApplyBonusToChoicesAmount(parâmetros: 2)`
- `public ApplyMultiplierToPointsWonInDuel(parâmetros: 2)`
- `public Clone(parâmetros: 0)`
- `public GetChoiceAmountBonus(parâmetros: 1)`
- `public GetChoiceAmountBonus(parâmetros: 2)`
- `public GetPointsWonInDuelMultiplier(parâmetros: 1)`
- `public GetPointsWonInDuelMultiplier(parâmetros: 2)`
- `public IsOrderOfDuelsAndBlessingsApplicationReversed(parâmetros: 0)`
- `public IsOrderOfDuelsAndBlessingsApplicationReversed(parâmetros: 1)`
- `public ReverseCurrentOrderOfDuelsAndBlessingsApplication(parâmetros: 0)`
- `public SubscribeToChoiceAmountBonusQueries(parâmetros: 2)`
- `public SubscribeToOrderOfDuelsAndBlessingsApplicationQueries(parâmetros: 1)`
- `public SubscribeToPointsWonInDuelMultiplierQueries(parâmetros: 2)`
- `public UnsubscribeFromChoiceAmountBonusQueries(parâmetros: 2)`
- `public UnsubscribeFromOrderOfDuelsAndBlessingsApplicationQueries(parâmetros: 1)`
- `public UnsubscribeFromPointsWonInDuelMultiplierQueries(parâmetros: 2)`

### `Flockade.FlockadePassiveManager+<>c`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__13_0`
- `public static <>9__15_0`
- `public static <>9__17_0`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <GetChoiceAmountBonus>b__13_0(parâmetros: 1)`
- `internal <GetPointsWonInDuelMultiplier>b__15_0(parâmetros: 1)`
- `internal <IsOrderOfDuelsAndBlessingsApplicationReversed>b__17_0(parâmetros: 1)`

### `Flockade.FlockadePlayer`

Assembly: `Assembly-CSharp.dll`  
Base: `Flockade.FlockadePlayerBase`  
Modificadores: `public`

Campos relevantes:
- `private _avatar`
- `private _highlight`
- `private _idleAnimation`
- `private _loseGameAnimation`
- `private _losePieceOrPointsAnimation`
- `private _loseRoundAnimation`
- `private _playPieceAnimation`
- `private _victorySentence`
- `private _winGameAnimation`
- `private _winPieceOrPointsAnimation`
- `private _winRoundAnimation`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual Animate(parâmetros: 1)`
- `public Configure(parâmetros: 5)`
- `public virtual special-name get_Avatar(parâmetros: 0)`
- `public virtual special-name get_Highlight(parâmetros: 0)`
- `public virtual special-name get_VictorySentence(parâmetros: 0)`
- `protected virtual PlaceGamePiece(parâmetros: 2)`
- `public virtual PrefocusChoice(parâmetros: 1)`
- `protected virtual SelectGamePiece(parâmetros: 1)`
- `protected virtual SetConfirmPhaseControlsVisible(parâmetros: 2)`

### `Flockade.FlockadePlayer+<>c__DisplayClass20_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public choice`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <SelectGamePiece>b__0(parâmetros: 0)`
- `internal <SelectGamePiece>g__Choose|1(parâmetros: 1)`

### `Flockade.FlockadePlayer+<SelectGamePiece>d__20`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`
- `public availableChoices`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `Flockade.FlockadePlayerBase`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public abstract`

Campos relevantes:
- `private <Core>k__BackingField`
- `private <Opponent>k__BackingField`
- `private <PlayerFarming>k__BackingField`
- `protected _bag`
- `private _blessingLinks`
- `private _blessings`
- `private static const _BLESSINGS_CONTAINER`
- `private static const _CANCEL_SELECTION_SOUND`
- `private _canvasGroup`
- `private static const _CONFIRM_PLACEMENT_SOUND`
- `protected _controlPrompts`
- `protected _gameBoard`
- `private static const _HIGHLIGHT_DURATION`
- `private static const _HIGHLIGHT_EASING`
- `private _inactiveOverlay`
- `protected _name`
- `private _nameAnimator`
- `private _originAnchoredPosition`
- `private _parent`
- `private _placingGamePiece`
- `private _pointCounter`
- `private _rectTransform`
- `private _selectedChoice`
- `private _selectedTile`
- `private _shouldTryShiftBlessings`
- `private _targetedTile`
- `private _victoryCounter`

Métodos relevantes:
- `protected special-name .ctor(parâmetros: 0)`
- `public virtual Animate(parâmetros: 1)`
- `protected virtual Awake(parâmetros: 0)`
- `public BindBlessing(parâmetros: 1)`
- `protected Configure(parâmetros: 5)`
- `public Enter(parâmetros: 0)`
- `private Exit(parâmetros: 0)`
- `public GetAcceptButtonDown(parâmetros: 0)`
- `public GetBoundBlessing(parâmetros: 1)`
- `public GetFastForwardButtonHeld(parâmetros: 0)`
- `public GetSkipButtonDown(parâmetros: 0)`
- `public abstract special-name get_Avatar(parâmetros: 0)`
- `public special-name get_CanPerformTurn(parâmetros: 0)`
- `public virtual special-name get_Core(parâmetros: 0)`
- `public abstract special-name get_Highlight(parâmetros: 0)`
- `public special-name get_Name(parâmetros: 0)`
- `public special-name get_Opponent(parâmetros: 0)`
- `public special-name get_PlayerFarming(parâmetros: 0)`
- `public special-name get_Points(parâmetros: 0)`
- `protected special-name get_SelectedTile(parâmetros: 0)`
- `public virtual special-name get_Side(parâmetros: 0)`
- `public special-name get_Victories(parâmetros: 0)`
- `public abstract special-name get_VictorySentence(parâmetros: 0)`
- `public virtual LateConfigure(parâmetros: 1)`
- `protected virtual LateUpdate(parâmetros: 0)`
- `public virtual OnBeforeTurn(parâmetros: 0)`
- `public PlaceGamePiece(parâmetros: 1)`
- `protected abstract PlaceGamePiece(parâmetros: 2)`
- `public abstract PrefocusChoice(parâmetros: 1)`
- `public SelectGamePiece(parâmetros: 0)`
- `protected abstract SelectGamePiece(parâmetros: 1)`
- `protected virtual SetConfirmPhaseControlsVisible(parâmetros: 2)`
- `private SetHighlighted(parâmetros: 1)`
- `public virtual SetTurn(parâmetros: 2)`
- `private special-name set_Core(parâmetros: 1)`
- `public special-name set_Opponent(parâmetros: 1)`
- `private special-name set_PlayerFarming(parâmetros: 1)`
- `protected special-name set_SelectedTile(parâmetros: 1)`
- `private TryShiftBlessings(parâmetros: 0)`
- `public UnbindBlessing(parâmetros: 1)`

### `Flockade.FlockadePointCounter`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private _animationSlot`
- `private static const _BETWEEN_POINTS_APPEARANCE_DISAPPEARANCE_DELAY`
- `private _count`
- `private _countBeforeFreeze`
- `private _frozen`
- `private _layoutGroups`
- `private static const _LEFT_SIDE_POINT_SCORED_SOUND`
- `private _markerGroups`
- `private _rectTransform`
- `private static const _RIGHT_SIDE_POINT_SCORED_SOUND`
- `private readonly _setCountWhileFrozen`
- `private readonly _setNextAsBonusWhileFrozen`
- `private _side`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `protected virtual Awake(parâmetros: 0)`
- `public Configure(parâmetros: 1)`
- `private static EnumerateFromLeftToRight(parâmetros: 3)`
- `private static EnumerateNormally(parâmetros: 3)`
- `public Freeze(parâmetros: 0)`
- `public virtual special-name get_Count(parâmetros: 0)`
- `private PlacePointStrikes(parâmetros: 0)`
- `public SetCount(parâmetros: 3)`
- `private SetCount(parâmetros: 4)`
- `private SetLayoutGroupsEnabled(parâmetros: 1)`
- `public SetNextAsBonus(parâmetros: 2)`
- `public virtual special-name set_Count(parâmetros: 1)`
- `public Unfreeze(parâmetros: 0)`
- `public Wipe(parâmetros: 0)`

### `Flockade.FlockadeStrategy`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract`

Campos relevantes:
- `protected readonly _gameBoard`
- `private _selectedChoice`
- `private _selectedTile`
- `protected readonly _side`

Métodos relevantes:
- `protected special-name .ctor(parâmetros: 2)`
- `public IsApplicable(parâmetros: 1)`
- `protected abstract IsApplicable(parâmetros: 3)`
- `public Place(parâmetros: 1)`
- `public Select(parâmetros: 1)`

### `Flockade.FlockadeTwitch+<Select>d__22`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <coroutine>5__2`
- `public choices`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `Flockade.FlockadeTwitch+<Vote>d__24`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`
- `private <poll>5__2`
- `public choices`
- `public pollType`
- `public promptTerm`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `Flockade.FlockadeUIController`

Assembly: `Assembly-CSharp.dll`  
Base: `Lamb.UI.UIMenuBase`  
Modificadores: `public`

Campos relevantes:
- `private GameCompleted`
- `private GameQuit`
- `private _afterInstructions`
- `private _blackOverlay`
- `private _currentMenu`
- `private _gameScreen`
- `private _instructionsScreen`
- `private _mainMenu`
- `private static const _MAIN_MENU_MUSIC`
- `private static const _MUSIC`
- `private _previousMusic`
- `private _previousMusicBaseId`
- `private readonly _wereNotInteractable`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Quit>b__27_0(parâmetros: 0)`
- `private <Start>b__22_0(parâmetros: 0)`
- `private <Start>b__22_1(parâmetros: 0)`
- `private <Start>b__22_2(parâmetros: 0)`
- `private <Start>b__22_3(parâmetros: 0)`
- `private <Start>b__22_4(parâmetros: 0)`
- `private <Start>g__TransitionToGameScreen|22_5(parâmetros: 0)`
- `public special-name add_GameCompleted(parâmetros: 1)`
- `public special-name add_GameQuit(parâmetros: 1)`
- `public virtual Awake(parâmetros: 0)`
- `private Complete(parâmetros: 1)`
- `protected virtual DoHideAnimation(parâmetros: 0)`
- `protected virtual DoRelease(parâmetros: 0)`
- `protected virtual DoShowAnimation(parâmetros: 0)`
- `public FakeLoss(parâmetros: 0)`
- `public FakeWin(parâmetros: 0)`
- `protected virtual OnHideCompleted(parâmetros: 0)`
- `protected virtual OnPush(parâmetros: 0)`
- `private Quit(parâmetros: 0)`
- `public special-name remove_GameCompleted(parâmetros: 1)`
- `public special-name remove_GameQuit(parâmetros: 1)`
- `public Show(parâmetros: 5)`
- `private Start(parâmetros: 0)`
- `private TransitionTo(parâmetros: 1)`

### `Flockade.FlockadeUIController+AfterInstructionsTransition`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `private sealed`

Campos relevantes:
- `public static const GameScreen`
- `public static const MainMenu`
- `public value__`

### `FlockadeOpponent`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private config`
- `private drawConversation`
- `private firstWinConversation`
- `private loseConversation`
- `private spine`
- `private winConversation`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public special-name get_Config(parâmetros: 0)`
- `public special-name get_DrawConversation(parâmetros: 0)`
- `public special-name get_FirstWinConversation(parâmetros: 0)`
- `public special-name get_LoseConversation(parâmetros: 0)`
- `public special-name get_Spine(parâmetros: 0)`
- `public special-name get_WinConversation(parâmetros: 0)`

### `FollowAsTail`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Angle`
- `private collider2DList`
- `public DamageCollider`
- `public Distance`
- `private EnemyHealth`
- `public FollowObject`
- `private FollowObjectMeshRenderer`
- `private followObjectParentUnit`
- `public Grav`
- `public Gravity`
- `public GravitySpeed`
- `public hasHealth`
- `public health`
- `private isTransformParentChanged`
- `private mainHealth`
- `private meshRenderer`
- `private Offset`
- `private simpleSpineFlash`
- `private _Spine`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private AssignToCorrectParent(parâmetros: 0)`
- `public ForcePosition(parâmetros: 1)`
- `private special-name get_Spine(parâmetros: 0)`
- `private OnCharmed(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnFreezeTime(parâmetros: 0)`
- `private OnIced(parâmetros: 0)`
- `private OnPoisoned(parâmetros: 0)`
- `private OnStasisCleared(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`
- `public UpdatePosition(parâmetros: 0)`

### `Follower`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <Brain>k__BackingField`
- `private <DLCFollowerPets>k__BackingField`
- `private <IgnoreBounds>k__BackingField`
- `private <LockToGround>k__BackingField`
- `private <Outfit>k__BackingField`
- `private <OverridingEmotions>k__BackingField`
- `private <OverridingOutfit>k__BackingField`
- `private <SpeedMultiplier>k__BackingField`
- `private <UseUnscaledTime>k__BackingField`
- `private adorationUI`
- `public AestivationIcon`
- `private Angle`
- `public AnimHoodDown`
- `public AnimHoodUp`
- `public AnimIdle`
- `public AnimPray`
- `public AnimWalking`
- `public AnimWorship`
- `public BlessedTodayIcon`
- `private blessFollowerCoroutine`
- `public BW_Material`
- `private cachedBarkMessage`
- `public CameraBone`
- `public ChainConnection`
- `public static const COMPLAINT_COOLDOWN_GAME_MINUTES`
- `public CompletedQuestIcon`
- `private completedQuestIconTween`
- `public Container`
- `private deathCoroutine`
- `public static const DEFAULT_MAX_SPEED`
- `private delayBetweenPositionUpdateSpread`
- `private static const DELAY_BETWEEN_POSITION_CHECK`
- `public DrowsyIcon`
- `public FollowerRadialProgress`
- `public static Followers`
- `public FollowerWarningIcons`
- `private frameCounter`
- `public Goop`
- `public Head`
- `public Health`
- `public Interaction_FollowerInteraction`
- `public static LastComplaintFromAnyFollowerTime`
- `public OnFollowerBrainAssigned`
- `private timeBetweenEnsuringFollowerIsWithinBounds`
- `public UIFollowerPrayingProgress`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <BecomePossessedIE>b__253_0(parâmetros: 0)`
- `private <BlessFollowerInterruptedCallback>b__212_0(parâmetros: 0)`
- `private <Init>b__109_0(parâmetros: 0)`
- `private <LevelUpRoutine>b__118_0(parâmetros: 0)`
- `private <ShowBarkMessage>b__242_0(parâmetros: 0)`
- `private <ShowCompletedQuestIcon>b__166_0(parâmetros: 0)`
- `private <Update>b__138_0(parâmetros: 0)`
- `private <Update>b__138_1(parâmetros: 0)`
- `private <Update>b__138_2(parâmetros: 0)`
- `private <UpdatePropagandaSpeakersThought>b__151_0(parâmetros: 0)`
- `public AddBathroom(parâmetros: 0)`
- `public AddBodyAnimation(parâmetros: 3)`
- `public AddThought(parâmetros: 1)`
- `public AddTrait(parâmetros: 2)`
- `public ApplyEffect(parâmetros: 4)`
- `public BecomePossessed(parâmetros: 2)`
- `private BecomePossessedIE(parâmetros: 2)`
- `public BlessFollower(parâmetros: 1)`
- `public BlessFollowerIE(parâmetros: 1)`
- `private BlessFollowerInterruptedCallback(parâmetros: 0)`
- `private Brain_OnCursedStateRemoved(parâmetros: 0)`
- `private Brain_OnPleasureAdded(parâmetros: 0)`
- `public ButtonDie(parâmetros: 0)`
- `private CalculateCuddleNormDifference(parâmetros: 0)`
- `private CheckForInteractionWithPlayer(parâmetros: 0)`
- `private CheckForUpdate(parâmetros: 0)`
- `public CheckRole(parâmetros: 0)`
- `public ClearPath(parâmetros: 0)`
- `public CopyFollowerConfigure(parâmetros: 0)`
- `public CreateNewPet(parâmetros: 3)`
- `public CreatePet(parâmetros: 3)`
- `public DebugSkinName(parâmetros: 0)`
- `public Die(parâmetros: 7)`
- `public DieWithAnimation(parâmetros: 7)`
- `public Drop(parâmetros: 0)`
- `public Dropped(parâmetros: 0)`
- `public EndTeleportToTransitionPosition(parâmetros: 1)`
- `private FollowerDieIE(parâmetros: 7)`
- `public special-name get_DLCFollowerPets(parâmetros: 0)`
- `public GiveSinToPlayer(parâmetros: 1)`
- `private GiveSinToPlayerRoutine(parâmetros: 1)`
- `public HideAllFollowerIcons(parâmetros: 0)`
- `private OnFollowerTaskStateChanged(parâmetros: 2)`
- `private OnThoughtModified(parâmetros: 1)`
- `public PlayerGetSoul(parâmetros: 1)`
- `private special-name set_DLCFollowerPets(parâmetros: 1)`
- `public ShowAllFollowerIcons(parâmetros: 1)`
- `private UpdatePropagandaSpeakersThought(parâmetros: 0)`

### `FollowerBrain`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `private <LeftCult>k__BackingField`
- `private <ShouldReconsiderTask>k__BackingField`
- `public static AdorationsAndActions`
- `public static AllBrains`
- `private bathroomOffset`
- `private cachedKitchens`
- `private cachedMeals`
- `private cachedToilets`
- `public static DEBUG_TESTING_POOP_TYPE`
- `public DesiredLocation`
- `public Info`
- `public LeftCultWithReason`
- `private ModifierTotal`
- `private static MultipleSpouseFaith`
- `public OnAdoration`
- `public OnBecomeDissenter`
- `public static OnBrainAdded`
- `public static OnBrainRemoved`
- `private OnCursedStateRemoved`
- `public static OnDwellingAssigned`
- `public static OnDwellingAssignedAwaitClaim`
- `public static OnDwellingCleared`
- `public OnGetXP`
- `public OnNewThought`
- `private OnPleasureAdded`
- `public OnStateChanged`
- `public OnTaskChanged`
- `public PendingTask`
- `public static PleasureAndActions`
- `private ReactionDictionary`
- `private ReturnString`
- `public SpeakersInRange`
- `public Stats`
- `private targetedFollowers`
- `public static readonly TemporaryHats`
- `public TemporaryOutfitStore`
- `private timer`
- `private static _brainsByID`
- `private _currentState`
- `private _currentTask`
- `private _followingPlayer`

Métodos relevantes:
- `public static AddMarriageThoughts(parâmetros: 0)`
- `public AddRandomThoughtFromList(parâmetros: 1)`
- `public AddThought(parâmetros: 2)`
- `public AddThought(parâmetros: 3)`
- `public static AllAvailableFollowerBrains(parâmetros: 0)`
- `public static CanFollowerGiveQuest(parâmetros: 1)`
- `public CanFreeze(parâmetros: 0)`
- `public CanFreezeExcludingScarf(parâmetros: 0)`
- `public CheckForInteraction(parâmetros: 2)`
- `public CheckForInteraction(parâmetros: 2)`
- `public CheckForLambInteraction(parâmetros: 1)`
- `public CheckForLockedFollowerInteraction(parâmetros: 2)`
- `public CheckForSimInteraction(parâmetros: 1)`
- `private CheckNonWinterThoughts(parâmetros: 0)`
- `private CheckWinterThoughts(parâmetros: 0)`
- `public ClearThought(parâmetros: 1)`
- `public GetDwellingAndSlot(parâmetros: 0)`
- `private GetFollowerState(parâmetros: 0)`
- `public GetThought(parâmetros: 1)`
- `public GetThoughtString(parâmetros: 1)`
- `public static GetTopPriorityFollowerTasks(parâmetros: 2)`
- `public static GetTopPriorityFollowerTasks(parâmetros: 2)`
- `public special-name get_FollowingPlayer(parâmetros: 0)`
- `public special-name get_ResourceHarvestingMultiplier(parâmetros: 0)`
- `public special-name get_SavedFollowerTaskDestination(parâmetros: 0)`
- `public special-name get_SavedFollowerTaskLocation(parâmetros: 0)`
- `public special-name get_SavedFollowerTaskType(parâmetros: 0)`
- `public HasThought(parâmetros: 1)`
- `public static RandomAvailableBrainToFreeze(parâmetros: 0)`
- `public RemoveThought(parâmetros: 2)`
- `public static SetFollowerCostume(parâmetros: 5)`
- `public static SetFollowerCostume(parâmetros: 12)`
- `public special-name set_FollowingPlayer(parâmetros: 1)`
- `public special-name set_SavedFollowerTaskDestination(parâmetros: 1)`
- `public special-name set_SavedFollowerTaskLocation(parâmetros: 1)`
- `public special-name set_SavedFollowerTaskType(parâmetros: 1)`
- `public ThoughtExists(parâmetros: 1)`
- `public ThoughtGroupExists(parâmetros: 1)`
- `public static UpdateInactiveFollowersThought(parâmetros: 1)`
- `private UpdateThoughts(parâmetros: 0)`

### `FollowerMinibossIntro`

Assembly: `Assembly-CSharp.dll`  
Base: `BossIntro`  
Modificadores: `public`

Campos relevantes:
- `private afterMathConversation`
- `private idleAnimation`
- `private jumpAnimation`
- `private jumpCurve`
- `private jumpEndAnimation`
- `private runAnimation`
- `private _attackAI`
- `private _followerAI`
- `private _lastScientistMovePosition`
- `private _scientistHealth`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <PlayAfterMathConversation>b__13_0(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `public JumpTo(parâmetros: 1)`
- `public MoveTo(parâmetros: 3)`
- `private PlayAfterMathConversation(parâmetros: 0)`
- `public virtual PlayRoutine(parâmetros: 1)`
- `private StartFight(parâmetros: 0)`

### `FollowerMinibossIntro+<PlayAfterMathConversation>d__13`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `FollowerOutfitCustomTarget`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Activating`
- `private c`
- `private Callback`
- `private DrawnCard`
- `private static const Path`
- `private pFarming`
- `public PickedOutfit`
- `public SpriteRenderer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Play>b__11_0(parâmetros: 0)`
- `private BackToIdle(parâmetros: 0)`
- `private BackToIdleRoutine(parâmetros: 0)`
- `public static Create(parâmetros: 5)`
- `public static Create(parâmetros: 6)`
- `private DelayEffectsRoutine(parâmetros: 0)`
- `private special-name get_state(parâmetros: 0)`
- `private OpenMenu(parâmetros: 0)`
- `public Play(parâmetros: 4)`

### `FollowerRecruit`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `private <MovePlayer>k__BackingField`
- `private <PlayConvo>k__BackingField`
- `private <PlaySpawnAnim>k__BackingField`
- `private Activating`
- `public CameraBone`
- `private dString`
- `public Follower`
- `public FollowerInteraction`
- `public FollowerRoleMenu`
- `private FollowersTurnedOff`
- `public LightingSettings`
- `public Menu`
- `public MenuRecruit`
- `public OnCharacterSetupCallback`
- `public static OnFollowerRecruited`
- `public static OnNewRecruit`
- `public static OnRecruitFinalised`
- `public overrideLightingProperties`
- `private portalSpine`
- `public RecruitOnComplete`
- `public SacrificeSting`
- `private skeletonAnimationLODManager`
- `private spawnedEgg`
- `public StatueCallback`
- `private static const triggerDistance`
- `public triggered`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <CompleteCallBack>b__47_0(parâmetros: 0)`
- `private <CompleteCallBack>b__47_1(parâmetros: 0)`
- `private <SimpleNewRecruitRoutine>b__51_0(parâmetros: 0)`
- `private <SimpleNewRecruitRoutine>b__51_1(parâmetros: 0)`
- `private <SimpleNewRecruitRoutine>b__51_2(parâmetros: 0)`
- `private <SpawnAnim>b__31_0(parâmetros: 0)`
- `private <SpawnAnim>b__31_1(parâmetros: 1)`
- `private CallbackClose(parâmetros: 0)`
- `private CallbackSacrifice(parâmetros: 0)`
- `private CharacterSetupCallback(parâmetros: 0)`
- `private CompleteCallBack(parâmetros: 2)`
- `private CompleteSacrifice(parâmetros: 0)`
- `public ContinueRecruit(parâmetros: 0)`
- `private ContinueRecruitRoutine(parâmetros: 0)`
- `private ContinueSacrifice(parâmetros: 0)`
- `private DelayedInteractable(parâmetros: 0)`
- `public DoRecruit(parâmetros: 3)`
- `private FollowerEvent(parâmetros: 2)`
- `private FrameDelay(parâmetros: 1)`
- `public virtual GetLabel(parâmetros: 0)`
- `public virtual GetSecondaryLabel(parâmetros: 0)`
- `public special-name get_MovePlayer(parâmetros: 0)`
- `public special-name get_PlayConvo(parâmetros: 0)`
- `public special-name get_PlaySpawnAnim(parâmetros: 0)`
- `private GiveExecutionerObjective(parâmetros: 0)`
- `public InstantRecruit(parâmetros: 1)`
- `private InstantRecruitRoutine(parâmetros: 1)`
- `public ManualTriggerAnimateIn(parâmetros: 0)`
- `protected virtual OnDisable(parâmetros: 0)`
- `protected virtual OnEnable(parâmetros: 0)`
- `public virtual OnInteract(parâmetros: 1)`
- `private OnRecruitFinished(parâmetros: 0)`
- `public virtual OnSecondaryInteract(parâmetros: 1)`
- `public special-name set_MovePlayer(parâmetros: 1)`
- `public special-name set_PlayConvo(parâmetros: 1)`
- `public special-name set_PlaySpawnAnim(parâmetros: 1)`
- `private ShowPortal(parâmetros: 0)`
- `private SimpleNewRecruitRoutine(parâmetros: 1)`
- `public SpawnAnim(parâmetros: 1)`

### `FollowerRecruit+<>c__DisplayClass51_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public indoctrinationMenuInstance`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <SimpleNewRecruitRoutine>b__3(parâmetros: 0)`

### `FollowerSkinCustomTarget`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Activating`
- `private c`
- `private Callback`
- `private DrawnCard`
- `public FollowerSkinForceSelection`
- `private FollowerSkinsAvailable`
- `public Menu`
- `private static const Path`
- `private pFarming`
- `public PickedSkin`
- `public Spine`
- `public SpriteRenderer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Play>b__15_0(parâmetros: 0)`
- `private BackToIdle(parâmetros: 0)`
- `private BackToIdleRoutine(parâmetros: 0)`
- `public static Create(parâmetros: 5)`
- `public static Create(parâmetros: 6)`
- `private DelayEffectsRoutine(parâmetros: 0)`
- `private special-name get_state(parâmetros: 0)`
- `private OpenMenu(parâmetros: 0)`
- `public Play(parâmetros: 4)`


## followers

Termos: `follower`, `cultist`, `bless`, `inspire`, `intimidate`, `thought`, `mind`, `confess`, `loyal`, `interaction`, `interactor`

### `AccessibilityManager`

Assembly: `Assembly-CSharp.dll`  
Base: `<type-specification>`  
Modificadores: `public`

Campos relevantes:
- `private <ColorblindMode>k__BackingField`
- `private static const kDitheringFadeDistance`
- `public static const kMaxDitheringFadeDistance`
- `public static const kMinDitheringFadeDistance`
- `public static const KTextScaleMax`
- `public static const kTextScaleMin`
- `public static const kWorldTimeScaleMax`
- `public static const kWorldTimeScaleMin`
- `public OnAutoCookChanged`
- `public OnAutoCraftChanged`
- `public OnBuildModeFilterChanged`
- `public OnCameraParticlesChanged`
- `public OnColorblindModeChanged`
- `public OnDyslexicFontValueChanged`
- `public OnHighContrastTextChanged`
- `public OnHoldActionToggleChanged`
- `public OnRemoveTextStylingChanged`
- `public OnRomanNumeralsChanged`
- `public OnStopTimeInCrusadeChanged`
- `public OnTextScaleChanged`
- `public OnWeatherScreenTintChanged`
- `public OnWorldTimeScaleChanged`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public DispatchAll(parâmetros: 0)`
- `public special-name get_AllColorblindModes(parâmetros: 0)`
- `public special-name get_ColorblindMode(parâmetros: 0)`
- `public SetCameraParticles(parâmetros: 1)`
- `public SetColorblindMode(parâmetros: 1)`
- `public SetHighContrastText(parâmetros: 1)`
- `public SetWeatherScreenTint(parâmetros: 1)`
- `private special-name set_ColorblindMode(parâmetros: 1)`
- `public UpdateAutoCook(parâmetros: 1)`
- `public UpdateAutoCraft(parâmetros: 1)`
- `public UpdateBuildModeFilter(parâmetros: 1)`
- `public static UpdateDitheringFadeDistance(parâmetros: 1)`
- `public UpdateDyslexicFontSetting(parâmetros: 1)`
- `public UpdateHoldActionsToggle(parâmetros: 1)`
- `public UpdateLightingEffectsSetting(parâmetros: 1)`
- `public UpdateRemoveTextStyling(parâmetros: 1)`
- `public UpdateRomanNumerals(parâmetros: 1)`
- `public UpdateStopTimeInCrusades(parâmetros: 1)`
- `public UpdateTextScale(parâmetros: 1)`
- `public static UpdateTextStyling(parâmetros: 0)`
- `public UpdateWorldTimeScale(parâmetros: 1)`

### `AchievementsWrapper+Tags`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Campos relevantes:
- `public static readonly ALL_DEPOSITFOLLOWER`
- `public static readonly ALL_FLOCKADE`
- `public static readonly ALL_LEGENDARY_WEAPONS`
- `public static readonly BEAT_EXECUTIONER`
- `public static readonly BEAT_WOLF`
- `public static readonly BEAT_YNGYA`
- `public static readonly BEAT_YNGYA_NOATTACK`
- `public static readonly INDOCTRINATE_MIDAS`
- `public static readonly RATAU_END`
- `public static readonly WOOLHAVEN_COMPLETE`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`

### `AddOutline`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public interaction`
- `public Layer`
- `protected Outliner`
- `public OutlineTarget`
- `private removed`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Highlighted(parâmetros: 0)`
- `private HighlightedRemoved(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`

### `Alerts`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public CharacterSkinAlerts`
- `public ClothingAlerts`
- `public ClothingAssignAlerts`
- `public ClothingCustomiseAlerts`
- `public Curses`
- `public Doctrine`
- `public FlockadePieceAlerts`
- `public FollowerInteractions`
- `public GalleryAlerts`
- `public Inventory`
- `public Locations`
- `public LoreAlerts`
- `public Recipes`
- `public RelicAlerts`
- `public Rituals`
- `public RunTarotCardAlerts`
- `public Structures`
- `public TarotCardAlerts`
- `public TraitManipulatorAlerts`
- `public Tutorial`
- `public Upgrades`
- `public Weapons`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`

### `AnimalInteractionModel`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static AreYouSureCommands(parâmetros: 0)`
- `public static AreYouSureNo(parâmetros: 0)`
- `public static AreYouSureYes(parâmetros: 0)`
- `public static Ascend(parâmetros: 0)`
- `public static Calm(parâmetros: 0)`
- `public static Clean(parâmetros: 0)`
- `public static EatSomething(parâmetros: 1)`
- `public static FeedBeetroot(parâmetros: 1)`
- `public static FeedBerry(parâmetros: 1)`
- `public static FeedCauliflower(parâmetros: 1)`
- `public static FeedChilli(parâmetros: 1)`
- `public static FeedFish(parâmetros: 1)`
- `public static FeedFishBig(parâmetros: 1)`
- `public static FeedFishBlowfish(parâmetros: 1)`
- `public static FeedFishCatfish(parâmetros: 1)`
- `public static FeedFishCod(parâmetros: 1)`
- `public static FeedFishCrab(parâmetros: 1)`
- `public static FeedFishLobster(parâmetros: 1)`
- `public static FeedFishOctopus(parâmetros: 1)`
- `public static FeedFishPike(parâmetros: 1)`
- `public static FeedFishSmall(parâmetros: 1)`
- `public static FeedFishSquid(parâmetros: 1)`
- `public static FeedFishSwordfish(parâmetros: 1)`
- `public static FeedFlowerRed(parâmetros: 1)`
- `public static FeedFollowerMeat(parâmetros: 1)`
- `public static FeedGrapes(parâmetros: 1)`
- `public static FeedGrass(parâmetros: 1)`
- `public static FeedHops(parâmetros: 1)`
- `public static FeedMeat(parâmetros: 1)`
- `public static FeedMeatMorsel(parâmetros: 1)`
- `public static FeedMushroom(parâmetros: 1)`
- `public static FeedPoop(parâmetros: 1)`
- `public static FeedPumpkin(parâmetros: 1)`
- `public static FeedYolk(parâmetros: 1)`
- `public static FollowPlayer(parâmetros: 0)`
- `public static Harvest(parâmetros: 0)`
- `public static Heal(parâmetros: 1)`
- `public static Interact(parâmetros: 0)`
- `public static Kill(parâmetros: 0)`
- `public static MilkAnimal(parâmetros: 0)`
- `public static StopFollowingPlayer(parâmetros: 0)`

### `AnimalInteractionModel+AnimalCommandItem`

Assembly: `Assembly-CSharp.dll`  
Base: `Lamb.UI.FollowerInteractionWheel.CommandItem`  
Modificadores: `public`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetDescription(parâmetros: 1)`
- `public virtual GetLockedDescription(parâmetros: 1)`
- `public virtual GetTitle(parâmetros: 1)`
- `public virtual IsAvailable(parâmetros: 1)`

### `AnimalInteractionModel+AscendItem`

Assembly: `Assembly-CSharp.dll`  
Base: `AnimalInteractionModel+AnimalCommandItem`  
Modificadores: `public`

Campos relevantes:
- `public static MULTIPLIER`
- `public static MULTIPLIER_RESOURCES`
- `public static REQUIRED_LEVEL`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetDescription(parâmetros: 1)`
- `public virtual GetLockedDescription(parâmetros: 1)`
- `public virtual IsAvailable(parâmetros: 1)`

### `AnimalInteractionModel+CalmItem`

Assembly: `Assembly-CSharp.dll`  
Base: `AnimalInteractionModel+AnimalCommandItem`  
Modificadores: `private`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetDescription(parâmetros: 1)`
- `public virtual GetLockedDescription(parâmetros: 1)`
- `public virtual IsAvailable(parâmetros: 1)`

### `AnimalInteractionModel+FeedItem`

Assembly: `Assembly-CSharp.dll`  
Base: `AnimalInteractionModel+AnimalCommandItem`  
Modificadores: `public`

Campos relevantes:
- `public FoodType`
- `public IsFavouriteFood`
- `public IsFavouriteFoodRevealed`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetDescription(parâmetros: 1)`
- `public virtual GetLockedDescription(parâmetros: 1)`
- `public virtual GetSubIcon(parâmetros: 0)`
- `public virtual GetTitle(parâmetros: 1)`
- `public virtual IsAvailable(parâmetros: 1)`

### `AnimalInteractionModel+FollowPlayerItem`

Assembly: `Assembly-CSharp.dll`  
Base: `AnimalInteractionModel+AnimalCommandItem`  
Modificadores: `public`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual IsAvailable(parâmetros: 1)`

### `AnimalInteractionModel+HarvestItem`

Assembly: `Assembly-CSharp.dll`  
Base: `AnimalInteractionModel+AnimalCommandItem`  
Modificadores: `private`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetDescription(parâmetros: 1)`
- `public virtual GetLockedDescription(parâmetros: 1)`
- `public virtual GetTitle(parâmetros: 1)`
- `public virtual IsAvailable(parâmetros: 1)`

### `AnimalInteractionModel+HealItem`

Assembly: `Assembly-CSharp.dll`  
Base: `AnimalInteractionModel+RequiresResourceItem`  
Modificadores: `private`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetDescription(parâmetros: 1)`
- `public virtual GetLockedDescription(parâmetros: 1)`
- `public virtual GetTitle(parâmetros: 1)`

### `AnimalInteractionModel+MilkItem`

Assembly: `Assembly-CSharp.dll`  
Base: `AnimalInteractionModel+AnimalCommandItem`  
Modificadores: `private`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetDescription(parâmetros: 1)`
- `public virtual GetLockedDescription(parâmetros: 1)`
- `public virtual IsAvailable(parâmetros: 1)`

### `AnimalInteractionModel+PetItem`

Assembly: `Assembly-CSharp.dll`  
Base: `AnimalInteractionModel+AnimalCommandItem`  
Modificadores: `public`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual IsAvailable(parâmetros: 1)`

### `AnimalInteractionModel+RequiresResourceItem`

Assembly: `Assembly-CSharp.dll`  
Base: `AnimalInteractionModel+AnimalCommandItem`  
Modificadores: `private`

Campos relevantes:
- `public Count`
- `public Resource`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetDescription(parâmetros: 1)`
- `public virtual GetLockedDescription(parâmetros: 1)`
- `public virtual IsAvailable(parâmetros: 1)`

### `AnimalInteractionModel+RideItem`

Assembly: `Assembly-CSharp.dll`  
Base: `AnimalInteractionModel+AnimalCommandItem`  
Modificadores: `public`

Campos relevantes:
- `public static REQUIRED_LEVEL`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetLockedDescription(parâmetros: 1)`
- `public virtual IsAvailable(parâmetros: 1)`

### `AnimalInteractionModel+SacrificeItem`

Assembly: `Assembly-CSharp.dll`  
Base: `AnimalInteractionModel+AnimalCommandItem`  
Modificadores: `private`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetDescription(parâmetros: 1)`

### `AnimalInteractionModel+SlaughterItem`

Assembly: `Assembly-CSharp.dll`  
Base: `AnimalInteractionModel+AnimalCommandItem`  
Modificadores: `private`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetDescription(parâmetros: 1)`

### `AnimalInteractionModel+StopFollowingPlayerItem`

Assembly: `Assembly-CSharp.dll`  
Base: `AnimalInteractionModel+AnimalCommandItem`  
Modificadores: `public`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual IsAvailable(parâmetros: 1)`

### `AudioManager`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private activeLoops`
- `private AtmosInstance`
- `private buildMenuSnapshot`
- `private cachedLoops`
- `private cachedLoopsCounter`
- `private currentMusicInstance`
- `private fmodBanksLoaded`
- `public footstepOverride`
- `private FreezeTimeSFXBus`
- `private gameManager`
- `private InstanceList`
- `private invalidEventInstance`
- `private listener`
- `private listenerPosBetweenCameraAndTarget`
- `private masterBusVolumeSnapshot`
- `private musicBusVolumeSnapshot`
- `public OnCreateLoop`
- `private oneShotCleanupCallback`
- `private oneShotEventInstances`
- `public OnReleaseLoop`
- `public playerFootstepOverride`
- `private queuedMusicPath`
- `private SetFilter`
- `private sfxBusVolumeSnapshot`
- `private SFXPauseBus`
- `private StingersPauseBus`
- `private voBusVolumeSnapshot`
- `private VOPauseBus`
- `private static _instance`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public AdjustAtmosParameter(parâmetros: 2)`
- `private Awake(parâmetros: 0)`
- `public CreateLoop(parâmetros: 3)`
- `public CreateLoop(parâmetros: 4)`
- `private CreateLoopInternal(parâmetros: 2)`
- `public CurrentEventInstanceIsPlaying(parâmetros: 1)`
- `public CurrentEventInstanceIsPlayingPath(parâmetros: 2)`
- `public CurrentEventIsPlaying(parâmetros: 1)`
- `public GetEventInstanceParameter(parâmetros: 2)`
- `public GetGroundType(parâmetros: 1)`
- `public GetVOBusVolume(parâmetros: 0)`
- `public special-name get_CurrentMusicInstance(parâmetros: 0)`
- `public static special-name get_Instance(parâmetros: 0)`
- `public special-name get_Listener(parâmetros: 0)`
- `public IsEventInstancePlaying(parâmetros: 1)`
- `public IsInstanceInActiveLoops(parâmetros: 1)`
- `public IsSoundPathValid(parâmetros: 1)`
- `private OnDisable(parâmetros: 0)`
- `private OneShotDelayed(parâmetros: 2)`
- `private OneShotDelayedTransform(parâmetros: 3)`
- `private static OneShotInstanceCleanup(parâmetros: 3)`
- `public PauseActiveLoops(parâmetros: 0)`
- `public PauseActiveLoopsAndSFX(parâmetros: 0)`
- `public PauseForFreezeTime(parâmetros: 0)`
- `private PauseSFXVOBusses(parâmetros: 0)`
- `public PlayAtmos(parâmetros: 1)`
- `public PlayCurrentAtmos(parâmetros: 0)`
- `public PlayFootstep(parâmetros: 1)`
- `public PlayFootstepPlayer(parâmetros: 1)`
- `public PlayLoop(parâmetros: 1)`
- `public PlayMusic(parâmetros: 2)`
- `public PlayOneShot(parâmetros: 1)`
- `public PlayOneShot(parâmetros: 2)`
- `public PlayOneShotAndSetParametersValue(parâmetros: 6)`
- `public PlayOneShotAndSetParametersValue(parâmetros: 7)`
- `public PlayOneShotAndSetParametersValue(parâmetros: 9)`
- `public PlayOneShotAndSetParameterValue(parâmetros: 4)`
- `public ResumeForFreezeTime(parâmetros: 0)`
- `public SetFollowersDance(parâmetros: 1)`
- `public SetFollowersSing(parâmetros: 1)`

### `BaseGoopDoor`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `private static <LockDoor>k__BackingField`
- `public Animator`
- `public BlockingCollider`
- `public static DLCDoor`
- `private doorLockedLabel`
- `private static doors`
- `private static doorUpContributors`
- `public IsDLCDoor`
- `public IsMainDoor`
- `public static IsOpen`
- `public IsWoolhavenDoor`
- `public static MainDoor`
- `private revealed`
- `public SimpleSetCamera`
- `private sIndoctrinateFollower`
- `private unlocked`
- `public static WoolhavenDoor`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `public static BlockGoopDoor(parâmetros: 1)`
- `public CanWoolhavenDoorOpen(parâmetros: 0)`
- `public CheckWoolhavenDoor(parâmetros: 0)`
- `public static DoorDown(parâmetros: 1)`
- `public static DoorUp(parâmetros: 2)`
- `public virtual EndIndicateHighlighted(parâmetros: 1)`
- `public virtual GetLabel(parâmetros: 0)`
- `public static special-name get_LockDoor(parâmetros: 0)`
- `public special-name get_woolhavenFollowerCountRequirement(parâmetros: 0)`
- `public virtual IndicateHighlighted(parâmetros: 1)`
- `private IsPlayerGameObject(parâmetros: 1)`
- `protected virtual OnDestroy(parâmetros: 0)`
- `protected virtual OnDisable(parâmetros: 0)`
- `public virtual OnDisableInteraction(parâmetros: 0)`
- `protected virtual OnEnable(parâmetros: 0)`
- `public virtual OnEnableInteraction(parâmetros: 0)`
- `private OnNewRecruit(parâmetros: 0)`
- `private OnTriggerEnter2D(parâmetros: 1)`
- `public PlayOpenDoorSequence(parâmetros: 1)`
- `private PlayOpenDoorSequenceRoutine(parâmetros: 1)`
- `public SetDoorUp(parâmetros: 1)`
- `public SetReveal(parâmetros: 1)`
- `public static special-name set_LockDoor(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `public static UnblockGoopDoor(parâmetros: 0)`
- `public virtual UpdateLocalisation(parâmetros: 0)`

### `BeholderEye`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `private BookTargetPosition`
- `private Delay`
- `public Image`
- `public static Instance`
- `private LabelName`
- `public Particles`
- `private Timer`
- `public type`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private DelayDoTween(parâmetros: 0)`
- `public virtual GetLabel(parâmetros: 0)`
- `public virtual OnDisableInteraction(parâmetros: 0)`
- `public virtual OnEnableInteraction(parâmetros: 0)`
- `public virtual OnInteract(parâmetros: 1)`
- `private PlayerPickUpBook(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `protected virtual Update(parâmetros: 0)`
- `public virtual UpdateLocalisation(parâmetros: 0)`

### `BellTower`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `private availableObject`
- `public Bell`
- `public BellBottom`
- `private BellSpeed`
- `public Elastic`
- `public Friction`
- `private health`
- `public ImpactForce`
- `private interactableTerm`
- `private isPub`
- `private nonInteractableTerm`
- `public OnHitCallback`
- `private zRotation`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetLabel(parâmetros: 0)`
- `public virtual OnInteract(parâmetros: 1)`
- `protected virtual Update(parâmetros: 0)`

### `BiomeBaseManager`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <SpawnExistingRecruits>k__BackingField`
- `private animals`
- `private baseAtmosPath`
- `private baseNightAtmosPath`
- `private biomeAtmosInstance`
- `private cachedColliderPoints`
- `public Church`
- `private createdLoop`
- `private static readonly DepthThreshold`
- `public DLC_ShrineRoom`
- `public DLC_ShrineRoomEntrance`
- `public DLC_ShrineRoomPosition`
- `public DoorRoom`
- `public static EnterTemple`
- `public static HasLoadedData`
- `private iceOverlayLoopingSFX`
- `private iceShown`
- `private iceTween`
- `public LightingSettings`
- `public LoadData`
- `public Lumberjack`
- `public NorthBase`
- `public OnNewRecruitRevealed`
- `public overrideLightingProperties`
- `public PlayerGreetLocation`
- `public PlayerReturnFromDoorRoomLocation`
- `public PlayerReturnFromEndlessLocation`
- `public PlayerSpawnLocation`
- `public recruitParticles`
- `public RecruitSpawnLocation`
- `public Room`
- `public RunResults`
- `public SouthBase`
- `public static SpawnedAnimalIDs`
- `public SpiderShop`
- `public static Testing`
- `private tweening`
- `public static WalkedBack`
- `private wasNight`
- `private wolvesSucceeded`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <Update>b__62_11(parâmetros: 0)`
- `private <Update>b__62_15(parâmetros: 0)`
- `private <Update>b__62_3(parâmetros: 0)`
- `private <Update>b__62_7(parâmetros: 0)`
- `public ActivateChurch(parâmetros: 0)`
- `public ActivateChurch(parâmetros: 1)`
- `public ActivateDLCShrineRoom(parâmetros: 0)`
- `public ActivateDoorRoom(parâmetros: 0)`
- `public ActivateRoom(parâmetros: 1)`
- `public AddSpyFollower(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private BeatenLeaderIE(parâmetros: 0)`
- `public BeatenLeaderRoutine(parâmetros: 0)`
- `public BtnCreateFollower(parâmetros: 0)`
- `public BtnCreateRecruit(parâmetros: 0)`
- `public BtnFakeRunBerries(parâmetros: 0)`
- `public BtnFakeRunLog(parâmetros: 0)`
- `public BtnNextDay(parâmetros: 0)`
- `public BtnReset(parâmetros: 0)`
- `private CheckMusic(parâmetros: 0)`
- `public CombineDLCRoomColliders(parâmetros: 0)`
- `private EndConversationZoom(parâmetros: 0)`
- `private FrameDelayCallback(parâmetros: 1)`
- `private GetAddressable(parâmetros: 1)`
- `public GetCirclePosition(parâmetros: 2)`
- `private static GetEvenlyDistributedPositions(parâmetros: 3)`
- `private GetNextSpawnPosition(parâmetros: 2)`
- `private GetRandomSpawnPosition(parâmetros: 1)`
- `public special-name get_BiomeAtmosPath(parâmetros: 0)`
- `public special-name get_CachedColliderPoints(parâmetros: 0)`
- `public static special-name get_Instance(parâmetros: 0)`
- `public special-name get_IsInTemple(parâmetros: 0)`
- `public special-name get_NightBiomeAtmosPath(parâmetros: 0)`
- `public special-name get_SpawnExistingRecruits(parâmetros: 0)`
- `public InitMusic(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private PlacePlayer(parâmetros: 0)`
- `private RefreshCoopBlockers(parâmetros: 0)`
- `private WaitForPlayerToBeReady(parâmetros: 1)`

### `BiomeBaseManager+<>c__DisplayClass89_1`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public CS$<>8__locals1`
- `public follower`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <UpgradeBaseRoutine>b__2(parâmetros: 0)`

### `BiomeBaseManager+<BeatenLeaderIE>d__91`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <availableFollowers>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BiomeBaseManager+<UpgradeBaseRoutine>d__89`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <>8__1`
- `private <followers>5__4`
- `private <shrineBrain>5__2`
- `private <shrinePosition>5__3`
- `public upgradeType`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BiomeConstants`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private amp`
- `public amplifyPostEffect`
- `public BlackHeartDamageIcon`
- `public blackSoulPrefab`
- `public BlockImpact`
- `public BlockImpactElectric`
- `public BlockImpactShield`
- `public BloodImpactPrefab`
- `public BloodSplatterGround`
- `private BloodSplatterGroundParticlesInitSize`
- `public bloom`
- `public burnAllSequenceData`
- `private burnVFX`
- `public charmAllSequenceData`
- `public chromaticAbberration`
- `public ChromaticAberrationDefaultValue`
- `public ColorBlindLUT`
- `public ConfettiVFX`
- `private coOpSpawnScreenEffect`
- `public craterVFX`
- `public DamageTextIcon`
- `public dawnColor`
- `public dayColor`
- `public DeadBodyExplodeVFX`
- `public defaultScale`
- `public depthoffield`
- `public DepthOfFieldDefaultLength`
- `private depthOfFieldRoutine`
- `public desaturateStencil`
- `public DisplacementPrefab`
- `public DungeonChallengeRatoo`
- `public duskColor`
- `private dustCloudParticles`
- `private dustCloudParticlesInitLifetime`
- `private dustCloudParticlesInitSize`
- `private DustCloudParticlesParams`
- `public EmitGroundSmashVFX`
- `private EmitGroundSmashVFXInitSize`
- `private emitParams`
- `public EmitRotRubbleHitFX`
- `public freezeAllSequenceData`
- `public freezeTimeSequenceData`
- `public interactionSmokeVFX`
- `private lastPlayerPosition`
- `public PlayerHitCritical`
- `public PlayerHitImpactPrefabDown`
- `public PlayerHitImpactPrefabDownRight`
- `public PlayerHitImpactPrefabUp`
- `public PlayerHitImpactPrefab_Ice`
- `public PlayerHitImpactPrefab_Poison`
- `public steppingInWaterParticles`
- `public UIDisplayCoop`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private BiomeGenerator_OnBiomeChangeRoom(parâmetros: 0)`
- `public BurnAllEnemies(parâmetros: 2)`
- `public CharmAllEnemies(parâmetros: 0)`
- `private ChromaticAbberationRoutine(parâmetros: 3)`
- `public ChromaticAbberationTween(parâmetros: 3)`
- `public CoOpScreenEffect(parâmetros: 0)`
- `public CreateBossPools(parâmetros: 0)`
- `public CreatePools(parâmetros: 0)`
- `private DelayedCallback(parâmetros: 2)`
- `private DepthOfFieldRoutine(parâmetros: 3)`
- `public DepthOfFieldTween(parâmetros: 5)`
- `public DesaturationStencil(parâmetros: 5)`
- `private DesaturationStencilRoutine(parâmetros: 5)`
- `public DesaturationStencilTween(parâmetros: 5)`
- `public DisableIndicators(parâmetros: 0)`
- `public EmitBlockElectricImpact(parâmetros: 4)`
- `public EmitBlockImpact(parâmetros: 4)`
- `public EmitBloodDieEffect(parâmetros: 3)`
- `public EmitBloodImpact(parâmetros: 5)`
- `public EmitBloodSplatter(parâmetros: 3)`
- `public EmitBloodSplatterGroundParticles(parâmetros: 5)`
- `public EmitBurnVFX(parâmetros: 1)`
- `public EmitConfettiVFX(parâmetros: 1)`
- `public EmitDeadBodyExplodeVFX(parâmetros: 1)`
- `public EmitDisplacementEffect(parâmetros: 1)`
- `public EmitDisplacementEffectScale(parâmetros: 2)`
- `public EmitDustCloudParticles(parâmetros: 4)`
- `public EmitFootprintsParticles(parâmetros: 3)`
- `public EmitGhostTwirlAttack(parâmetros: 2)`
- `public EmitGroundSmashVFXParticles(parâmetros: 2)`
- `public EmitHammerEffects(parâmetros: 3)`
- `public EmitHammerEffects(parâmetros: 7)`
- `public EmitHammerEffectsInstantiated(parâmetros: 8)`
- `public EmitHeartPickUpVFX(parâmetros: 5)`
- `public EmitHitFX_BlockedRedSmall(parâmetros: 3)`
- `public EmitHitImpactEffect(parâmetros: 3)`
- `public EmitHitVFX(parâmetros: 3)`
- `public EmitHitVFXSoul(parâmetros: 2)`
- `public EmitLightningStrike(parâmetros: 1)`
- `public EmitSmokeInteractionVFX(parâmetros: 2)`
- `public EmitSmokeInteractionVFXForDuration(parâmetros: 4)`
- `public EmitSteppingInWaterParticles(parâmetros: 2)`
- `public FreezeAllEnemies(parâmetros: 1)`
- `public FreezeAllEnemiesInstant(parâmetros: 1)`
- `public FreezeTime(parâmetros: 0)`
- `public PlayerEmitHitCriticalImpactEffect(parâmetros: 5)`
- `public PlayerEmitHitImpactEffect(parâmetros: 7)`
- `public ShakeCamera(parâmetros: 0)`
- `private SmokeInteractionVFXRoutine(parâmetros: 4)`

### `BiomeConstants+<>c__DisplayClass239_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public freezePoisonAllSequence`
- `public maxDuration`
- `public minDuration`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <BurnAllEnemies>b__1(parâmetros: 0)`
- `internal <BurnAllEnemies>g__DoBurnAll|0(parâmetros: 2)`

### `BiomeConstants+<SmokeInteractionVFXRoutine>d__180`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <elapsed>5__2`
- `public duration`
- `public interval`
- `public position`
- `public scale`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BlizzardMonster`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private followerBones`
- `private lightOverride`
- `private snowmen`
- `private static const SNOWMEN_REQUIRED`
- `private spine`
- `private targetDistanceOffset`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public Configure(parâmetros: 3)`
- `private DestroyStructuresIE(parâmetros: 1)`
- `private EnterMonsterSequence(parâmetros: 3)`
- `private ExitMonsterSequence(parâmetros: 2)`
- `private static FadeIn(parâmetros: 0)`
- `private static FadeOut(parâmetros: 0)`
- `private FadeRedAway(parâmetros: 0)`
- `private FadeRedIn(parâmetros: 0)`
- `private HitPlayerIE(parâmetros: 0)`
- `private KillAnimalsIE(parâmetros: 1)`
- `private KillFollowersIE(parâmetros: 1)`
- `private PerformSequence(parâmetros: 3)`
- `private SecretIE(parâmetros: 3)`
- `private SpawnSnowmenIE(parâmetros: 3)`
- `private TakeDevotionIE(parâmetros: 0)`

### `BlizzardMonster+<KillFollowersIE>d__10`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>7__wrap1`
- `private <follower>5__3`
- `public info`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private <>m__Finally1(parâmetros: 0)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BlizzardMonster+<PerformSequence>d__8`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>7__wrap3`
- `private <>8__1`
- `private <availableFollowers>5__3`
- `private <pos>5__2`
- `private <structureBrain>5__5`
- `public callback`
- `public info`
- `public success`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private <>m__Finally1(parâmetros: 0)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BlizzardMonster+<SecretIE>d__20`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <centerPoint>5__5`
- `private <moveDuration>5__4`
- `private <pos>5__6`
- `private <resurrectingFollower>5__2`
- `private <revivedFollower>5__3`
- `private <targetPos>5__7`
- `public availableFollowers`
- `public callback`
- `public spawnPosition`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BlizzardMonster+<SpawnSnowmenIE>d__21`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <revivedFollower>5__2`
- `public duration`
- `public spawnPosition`
- `public targetPosition`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BlizzardMonster+Params`

Assembly: `Assembly-CSharp.dll`  
Base: `System.ValueType`  
Modificadores: `public sealed`

Campos relevantes:
- `public AnimalsToKill`
- `public FollowersToKill`
- `public HitPlayer`
- `public StructuresToBreak`
- `public TakeDevotion`

### `BloodStoneStructure`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `private Activating`
- `public static BloodStones`
- `public BuildSiteProgressUIPrefab`
- `public DropLootOnDeath`
- `private Health`
- `public static PlayerActivatingEnd`
- `public static PlayerActivatingStart`
- `private ProgressUI`
- `private ShowTimer`
- `private sString`
- `public Structure`
- `private TotalHealth`
- `private tShakes`
- `public tToShake`
- `private _StructureInfo`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private DoBuild(parâmetros: 0)`
- `public virtual GetLabel(parâmetros: 0)`
- `public special-name get_StructureBrain(parâmetros: 0)`
- `public special-name get_StructureInfo(parâmetros: 0)`
- `private LateUpdate(parâmetros: 0)`
- `private OnBrainAssigned(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `public virtual OnDisableInteraction(parâmetros: 0)`
- `public virtual OnEnableInteraction(parâmetros: 0)`
- `public virtual OnInteract(parâmetros: 1)`
- `private OnRemovalProgressChanged(parâmetros: 1)`
- `public special-name set_StructureBrain(parâmetros: 1)`
- `public ShowUI(parâmetros: 0)`
- `private SimpleSpineAnimator_OnSpineEvent(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `protected virtual Update(parâmetros: 0)`
- `public virtual UpdateLocalisation(parâmetros: 0)`

### `BossPortalEffect`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private createdLoop`
- `private distortionObject`
- `private lifeTime`
- `public LifeTimeMultiplier`
- `private LoopInstance`
- `private MusicStopped`
- `public PortalContainer`
- `public PortalInteraction`
- `private timer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Start>b__9_0(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `BuildingAbilities`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <HasChanged>k__BackingField`
- `public BuildingAbilityList`
- `public BuildingDescriptionTxt`
- `public BuildingNameTxt`
- `public BuildingType`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetBuildingDescription(parâmetros: 0)`
- `public virtual GetBuildingName(parâmetros: 0)`
- `public special-name get_HasChanged(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `public virtual OnDisableInteraction(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public virtual OnEnableInteraction(parâmetros: 0)`
- `protected special-name set_HasChanged(parâmetros: 1)`
- `public virtual UpdateLocalisation(parâmetros: 0)`

### `BuildingShrine`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `private Activating`
- `private addFuel`
- `public static AnimateSnowDLCTree`
- `private cFadeGlowMaterial`
- `private Delay`
- `private delayBetweenChecks`
- `private static const DELAY_DELTA`
- `public devotionCounterOverlay`
- `public DistanceToTriggerDeposits`
- `private emissionModule`
- `private flameLevels`
- `private godTearPrefab`
- `private hasUnlockAvailable`
- `private holdingDuration`
- `private nudismCeremonyObject`
- `private Player`
- `public psDevotion`
- `public ReceiveSoulPosition`
- `private ReduceDelay`
- `public static ShowingDLCTree`
- `public ShrineCanLevelUp`
- `public ShrineCantLevelUp`
- `public ShrineGlow`
- `public shrineLevelUpAnimator`
- `public static Shrines`
- `private spawnPositions`
- `private sResearch`
- `private sString`
- `public Structure`
- `public twitchLevelUpAnimator`
- `private wasFull`
- `public XPBar`
- `private _abilityScreenLoc`
- `private _collectAbilityLoc`
- `private _collectTearLoc`
- `private _doOnce`
- `private _isLabelCached`
- `private _isSecondaryLabelCached`
- `private _lastSoulCount`
- `private _unlockAvailable`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public CheckXP(parâmetros: 0)`
- `public virtual EndIndicateHighlighted(parâmetros: 1)`
- `private EndUpgradeRoutine(parâmetros: 1)`
- `private FadeGlowMaterial(parâmetros: 0)`
- `public virtual GetLabel(parâmetros: 0)`
- `public virtual GetSecondaryLabel(parâmetros: 0)`
- `public special-name get_SpawnPositions(parâmetros: 0)`
- `public special-name get_StructureBrain(parâmetros: 0)`
- `private GiveFollowerIE(parâmetros: 1)`
- `private GiveGodTearIE(parâmetros: 0)`
- `private GivePlayerSoul(parâmetros: 0)`
- `private GiveTwitchTotemReward(parâmetros: 0)`
- `public HideNudismDecos(parâmetros: 0)`
- `public virtual IndicateHighlighted(parâmetros: 1)`
- `private NewFollowerAndTutorial(parâmetros: 0)`
- `public virtual OnBecomeCurrent(parâmetros: 1)`
- `public virtual OnBecomeNotCurrent(parâmetros: 1)`
- `private OnBrainAssigned(parâmetros: 0)`
- `protected virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDisableInteraction(parâmetros: 0)`
- `public virtual OnEnableInteraction(parâmetros: 0)`
- `private OnFuelModified(parâmetros: 1)`
- `public virtual OnInteract(parâmetros: 1)`
- `public virtual OnSecondaryInteract(parâmetros: 1)`
- `private OnSoulsGained(parâmetros: 1)`
- `private OnStructuresPlaced(parâmetros: 0)`
- `private OnTotemUpdated(parâmetros: 1)`
- `private OnUpgradeUnlocked(parâmetros: 1)`
- `public ShowNudismDecos(parâmetros: 0)`
- `private Spawn(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private TwitchAuthentication_OnAuthenticated(parâmetros: 0)`
- `private TwitchTotem_TotemUpdated(parâmetros: 1)`
- `protected virtual Update(parâmetros: 0)`
- `public UpdateBar(parâmetros: 0)`
- `public virtual UpdateLocalisation(parâmetros: 0)`

### `BuildingShrine+<GiveFollowerIE>d__57`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public f`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BuildingShrine+<NewFollowerAndTutorial>d__36`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BuildingShrinePassive`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `private Activating`
- `private addFuel`
- `private cShowRangeSprite`
- `private Delay`
- `public devotionCounterOverlay`
- `private Distance`
- `private distanceChanged`
- `private DistanceRadius`
- `public DistanceToTriggerDeposits`
- `private FadeOut`
- `private FrameIntervalOffset`
- `private InRange`
- `private Player`
- `private rangeCircle`
- `private RangeDistance`
- `public ReceiveSoulPosition`
- `private shrineEyes`
- `public static Shrines`
- `private spawnPositions`
- `private sString`
- `public Structure`
- `private UpdateInterval`
- `private XpBar`
- `private _updatePos`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetLabel(parâmetros: 0)`
- `public special-name get_SpawnPositions(parâmetros: 0)`
- `public special-name get_StructureBrain(parâmetros: 0)`
- `private GivePlayerSoul(parâmetros: 0)`
- `public virtual OnBecomeCurrent(parâmetros: 1)`
- `public virtual OnBecomeNotCurrent(parâmetros: 1)`
- `private OnBrainAssigned(parâmetros: 0)`
- `public virtual OnDisableInteraction(parâmetros: 0)`
- `public virtual OnEnableInteraction(parâmetros: 0)`
- `private OnFuelModified(parâmetros: 1)`
- `public virtual OnInteract(parâmetros: 1)`
- `private OnSoulsGained(parâmetros: 1)`
- `private OnStructuresPlaced(parâmetros: 0)`
- `private OnUpgradeUnlocked(parâmetros: 1)`
- `public ShowRangeSprite(parâmetros: 2)`
- `private Start(parâmetros: 0)`
- `protected virtual Update(parâmetros: 0)`
- `private UpdateBar(parâmetros: 0)`
- `public virtual UpdateLocalisation(parâmetros: 0)`

### `BuildSitePlot`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public Bounds`
- `public static BuildSitePlots`
- `private cBuildSmokeRoutine`
- `public CentrePosition`
- `public Interaction`
- `private particleSystems`
- `public PlacementSquare`
- `public RotatedObject`
- `private SmokeObject`
- `public SmokePrefab`
- `public Structure`
- `public Worshippers`
- `private _StructureInfo`
- `public _uiProgressIndicator`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <UpdateBar>b__25_0(parâmetros: 0)`
- `private AutoBuild(parâmetros: 0)`
- `private BuildSmokeRoutine(parâmetros: 0)`
- `private CheckTutorialRoutine(parâmetros: 0)`
- `public virtual special-name get_StructureBrain(parâmetros: 0)`
- `public special-name get_StructureInfo(parâmetros: 0)`
- `private OnBrainAssigned(parâmetros: 0)`
- `private OnBuildProgressChanged(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public virtual special-name set_StructureBrain(parâmetros: 1)`
- `private SpawnTiles(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `public static StructureOfTypeUnderConstruction(parâmetros: 1)`
- `public UpdateBar(parâmetros: 0)`

### `BuildSitePlotProject`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public Bounds`
- `public static BuildSitePlots`
- `private cBuildSmokeRoutine`
- `public CentrePosition`
- `public Interaction`
- `private particleSystems`
- `public PlacementSquare`
- `public RotatedObject`
- `private SmokeObject`
- `public SmokePrefab`
- `public Structure`
- `public Worshippers`
- `private _StructureInfo`
- `private _uiProgressIndicator`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <UpdateBar>b__23_0(parâmetros: 0)`
- `private BuildSmokeRoutine(parâmetros: 0)`
- `public virtual special-name get_StructureBrain(parâmetros: 0)`
- `public special-name get_StructureInfo(parâmetros: 0)`
- `private OnBrainAssigned(parâmetros: 0)`
- `private OnBuildProgressChanged(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public virtual special-name set_StructureBrain(parâmetros: 1)`
- `private SpawnTiles(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `public static StructureOfTypeUnderConstruction(parâmetros: 1)`
- `private UpdateBar(parâmetros: 0)`

### `CameraWeatherVFX`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private enableFollowEffect`
- `private followerTarget`
- `private weatherSlots`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private AutoPopulateFromChildren(parâmetros: 0)`
- `private ForceUpdateMaterialProperties(parâmetros: 0)`
- `public ForceUpdateMaterialProperties(parâmetros: 1)`
- `private InitializeSlots(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`
- `private UpdateAllSlotMaterials(parâmetros: 0)`
- `private UpdateFollowerTarget(parâmetros: 0)`
- `private UpdateFollowPosition(parâmetros: 0)`
- `private UpdateParticleSystemShape(parâmetros: 2)`
- `private UpdateSlotMaterialProperties(parâmetros: 1)`

### `CameraWeatherVFX_Follower`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private frustumDepth`
- `private targetCamera`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private CalculateFrustumBounds(parâmetros: 0)`
- `public special-name get_CurrentLocation(parâmetros: 0)`
- `public special-name get_FrustumBounds(parâmetros: 0)`
- `public special-name get_FrustumSize(parâmetros: 0)`
- `private OnDrawGizmosSelected(parâmetros: 0)`

### `CapturedFollowerChain`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <DroppingFervour>k__BackingField`
- `private fervourDropPosition`
- `private follower`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private AnimationState_Event(parâmetros: 2)`
- `public DropFervour(parâmetros: 0)`
- `private FrameDelay(parâmetros: 0)`
- `public special-name get_DroppingFervour(parâmetros: 0)`
- `public Init(parâmetros: 1)`
- `private special-name set_DroppingFervour(parâmetros: 1)`
- `private SpawnFervourIE(parâmetros: 0)`

### `CapturedFollowerChain+<FrameDelay>d__7`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CapturedFollowerChain+<SpawnFervourIE>d__9`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <i>5__3`
- `private <Rewards>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CheatConsole`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public static AllBuildingsUnlocked`
- `public static AllMapNodesAttainable`
- `private autoCompleteItems`
- `public autoCompleteItemText`
- `public backgroundText`
- `public static BleatKillAll`
- `public static BuildingsFree`
- `public Cheats`
- `private CheatsKey`
- `public static CurrentPhase`
- `public static DemoBeginTime`
- `public static const DEMO_ATTRACT_MODE_TIMER`
- `public static const DEMO_HOLD_TO_RESET_TIMER`
- `public static const DEMO_INACTIVE_TIMER`
- `public static const DEMO_MAX_TIMER`
- `public static DoOverrideDungeonSeed`
- `public static FaithType`
- `public static ForceAutoAttractMode`
- `public static ForceBaal`
- `public static ForceBlessEnabled`
- `public static ForcedCustomObjective`
- `public static ForcedFollowerCursedState`
- `public static ForcedItem`
- `public static ForcedMiniBossIndex`
- `public static ForcedObjective`
- `public static ForcedRitualObjective`
- `public static ForceRatoo`
- `public static ForceRoom`
- `public static ForceRoomPath`
- `public static ForceSmoochEnabled`
- `public static ForceSpiderMiniBoss`
- `private static GrassBits`
- `private static GrassTufts`
- `private static HideUIObject`
- `public static HidingUI`
- `public static Instance`
- `private lastCheat`
- `private static LastKeyPressTime`
- `public static MAJOR_DLC_DISABLED`
- `public static OnHideUI`
- `public static OverrideDungeonSeed`
- `private static playerHidden`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private static AddHeart(parâmetros: 1)`
- `private static AddReturnToBlacksmithQuest(parâmetros: 0)`
- `private static AddReturnToDecoQuest(parâmetros: 0)`
- `private static AddReturnToFlockadeQuest(parâmetros: 0)`
- `private static AddReturnToGraveyardQuest(parâmetros: 0)`
- `private static AddReturnToRancherQuest(parâmetros: 0)`
- `private static AddReturnToTarotQuest(parâmetros: 0)`
- `private static AddTraitToAllFollowers(parâmetros: 1)`
- `private static AddTraitToClosestFollower(parâmetros: 1)`
- `private static AllBuildingsFree(parâmetros: 0)`
- `private static AllCurses(parâmetros: 0)`
- `private static AllTrinkets(parâmetros: 0)`
- `private static BlueHearts(parâmetros: 0)`
- `private static BossNodes(parâmetros: 0)`
- `private static BossRoom(parâmetros: 2)`
- `private static BuildAll(parâmetros: 0)`
- `private Cancel(parâmetros: 0)`
- `private CheatAccepted(parâmetros: 0)`
- `private static ClearRubble(parâmetros: 0)`
- `private static ClearWeed(parâmetros: 0)`
- `private static CombatNodes(parâmetros: 0)`
- `private static CompleteCurrentObjectives(parâmetros: 0)`
- `private static CompleteQuestGroupExcept(parâmetros: 2)`
- `private static CreateFollower(parâmetros: 3)`
- `private static CreateSnowmanFollower(parâmetros: 1)`
- `private static CustomObjective_Complete(parâmetros: 0)`
- `private static CustomObjective_Create(parâmetros: 0)`
- `private static Damage(parâmetros: 0)`
- `private static Damage5(parâmetros: 0)`
- `private static DebugInfo(parâmetros: 0)`
- `private static Die(parâmetros: 0)`
- `private static Die2(parâmetros: 0)`
- `private static Die3(parâmetros: 0)`
- `public DisplayText(parâmetros: 2)`
- `private static Down(parâmetros: 0)`
- `private static Egg(parâmetros: 0)`
- `private static EmptyFurnaceFuel(parâmetros: 0)`
- `private static EnableBlackSouls(parâmetros: 0)`
- `private static FollowerDebug(parâmetros: 0)`
- `private static FollowerToken(parâmetros: 0)`
- `private static FollowerTokens(parâmetros: 0)`
- `private static GetPossibleQuestFollowers(parâmetros: 0)`
- `private static KillFollowers(parâmetros: 0)`
- `private static KillRandomFollower(parâmetros: 0)`
- `private static KillRotFollower(parâmetros: 0)`

### `CheatConsole+<>c`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__125_3`
- `public static <>9__179_0`
- `public static <>9__52_0`
- `public static <>9__64_0`
- `public static <>9__66_0`
- `public static <>9__66_1`
- `public static <>9__66_2`
- `public static <>9__77_0`
- `public static <>9__77_1`
- `public static <>9__77_2`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <CreateFollower>b__179_0(parâmetros: 2)`
- `internal <Egg>b__125_3(parâmetros: 0)`
- `internal <LoadGame>b__64_0(parâmetros: 0)`
- `internal <OnEnable>b__66_0(parâmetros: 1)`
- `internal <OnEnable>b__66_1(parâmetros: 1)`
- `internal <OnEnable>b__66_2(parâmetros: 1)`
- `internal <SpawnSnowball>b__52_0(parâmetros: 1)`
- `internal <UpdateAutoComplete>b__77_0(parâmetros: 1)`
- `internal <UpdateAutoComplete>b__77_1(parâmetros: 1)`
- `internal <UpdateAutoComplete>b__77_2(parâmetros: 1)`

### `CheatConsole+<>c__DisplayClass125_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public followerSelectEntries`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <Egg>b__0(parâmetros: 0)`

### `ChoiceReward`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public Cost`
- `public CrownAbility`
- `public Currency`
- `public FollowerInfo`
- `public FollowerRole`
- `public ItemType`
- `public Locked`
- `public Paid`
- `public Quantity`
- `public SubTitle`
- `public Title`
- `public Type`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 3)`
- `public special-name .ctor(parâmetros: 4)`
- `public special-name .ctor(parâmetros: 5)`

### `ChoiceReward+RewardType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const CrownAbility`
- `public static const Follower`
- `public static const FollowerRole`
- `public static const Resource`
- `public value__`

### `ChurchFollower`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public AnimHoodDown`
- `public AnimHoodUp`
- `public AnimIdle`
- `public AnimPray`
- `public AnimWalking`
- `public AnimWorship`
- `private Callback`
- `public ColorGradient`
- `public Spine`
- `public wim`
- `public worshipperBubble`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public AnimateWhenPlayerNear(parâmetros: 2)`
- `private AnimateWhenPlayerNearRouitine(parâmetros: 2)`
- `public ApplySermonEffect(parâmetros: 2)`
- `public ApplySermonEffectRoutine(parâmetros: 2)`
- `public ArriveAtDevotionCircle(parâmetros: 0)`
- `private ArriveAtDevotionCircleRoutine(parâmetros: 0)`
- `public ArriveAtRitualCircle(parâmetros: 0)`
- `private ArriveAtRitualCircleRoutine(parâmetros: 0)`
- `public ArriveAtSermonAudience(parâmetros: 0)`
- `private ArriveAtSermonAudienceRoutine(parâmetros: 0)`
- `public Dance(parâmetros: 0)`
- `public DestroySelf(parâmetros: 0)`
- `public DevotionLoop(parâmetros: 0)`
- `public DevotionRefuseSoul(parâmetros: 0)`
- `public FacePosition(parâmetros: 1)`
- `public GoTo(parâmetros: 2)`
- `public GoToDoor(parâmetros: 0)`
- `private GoToRoutine(parâmetros: 1)`
- `public HoodOff(parâmetros: 1)`
- `public HoodOn(parâmetros: 2)`
- `private OnDisable(parâmetros: 0)`
- `public Pray(parâmetros: 0)`
- `private PutHoodOn(parâmetros: 1)`
- `private TakeHoodOff(parâmetros: 1)`
- `public TakeHoodOffAndGo(parâmetros: 2)`
- `private TakeHoodOffAndGoRoutine(parâmetros: 2)`
- `public Worship(parâmetros: 0)`
- `public WorshipUp(parâmetros: 0)`

### `ChurchFollower+<>c__DisplayClass31_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public hoodAnimfinished`
- `public reactAnimFinished`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <ApplySermonEffectRoutine>b__0(parâmetros: 1)`
- `internal <ApplySermonEffectRoutine>b__1(parâmetros: 1)`

### `ChurchFollower+<AnimateWhenPlayerNearRouitine>d__25`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public Animation`
- `public AnimationNear`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `ChurchFollower+<ApplySermonEffectRoutine>d__31`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`
- `public Anim`
- `public EffectCallback`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `ChurchFollower+<ArriveAtDevotionCircleRoutine>d__20`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `ChurchFollower+<ArriveAtRitualCircleRoutine>d__22`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `ChurchFollower+<ArriveAtSermonAudienceRoutine>d__24`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `ChurchFollower+<GoToRoutine>d__35`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <Duration>5__4`
- `private <Progress>5__3`
- `private <StartPosition>5__2`
- `public Destination`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `ChurchFollower+<PutHoodOn>d__11`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public Animation`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `ChurchFollower+<TakeHoodOff>d__27`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public Animation`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `ChurchFollower+<TakeHoodOffAndGoRoutine>d__29`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public Callback`
- `public Destination`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `ChurchFollowerManager`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public Altar`
- `public AltarPosition`
- `public ColorGradient`
- `public devotionCounterOverlay`
- `public DoorPosition`
- `public DrinkTable`
- `public FarmMud`
- `public FeastTable`
- `public FireOverlay`
- `public FirePit`
- `public GodRays`
- `public Goop`
- `public static Instance`
- `public Light`
- `public Mushrooms`
- `public NormalLightingVolume`
- `public PortalEffect`
- `public RanchableAnimal`
- `private randomNumber`
- `public RedLightingVolume`
- `public RedOverlay`
- `public Ring`
- `public RitualCameraPosition`
- `public RitualCenterPosition`
- `public RitualEffect`
- `public RitualOverlay`
- `public SacrificeOverlay`
- `public SacrificeTentacles`
- `public SermonEffect`
- `public SermonOverlay`
- `public Snow`
- `public Sparkles`
- `private studySlots`
- `public WatchSermonPosition`
- `public Water`
- `private _audienceMemberBrainIDs`
- `private _audiencePositions`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <EndFireOverlay>b__44_0(parâmetros: 0)`
- `public AddBrainToAudience(parâmetros: 1)`
- `private Awake(parâmetros: 0)`
- `public ClearAudienceBrains(parâmetros: 0)`
- `private DisableAllEffects(parâmetros: 0)`
- `public DisableAllOverlays(parâmetros: 0)`
- `public DoSacrificeRoutine(parâmetros: 3)`
- `private EffectComplete(parâmetros: 1)`
- `public EndFireOverlay(parâmetros: 0)`
- `public EndRitualOverlay(parâmetros: 0)`
- `public EndSermonEffect(parâmetros: 0)`
- `public EndSermonEffectClean(parâmetros: 0)`
- `public EndSermonOverlay(parâmetros: 0)`
- `public ExitAllFollowers(parâmetros: 0)`
- `public GetAudienceMemberPosition(parâmetros: 1)`
- `public GetCirclePosition(parâmetros: 1)`
- `public GetClosestSlotIndex(parâmetros: 1)`
- `public GetSlotPosition(parâmetros: 1)`
- `public special-name get_StudySlots(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OverlayComplete(parâmetros: 1)`
- `public PlayEffect(parâmetros: 2)`
- `public PlayOverlay(parâmetros: 4)`
- `public PlayPortalEffect(parâmetros: 0)`
- `public PlaySacrificePortalEffect(parâmetros: 0)`
- `private PortalEffectComplete(parâmetros: 1)`
- `public RemoveBrainFromAudience(parâmetros: 1)`
- `public SetOverlayCanvasOrder(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `public StartFireOverlay(parâmetros: 0)`
- `public StartRitualOverlay(parâmetros: 0)`
- `public StartSermonEffect(parâmetros: 0)`
- `public StartSermonEffectClean(parâmetros: 0)`
- `public StartSermonOverlay(parâmetros: 0)`
- `public StopPortalEffect(parâmetros: 0)`
- `public StopSacrificePortalEffect(parâmetros: 0)`
- `public UpdateChurch(parâmetros: 0)`

### `ChurchFollowerManager+<DoSacrificeRoutine>d__75`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `ChurchFollowerManager+EffectType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Ritual`
- `public static const Sermon`
- `public value__`

### `ChurchFollowerManager+OverlayType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Fire`
- `public static const Ritual`
- `public static const Sacrifice`
- `public static const Sermon`
- `public value__`

### `ClothingData`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.ScriptableObject`  
Modificadores: `public`

Campos relevantes:
- `public CanBeCrafted`
- `public ClothingType`
- `public Effects`
- `public ForSale`
- `public HideOnTailorMenu`
- `public IsCultist`
- `public IsDLC`
- `public IsHeretic`
- `public IsMajorDLC`
- `public IsPilgrim`
- `public IsSecret`
- `public IsSinful`
- `public ProtectionType`
- `public SkeletonData`
- `public SlotAndColours`
- `public SpecialClothing`
- `public Variants`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public ExportData(parâmetros: 0)`
- `public special-name get_Cost(parâmetros: 0)`

### `CommandPosition`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public FollowerCommand`
- `public ShowNotification`
- `public WheelPosition`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 3)`

### `CookingData`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const MaxIngredientSlots`
- `public static OnRecipeDiscovered`
- `private static const RecipeBalanceValue`
- `public static REQUIRES_LOC`
- `private static const SATIATION_PER_DAY`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private static BalanceValue(parâmetros: 1)`
- `public static CanMakeDrinks(parâmetros: 1)`
- `public static CanMakeMeal(parâmetros: 1)`
- `public static CanMakeMeals(parâmetros: 1)`
- `public static CanMakeMealUsingRecipe(parâmetros: 1)`
- `public static CookedMeal(parâmetros: 1)`
- `public static DetermineIngredientTypeLevel(parâmetros: 2)`
- `public static DoMealEffect(parâmetros: 2)`
- `private static DrawEffectChance(parâmetros: 2)`
- `private static DropLoot(parâmetros: 1)`
- `private static FrameDelay(parâmetros: 1)`
- `public static GetAllDrinks(parâmetros: 0)`
- `public static GetAllFoods(parâmetros: 0)`
- `public static GetAllGoodMeals(parâmetros: 0)`
- `public static GetAllGreatMeals(parâmetros: 0)`
- `public static GetAllMeals(parâmetros: 0)`
- `public static GetCookableRecipeAmount(parâmetros: 2)`
- `public static GetCookedMeal(parâmetros: 1)`
- `public static GetDaysOfFood(parâmetros: 2)`
- `public static GetDiscoveredMealTypes(parâmetros: 0)`
- `public static GetDrinksFromIngredients(parâmetros: 2)`
- `public static GetDrinkSkin(parâmetros: 1)`
- `public static GetEffectDescription(parâmetros: 2)`
- `public static GetFaithAmount(parâmetros: 1)`
- `public static GetFoodForDays(parâmetros: 3)`
- `public static GetGoodOrBetterMealsFromIngredients(parâmetros: 2)`
- `public static GetHighQualityFoods(parâmetros: 0)`
- `public static GetIcon(parâmetros: 1)`
- `public static GetIllnessAmount(parâmetros: 2)`
- `public static GetIngredientCategory(parâmetros: 1)`
- `public static GetIngredientFromInventory(parâmetros: 1)`
- `public static GetIngredientFromMealType(parâmetros: 1)`
- `public static GetIngredientType(parâmetros: 1)`
- `public static GetIngredientTypeWeight(parâmetros: 1)`
- `public static GetLeftoverFoodAfterDays(parâmetros: 3)`
- `public static GetLocalizedDescription(parâmetros: 1)`
- `public static GetLocalizedName(parâmetros: 1)`
- `public static GetLowQualityFoods(parâmetros: 0)`
- `public static GetMealCookDuration(parâmetros: 1)`
- `public static GetSatationAmountPlayer(parâmetros: 1)`
- `public static RecipeTypeFromFollowerCommand(parâmetros: 1)`
- `public static ThoughtDataForMeal(parâmetros: 1)`

### `CookingData+<>c__DisplayClass58_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>9__0`
- `public <>9__1`
- `public <>9__2`
- `public <>9__3`
- `public follower`
- `public task`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <DoMealEffect>b__0(parâmetros: 0)`
- `internal <DoMealEffect>b__1(parâmetros: 0)`
- `internal <DoMealEffect>b__2(parâmetros: 0)`
- `internal <DoMealEffect>b__3(parâmetros: 0)`

### `CookingData+<>c__DisplayClass63_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public follower`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <InstantlyDie>b__0(parâmetros: 0)`

### `CookingData+IngredientType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const FISH`
- `public static const FISH_HIGH`
- `public static const FISH_LOW`
- `public static const FISH_MEDIUM`
- `public static const FRUIT`
- `public static const FRUIT_LOW`
- `public static const MEAT`
- `public static const MEAT_HIGH`
- `public static const MEAT_LOW`
- `public static const MEAT_MEDIUM`
- `public static const MIXED`
- `public static const MIXED_HIGH`
- `public static const MIXED_LOW`
- `public static const MIXED_MEDIUM`
- `public static const NONE`
- `public static const SPECIAL`
- `public static const SPECIAL_DEADLY`
- `public static const SPECIAL_FOLLOWER_MEAT`
- `public static const SPECIAL_GRASS`
- `public static const SPECIAL_POOP`
- `public value__`
- `public static const VEGETABLE`
- `public static const VEGETABLE_HIGH`
- `public static const VEGETABLE_LOW`
- `public static const VEGETABLE_MEDIUM`

### `CookingData+MealEffectType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const AddRandomTrait`
- `public static const CausesDissent`
- `public static const CausesDrunk`
- `public static const CausesExhaustion`
- `public static const CausesIllness`
- `public static const CausesIllnessOrDissent`
- `public static const CausesIllPoopy`
- `public static const CausesWorkAllNight`
- `public static const DropLoot`
- `public static const GivesWarmBloodedTrait`
- `public static const HealsIllness`
- `public static const IncreasesLoyalty`
- `public static const InstantlyDie`
- `public static const InstantlyPoop`
- `public static const InstantlyVomit`
- `public static const None`
- `public static const OldFollowerYoung`
- `public static const RemoveFreezing`
- `public static const RemoveMajorNegativeStates`
- `public static const RemoveMutation`
- `public static const RemovesDissent`
- `public static const RemovesIllness`
- `public static const RemoveStarvation`
- `public value__`

### `COTLMultiplayerExpansion.Patches`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Campos relevantes:
- `private static const AutoRemoveSuppressSeconds`
- `private static const BoostedWakeHealthThreshold`
- `private static const DelayedReviveRespawnInitialDelay`
- `private static const DelayedReviveRespawnMaxDuration`
- `private static const DelayedReviveRespawnPollInterval`
- `private static const PostReviveRaceGuardPollInterval`
- `private static const PostReviveRaceGuardSeconds`
- `private static const SacrificialReviveWindowSeconds`
- `private static readonly SpawnOffsets`
- `private static _autoRemoveSuppressedUntil`
- `private static _autoRespawnRoutineRunning`
- `private static readonly _cachedHaloSprites`
- `private static readonly _cachedHaloSR`
- `private static _cachedHealthReflectionType`
- `private static readonly _cachedSprites`
- `private static readonly _cachedTextImages`
- `private static readonly _clearRubbleActivatingPlayersField`
- `private static readonly _clearRubbleButtonDownField`
- `private static readonly _coopIndicatorAnimateOnDamagedField`
- `private static _delayedRespawnAfterReviveQueued`
- `private static readonly _desiredExtraSlots`
- `private static readonly _digitBitmaps`
- `private static _dungeonIntroProtectUntil`
- `private static _dungeonRoomStabilizeRunning`
- `private static readonly _extraHeartBars`
- `private static _faithAmmoDumped`
- `private static readonly _faithAmmoUpdateBar`
- `private static readonly _haloLogged`
- `private static readonly _haloSpriteNames`
- `private static _healthClearAllStasisEffectsMethod`
- `private static _healthIgnoreProjectilesField`
- `private static _healthIgnoreProjectilesProperty`
- `private static _healthInvincibleField`
- `private static _healthMaxHpField`
- `private static _healthMaxHpProperty`
- `private static _healthTotalHpField`
- `private static _healthTotalHpProperty`
- `private static _healthUntouchableField`
- `private static readonly _hudHeartsClearHealthEvents`
- `private static _lastLoggedDungeonRoomPath`
- `private static _nextControllerHealHeartbeatAt`
- `private static readonly _pendingSpawnSlots`
- `private static readonly _playerControllerImmuneToProjectilesTimerField`
- `private static readonly _playerControllerInvincibleTimerField`
- `private static readonly _playerControllerUntouchableTimerField`
- `private static readonly _playerControllerUntouchableTimerFlashField`
- `private static readonly _podiumOwnerSlotByInstanceId`
- `private static readonly _postReviveHardResetSlots`
- `private static _removingPlayer`
- `private static _savedExtraSlotCount`
- `private static readonly _templeAltarCoopPlayerFrozenField`
- `private static readonly _twoPlayerListScopes`
- `private static readonly _warnedOrphanSlotObjects`

Métodos relevantes:
- `public static AddPlayerFromMenu(parâmetros: 0)`
- `private static AggressiveControllerOwnershipHeartbeat(parâmetros: 1)`
- `private static AnyNonLambPlayerNeedsWakeRecovery(parâmetros: 0)`
- `private static AutoRespawnMissingSlotsRoutine(parâmetros: 2)`
- `private static BeginTwoPlayerListScope(parâmetros: 1)`
- `public static CoopAssign_OnShowStarted(parâmetros: 1)`
- `public static CoopIndicatorIcon_AnimateDamageOnIcons_Prefix(parâmetros: 1)`
- `public static CoopManager_Awake(parâmetros: 0)`
- `public static CoopManager_ResetMainPlayerOnConversationEnd_Postfix(parâmetros: 2)`
- `public static CoopManager_Start_Postfix(parâmetros: 0)`
- `public static CoopManager_Start_Postfix_Inner(parâmetros: 0)`
- `public static CoopManager_WakeAllKnockedOutPlayersWithHealth_Postfix(parâmetros: 1)`
- `public static CoopManager_WakeAllKnockedOutPlayers_Postfix(parâmetros: 0)`
- `public static CoopManager_WakeKnockedOutPlayer_Postfix(parâmetros: 3)`
- `private static DeferredEnsurePodiumOwner(parâmetros: 2)`
- `private static DeferredPositionAllPlayers(parâmetros: 3)`
- `private static EndTwoPlayerListScope(parâmetros: 0)`
- `private static EnforceKeyboardOwnership(parâmetros: 0)`
- `private static EnsureAllExtraPlayersUnlocked(parâmetros: 1)`
- `private static EnsureAllPlayersAwake(parâmetros: 1)`
- `private static EnsurePlayerAwakeAfterRespawn(parâmetros: 2)`
- `private static EnsurePlayerClearRubbleCapacity(parâmetros: 2)`
- `private static EnsurePlayerWorkButtonCapacity(parâmetros: 2)`
- `private static EnsurePodiumCloneOwner(parâmetros: 4)`
- `private static FindActivePlayerBySlot(parâmetros: 1)`
- `private static FindJoystickOwnerSlot(parâmetros: 1)`
- `public static FishingTwoPlayerCount_Transpiler(parâmetros: 1)`
- `public static FishingTwoPlayerScope_Finalizer(parâmetros: 1)`
- `public static FishingTwoPlayerScope_Prefix(parâmetros: 0)`
- `private static GetActiveExtraSlotsForPodiums(parâmetros: 0)`
- `public static GetClearRubblePlayerIndex(parâmetros: 2)`
- `private static GetMissingSpawnableExtraSlots(parâmetros: 0)`
- `private static GetPlayerListIndex(parâmetros: 1)`
- `private static HasExtraTemplePlayers(parâmetros: 0)`
- `private static HasLockedExtraTemplePlayer(parâmetros: 0)`
- `public static HUDActiveTrinketsCoOp_OnRomanNumeralSettingChanged_Prefix(parâmetros: 2)`
- `public static HUDActiveTrinketsCoOp_OnTrinketsChanged_Prefix(parâmetros: 2)`
- `public static InteractionFishing_BlockExtraPlayers_Prefix(parâmetros: 1)`
- `private static IsExtraTemplePlayer(parâmetros: 1)`
- `private static IsLiveFaithAmmoForOwner(parâmetros: 1)`
- `private static IsSlotExpectedToKeepJoystick(parâmetros: 2)`
- `private static IsTempleSinOrConversationFlowActive(parâmetros: 0)`
- `private static MarkDesiredExtraSlot(parâmetros: 2)`
- `public static OnControllerConnected(parâmetros: 1)`
- `public static OnCoopButtonPressed(parâmetros: 1)`
- `public static PlayerClearRubblePlayerIndex_Transpiler(parâmetros: 1)`
- `public static PlayerClearRubble_DoBuildMoveNext_Prefix(parâmetros: 1)`
- `public static PlayerClearRubble_DoBuild_Prefix(parâmetros: 2)`
- `public static PlayerClearRubble_Finalizer(parâmetros: 2)`
- `public static PlayerClearRubble_OnInteract_Prefix(parâmetros: 2)`
- `public static PlayerClearRubble_Update_Prefix(parâmetros: 1)`
- `public static PlayerFarming_OnEnable_Prefix(parâmetros: 1)`
- `public static PlayerFarming_Update_Camera(parâmetros: 1)`
- `public static PlayerWork_Finalizer(parâmetros: 2)`
- `public static PlayerWork_MoveNext_Prefix(parâmetros: 1)`
- `public static PlayerWork_OnInteract_Prefix(parâmetros: 2)`
- `public static PlayerWork_Update_Prefix(parâmetros: 1)`
- `public static PositionAllPlayers_Prefix(parâmetros: 2)`
- `private static PruneClearRubbleActivatingPlayers(parâmetros: 1)`
- `private static PrunePendingSpawnSlots(parâmetros: 0)`
- `private static PrunePlayerWorkActivatingPlayers(parâmetros: 1)`
- `private static RecoverClearRubblePlayer(parâmetros: 1)`
- `private static RecoverPlayerWorkPlayer(parâmetros: 1)`
- `private static RecoverTeleporterPlayerState(parâmetros: 1)`
- `public static RefreshCoopPlayerRewired(parâmetros: 0)`
- `public static RefreshCoopText(parâmetros: 1)`
- `private static RefreshDesiredExtraSlotsFromActivePlayers(parâmetros: 0)`
- `public static RefreshPlayersCount_Postfix(parâmetros: 0)`
- `private static RelaxPodiumAffinityFor3PlusPlayers(parâmetros: 1)`
- `private static ReleaseTempleExtraPlayers(parâmetros: 1)`
- `public static RemovePlayerFromMenu(parâmetros: 0)`
- `private static ResolveClearRubblePlayerFromStateMachine(parâmetros: 1)`
- `private static ResolveCoroutineOwner(parâmetros: 1)`
- `private static ResolveCoroutinePlayer(parâmetros: 1)`
- `private static ResolveTeleporterSlot(parâmetros: 1)`
- `private static RespawnExtraSlots(parâmetros: 1)`
- `private static ShouldUseCoopSafeSinOnboarding(parâmetros: 0)`
- `private static SlotHasJoystick(parâmetros: 1)`
- `private static SnapSpawnedPlayerToAwakeIdle(parâmetros: 2)`
- `public static SpawnCoopPlayer_Postfix(parâmetros: 1)`

### `COTLMultiplayerTarotAddon.TarotPatches`

Assembly: `COTLMP - Tarot Addon.dll`  
Base: `System.Object`  
Modificadores: `internal abstract sealed`

Campos relevantes:
- `private static const CardsOnlyTarotRoomPath`
- `private static const ChestTarotFallbackRadius`
- `private static const ClauneckTarotRoomPath`
- `private static readonly InteractionChestRewardField`
- `private static IsSpawningExtraChestTarot`
- `private static PendingChestTarotAnyExpiry`
- `private static readonly PendingChestTarotExpiryByChest`
- `private static PendingChestTarotExtraAny`
- `private static readonly PendingChestTarotExtraByChest`
- `private static PendingChestTarotSourceChestId`
- `private static readonly PendingShrineTarotQueueByInstance`
- `private static readonly PendingTarotQueueByInstance`
- `private static RecentChestRewardAnyExpiry`
- `private static readonly RecentChestRewardPositionByChest`
- `private static RecentChestRewardSourceChestId`
- `private static readonly RecentChestRewardWindowByChest`
- `private static const RecentChestRewardWindowSeconds`
- `private static readonly ShrineTarotOwnerByInstance`
- `private static readonly TarotCardOwnerByInstance`
- `private static readonly TarotOwnerByInstance`
- `private static VERBOSE_LOGS`
- `private static readonly WarnedSuppressedDiscardByInstance`
- `private static readonly WarnedSuppressedShrineDiscardByInstance`
- `private static _loggedTarotRoomPolicy`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public static BiomeGenerator_Generate_Prefix(parâmetros: 1)`
- `private static BuildTarotQueue(parâmetros: 1)`
- `private static CleanupInteractionState(parâmetros: 1)`
- `private static CleanupShrineTarotState(parâmetros: 1)`
- `private static CleanupTarotCardState(parâmetros: 1)`
- `private static ClearPendingChestTarot(parâmetros: 1)`
- `private static ClearPendingChestTarotAny(parâmetros: 0)`
- `private static ClearRecentChestRewardState(parâmetros: 1)`
- `private static CountRelaxedActivePlayerSlots(parâmetros: 0)`
- `private static EnqueueSlotIfActive(parâmetros: 2)`
- `internal static EnsureClauneckTarotRoomsOnly(parâmetros: 2)`
- `private static GetActivePlayerBySlot(parâmetros: 1)`
- `private static GetEffectivePlayerCountForChestTarot(parâmetros: 0)`
- `private static GetPreferredVanillaOwnerSlot(parâmetros: 1)`
- `private static GetTrackedShrineTarotOwner(parâmetros: 1)`
- `private static GetTrackedTarotOwner(parâmetros: 1)`
- `private static HasInputAssignedToSlot(parâmetros: 1)`
- `private static HasUsableInput(parâmetros: 1)`
- `public static InteractionChest_OnDisableInteraction_Postfix(parâmetros: 1)`
- `public static InteractionChest_SelectReward_Postfix(parâmetros: 1)`
- `public static InteractionTarotCard_DelayEffectsRoutine_Prefix(parâmetros: 2)`
- `public static InteractionTarotCard_DoRoutine_Prefix(parâmetros: 1)`
- `public static InteractionTarotCard_OnDisable_Postfix(parâmetros: 1)`
- `public static InteractionTarotCard_OnInteract_Prefix(parâmetros: 2)`
- `public static InteractionTarot_DelayEffectsRoutine_Postfix(parâmetros: 5)`
- `public static InteractionTarot_DelayEffectsRoutine_Prefix(parâmetros: 5)`
- `public static InteractionTarot_DoRoutine_Prefix(parâmetros: 1)`
- `public static InteractionTarot_OnDisable_Postfix(parâmetros: 1)`
- `public static InteractionTarot_OnInteract_Prefix(parâmetros: 2)`
- `public static InventoryItem_Spawn_Prefix(parâmetros: 5)`
- `private static IsDisallowedTarotRoomPath(parâmetros: 1)`
- `private static NormalizeRoomPath(parâmetros: 1)`
- `private static RemoveDisallowedTarotRoomPaths(parâmetros: 1)`
- `private static ResolvePlayerFromState(parâmetros: 1)`
- `private static SafeMoveNext(parâmetros: 1)`
- `private static SetInteractionContext(parâmetros: 3)`
- `public static Shrines_DelayEffectsRoutine_Postfix(parâmetros: 5)`
- `public static Shrines_DelayEffectsRoutine_Prefix(parâmetros: 5)`
- `public static Shrines_DrawCardRoutine_Prefix(parâmetros: 2)`
- `private static TriggerNextShrineTarotInteraction(parâmetros: 2)`
- `private static TriggerNextTarotInteraction(parâmetros: 2)`
- `private static TryResolveInteractionPlayer(parâmetros: 1)`
- `private static TryResolveInteractionState(parâmetros: 1)`
- `private static TrySetAllowedInputPlayer(parâmetros: 1)`
- `private static TrySetInteractionPlayer(parâmetros: 2)`
- `private static TrySetInteractionState(parâmetros: 2)`

### `COTLMultiplayerTarotAddon.TarotPatches+<WrapAndAdvanceTarotQueue>d__54`

Assembly: `COTLMP - Tarot Addon.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <id>5__2`
- `private <queue>5__3`
- `public interaction`
- `public original`
- `public owner`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CreateObjective+ObjectiveToGive+QuestType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const BuildStructure`
- `public static const CollectItem`
- `public static const Custom`
- `public static const DepositFood`
- `public static const FindChildren`
- `public static const GetAnimal`
- `public static const Knucklebones`
- `public static const LegendaryWeaponRun`
- `public static const PlaceDecoration`
- `public static const RecruitFollower`
- `public static const ShowFleece`
- `public value__`
- `public static const WinFlockadeBet`

### `CritterRat`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private DangerDistance`
- `private EatGrass`
- `private EscapeTimer`
- `private FleeIntoGround`
- `private FleeNearEnemies`
- `private FleeTimer`
- `private IgnorePlayer`
- `private initialSkins`
- `private Interaction_CatchRat`
- `public IsCurrent`
- `private RunSpeed`
- `private spine`
- `private TargetAngle`
- `private Timer`
- `private WalkSpeed`
- `private WonderAround`
- `private _prevState`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private HandleEvent(parâmetros: 2)`
- `private LookForDanger(parâmetros: 0)`
- `private OnCollisionStay2D(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`
- `private WonderFreely(parâmetros: 0)`

### `CritterSpider`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private <CanTeleport>k__BackingField`
- `private <IsPet>k__BackingField`
- `private <TargetHost>k__BackingField`
- `private animator`
- `public idleAnimName`
- `private IgnorePlayer`
- `public Inventory`
- `private isSleeping`
- `public runAnimName`
- `public RunSpeed`
- `public sleepAnimName`
- `public static Spiders`
- `public Spine`
- `private Stealing`
- `private TargetAngle`
- `private TargetPickUp`
- `private Timer`
- `public WalkSpeed`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private ArriveAtPickUp(parâmetros: 0)`
- `private FollowerHost(parâmetros: 0)`
- `public special-name get_CanTeleport(parâmetros: 0)`
- `public special-name get_IsPet(parâmetros: 0)`
- `public special-name get_IsSleeping(parâmetros: 0)`
- `public special-name get_TargetHost(parâmetros: 0)`
- `public Initialise(parâmetros: 0)`
- `private LookForDanger(parâmetros: 0)`
- `private OnCollisionStay2D(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public special-name set_CanTeleport(parâmetros: 1)`
- `public special-name set_IsPet(parâmetros: 1)`
- `public special-name set_IsSleeping(parâmetros: 1)`
- `public special-name set_TargetHost(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `private StealPickUp(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`
- `private WonderFreely(parâmetros: 0)`

### `CrownAbilities+TYPE`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Abilities_FishingRod`
- `public static const Abilities_GrappleHook`
- `public static const Abilities_Heart_I`
- `public static const Abilities_Heart_II`
- `public static const Abilities_Heart_III`
- `public static const Abilities_Hunting`
- `public static const Abilities_SpecialKey`
- `public static const Combat_Arrows`
- `public static const Combat_Arrows_I`
- `public static const Combat_Hearts`
- `public static const Combat_HeavyAttack`
- `public static const Followers_Bliss`
- `public static const Followers_Charisma`
- `public static const Followers_CheerUp`
- `public value__`

### `CultFaithManager`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private activatedLock`
- `public BarController`
- `public CanvasGroup`
- `public Container`
- `private delay`
- `private faithImageDefaultSprite`
- `private faithImageHolder`
- `private faithImageWinterSprite`
- `private faithLock`
- `private flash`
- `public static Instance`
- `public static const LOW_FAITH`
- `public static const MAX_FAITH`
- `public static const MIN_FAITH`
- `public static OnPulse`
- `private OnThoughtAdded`
- `private OnThoughtModified`
- `private static OnUpdateFaith`
- `private PulseSequence`
- `private sequence`
- `private showing`
- `private static const STARTING_FAITH`
- `private static targetedFollowers`
- `public WhitePulse`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <Update>b__63_0(parâmetros: 0)`
- `public static AddThought(parâmetros: 4)`
- `public special-name add_OnThoughtAdded(parâmetros: 1)`
- `public special-name add_OnThoughtModified(parâmetros: 1)`
- `private Awake(parâmetros: 0)`
- `private static DelayGetFaith(parâmetros: 1)`
- `private Flash(parâmetros: 0)`
- `public static GetFaith(parâmetros: 7)`
- `private static GetNotificationFlair(parâmetros: 1)`
- `public static special-name get_CultFaithNormalised(parâmetros: 0)`
- `public static special-name get_CurrentFaith(parâmetros: 0)`
- `private static special-name get_makeDissenterDeltaTime(parâmetros: 0)`
- `public static special-name get_StaticFaith(parâmetros: 0)`
- `public static special-name get_TrackedThoughts(parâmetros: 0)`
- `public static HasThought(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnSeasonChanged(parâmetros: 1)`
- `private Pulse(parâmetros: 4)`
- `private ReadThoughts(parâmetros: 0)`
- `public static RemoveThought(parâmetros: 1)`
- `public special-name remove_OnThoughtAdded(parâmetros: 1)`
- `public special-name remove_OnThoughtModified(parâmetros: 1)`
- `public Reveal(parâmetros: 0)`
- `private RevealRoutine(parâmetros: 0)`
- `public static special-name set_CurrentFaith(parâmetros: 1)`
- `public static special-name set_StaticFaith(parâmetros: 1)`
- `public static special-name set_TrackedThoughts(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `private TurnFaithLockOff(parâmetros: 0)`
- `private TurnFaithLockOn(parâmetros: 0)`
- `private Update(parâmetros: 0)`
- `private UpdateBar(parâmetros: 2)`
- `public static UpdateSimulation(parâmetros: 1)`
- `public static UpdateThoughts(parâmetros: 1)`

### `CultFaithManager+<DelayGetFaith>d__48`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public thought`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CultFaithManager+ThoughtEvent`

Assembly: `Assembly-CSharp.dll`  
Base: `System.MulticastDelegate`  
Modificadores: `public sealed`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 2)`
- `public virtual BeginInvoke(parâmetros: 3)`
- `public virtual EndInvoke(parâmetros: 1)`
- `public virtual Invoke(parâmetros: 1)`

### `CustomizeClothesFollowerDisplay`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private _descriptionText`
- `private _headerText`
- `private _spine`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public Configure(parâmetros: 1)`

### `Data.Serialization.FinalizedNotificationPolymorphicFormatter+Tag`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `private sealed`

Campos relevantes:
- `public static const Base`
- `public static const Faith`
- `public static const Follower`
- `public static const Item`
- `public static const Relationship`
- `public value__`

### `DataManager`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public AssignedFollowersOutfits`
- `public CanReadMinds`
- `public ChoreXPLevel_Coop`
- `public ChoreXP_Coop`
- `public ChoreXP_Coop_Temp_Gained`
- `public CompletedMidasFollowerQuest`
- `public CompletedQuestFollowerIDs`
- `public COOP_PLAYER_BLACK_HEARTS`
- `public COOP_PLAYER_BLUE_HEARTS`
- `public COOP_PLAYER_FIRE_HEARTS`
- `public COOP_PLAYER_ICE_HEARTS`
- `public COOP_PLAYER_REMOVED_HEARTS`
- `public COOP_PLAYER_SPIRIT_HEARTS`
- `public COOP_PLAYER_SPIRIT_TOTAL_HEARTS`
- `public static CultistDLCSkins`
- `public static CultistDLCStructures`
- `public Cultist_DLC_Clothing`
- `public CurrentOnboardingFollowerID`
- `public CurrentOnboardingFollowerTerm`
- `public CurrentOnboardingFollowerType`
- `public CurrentPlayerUpgradeTreeTier`
- `public damnedConversation`
- `public damnedFightConversation`
- `public DaySinseLastMutatedFollower`
- `public DeathCatConversationLastRun`
- `public DepositedFollowerRewardsClaimed`
- `public DepositedFollowers`
- `public DepositFinalFollowerNPC`
- `public DepositFollowerTargetTraits`
- `public DessentingFollowerChoiceQuestionIndex`
- `public DifficultyReminded`
- `public DLC_Cultist_Pack`
- `public Doctrine_PlayerUpgrade_Level`
- `public Doctrine_PlayerUpgrade_XP`
- `public ExecutionerFollowerNoteGiverID`
- `public FirstFollowerRescue`
- `public FirstFollowerSpawnInteraction`
- `public FirstRotFollowerAilmentAvoided`
- `public FirstTimeFertilizing`
- `public FirstTimeSeedMarketplace`
- `public FollowerForSale`
- `public FollowerID`
- `public FollowerKnucklebonesMatch`
- `public FollowerOnboardedAutumnComing`
- `public FollowerOnboardedBlizzard`
- `public FollowerOnboardedFreezing`
- `public FollowerOnboardedOverheating`
- `public FollowerOnboardedRanchChoppingBlock`
- `public FollowerOnboardedTyphoon`
- `public FollowerOnboardedWinterAlmostHere`
- `public FollowerOnboardedWinterComing`
- `public FollowerOnboardedWinterHere`
- `public FollowerOnboardedWoolyShack`
- `public followerRecruitWaiting`
- `public Followers`
- `public FollowerShopUses`
- `public FollowerSkinsBlacklist`
- `public FollowerSkinsUnlocked`
- `public FollowersPlayedKnucklebonesToday`
- `public FollowersRecruitedInNodes`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public static ActivateCultistDLC(parâmetros: 0)`
- `public static ActivateHereticDLC(parâmetros: 0)`
- `public static ActivateMajorDLC(parâmetros: 0)`
- `public static ActivatePAXDLC(parâmetros: 0)`
- `public static ActivatePilgrimDLC(parâmetros: 0)`
- `public static ActivatePlushBonusDLC(parâmetros: 0)`
- `public static ActivatePrePurchaseDLC(parâmetros: 0)`
- `public static ActivateSinfulDLC(parâmetros: 0)`
- `public static ActivateSupportStreamer(parâmetros: 0)`
- `public static ActivateTwitchDrop1(parâmetros: 0)`
- `public static ActivateTwitchDrop10(parâmetros: 0)`
- `public static ActivateTwitchDrop11(parâmetros: 0)`
- `public static ActivateTwitchDrop12(parâmetros: 0)`
- `public static ActivateTwitchDrop13(parâmetros: 0)`
- `public static ActivateTwitchDrop14(parâmetros: 0)`
- `public static ActivateTwitchDrop15(parâmetros: 0)`
- `public static ActivateTwitchDrop16(parâmetros: 0)`
- `public static ActivateTwitchDrop17(parâmetros: 0)`
- `public static ActivateTwitchDrop18(parâmetros: 0)`
- `public static ActivateTwitchDrop19(parâmetros: 0)`
- `public static ActivateTwitchDrop2(parâmetros: 0)`
- `public static ActivateTwitchDrop20(parâmetros: 0)`
- `public static ActivateTwitchDrop3(parâmetros: 0)`
- `public static ActivateTwitchDrop4(parâmetros: 0)`
- `public static ActivateTwitchDrop5(parâmetros: 0)`
- `public static ActivateTwitchDrop6(parâmetros: 0)`
- `public static ActivateTwitchDrop7(parâmetros: 0)`
- `public static ActivateTwitchDrop8(parâmetros: 0)`
- `public static ActivateTwitchDrop9(parâmetros: 0)`
- `public AddCurse(parâmetros: 1)`
- `public AddDungeonLayer(parâmetros: 1)`
- `public AddEncounteredEnemy(parâmetros: 1)`
- `public AddEnemyKilled(parâmetros: 1)`
- `public AddKilledBoss(parâmetros: 1)`
- `public AddLegendaryWeaponToUnlockQueue(parâmetros: 1)`
- `public AddNewClothes(parâmetros: 1)`
- `public AddNewDungeonSeed(parâmetros: 1)`
- `public AddToCompletedQuestHistory(parâmetros: 1)`
- `public static DeactivateCultistDLC(parâmetros: 0)`
- `public static GetFollowerSkinUnlocked(parâmetros: 1)`
- `public GetItemSelectorCategory(parâmetros: 1)`
- `public GetRottingFollowers(parâmetros: 0)`
- `public special-name get_PlayerDamageDealt(parâmetros: 0)`
- `public special-name get_PlayerDamageReceived(parâmetros: 0)`
- `public special-name get_PLAYER_STARTING_HEALTH(parâmetros: 0)`
- `public HasDeathCatFollower(parâmetros: 0)`
- `public PlayerFoundTrinketsAdd(parâmetros: 2)`
- `public PlayerFoundTrinketsContains(parâmetros: 2)`
- `public PlayerRunTrinketsAdd(parâmetros: 2)`
- `public PlayerRunTrinketsContains(parâmetros: 2)`
- `public PlayerTrinketsRemove(parâmetros: 2)`
- `public static RemoveUnlockedFollowerSkin(parâmetros: 1)`
- `public static SetFollowerSkinUnlocked(parâmetros: 1)`
- `public special-name set_PlayerDamageDealt(parâmetros: 1)`
- `public special-name set_PlayerDamageReceived(parâmetros: 1)`
- `public static TryGetFollowerInfoByID(parâmetros: 2)`

### `DataManager+DepositedFollower`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public DepositedDay`
- `public FollowerInfo`
- `public Hatched`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`

### `DataManager+Variables`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const AssignedFollowersOutfits`
- `public static const BaalAndAymSpecialEncounterd`
- `public static const BaalNeedsRescue`
- `public static const BaalRescued`
- `public static const BeatenDeathCat`
- `public static const BeatenDungeon1`
- `public static const BeatenDungeon2`
- `public static const BeatenDungeon3`
- `public static const BeatenDungeon4`
- `public static const BeatenDungeon5`
- `public static const BeatenDungeon6`
- `public static const BeatenExecutioner`
- `public static const BeatenFirstMiniBoss`
- `public static const BeatenFourDungeons`
- `public static const BeatenOneDungeons`
- `public static const BeatenThreeDungeons`
- `public static const BeatenTwoDungeons`
- `public static const BeatenWitnessDungeon1`
- `public static const BeatenWitnessDungeon2`
- `public static const BeatenWitnessDungeon3`
- `public static const BeatenWitnessDungeon4`
- `public static const BeatenWolf`
- `public static const BeatenYngya`
- `public static const BirdConvo`
- `public static const BlacksmithShopFixed`
- `public static const BlacksmithSpokeAboutBrokenShop`
- `public static const BlizzardOfferedThisWinter`
- `public static const BlizzardOfferingsCompleted`
- `public static const BlizzardOfferingsGiven`
- `public static const CanBuildShrine`
- `public static const CanFindLeaderRelic`
- `public static const CanFindTarotCards`
- `public static const CanShowExecutionerRoom1`
- `public static const CanShowExecutionerRoom2`
- `public static const CanUnlockRelics`
- `public static const ChefShopDoublePrices`
- `public static const ChemachOnboardedSin`
- `public static const CompletedBlacksmithJobBoard`
- `public static const CompletedDecoJobBoard`
- `public static const CompletedFlockadeJobBoard`
- `public static const DepositFinalFollowerNPC`
- `public static const FirstFollowerRescue`
- `public static const FirstTimeSeedMarketplace`
- `public static const FollowerShopUses`
- `public static const GetFirstFollower`
- `public static const GivenFreeDungeonFollower`
- `public static const HaroConversationCompleted`
- `public static const OnboardedDepositFollowerNPC`
- `public static const OnboardedRotHelobFollowers`
- `public static const PlayerHasFollowers`
- `public static const PromoteFollowerExplained`
- `public static const RatauExplainsFollowers`
- `public static const SeedMarketPlacePostGame`
- `public static const ShowLoyaltyBars`

### `DeadFollowerInformationBox`

Assembly: `Assembly-CSharp.dll`  
Base: `FollowerSelectItem`  
Modificadores: `public`

Campos relevantes:
- `private _ageHeaderText`
- `private _ageText`
- `private _causeOfDeathText`
- `private _followerContainer`
- `private _followerName`
- `private _followerSpine`
- `private _timeOfDeathText`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `protected virtual ConfigureImpl(parâmetros: 0)`
- `private OnButtonClicked(parâmetros: 0)`
- `public virtual OnRecycled(parâmetros: 0)`

### `DeadWorshipper`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public DeadAnimation`
- `public static DeadWorshippers`
- `public DieAnimation`
- `public Flowers`
- `public followerInfo`
- `public freezingParticle`
- `public ItemIndicator`
- `public PlayAnimation`
- `private rotSequencePlayed`
- `public Rotted`
- `public RottenParticles`
- `public Spine`
- `public Structure`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <PlaceRotPathing>b__46_0(parâmetros: 1)`
- `private <PlaceRotRubble>b__47_0(parâmetros: 1)`
- `public AddWorshipper(parâmetros: 0)`
- `private AnimationState_End(parâmetros: 1)`
- `public BounceOutFromPosition(parâmetros: 1)`
- `public BounceOutFromPosition(parâmetros: 2)`
- `private Data(parâmetros: 0)`
- `private DeactivateSpine(parâmetros: 0)`
- `private GetRandomTilesInDirection(parâmetros: 4)`
- `public special-name get_IsRotten(parâmetros: 0)`
- `public special-name get_ShowWidget(parâmetros: 0)`
- `public special-name get_StructureInfo(parâmetros: 0)`
- `public HideBody(parâmetros: 0)`
- `public HideIndicator(parâmetros: 0)`
- `public IsWithinScreenView(parâmetros: 0)`
- `private OnBrainAssigned(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public OnNewDayStarted(parâmetros: 0)`
- `private PlaceRotPathing(parâmetros: 1)`
- `private PlaceRotRubble(parâmetros: 1)`
- `private PlaceRubble(parâmetros: 3)`
- `public RemoveWorshipper(parâmetros: 0)`
- `private RotDeathSequence(parâmetros: 0)`
- `private RottedIE(parâmetros: 0)`
- `private ScaleOverTime(parâmetros: 3)`
- `public SetOutfit(parâmetros: 0)`
- `public SetOutfit(parâmetros: 1)`
- `private SetRotten(parâmetros: 0)`
- `public Setup(parâmetros: 0)`
- `public ShowBody(parâmetros: 0)`
- `public ShowIndicator(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private StructureModified(parâmetros: 1)`
- `private WaitRotten(parâmetros: 0)`
- `public WrapBody(parâmetros: 0)`

### `DeathCatController`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <DroppingFervour>k__BackingField`
- `private backgroundBreak1Animation`
- `private backgroundBreak2Animation`
- `private backgroundBreak3Animation`
- `private backgroundBreak4Animation`
- `public BChain1Spine`
- `public BChain2Spine`
- `public BChain3Spine`
- `public BChain4Spine`
- `private blackFade`
- `private breakAnimation`
- `private brokenAnimation`
- `private cagedFollowers`
- `private cages`
- `public Chain1Spine`
- `public Chain2Spine`
- `public Chain3Spine`
- `private chainedFollowers`
- `public conversation0`
- `public conversation0_B`
- `public conversation0_C`
- `public conversation1`
- `public conversation2`
- `public conversation3`
- `public conversation4`
- `public conversation5`
- `public conversation6_A`
- `public conversation6_B`
- `private static count`
- `private deathCatBig`
- `private deathCatClone`
- `private deathCatCloneCamera`
- `private deathCatLighting`
- `private distortionObject`
- `private eyeBones`
- `private eyes`
- `private eyesManager`
- `private fervourTimeDropInterval`
- `private followerChains`
- `private followerChainsParent`
- `private followerSpawn`
- `private followerToSpawn`
- `private static const MAX_FOLLOWERS`
- `private playerBehind`
- `private playerBehindTargetPosition`
- `private playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <DeathCatBigTransformIE>b__90_0(parâmetros: 0)`
- `private <DeathCatBigTransformIE>b__90_1(parâmetros: 0)`
- `private <DeathCatBigTransformIE>b__90_2(parâmetros: 0)`
- `private <DeathCatBigTransformIE>g__SpawnChainedFollower|90_3(parâmetros: 2)`
- `private <IKneelCallback>b__73_3(parâmetros: 0)`
- `private <OnSpineEvent>b__76_0(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `public DeathCatBigTransform(parâmetros: 0)`
- `private DeathCatBigTransformIE(parâmetros: 0)`
- `public DeathCatCloneTransform(parâmetros: 0)`
- `private DeathCatCloneTransformIE(parâmetros: 0)`
- `public DeathCatKilled(parâmetros: 0)`
- `private DeathCatKilledIE(parâmetros: 0)`
- `private DelayCallback(parâmetros: 2)`
- `private DoSlowMo(parâmetros: 0)`
- `private DropFollower(parâmetros: 2)`
- `private GetFollowerPosition(parâmetros: 1)`
- `public special-name get_DroppingFervour(parâmetros: 0)`
- `private Guardian1_OnDie(parâmetros: 5)`
- `private IKneelCallback(parâmetros: 0)`
- `private InitializeFollowers(parâmetros: 0)`
- `public InitPlayerWalking(parâmetros: 0)`
- `private IntroIE(parâmetros: 0)`
- `public KneelCallback(parâmetros: 0)`
- `private LateUpdate(parâmetros: 0)`
- `private MurderDeathCat(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnLanguageChanged(parâmetros: 0)`
- `private OnSpineEvent(parâmetros: 1)`
- `public Play(parâmetros: 0)`
- `public RefuseToKneel(parâmetros: 0)`
- `private RefuseToKneelRoutine(parâmetros: 0)`
- `private ResetPlayerWalking(parâmetros: 0)`
- `private Save(parâmetros: 0)`
- `public special-name set_DroppingFervour(parâmetros: 1)`
- `private SkipIntro(parâmetros: 0)`
- `public SoundTrigger1(parâmetros: 0)`
- `private SpawnFollowersInCage(parâmetros: 0)`
- `private SpawnFollowersInCageIE(parâmetros: 0)`

### `DeathCatController+<<DeathCatBigTransformIE>g__SpawnChainedFollower|90_3>d`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public delay`
- `public index`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DeathCatController+<>c__DisplayClass98_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public follower`
- `public waiting`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <DropFollower>b__0(parâmetros: 0)`

### `DeathCatController+<DeathCatKilledIE>d__93`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`
- `private <>8__2`
- `private <choice>5__4`
- `private <Follower>5__2`
- `private <g>5__3`
- `private <i>5__5`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DeathCatController+<DropFollower>d__98`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`
- `public follower`
- `public index`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DeathCatController+<SpawnFollowersInCageIE>d__71`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <half>5__2`
- `private <i>5__3`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `Demon`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `protected followerID`
- `private followerInfo`
- `private forcedLevel`
- `protected MasterHealth`
- `protected MasterState`
- `protected _Master`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `protected virtual BiomeGenerator_OnBiomeChangeRoom(parâmetros: 0)`
- `public static GetDemonLeftovers(parâmetros: 0)`
- `public special-name get_FollowerInfo(parâmetros: 0)`
- `public special-name get_Level(parâmetros: 0)`
- `protected special-name get_Master(parâmetros: 0)`
- `private Health_OnDie(parâmetros: 1)`
- `public virtual Init(parâmetros: 2)`
- `protected virtual OnDestroy(parâmetros: 0)`
- `public SetMaster(parâmetros: 1)`
- `protected virtual SetSkin(parâmetros: 0)`
- `protected special-name set_Master(parâmetros: 1)`
- `protected virtual Start(parâmetros: 0)`

### `DemonFollowerItem`

Assembly: `Assembly-CSharp.dll`  
Base: `FollowerSelectItem`  
Modificadores: `public`

Campos relevantes:
- `private _demonDescription`
- `private _demonIcon`
- `private _demonName`
- `private _demonSpine`
- `private _effectsContainer`
- `private _effectsText`
- `private _followerName`
- `private _iconNumber`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `protected virtual ConfigureImpl(parâmetros: 0)`

### `DemonModel`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public static const Arrows`
- `public static const Aym`
- `public static const Baal`
- `public static const Chompy`
- `public static const ChosenChild`
- `public static const Collector`
- `public static const Exploder`
- `public static const Heket`
- `public static const Kallamar`
- `public static const kDemonArchetypeLimit`
- `public static const Leshy`
- `public static const Rot`
- `public static const Shamura`
- `public static const Shooty`
- `public static const Spirit`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public static AvailableFollowersForDemonConversion(parâmetros: 0)`
- `public static GetDemonIcon(parâmetros: 1)`
- `public static GetDemonName(parâmetros: 1)`
- `public static GetDemonType(parâmetros: 1)`
- `public static GetDemonUpgradeDescription(parâmetros: 1)`
- `public static GetDescription(parâmetros: 1)`
- `public static GetDescription(parâmetros: 2)`
- `public static GetTitle(parâmetros: 2)`

### `DemonSelectionButton`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private demonType`
- `private descriptionText`
- `private followerID`
- `private titleText`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public Init(parâmetros: 2)`
- `public virtual OnDeselect(parâmetros: 1)`
- `public virtual OnSelect(parâmetros: 1)`

### `DLCRebuildableShop`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `private broken`
- `private canRestoreEffect`
- `private cost`
- `private id`
- `private onBuild`
- `public static OnRestored`
- `private repairParticles`
- `private requiredVariableToBuild`
- `private restored`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public Break(parâmetros: 0)`
- `public virtual GetLabel(parâmetros: 0)`
- `public special-name get_canRestore(parâmetros: 0)`
- `public special-name get_Cost(parâmetros: 0)`
- `private special-name get_IsRestored(parâmetros: 0)`
- `public virtual OnInteract(parâmetros: 1)`
- `private RepairIE(parâmetros: 0)`
- `public Restore(parâmetros: 0)`
- `private SetBroken(parâmetros: 0)`
- `public SetInteractable(parâmetros: 0)`
- `private SetRestored(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `public Update(parâmetros: 0)`
- `private UpdateCarving(parâmetros: 0)`

### `DLCSlot+DLC`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Cultist`
- `public static const DLC_1`
- `public static const Heretic`
- `public static const Pilgrim`
- `public static const Sinful`
- `public value__`

### `DoctrineUpgradeSystem+DoctrineCategory`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const FollowerAction`
- `public static const None`
- `public static const Ritual`
- `public static const Trait`
- `public value__`

### `DoctrineUpgradeSystem+DoctrineType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Category_Afterlife`
- `public static const Category_Food`
- `public static const Category_LawAndOrder`
- `public static const Category_Possession`
- `public static const Category_WorkAndWorship`
- `public static const Count`
- `public static const DeathSacrifice_BuildingGoodGraves`
- `public static const DeathSacrifice_BuildingReturnToEarth`
- `public static const DeathSacrifice_Funeral`
- `public static const DeathSacrifice_RessurectionRitual`
- `public static const DeathSacrifice_TraitDesensitisedToDeath`
- `public static const DeathSacrifice_TraitOldDieYoung`
- `public static const DeathSacrifice_TraitRespectElders`
- `public static const DeathSacrifice_TraitSacrificeEnthusiast`
- `public static const LawOrder_AscendFollower`
- `public static const LawOrder_AssignFaithEnforcerRitual`
- `public static const LawOrder_AssignTaxCollectorRitual`
- `public static const LawOrder_FightPitRitual`
- `public static const LawOrder_JudgementRitual`
- `public static const LawOrder_MurderFollower`
- `public static const LawOrder_TraitDisciplinarian`
- `public static const LawOrder_TraitLibertarian`
- `public static const None`
- `public static const Pleasure_Allegiance`
- `public static const Pleasure_AtoneSin`
- `public static const Pleasure_Cannibal`
- `public static const Pleasure_Doctrinal_Extremist`
- `public static const Pleasure_Fertility`
- `public static const Pleasure_Nudist`
- `public static const Pleasure_Purge`
- `public static const Pleasure_Violent_Extremist`
- `public static const Possessions_AlmsToPoorRitual`
- `public static const Possessions_Bribe`
- `public static const Possessions_DonationRitual`
- `public static const Possessions_ExtortTithes`
- `public static const Possessions_MoreFaithFromHomes`
- `public static const Possessions_MoreFaithFromRituals`
- `public static const Possessions_TraitFalseIdols`
- `public static const Possessions_TraitMaterialistic`
- `public static const Special_BecomeDisciple`
- `public static const Special_ReadMind`
- `public static const Sustenance_TraitHarvestRitual`
- `public static const Winter_Follower_Wedding_Ritual`
- `public static const Winter_FurnaceFollower`
- `public static const Winter_RanchHarvest`
- `public static const WorkWorship_Inspire`
- `public static const WorkWorship_Intimidate`

### `DoctrineUpgradeSystem+DoctrineUnlockType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Building`
- `public static const FollowerAbility`
- `public static const None`
- `public static const Ritual`
- `public static const Trait`
- `public value__`

### `DooglerMageMiniBoss`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private <Damage>k__BackingField`
- `private <FollowPlayer>k__BackingField`
- `private amountBigLightningStrikes`
- `public amountSingleLightningStrikes`
- `public Angle`
- `private angleBetweenAvalanchesSpiral`
- `private AttackDelay`
- `public AttackDelayTime`
- `protected Attacking`
- `private static attackParryWindow`
- `public attackSoundPath`
- `public AttackTimer`
- `public AttackVO`
- `public AttackWithinRange`
- `private avalanchePoints`
- `public BasicTeleportStartSFX`
- `private BellCastTime`
- `public BigCrossStrikeSFX`
- `public BigLightningAdjacentStrikeDistance`
- `public BigLightningIndividualStrikesDelay`
- `public BigLightningTimeBetweenStrikes`
- `public CanBeInterrupted`
- `private canBeParried`
- `public castAnim`
- `public castDownAnim`
- `public castForwardAnim`
- `public castSpiralAnim`
- `private chasingAvalancheFlashAfter`
- `public ChasingLineAttackSFX`
- `public ChasingLineExplosionSFX`
- `public CircleAttackTimer`
- `public CircleCastOffset`
- `public CircleCastRadius`
- `public damageColliderEvents`
- `public DeathVO`
- `public DefensiveAttack`
- `public DelayAfterFlash1`
- `public DelayAfterFlash2`
- `private delayAttackChasing`
- `private delayAttackSpiral`
- `public TeleportMinDistance`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <LoadAssets>b__125_0(parâmetros: 1)`
- `public virtual Awake(parâmetros: 0)`
- `public virtual BeAlarmed(parâmetros: 1)`
- `protected BigLightningAttack(parâmetros: 0)`
- `private BiomeGenerator_OnBiomeChangeRoom(parâmetros: 0)`
- `private CastFlashTeleportMechanicRoutine(parâmetros: 1)`
- `public CastOoglerBell(parâmetros: 0)`
- `private CastTeleportMechanicRoutine(parâmetros: 2)`
- `protected ChasingLightningAttack(parâmetros: 0)`
- `protected ChooseNextFarRangeAttack(parâmetros: 0)`
- `private CloseRangeAttackPlayer(parâmetros: 0)`
- `private CreateBeam(parâmetros: 2)`
- `public DoStaffDownSpineEvent(parâmetros: 0)`
- `protected DropAvalanche(parâmetros: 1)`
- `private DropAvalanches(parâmetros: 0)`
- `private EnableDamageCollider(parâmetros: 2)`
- `private FindPath(parâmetros: 1)`
- `protected Flash1Attack(parâmetros: 0)`
- `protected Flash2Attack(parâmetros: 0)`
- `private GetDistantRandomPoint(parâmetros: 0)`
- `private GetNextMeleeAttack(parâmetros: 0)`
- `private GetNextRangedAttack(parâmetros: 0)`
- `public GetShuffledEnumList<1>(parâmetros: 1)`
- `private GetTeleportFleePosition(parâmetros: 0)`
- `public special-name get_CanSpawnBell(parâmetros: 0)`
- `public special-name get_Damage(parâmetros: 0)`
- `public special-name get_FollowPlayer(parâmetros: 0)`
- `public special-name get_Phase(parâmetros: 0)`
- `public GiveSkin(parâmetros: 1)`
- `protected IndividualLightningStrikes(parâmetros: 0)`
- `public KeepDistanceFromPlayer(parâmetros: 0)`
- `private LoadAssets(parâmetros: 0)`
- `private LookAtTarget(parâmetros: 0)`
- `private OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `public special-name set_FollowPlayer(parâmetros: 1)`

### `DoorRoomLocationManager+<>c__DisplayClass20_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public follower`
- `public waiting`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <DeathCatRelicSequenceIE>b__0(parâmetros: 0)`
- `internal <DeathCatRelicSequenceIE>b__1(parâmetros: 0)`

### `DoorRoomLocationManager+<>c__DisplayClass20_2`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public spawnedFollower`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <DeathCatRelicSequenceIE>b__3(parâmetros: 0)`

### `DoorRoomLocationManager+<PlaySoundDelay>d__21`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public spawnedFollower`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonLeaderMechanics`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private addedFakeHealth`
- `private alternateConversation`
- `private awakeCallback`
- `private callback`
- `private cameraTarget`
- `private completed`
- `private conditionalVariables`
- `private controllerRumbleCurve`
- `private conversation`
- `private distortionObject`
- `private dungeonNumber`
- `private enemyRounds`
- `private enter`
- `private fadedRed`
- `private followerMaterial`
- `private followersDead`
- `private followerSpawnOffset`
- `private goopFloorParticle`
- `private hasEnemyRounds`
- `private hasQuestion`
- `private hasTraps`
- `private idle`
- `private insideAtmosParam`
- `public static Instance`
- `private introStarted`
- `private introType`
- `private isCombatFollower`
- `private isExecutioner`
- `private isInside`
- `private isRottingFollower`
- `private static readonly LeaderEncounterColorBoost`
- `private leaderNewMaterial`
- `private leaderOldMaterial`
- `private leaderSpine`
- `private lightOverride`
- `private maxScreenShake`
- `private midCombatTimestamp`
- `private middleCollider`
- `private modifiedMaterials`
- `private music`
- `private playerAnimsPlayed`
- `private spawnedFollowers`
- `private spawnsFollower`
- `private startedInteraction`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <AskQuestionIE>b__109_0(parâmetros: 0)`
- `private <AskQuestionIE>b__109_1(parâmetros: 0)`
- `private <BeginEnemyRoundsIE>b__92_0(parâmetros: 0)`
- `private <BeginEnemyRoundsIE>b__92_1(parâmetros: 1)`
- `private <DrawnOutIntroIE>b__79_0(parâmetros: 0)`
- `private <GiveHealthIE>b__106_0(parâmetros: 0)`
- `private <InstantSpawnIntroIE>b__80_0(parâmetros: 0)`
- `private <PodiumIntroIE>b__82_0(parâmetros: 0)`
- `private <SpawnDistortionObject>b__89_0(parâmetros: 0)`
- `private ACallbackIE(parâmetros: 0)`
- `public AlternateDungeon1Leader3(parâmetros: 0)`
- `public AlternateDungeon2Leader1(parâmetros: 0)`
- `public AlternateDungeon2Leader2(parâmetros: 0)`
- `public AlternateDungeon2Leader4(parâmetros: 0)`
- `public AlternateDungeon2Leader5(parâmetros: 0)`
- `public AlternateDungeon3Leader3(parâmetros: 0)`
- `public AlternateDungeon3Leader4(parâmetros: 0)`
- `public AskQuestion(parâmetros: 0)`
- `private AskQuestionIE(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private BCallbackIE(parâmetros: 0)`
- `public BeginEnemyRounds(parâmetros: 0)`
- `private BeginEnemyRoundsIE(parâmetros: 0)`
- `public Bow(parâmetros: 0)`
- `private BowIE(parâmetros: 0)`
- `private CanMutateFollower(parâmetros: 1)`
- `public CompleteRoom(parâmetros: 0)`
- `public ConvertAllMapNodes(parâmetros: 0)`
- `private ConvertAllMapNodesIE(parâmetros: 0)`
- `public ConvertMiniBossNodeToBossNode(parâmetros: 0)`
- `private ConvertMiniBossNodeToBossNodeIE(parâmetros: 0)`
- `private DamageEnemies(parâmetros: 1)`
- `private DrawnOutIntroIE(parâmetros: 0)`
- `public Dungeon2Encounter1(parâmetros: 0)`
- `public Dungeon2Encounter3(parâmetros: 0)`
- `public Dungeon3Encounter1(parâmetros: 0)`
- `public Dungeon3Encounter2(parâmetros: 0)`
- `public Dungeon4Encounter1(parâmetros: 0)`
- `public EndConversation(parâmetros: 0)`
- `private FollowerDied(parâmetros: 5)`
- `public LightningStrikePlayer(parâmetros: 0)`
- `private Make3FollowersMutatedIE(parâmetros: 1)`
- `public MakeAllFollowersIll(parâmetros: 0)`
- `private MakeAllFollowersIllIE(parâmetros: 0)`
- `public MakeAllFollowersStarving(parâmetros: 0)`
- `private MakeAllFollowersStarvingIE(parâmetros: 0)`
- `private MakeFollowerIll(parâmetros: 2)`
- `private MakeFollowerMutated(parâmetros: 2)`
- `public MakeFollowerMutatedAndBeginCombat(parâmetros: 0)`
- `private MakeFollowerStarving(parâmetros: 2)`
- `public MakeRandomFollowerIll(parâmetros: 0)`
- `private MakeRandomFollowerIllIE(parâmetros: 0)`
- `public MakeRandomFollowerMutated(parâmetros: 0)`
- `private MakeRandomFollowerMutatedIE(parâmetros: 0)`
- `public MakeRandomFollowerStarving(parâmetros: 0)`
- `private MakeRandomFollowerStarvingIE(parâmetros: 0)`
- `private OnInteraction(parâmetros: 1)`
- `private SetFollowerOutfit(parâmetros: 2)`
- `private SetPlayerAnimations(parâmetros: 1)`
- `public SetRottingCombatFollower(parâmetros: 1)`
- `private SpawnFollower(parâmetros: 2)`
- `public SpawnInCombatFollower(parâmetros: 0)`
- `private SpawnInCombatFollowerIE(parâmetros: 0)`

### `DungeonLeaderMechanics+<>c`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__123_0`
- `public static <>9__137_0`
- `public static <>9__87_0`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <FadeRedAway>b__87_0(parâmetros: 0)`
- `internal <FollowerDied>b__123_0(parâmetros: 2)`
- `internal <MakeFollowerMutatedAndBeginCombat>b__137_0(parâmetros: 0)`

### `DungeonLeaderMechanics+<Make3FollowersMutatedIE>d__138`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <angleBetween>5__4`
- `private <delay>5__6`
- `private <i>5__7`
- `private <possibleFollowers>5__2`
- `private <startingAngle>5__5`
- `private <total>5__3`
- `public callback`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonLeaderMechanics+<MakeAllFollowersIllIE>d__128`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <angleBetween>5__4`
- `private <delay>5__6`
- `private <i>5__7`
- `private <possibleFollowers>5__2`
- `private <startingAngle>5__5`
- `private <total>5__3`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonLeaderMechanics+<MakeAllFollowersStarvingIE>d__133`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <angleBetween>5__4`
- `private <delay>5__7`
- `private <distanceBetween>5__6`
- `private <i>5__8`
- `private <possibleFollowers>5__2`
- `private <startingAngle>5__5`
- `private <total>5__3`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonLeaderMechanics+<MakeFollowerIll>d__126`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <e>5__3`
- `private <followerIllnessWarning>5__5`
- `private <i>5__6`
- `private <offset>5__2`
- `private <track>5__4`
- `public delay`
- `public spawnedFollower`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonLeaderMechanics+<MakeFollowerMutated>d__136`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <e>5__3`
- `private <i>5__5`
- `private <offset>5__2`
- `private <track>5__4`
- `public delay`
- `public spawnedFollower`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonLeaderMechanics+<MakeFollowerStarving>d__131`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <e>5__3`
- `private <followerStarvingWArning>5__5`
- `private <i>5__6`
- `private <offset>5__2`
- `private <track>5__4`
- `public delay`
- `public spawnedFollower`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonLeaderMechanics+<MakeRandomFollowerIllIE>d__125`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <possibleFollowers>5__2`
- `private <spawnedFollower>5__3`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonLeaderMechanics+<MakeRandomFollowerMutatedIE>d__135`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <possibleFollowers>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonLeaderMechanics+<MakeRandomFollowerStarvingIE>d__130`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <possibleFollowers>5__2`
- `private <spawnedFollower>5__3`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonLeaderMechanics+<SpawnInCombatFollowerIE>d__121`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <i>5__4`
- `private <possibleFollowers>5__2`
- `private <spawnPositions>5__3`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonMissionaryFollower`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <IsActivated>k__BackingField`
- `public Type`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public special-name get_IsActivated(parâmetros: 0)`
- `public GoToRandomEntrance(parâmetros: 0)`
- `private HiddenInBushSequence(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private PlayHiddenInBushSequence(parâmetros: 0)`
- `public special-name set_IsActivated(parâmetros: 1)`
- `private Update(parâmetros: 0)`
- `private WaitForEndOfPath(parâmetros: 1)`

### `DungeonMissionaryFollower+<HiddenInBushSequence>d__9`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <follower>5__2`
- `private <playerFarming>5__3`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonMissionaryFollower+<WaitForEndOfPath>d__11`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public state`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonMissionaryFollower+HiddenType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const HiddenInBush`
- `public static const HiddenInChest`
- `public value__`

### `DungeonWorldMapIcon+NodeType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Base`
- `public static const Completed`
- `public static const Door`
- `public static const Dungeon1`
- `public static const Dungeon5`
- `public static const Dungeon5_Boss`
- `public static const Dungeon5_Follower`
- `public static const Dungeon5_GhostNPC`
- `public static const Dungeon5_MiniBoss`
- `public static const Dungeon5_Puzzle`
- `public static const Dungeon5_Story`
- `public static const Dungeon5_Witness`
- `public static const Dungeon6`
- `public static const Dungeon6_Boss`
- `public static const Dungeon6_Follower`
- `public static const Dungeon6_GhostNPC`
- `public static const Dungeon6_MiniBoss`
- `public static const Dungeon6_Puzzle`
- `public static const Dungeon6_Story`
- `public static const Dungeon6_Witness`
- `public static const GhostResource`
- `public static const Key`
- `public static const Key_2`
- `public static const Key_3`
- `public static const Lock`
- `public static const Lock_2`
- `public static const Lock_3`
- `public static const Random`
- `public static const Reward`
- `public static const Shrine`
- `public value__`
- `public static const Yngya`

### `DynamicNotification_DissentingFolllower`

Assembly: `Assembly-CSharp.dll`  
Base: `DynamicNotificationData`  
Modificadores: `public`

Campos relevantes:
- `private _dissenterFollowerIDs`
- `private _soonestLeaverID`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public AddFollower(parâmetros: 1)`
- `public virtual special-name get_CurrentProgress(parâmetros: 0)`
- `public virtual special-name get_HasDynamicProgress(parâmetros: 0)`
- `public virtual special-name get_HasProgress(parâmetros: 0)`
- `public virtual special-name get_IsEmpty(parâmetros: 0)`
- `public virtual special-name get_SkinColor(parâmetros: 0)`
- `public virtual special-name get_SkinName(parâmetros: 0)`
- `public virtual special-name get_TotalCount(parâmetros: 0)`
- `public virtual special-name get_Type(parâmetros: 0)`
- `private RecalculateSoonestLeaver(parâmetros: 0)`
- `public RemoveFollower(parâmetros: 1)`
- `public UpdateFollowers(parâmetros: 0)`

### `DynamicNotification_DrunkFolllower`

Assembly: `Assembly-CSharp.dll`  
Base: `DynamicNotificationData`  
Modificadores: `public`

Campos relevantes:
- `private _drunkFollowerIDs`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public AddFollower(parâmetros: 1)`
- `public virtual special-name get_CurrentProgress(parâmetros: 0)`
- `public virtual special-name get_HasDynamicProgress(parâmetros: 0)`
- `public virtual special-name get_HasProgress(parâmetros: 0)`
- `public virtual special-name get_IsEmpty(parâmetros: 0)`
- `public virtual special-name get_SkinColor(parâmetros: 0)`
- `public virtual special-name get_SkinName(parâmetros: 0)`
- `public virtual special-name get_TotalCount(parâmetros: 0)`
- `public virtual special-name get_Type(parâmetros: 0)`
- `public RemoveFollower(parâmetros: 1)`
- `public UpdateFollowers(parâmetros: 0)`

### `DynamicNotification_ExhaustedFolllower`

Assembly: `Assembly-CSharp.dll`  
Base: `DynamicNotificationData`  
Modificadores: `public`

Campos relevantes:
- `private _exhaustedFollowerIDs`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public AddFollower(parâmetros: 1)`
- `public virtual special-name get_CurrentProgress(parâmetros: 0)`
- `public virtual special-name get_HasDynamicProgress(parâmetros: 0)`
- `public virtual special-name get_HasProgress(parâmetros: 0)`
- `public virtual special-name get_IsEmpty(parâmetros: 0)`
- `public virtual special-name get_SkinColor(parâmetros: 0)`
- `public virtual special-name get_SkinName(parâmetros: 0)`
- `public virtual special-name get_TotalCount(parâmetros: 0)`
- `public virtual special-name get_Type(parâmetros: 0)`
- `public RemoveFollower(parâmetros: 1)`
- `public UpdateFollowers(parâmetros: 0)`

### `DynamicNotification_FreezingFolllower`

Assembly: `Assembly-CSharp.dll`  
Base: `DynamicNotificationData`  
Modificadores: `public`

Campos relevantes:
- `private _freezingFollowerIDs`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public AddFollower(parâmetros: 1)`
- `public virtual special-name get_CurrentProgress(parâmetros: 0)`
- `public virtual special-name get_HasDynamicProgress(parâmetros: 0)`
- `public virtual special-name get_HasProgress(parâmetros: 0)`
- `public virtual special-name get_IsEmpty(parâmetros: 0)`
- `public virtual special-name get_SkinColor(parâmetros: 0)`
- `public virtual special-name get_SkinName(parâmetros: 0)`
- `public virtual special-name get_TotalCount(parâmetros: 0)`
- `public virtual special-name get_Type(parâmetros: 0)`
- `public RemoveFollower(parâmetros: 1)`
- `public UpdateFollowers(parâmetros: 0)`

### `DynamicNotification_HomelessFollower`

Assembly: `Assembly-CSharp.dll`  
Base: `DynamicNotificationData`  
Modificadores: `public`

Campos relevantes:
- `private FollowersCount`
- `private HouseCount`
- `private PrevTotalCount`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public CheckAll(parâmetros: 0)`
- `private CheckEnoughBeds(parâmetros: 0)`
- `public CheckFollowerCount(parâmetros: 0)`
- `public virtual special-name get_CurrentProgress(parâmetros: 0)`
- `public virtual special-name get_HasDynamicProgress(parâmetros: 0)`
- `public virtual special-name get_HasProgress(parâmetros: 0)`
- `public virtual special-name get_IsEmpty(parâmetros: 0)`
- `public virtual special-name get_SkinColor(parâmetros: 0)`
- `public virtual special-name get_SkinName(parâmetros: 0)`
- `public virtual special-name get_TotalCount(parâmetros: 0)`
- `public virtual special-name get_Type(parâmetros: 0)`
- `public OnStructureAdded(parâmetros: 1)`
- `public OnStructuresPlaced(parâmetros: 0)`

### `DynamicNotification_InjuredFolllower`

Assembly: `Assembly-CSharp.dll`  
Base: `DynamicNotificationData`  
Modificadores: `public`

Campos relevantes:
- `private _injuredFollowerIDs`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public AddFollower(parâmetros: 1)`
- `public virtual special-name get_CurrentProgress(parâmetros: 0)`
- `public virtual special-name get_HasDynamicProgress(parâmetros: 0)`
- `public virtual special-name get_HasProgress(parâmetros: 0)`
- `public virtual special-name get_IsEmpty(parâmetros: 0)`
- `public virtual special-name get_SkinColor(parâmetros: 0)`
- `public virtual special-name get_SkinName(parâmetros: 0)`
- `public virtual special-name get_TotalCount(parâmetros: 0)`
- `public virtual special-name get_Type(parâmetros: 0)`
- `public RemoveFollower(parâmetros: 1)`
- `public UpdateFollowers(parâmetros: 0)`

### `DynamicNotification_SickFolllower`

Assembly: `Assembly-CSharp.dll`  
Base: `DynamicNotificationData`  
Modificadores: `public`

Campos relevantes:
- `private _sickFollowerIDs`
- `private _soonestDeathID`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public AddFollower(parâmetros: 1)`
- `public virtual special-name get_CurrentProgress(parâmetros: 0)`
- `public virtual special-name get_HasDynamicProgress(parâmetros: 0)`
- `public virtual special-name get_HasProgress(parâmetros: 0)`
- `public virtual special-name get_IsEmpty(parâmetros: 0)`
- `public virtual special-name get_SkinColor(parâmetros: 0)`
- `public virtual special-name get_SkinName(parâmetros: 0)`
- `public virtual special-name get_TotalCount(parâmetros: 0)`
- `public virtual special-name get_Type(parâmetros: 0)`
- `private RecalculateSoonestDeath(parâmetros: 0)`
- `public RemoveFollower(parâmetros: 1)`
- `public UpdateFollowers(parâmetros: 0)`

### `DynamicNotification_StarvingFollower`

Assembly: `Assembly-CSharp.dll`  
Base: `DynamicNotificationData`  
Modificadores: `public`

Campos relevantes:
- `private PrevTotalCount`
- `private _soonestStarverID`
- `public _starvingFollowerIDs`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public AddFollower(parâmetros: 1)`
- `private CheckThoughts(parâmetros: 0)`
- `public virtual special-name get_CurrentProgress(parâmetros: 0)`
- `public virtual special-name get_HasDynamicProgress(parâmetros: 0)`
- `public virtual special-name get_HasProgress(parâmetros: 0)`
- `public virtual special-name get_IsEmpty(parâmetros: 0)`
- `public virtual special-name get_SkinColor(parâmetros: 0)`
- `public virtual special-name get_SkinName(parâmetros: 0)`
- `public virtual special-name get_TotalCount(parâmetros: 0)`
- `public virtual special-name get_Type(parâmetros: 0)`
- `private RecalculateSoonestStarver(parâmetros: 0)`
- `public RemoveFollower(parâmetros: 1)`
- `public UpdateFollowers(parâmetros: 0)`

### `EnemyArcher+<ShootArrowRoutine>d__66`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <Progress>5__3`
- `private <time>5__2`
- `private <x>5__4`
- `public hasCharge`
- `public maxDelay`
- `public minDelay`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyBlueJellySpawner`

Assembly: `Assembly-CSharp.dll`  
Base: `EnemyJellyCharger`  
Modificadores: `public`

Campos relevantes:
- `private attackAnimation`
- `private attackChargeDur`
- `private attackCooldown`
- `private attackDistance`
- `private attacking`
- `private attackOnHit`
- `private attackTimer`
- `private canAttack`
- `private cDelayTeleport`
- `private charging`
- `private circleCastRadius`
- `private damageDuration`
- `public EndPoints`
- `public EndPointsLink`
- `private growEase`
- `private growSpeed`
- `private hpBar`
- `private isSpawnablesIncreasingDamageMultiplier`
- `private killSpawnablesOnDeath`
- `private maxEnemiesActive`
- `public Points`
- `public PointsLink`
- `private randomSpawnDirection`
- `private randomSpawnMaxDelay`
- `private randomSpawnMinDelay`
- `private randomTeleportMaxDelay`
- `private randomTeleportMinDelay`
- `public ShowDebug`
- `private spawnableEnemies`
- `private spawnAmountMax`
- `private spawnAmountMin`
- `private spawnAnimation`
- `private spawnCooldown`
- `private spawnDuration`
- `private spawnedAmount`
- `private spawnedEnemies`
- `private spawning`
- `private spawnRoutine`
- `private spawnSpitOutForce`
- `private spawnTime`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Attack(parâmetros: 0)`
- `private AttackCooldownIE(parâmetros: 0)`
- `private ChargeAttack(parâmetros: 0)`
- `private DelayTeleport(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `private OnDrawGizmos(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `private OnEnemyKilled(parâmetros: 5)`
- `public virtual OnHit(parâmetros: 4)`
- `private SetSpawnTime(parâmetros: 0)`
- `private SetTeleportTime(parâmetros: 0)`
- `private SpawnDelay(parâmetros: 0)`
- `private SpawnEnemy(parâmetros: 0)`
- `protected virtual Start(parâmetros: 0)`
- `private TeleportIE(parâmetros: 0)`
- `private TurnOnDamageColliderForDuration(parâmetros: 1)`
- `public virtual Update(parâmetros: 0)`
- `protected virtual UpdateMoving(parâmetros: 0)`

### `EnemyBrogyMiniboss`

Assembly: `Assembly-CSharp.dll`  
Base: `EnemyDual`  
Modificadores: `public`

Campos relevantes:
- `protected angularMovement`
- `private attack_10_angleIncrement`
- `private attack_10_angularSpeed`
- `private attack_10_delay`
- `private attack_10_duration`
- `private attack_10_movementSpeed`
- `private attack_10_projectileAngleRate`
- `private attack_10_projectileRate`
- `private attack_10_projectileSpeed`
- `private attack_10_Routine`
- `private attack_2_delay`
- `private attack_2_duration`
- `private attack_2_Routine`
- `private attack_3_delay`
- `private attack_3_duration`
- `private attack_3_projectilesAmount`
- `private attack_3_projectileSpeed`
- `private attack_3_Routine`
- `private attack_3_wavesAmount`
- `private attack_3_wavesRate`
- `private attack_4_chargeSpeed`
- `private attack_4_circleRadius`
- `private attack_4_circleSpeed`
- `private attack_4_delay`
- `private attack_4_duration`
- `private attack_4_Routine`
- `private attack_5_damageCollider`
- `private attack_5_delay`
- `private attack_5_duration`
- `private attack_5_length`
- `private attack_5_lineTrigger`
- `private attack_5_rageDuration`
- `private attack_5_Routine`
- `private attack_5_trackingSpeed`
- `private attack_6_angleIncrement`
- `private attack_6_angularSpeed`
- `private attack_6_delay`
- `private attack_6_duration`
- `private attack_6_projectileAngleRate`
- `private attack_6_projectileRate`
- `private attack_8_minDistancePlayer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Attack_10(parâmetros: 0)`
- `private Attack_2(parâmetros: 0)`
- `private Attack_3(parâmetros: 0)`
- `private Attack_4(parâmetros: 0)`
- `private Attack_5(parâmetros: 0)`
- `private Attack_6(parâmetros: 0)`
- `private Attack_7(parâmetros: 0)`
- `private Attack_8(parâmetros: 0)`
- `private Attack_9(parâmetros: 0)`
- `private Attack_Together(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `private BiomeGenerator_OnBiomeChangeRoom(parâmetros: 0)`
- `private CalculateBeamPosition(parâmetros: 1)`
- `private DisableAllDamageColliders(parâmetros: 0)`
- `private DisableDamageCollider(parâmetros: 1)`
- `private DisposeDamageColliders(parâmetros: 0)`
- `private EnableDamageCollider(parâmetros: 2)`
- `private EnableDamageColliderTime(parâmetros: 2)`
- `private FacePosition(parâmetros: 2)`
- `private FindPath(parâmetros: 1)`
- `protected virtual FixedUpdate(parâmetros: 0)`
- `public special-name get_CURRENT_BROGY_STATE(parâmetros: 0)`
- `public special-name get_FacingDirection(parâmetros: 0)`
- `private special-name get_IdleAnim(parâmetros: 0)`
- `private HasObstacle(parâmetros: 3)`
- `private IdleState(parâmetros: 0)`
- `private InitDamageColliders(parâmetros: 0)`
- `private KeepDistanceState(parâmetros: 0)`
- `protected Move(parâmetros: 1)`
- `protected Move(parâmetros: 2)`
- `protected MoveCircle(parâmetros: 2)`
- `private OnDamageTriggerEnter(parâmetros: 1)`
- `private OnDamageTriggerStay(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private OnHitEarly(parâmetros: 4)`

### `EnemyConversation`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private currentSpeech`
- `private gm`
- `private lastSpeech`
- `private static minDelayBetweenSpeechesCalm`
- `private static minDelayBetweenSpeechesStressed`
- `private nextSpeechTimestamp`
- `private static speechDurationCalm`
- `private static speechDurationStressed`
- `private speechEffectCalm`
- `private speechEffectStressed`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private OnBiomeChangeRoom(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private Speak(parâmetros: 2)`
- `private StopSpeech(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `EnemyDogMiniboss`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private active`
- `public AttackBurrowBurstSFX`
- `private attackBurrowInstanceSFX`
- `public AttackBurrowLoopSFX`
- `public AttackBurrowStartSFX`
- `public AttackJumpLandSFX`
- `private attackJumpWarningInstanceSFX`
- `public AttackJumpWarningVO`
- `public AttackVO`
- `public AttackVomitBombLaunchSFX`
- `public AttackVomitBombStartSFX`
- `public AttackVomitEnemyStartSFX`
- `public bombPrefab`
- `public BombSpeed`
- `public BurrowAttackAnimation`
- `public BurrowDiveCurve`
- `public BurrowDiveDuration`
- `public BurrowDiveHeight`
- `public BurrowDiveIntoGroundAnimation`
- `public BurrowEmergeDuration`
- `public BurrowEmergeHeight`
- `public BurrowHiddenAnimation`
- `public BurrowMoveSpeed`
- `public BurrowRecoveryTime`
- `public BurrowSpeedCurve`
- `public BurrowStunnedDuration`
- `private burrowUndergroundAttackDistance`
- `public BurrowUndergroundMaxTime`
- `public BurrowUndergroundMinTime`
- `public ChargeAttackAnimation`
- `public ChargeAttackCooldown`
- `public ChargeAttackPauseBeforeReposition`
- `public ChargeAttackRepositionHeight`
- `public ChargeAttackRepositionTime`
- `public ChargeAttackSignPostAnimation`
- `public ChargeAttackSpeed`
- `public ChargeAttackWallCollisionAnimation`
- `public CircleCastRadius`
- `private currentAttack`
- `private currentChargeAttack`
- `private currentSlamIndicator`
- `private loadedSlamIndicator`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Preload>b__169_0(parâmetros: 1)`
- `private <Preload>b__169_1(parâmetros: 1)`
- `private <Preload>b__169_2(parâmetros: 1)`
- `private ApplyForceRoutine(parâmetros: 1)`
- `public BombAttack(parâmetros: 0)`
- `public BurrowAttack(parâmetros: 0)`
- `private DelayedDestroy(parâmetros: 0)`
- `public DiveBombAttack(parâmetros: 0)`
- `private DoBurrowAttack(parâmetros: 0)`
- `private DoBurrowChase(parâmetros: 0)`
- `private DoBurrowDiveIntoGround(parâmetros: 0)`
- `private DoBurrowEmergeAttack(parâmetros: 0)`
- `private DoBurrowEmergeShoot(parâmetros: 0)`
- `private DoBurrowPauseBeforeEmerge(parâmetros: 0)`
- `private DoBurrowStunned(parâmetros: 0)`
- `private DoChargeAttack(parâmetros: 1)`
- `private DoChargeAttackCooldown(parâmetros: 0)`
- `private DoChargeAttackMovement(parâmetros: 0)`
- `private DoChargeAttackReposition(parâmetros: 0)`
- `private DoChargeAttackSignPost(parâmetros: 0)`
- `private DoChargeAttackWallCollision(parâmetros: 0)`
- `private DoDiveBombAttack(parâmetros: 1)`
- `private DoDiveBombLanding(parâmetros: 0)`
- `private DoDiveBombMovement(parâmetros: 0)`
- `public DoDiveImpactEffects(parâmetros: 0)`
- `private DoHowlLoop(parâmetros: 2)`
- `private DoSignpostDiveBombAttack(parâmetros: 0)`
- `private DoSpawnEnemies(parâmetros: 1)`
- `private DoVomitAnticipation(parâmetros: 0)`
- `private DoVomitAttack(parâmetros: 0)`
- `private DoVomitBombs(parâmetros: 0)`
- `private DoVomitShootVolley(parâmetros: 0)`
- `public GiveSkin(parâmetros: 1)`
- `private IsReadyForNextBossPhase(parâmetros: 0)`
- `private LerpFacingToCloserPlayer(parâmetros: 1)`
- `private LookAtClosestPlayer(parâmetros: 0)`
- `private OnCollisionEnter2D(parâmetros: 1)`
- `protected virtual OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`

### `EnemyDorryMiniboss`

Assembly: `Assembly-CSharp.dll`  
Base: `EnemyDual`  
Modificadores: `public`

Campos relevantes:
- `protected angularMovement`
- `private attack_12_chargeSpeed`
- `private attack_12_delay`
- `private attack_12_duration`
- `private attack_12_projectileAngleOffset`
- `private attack_12_projectileRate`
- `private attack_12_projectileSpeed`
- `private attack_12_Routine`
- `private attack_1_delay`
- `private attack_1_duration`
- `private attack_1_Routine`
- `private attack_2_A_delay`
- `private attack_2_A_duration`
- `private attack_2_B_delay`
- `private attack_2_B_duration`
- `private attack_2_Routine`
- `private attack_3_chargeSpeed`
- `private attack_3_delay`
- `private attack_3_duration`
- `private attack_3_ng_projectileAngleOffset`
- `private attack_3_ng_projectileRate`
- `private attack_3_ng_projectileSpeed`
- `private attack_3_Routine`
- `private attack_4_angleIncrement`
- `private attack_4_angularSpeed`
- `private attack_4_chargeSpeed`
- `private attack_4_delay`
- `private attack_4_duration`
- `private attack_4_Routine`
- `private attack_5_delay`
- `private attack_5_duration`
- `private attack_5_Routine`
- `private attack_6_chargeSpeed`
- `private attack_6_delay`
- `private attack_6_duration`
- `private attack_6_impactDistance`
- `private attack_6_Routine`
- `private attack_7_chargeSpeed`
- `private attack_7_delay`
- `private attack_7_duration`
- `private attack_7_playerMinDistance`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Attack_1(parâmetros: 0)`
- `private Attack_12(parâmetros: 0)`
- `private Attack_2(parâmetros: 0)`
- `private Attack_3(parâmetros: 0)`
- `private Attack_4(parâmetros: 0)`
- `private Attack_5(parâmetros: 0)`
- `private Attack_6(parâmetros: 0)`
- `private Attack_7(parâmetros: 0)`
- `private Attack_8(parâmetros: 0)`
- `private Attack_9(parâmetros: 0)`
- `private Attack_Together(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `private BiomeGenerator_OnBiomeChangeRoom(parâmetros: 0)`
- `private ChaseState(parâmetros: 0)`
- `private DisableAllDamageColliders(parâmetros: 0)`
- `private DisableDamageCollider(parâmetros: 1)`
- `private DisposeDamageColliders(parâmetros: 0)`
- `private EnableDamageCollider(parâmetros: 2)`
- `private EnableDamageColliderTime(parâmetros: 2)`
- `private FacePosition(parâmetros: 1)`
- `private FacePosition(parâmetros: 2)`
- `private FindPath(parâmetros: 1)`
- `protected virtual FixedUpdate(parâmetros: 0)`
- `public special-name get_CURRENT_DORRY_STATE(parâmetros: 0)`
- `public special-name get_FacingDirection(parâmetros: 0)`
- `private special-name get_IdleAnim(parâmetros: 0)`
- `public special-name get_PlayerDirection(parâmetros: 0)`
- `private HasObstacle(parâmetros: 3)`
- `private IdleState(parâmetros: 0)`
- `private InitDamageColliders(parâmetros: 0)`
- `protected Move(parâmetros: 1)`
- `protected Move(parâmetros: 2)`
- `protected MoveCircle(parâmetros: 2)`
- `private OnDamageTriggerEnter(parâmetros: 1)`
- `private OnDamageTriggerStay(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`

### `EnemyExecutionerBoss`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Activated`
- `public ActivateDistance`
- `public ActivateOffset`
- `public CombatMusic`
- `public enemyBrute`
- `private EnemySpawnerGO`
- `public GruntsToEnable`
- `public health`
- `public Interaction_MonsterHeart`
- `private NotDead`
- `private Player`
- `public PreCombatMusic`
- `public Spine`
- `private SummonedCount`
- `public SummonList`
- `private Timer`
- `public TriggerCanvasGroup`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private DoPlay(parâmetros: 0)`
- `private OnDie(parâmetros: 5)`
- `private OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnHeartTaken(parâmetros: 0)`
- `public Play(parâmetros: 0)`
- `private RemoveSpawned(parâmetros: 5)`
- `private Summon(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `EnemyFollower`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private <Damage>k__BackingField`
- `private <VanishOnRoomComplete>k__BackingField`
- `public Aiming`
- `public Angle`
- `public Arrow`
- `private artificialUpdate`
- `private AttackDelay`
- `public AttackDelayRandomRange`
- `private static attackParryWindow`
- `public attackSoundPath`
- `public AttackWithinRange`
- `private canBeParried`
- `public CanShoot`
- `public CanSpawnEnemies`
- `public ChargeAndAttack`
- `public CircleCastOffset`
- `public CircleCastRadius`
- `public damageColliderEvents`
- `public DelayBetweenShots`
- `public DelayReaiming`
- `public DoubleAttack`
- `public EndPoints`
- `public EndPointsLink`
- `private enemiesSpawningProgress`
- `private EnemyHealth`
- `private followerTimestamp`
- `protected Force`
- `public MaintainTargetDistance`
- `private MaxAttackDelay`
- `public MaxAttackDelayRandomRange`
- `public MaxEnemies`
- `public MoveCloserDistance`
- `private MyState`
- `public NewPositionDistance`
- `public onHitSoundPath`
- `public Points`
- `public PointsLink`
- `private RepathTimer`
- `public shootSoundPath`
- `public ShotsToFire`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <RoomLockController_OnRoomCleared>b__74_0(parâmetros: 0)`
- `private <Update>b__49_0(parâmetros: 1)`
- `protected virtual ApplyForceRoutine(parâmetros: 1)`
- `private ArtificialUpdate(parâmetros: 0)`
- `public virtual BeAlarmed(parâmetros: 1)`
- `private BiomeGenerator_OnBiomeChangeRoom(parâmetros: 0)`
- `public ChasePlayer(parâmetros: 0)`
- `public virtual CustomAttackLogic(parâmetros: 0)`
- `private Delay(parâmetros: 2)`
- `private EnableDamageCollider(parâmetros: 1)`
- `private FightPlayer(parâmetros: 1)`
- `private FindPath(parâmetros: 1)`
- `public special-name get_Damage(parâmetros: 0)`
- `public special-name get_VanishOnRoomComplete(parâmetros: 0)`
- `private Health_OnDie(parâmetros: 5)`
- `private OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private OnHitEarly(parâmetros: 4)`
- `private PlaceIE(parâmetros: 0)`
- `private RoomLockController_OnRoomCleared(parâmetros: 0)`
- `public special-name set_Damage(parâmetros: 1)`
- `public special-name set_VanishOnRoomComplete(parâmetros: 1)`
- `private ShootArrowRoutine(parâmetros: 2)`
- `private Start(parâmetros: 0)`
- `private TeleportRoutine(parâmetros: 1)`
- `public virtual Update(parâmetros: 0)`
- `private WaitForTarget(parâmetros: 0)`

### `EnemyFollower+<ApplyForceRoutine>d__57`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public Attacker`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFollower+<ArtificialUpdate>d__53`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFollower+<ChasePlayer>d__66`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <Loop>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFollower+<Delay>d__76`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public callback`
- `public delay`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFollower+<EnableDamageCollider>d__80`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public initialDelay`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFollower+<FightPlayer>d__72`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <AttackCount>5__3`
- `private <AttackSpeed>5__5`
- `private <Loop>5__6`
- `private <MaxAttackSpeed>5__4`
- `private <NumAttacks>5__2`
- `private <SignPostDelay>5__7`
- `public AttackDistance`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFollower+<PlaceIE>d__77`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <offset>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFollower+<ShootArrowRoutine>d__75`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <i>5__4`
- `private <Progress>5__3`
- `private <time>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFollower+<TeleportRoutine>d__70`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <Duration>5__3`
- `private <Progress>5__2`
- `public Position`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFollower+<WaitForTarget>d__58`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <InRange>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFollower+State`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `private sealed`

Campos relevantes:
- `public static const Attacking`
- `public static const Shooting`
- `public static const Teleporting`
- `public value__`
- `public static const WaitAndTaunt`

### `EnemyFollowerPossessed`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `public attackSoundPath`
- `private BoomerangArrow`
- `private BoomerangCount`
- `private Boomeranges`
- `private BoomerangReturnSpeed`
- `private BoomerangSpeed`
- `private BouncingArrow`
- `public CanDoBoomerangShot`
- `public CanDoRingShot`
- `private collider2DList`
- `public damageColliderEvents`
- `public DashParticles`
- `public deadBodySliding`
- `private EnemyHealth`
- `private guardianGameObject`
- `private HealthCollider`
- `private static LastSimpleGuardianRingProjectiles`
- `public onHitSoundPath`
- `private OutwardDuration`
- `private PauseDuration`
- `private projectilePatternRings`
- `private projectilePatternRingsAcceleration`
- `private projectilePatternRingsRadius`
- `private projectilePatternRingsSpeed`
- `private requireLineOfSite`
- `private ReturnDuration`
- `private static SimpleGuardians`
- `private SimpleSpineFlash`
- `public Spine`
- `private TargetObject`
- `private TargetPosition`
- `public WalkAnimation`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <ProjectilePulseRoutine>b__53_0(parâmetros: 1)`
- `public virtual Awake(parâmetros: 0)`
- `private FightPlayer(parâmetros: 0)`
- `private GetPath(parâmetros: 0)`
- `private special-name get_GlobalRingAttackDelay(parâmetros: 0)`
- `private LookAtTarget(parâmetros: 0)`
- `private OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private ProjectileBoomerangs(parâmetros: 0)`
- `private ProjectileBoomerangsRoutine(parâmetros: 0)`
- `private ProjectileBounce(parâmetros: 0)`
- `private ProjectileBounceRoutine(parâmetros: 0)`
- `private ProjectilePulse(parâmetros: 0)`
- `private ProjectilePulseRoutine(parâmetros: 0)`
- `private ProjectileRings(parâmetros: 0)`
- `private ProjectileRingsRoutine(parâmetros: 0)`
- `private ReconsiderTarget(parâmetros: 0)`
- `private SetProjectilePulse(parâmetros: 1)`
- `private SetTargetObject(parâmetros: 0)`
- `protected WaitForTarget(parâmetros: 0)`

### `EnemyFollowerPossessed+<>c__DisplayClass38_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public arrow`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <ProjectileRingsRoutine>b__0(parâmetros: 0)`

### `EnemyFollowerPossessed+<>c__DisplayClass51_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public a`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <ProjectileBoomerangsRoutine>b__0(parâmetros: 0)`
- `internal <ProjectileBoomerangsRoutine>b__1(parâmetros: 1)`

### `EnemyFollowerPossessed+<>c__DisplayClass51_1`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public a`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <ProjectileBoomerangsRoutine>b__2(parâmetros: 0)`
- `internal <ProjectileBoomerangsRoutine>b__3(parâmetros: 1)`

### `EnemyFollowerPossessed+<FightPlayer>d__30`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <AttackSpeed>5__4`
- `private <Loop>5__5`
- `private <NumAttacks>5__3`
- `private <RepathTimer>5__2`
- `private <time>5__6`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFollowerPossessed+<ProjectileBoomerangsRoutine>d__51`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <time>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFollowerPossessed+<ProjectileBounceRoutine>d__48`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <time>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFollowerPossessed+<ProjectilePulseRoutine>d__53`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <a>5__3`
- `private <amount>5__2`
- `private <i>5__4`
- `private <time>5__5`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFollowerPossessed+<ProjectileRingsRoutine>d__38`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`
- `private <time>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFollowerPossessed+<SetProjectilePulse>d__54`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public projectiles`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFollowerPossessed+<WaitForTarget>d__18`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <InRange>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyFrogBoss`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private active`
- `private anticipating`
- `private anticipationDuration`
- `private anticipationTimer`
- `private aoeDuration`
- `private aoeParticles`
- `private attacking`
- `private baseProjectile`
- `private bounceAnimation`
- `private bounceAnticipation`
- `private bounces`
- `private burpAnimation`
- `private burpAnticipation`
- `private burpPosition`
- `private cameraTarget`
- `private collider`
- `private currentAttackRoutine`
- `private currentPhaseNumber`
- `private currentPhaseRoutine`
- `private currentTarget`
- `private damageColliderEvents`
- `private damageColliderRoutine`
- `private distortionObject`
- `private eggPrefab`
- `private eggsKnockback`
- `private eggsMultipleAnticipation`
- `private eggsMultipleSpawnDelay`
- `private eggsMultipleToSpawn`
- `private eggSpawnAnimation`
- `private eggSpawnDelay`
- `private eggsToSpawn`
- `private enemiesAlive`
- `private enemyHopperTarget`
- `private enemyHopperTargetHandle`
- `private enemyRare`
- `private enragedAnimation`
- `private enragedDuration`
- `private facePlayer`
- `private followerToSpawn`
- `private hasCollidedWithObstacle`
- `private interaction_MonsterHeart`
- `private static const PHASE3_SPAWN_MULTIPLAYER`
- `private playerBlocker`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Preload>b__123_0(parâmetros: 1)`
- `private <Preload>b__123_1(parâmetros: 1)`
- `private <Preload>b__123_2(parâmetros: 1)`
- `private <Preload>b__123_3(parâmetros: 1)`
- `private AllMiniBossesKilled(parâmetros: 0)`
- `private AnimationEvent(parâmetros: 2)`
- `public virtual Awake(parâmetros: 0)`
- `public BeginPhase1(parâmetros: 0)`
- `private BeginPhase2(parâmetros: 0)`
- `private BeginPhase3(parâmetros: 0)`
- `private BounceAOE(parâmetros: 0)`
- `private BounceAOEIE(parâmetros: 0)`
- `private BurpProjectiles(parâmetros: 0)`
- `private BurpProjectilesIE(parâmetros: 1)`
- `private DelayAddCamera(parâmetros: 0)`
- `private Die(parâmetros: 0)`
- `private DoAOE(parâmetros: 0)`
- `private Enemy_OnDie(parâmetros: 5)`
- `public EnragedIE(parâmetros: 0)`
- `private GetAngleToTarget(parâmetros: 0)`
- `private GetRandomAngle(parâmetros: 0)`
- `private GetTongue(parâmetros: 0)`
- `public special-name get_TonguePosition(parâmetros: 0)`
- `private Hop(parâmetros: 0)`
- `private HopAOE(parâmetros: 0)`
- `private HopDown(parâmetros: 0)`
- `private HopDownIE(parâmetros: 0)`
- `private HopIE(parâmetros: 2)`
- `private HopToBack(parâmetros: 0)`
- `private HopToPositionIE(parâmetros: 1)`
- `private HopUp(parâmetros: 0)`
- `private HopUpIE(parâmetros: 1)`
- `private IgnoreCollision(parâmetros: 1)`
- `private IncrementPhase(parâmetros: 0)`
- `private InitializeBurpingProjectiles(parâmetros: 0)`
- `private InitializeMortarStrikes(parâmetros: 0)`
- `private KillAllSpawnedEnemies(parâmetros: 0)`
- `private LookAt(parâmetros: 1)`
- `private MiniBossKilled(parâmetros: 5)`

### `EnemyFrogBoss+<Die>d__185`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <beatenLayer2>5__2`
- `private <Follower>5__4`
- `private <isDeathWithHeart>5__3`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyGuardian2`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private active`
- `public attackSoundPath`
- `public BreakTempleChain`
- `public CameraBone`
- `public CenterOfLevelObject`
- `private CentreOfLevel`
- `public CombatMusic`
- `public damageColliderEvents`
- `public deadBodySliding`
- `public DisplayName`
- `private enemies`
- `private enemiesAlive`
- `private EnemyHealth`
- `public EnemyToSpawn`
- `public Goat_GuardianDoor`
- `private HealthCollider`
- `public interaction_MonsterHeart`
- `public lineRenderer`
- `private static const maxEnemies`
- `private NumWaves`
- `public onHitSoundPath`
- `public Particles`
- `private projectilePatternRings`
- `private projectilePatternRingsAcceleration`
- `private projectilePatternRingsAmount`
- `private projectilePatternRingsRadius`
- `private projectilePatternRingsSpeed`
- `private projectilePatternRingsTimeBetween`
- `private projectilePatternScattedAcceleration`
- `private projectilePatternScattedSpeed`
- `private projectilePatternScatteredAmount`
- `private projectilePatternScatteredDelay`
- `private projectilePatternShootDelay`
- `private projectileScatteredRadius`
- `private simpleSpineAnimator`
- `private simpleSpineEventListener`
- `private TargetEnemies`
- `private TargetObject`
- `public Trap`
- `private TrapPattern`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <ShootRingsScattered>b__52_0(parâmetros: 0)`
- `private <ShootRingsTargeted>b__51_0(parâmetros: 0)`
- `public Activate(parâmetros: 0)`
- `private ActivateIE(parâmetros: 0)`
- `private ActivateTheNextPhase(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `private Die(parâmetros: 0)`
- `private DoHurt(parâmetros: 0)`
- `private EnemyDied(parâmetros: 5)`
- `private GetAngleToPlayer(parâmetros: 0)`
- `private special-name get_TargetPosition(parâmetros: 0)`
- `private InitializeProjectilePatternRings(parâmetros: 0)`
- `private InitializeTraps(parâmetros: 0)`
- `private OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private OnLanguageChanged(parâmetros: 0)`
- `private OnSpineEvent(parâmetros: 1)`
- `private ShootRingsScattered(parâmetros: 0)`
- `private ShootRingsTargeted(parâmetros: 0)`
- `private ShowLineRenderer(parâmetros: 1)`
- `private SpawnEnemies(parâmetros: 0)`
- `private SpawnTraps(parâmetros: 1)`
- `private Teleport(parâmetros: 1)`
- `private TeleportAndShoot(parâmetros: 0)`
- `private TeleportAway(parâmetros: 0)`
- `private TrapPattern0(parâmetros: 0)`
- `private TrapPatternChasePlayer(parâmetros: 1)`

### `EnemyJailer`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `public AttackArcStartSFX`
- `public AttackArcStartVO`
- `public AttackSlamImpactSFX`
- `public AttackSlamStartSFX`
- `public AttackVO`
- `private attack_0_comboIndex`
- `private attack_0_delay`
- `private attack_0_duration`
- `private attack_0_Routine`
- `private attack_0_timeScaleMultiplier`
- `private attack_1_comboIndex`
- `private attack_1_delay`
- `private attack_1_duration`
- `private attack_1_Routine`
- `private attack_1_timeScaleMultiplier`
- `private attack_2_comboIndex`
- `private attack_2_delay`
- `private attack_2_duration`
- `private attack_2_Routine`
- `private attack_2_timeScaleMultiplier`
- `private attack_3_comboIndex`
- `private attack_3_delay`
- `private attack_3_duration`
- `private attack_3_Routine`
- `private attack_3_timeScaleMultiplier`
- `private attack_4_comboIndex`
- `private attack_4_delay`
- `private attack_4_duration`
- `private attack_4_maxDistance`
- `private attack_4_minDistance`
- `private attack_4_projectile`
- `private attack_4_projectileAmount`
- `private attack_4_projectileLifetime`
- `private attack_4_projectileRadiusOffset`
- `private attack_4_projectileSpeed`
- `private attack_4_Routine`
- `private attack_4_timeScaleMultiplier`
- `private attack_5_comboIndex`
- `private attack_5_delay`
- `private attack_5_duration`
- `private attack_5_minDistance`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <ChainAttack_4>b__113_0(parâmetros: 1)`
- `private <ChainAttack_5>b__114_0(parâmetros: 1)`
- `private Attack_0(parâmetros: 0)`
- `private Attack_1(parâmetros: 0)`
- `private Attack_2(parâmetros: 0)`
- `private Attack_3(parâmetros: 0)`
- `private Attack_4(parâmetros: 0)`
- `private Attack_5(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `private BiomeGenerator_OnBiomeChangeRoom(parâmetros: 0)`
- `private ChainAttack_0(parâmetros: 0)`
- `private ChainAttack_1(parâmetros: 0)`
- `private ChainAttack_2(parâmetros: 0)`
- `private ChainAttack_3(parâmetros: 0)`
- `private ChainAttack_4(parâmetros: 0)`
- `private ChainAttack_5(parâmetros: 0)`
- `private DisableAllDamageColliders(parâmetros: 0)`
- `private DisableDamageCollider(parâmetros: 1)`
- `private DisposeDamageColliders(parâmetros: 0)`
- `private EnableDamageCollider(parâmetros: 2)`
- `private EnableDamageColliderTime(parâmetros: 2)`
- `private FacePosition(parâmetros: 2)`
- `private FindPath(parâmetros: 1)`
- `public special-name get_CURRENT_JAILER_STATE(parâmetros: 0)`
- `private IdleState(parâmetros: 0)`
- `private InitDamageColliders(parâmetros: 0)`
- `protected Move(parâmetros: 1)`
- `private MoveToTargetState(parâmetros: 0)`
- `private OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private OnHitEarly(parâmetros: 4)`
- `private OnStateChange(parâmetros: 2)`
- `private PlaceIE(parâmetros: 0)`
- `public special-name set_CURRENT_JAILER_STATE(parâmetros: 1)`
- `private StopAttackInstanceSFX(parâmetros: 0)`

### `EnemyJellySpawner`

Assembly: `Assembly-CSharp.dll`  
Base: `EnemyJellyCharger`  
Modificadores: `public`

Campos relevantes:
- `private attackAnimation`
- `private attackChargeDur`
- `private attackCooldown`
- `private attackDistance`
- `private attacking`
- `private attackOnHit`
- `private attackTimer`
- `private bombsToDrop`
- `private canAttack`
- `private canDropBombs`
- `private canShoot`
- `private canShootSwirl`
- `private charging`
- `private circleCastRadius`
- `private damageDuration`
- `public EndPoints`
- `public EndPointsLink`
- `private growEase`
- `private growSpeed`
- `private hpBar`
- `private killSpawnablesOnDeath`
- `private lastBeamTime`
- `private lastDropBombTime`
- `private lastProjectileShootingTime`
- `private lastProjectileSwirlShootingTime`
- `private loadedAddressableAssets`
- `private maxEnemiesActive`
- `public Points`
- `public PointsLink`
- `private projectileAnticipation`
- `private projectilePattern`
- `private projectileSwirlAnticipation`
- `private projectileSwirlPattern`
- `private randomSpawnDirection`
- `private randomSpawnMaxDelay`
- `private randomSpawnMinDelay`
- `private shootAnimation`
- `private shootLongAnimation`
- `private shootLongAnticipateAnimation`
- `public ShowDebug`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <>n__0(parâmetros: 0)`
- `private Attack(parâmetros: 0)`
- `private AttackCooldownIE(parâmetros: 0)`
- `private ChargeAttack(parâmetros: 0)`
- `private DropTrapBombs(parâmetros: 0)`
- `private GetRandomSpawnPosition(parâmetros: 0)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `private OnDrawGizmos(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `private OnEnemyKilled(parâmetros: 5)`
- `public virtual OnHit(parâmetros: 4)`
- `public Preload(parâmetros: 0)`
- `private ProjectilePattern(parâmetros: 0)`
- `private ProjectileSwirlPattern(parâmetros: 0)`
- `private SetSpawnTime(parâmetros: 0)`
- `private ShootProjectile(parâmetros: 0)`
- `private ShootSwirl(parâmetros: 0)`
- `private SpawnDelay(parâmetros: 0)`
- `private SpawnEnemy(parâmetros: 0)`
- `private SpawnTrapBombs(parâmetros: 0)`
- `protected Start(parâmetros: 0)`
- `private TeleportIE(parâmetros: 0)`
- `private TeleportToPositionIE(parâmetros: 2)`
- `private TurnOnDamageColliderForDuration(parâmetros: 1)`
- `public virtual Update(parâmetros: 0)`
- `protected virtual UpdateMoving(parâmetros: 0)`

### `EnemyJellySpikerMiniBoss`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private aboutToChargeAttacking`
- `private aiming`
- `private anticipating`
- `private anticipationDuration`
- `private anticipationTimer`
- `private attacking`
- `private chargeAnticipation`
- `private chargeAttackAnimation`
- `private chargeAttackEndAnimation`
- `private chargeAttacking`
- `private chargeCooldown`
- `private chargeMinDistance`
- `private chargeSpeed`
- `private closeAnticipationAnimation`
- `private cooldown`
- `private currentTarget`
- `private damageColliderEvents`
- `private delayBetweenSpikes`
- `private delayBetweenSpikesRing`
- `private distanceAnticipationAnimation`
- `private distanceBetweenSpikes`
- `private distanceBetweenSpikesRing`
- `private DistanceRange`
- `private flashTickTimer`
- `private hitWallProjectilePattern`
- `private idleAnimation`
- `private knockback`
- `private loadedAddressableAssets`
- `private LoopedSound`
- `private patrolIndex`
- `private patrolRoute`
- `private phase`
- `private randomDirection`
- `private repathTimeInterval`
- `private repathTimestamp`
- `private shortAttacking`
- `private simpleSpineFlash`
- `private slamAnimation`
- `private spawnable`
- `private spawnedSpikes`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Preload>b__54_0(parâmetros: 1)`
- `private AttackEnd(parâmetros: 0)`
- `private BeginChargeAttackIE(parâmetros: 0)`
- `private ChargeAtTarget(parâmetros: 0)`
- `private CoolingDown(parâmetros: 1)`
- `private GetRandomTargetPosition(parâmetros: 0)`
- `private GetSpawnSpike(parâmetros: 0)`
- `private InitializeTrailSpikes(parâmetros: 0)`
- `private LookAtAngle(parâmetros: 1)`
- `private LookAtTarget(parâmetros: 0)`
- `private OnCollisionEnter2D(parâmetros: 1)`
- `protected virtual OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private OnTriggerEnterEvent(parâmetros: 1)`
- `public Preload(parâmetros: 0)`
- `public ShootSpikesInDirectionIE(parâmetros: 4)`
- `private SpawnEnemies(parâmetros: 0)`
- `private SpawnSpikesInCircleIE(parâmetros: 3)`
- `private SpawnSpikesInCircleLongIE(parâmetros: 2)`
- `private SpawnSpikesInLineIE(parâmetros: 3)`
- `private SpikeAttack(parâmetros: 0)`
- `private SpikeAttackIE(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private TurnOnDamageColliderForDuration(parâmetros: 1)`
- `public virtual Update(parâmetros: 0)`
- `private UpdateMovement(parâmetros: 0)`

### `EnemyJuicedWormMiniboss`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private amountOfRounds`
- `private amountOfShots`
- `private canBeKnockedBack`
- `private chargeAnticipation`
- `public chargeAttackAnticipationAnimation`
- `public chargeAttackImpactAnimation`
- `public chargeAttackingAnimation`
- `public chargeAttackWeight`
- `private chargeMaxSpeed`
- `private chargePost`
- `private currentAttack`
- `private damageCollider`
- `private dashAnticipation`
- `public dashAttackAnticipationAnimation`
- `public dashAttackImpactAnimation`
- `public dashAttackWeight`
- `private dashDuration`
- `private dashForce`
- `private dashPost`
- `private delayBetweenShots`
- `private delayBetweenSpawns`
- `private distanceRange`
- `private enragedAnticipation`
- `public enragedAttackAnticipationAnimation`
- `public enragedAttackWeight`
- `private enragedDuration`
- `public enragedFinishedAnimation`
- `private enragedMaxSpeed`
- `public enragedMovingAnimation`
- `private enragedPost`
- `public GetHitVO`
- `private gravSpeed`
- `private grenadeBullet`
- `public idleAnimation`
- `private idleWaitRange`
- `private loadedAddressableAssets`
- `private maxDistanceToDash`
- `private maxEnemies`
- `private minDistanceToStartCharging`
- `private minDistanceToTargetShooting`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Preload>b__67_0(parâmetros: 1)`
- `public virtual Awake(parâmetros: 0)`
- `private ChargeAttack(parâmetros: 0)`
- `private ChargeAttackIE(parâmetros: 0)`
- `private DashAttack(parâmetros: 0)`
- `protected virtual DashAttackIE(parâmetros: 0)`
- `private DisableMovement(parâmetros: 0)`
- `private EnabledDamageCollider(parâmetros: 1)`
- `public EnragedAttack(parâmetros: 0)`
- `private EnragedAttackIE(parâmetros: 0)`
- `public GetNewTargetPosition(parâmetros: 0)`
- `private OnDamagedEnemy(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `public Preload(parâmetros: 0)`
- `public Shoot(parâmetros: 0)`
- `private ShootIE(parâmetros: 2)`
- `public SpawnEnemies(parâmetros: 0)`
- `private SpawnEnemiesIE(parâmetros: 0)`
- `public Start(parâmetros: 0)`
- `public TargetedShoot(parâmetros: 0)`
- `private TargetedShootIE(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`

### `EnemyKingJailerMiniboss`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `public AimingArrow`
- `private arcStartInstanceSFX`
- `public AttackArcImpactFX`
- `public AttackArcStartSFX`
- `public AttackArcStartVO`
- `public AttackBigCageImpactSFX`
- `public AttackBigCageStartSFX`
- `public AttackBigCageStartVO`
- `public AttackBoomerangCatchSFX`
- `public AttackBoomerangStartSFX`
- `public AttackBoomerangStartVO`
- `public AttackSpinningTrapSFX`
- `public AttackVO`
- `private attack_1_comboIndex`
- `private attack_1_delay`
- `private attack_1_duration`
- `private attack_1_prob`
- `private attack_1_Routine`
- `private attack_2_comboIndex`
- `private attack_2_delay`
- `private attack_2_duration`
- `private attack_2_maxDistance`
- `private attack_2_minDistance`
- `private attack_2_Routine`
- `private attack_2_weight`
- `private attack_3_comboIndex`
- `private attack_3_delay`
- `private attack_3_duration`
- `private attack_3_followsPlayer`
- `private attack_3_loopTime`
- `private attack_3_maxDistance`
- `private attack_3_minDistance`
- `private attack_3_projectile`
- `private attack_3_projectileAmount`
- `private attack_3_projectileLifetime`
- `private attack_3_projectileRadiusOffset`
- `private attack_3_projectileSpeed`
- `private attack_3_Routine`
- `private attack_3_weight`
- `private attack_4_boomerangDecelartion`
- `private boomerangHitPlayer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Attack_4>b__146_0(parâmetros: 0)`
- `private <ChainAttack_2>b__168_0(parâmetros: 1)`
- `private <ChainAttack_3>b__169_0(parâmetros: 1)`
- `private <ChainAttack_5>b__170_0(parâmetros: 1)`
- `private ActivateSlamIndicator(parâmetros: 4)`
- `private AddRopeTrap(parâmetros: 2)`
- `public Attack1(parâmetros: 0)`
- `public Attack2(parâmetros: 0)`
- `public Attack3(parâmetros: 0)`
- `public Attack4(parâmetros: 0)`
- `public Attack5(parâmetros: 0)`
- `public Attack6(parâmetros: 0)`
- `private Attack_1(parâmetros: 0)`
- `private Attack_2(parâmetros: 0)`
- `private Attack_3(parâmetros: 0)`
- `private Attack_4(parâmetros: 0)`
- `private Attack_5(parâmetros: 0)`
- `private Attack_6(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `private BiomeGenerator_OnBiomeChangeRoom(parâmetros: 0)`
- `private BoomerangMovement(parâmetros: 1)`
- `private CalculateBoomerangeAngle(parâmetros: 0)`
- `private CalculateBoomerangSpawnPos(parâmetros: 0)`
- `private ChainAttack_1(parâmetros: 0)`
- `private ChainAttack_2(parâmetros: 0)`
- `private ChainAttack_3(parâmetros: 0)`
- `private ChainAttack_5(parâmetros: 0)`
- `private CountFleshBallTraps(parâmetros: 0)`
- `private CountRopeTraps(parâmetros: 0)`
- `private DestroyAllRopeTraps(parâmetros: 0)`
- `private DisableAllDamageColliders(parâmetros: 0)`
- `private DisableDamageCollider(parâmetros: 1)`
- `private DisableSlamIndicators(parâmetros: 0)`
- `private DisposeDamageColliders(parâmetros: 0)`
- `private EnableDamageCollider(parâmetros: 2)`
- `private EnableDamageColliderTime(parâmetros: 2)`
- `private FacePosition(parâmetros: 1)`
- `private FindPath(parâmetros: 1)`
- `private GetBoomerangDirection(parâmetros: 0)`
- `private OnHitOwner(parâmetros: 1)`
- `private OnHitPlayer(parâmetros: 1)`
- `private UpdateSlamIndicatorPosition(parâmetros: 2)`

### `EnemyKingJailerMiniboss+<Attack_2>d__142`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <maxDistance>5__4`
- `private <minDistance>5__3`
- `private <time>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyLavaIgnitor`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `public AttackSlamExplosionSFX`
- `public AttackVO`
- `public circleCollider`
- `private currentHealPoint`
- `private currentStateRoutine`
- `public damageColliderEvents`
- `public DeathVO`
- `private DiveSFX`
- `public ExtinguishedFX`
- `public ExtinguishedSkin`
- `public ExtinguishSFX`
- `public FlyAnimation`
- `public FlyStartSFX`
- `public GetHitVO`
- `private healPointTimeoutDuration`
- `private healPointTimeoutTimer`
- `public IdleAnimation`
- `private inHealDistanceTime`
- `public isDying`
- `protected isReadyToDie`
- `public JumpAnimation`
- `public JumpAnimationSignpost`
- `private minDistanceToHealPoint`
- `private nextPounce`
- `public numberOfTraps`
- `private oneLuckyChanceUsed`
- `public onFire`
- `public OnFireFX`
- `private OnFireLoop`
- `private onFireLoopInstance`
- `public OnFireSkin`
- `public onHitSoundPath`
- `public pounceDistance`
- `private prioritiseTraps`
- `public ReigniteSFX`
- `public reigniteThreshold`
- `public RunAnimation`
- `public RunDropSFX`
- `public RunScaredAnimation`
- `private SimpleSpineFlash`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <checkFireStatusFromHit>b__55_0(parâmetros: 0)`
- `private <OnHit>b__57_0(parâmetros: 0)`
- `private ApproachEnemyState(parâmetros: 0)`
- `private ApproachHealPointState(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `private checkFireStatusFromHit(parâmetros: 2)`
- `private DyingState(parâmetros: 0)`
- `private FaceTarget(parâmetros: 1)`
- `private FleeEnemyState(parâmetros: 1)`
- `public GetBestHealPoint(parâmetros: 1)`
- `private HealUnit(parâmetros: 1)`
- `private IdleState(parâmetros: 0)`
- `private OnBurned(parâmetros: 0)`
- `public OnDamaged(parâmetros: 5)`
- `private OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDieEarly(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private OnIced(parâmetros: 0)`
- `private PounceOnHealPointState(parâmetros: 0)`
- `private PounceOnTarget(parâmetros: 2)`
- `private SetExtinguised(parâmetros: 0)`
- `private SetOnFire(parâmetros: 0)`
- `private SetSkin(parâmetros: 1)`
- `private SlamImmediate(parâmetros: 0)`
- `private SpawnTrapOnWalk(parâmetros: 1)`
- `private SpawnTrapsAroundPoint(parâmetros: 1)`
- `public SpineEventWingFlag(parâmetros: 0)`
- `private StartState(parâmetros: 1)`

### `EnemyLightningTeleporter`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `public AttackAnimation`
- `public AttackVO`
- `public CircleCastOffset`
- `public CircleCastRadius`
- `private CircleCollider`
- `public DeathVO`
- `public EndPoints`
- `public EndPointsLink`
- `private fleeDelay`
- `public FleeRange`
- `public GetHitVO`
- `public IdleAnimation`
- `public KnockbackSpeed`
- `public LightningEnemyDamage`
- `public LightningExpansionSpeed`
- `private static const LIGHTNING_DAMAGE_PLAYER`
- `private logicStateMachine`
- `private LoopedSound`
- `public LoopedSoundSFX`
- `public Points`
- `public PointsLink`
- `public Shadow`
- `public shorterTeleportSearch`
- `public shorterTeleportSteps`
- `public ShowDebug`
- `public simpleSpineFlash`
- `public Spine`
- `private StartSpeed`
- `private TargetObject`
- `public TeleportAnimation`
- `public TeleportAppearVO`
- `public TeleportAwayVO`
- `private teleportBuffer`
- `private teleportDelay`
- `public TeleportDelayMax`
- `public TeleportDelayMin`
- `public teleportEffect`
- `public TeleportFleeDelayMax`
- `public TeleportFleeRadius`
- `public TeleportMaxDistance`
- `public TeleportMinDistance`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `private DoLightningExplosion(parâmetros: 1)`
- `private HandleAnimationStateEvent(parâmetros: 2)`
- `private LookAtTarget(parâmetros: 0)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private ResetTeleportBuffer(parâmetros: 0)`
- `private SetupStateMachine(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Teleport(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`

### `EnemyOnboarding`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private chef`
- `private static dungeonRoomsEncounteredThisFloor`
- `private enemies`
- `private lastPossessedEnemySpawnRoom`
- `private possessedLoop`
- `private receiveLoop`
- `private redFadedIn`
- `private waitingRoutine`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal static <SpawnPossessedFollower>g__SlowMo|14_10(parâmetros: 1)`
- `private ChefDied(parâmetros: 5)`
- `private FadeOut(parâmetros: 0)`
- `public ForceSpawnPossessedFollower(parâmetros: 0)`
- `public ForceTestIndoctrinationSequence(parâmetros: 0)`
- `private KilledPossessedEnemyIE(parâmetros: 1)`
- `private OnboardEnemy(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnRoomCompleted(parâmetros: 0)`
- `private SpawnAndTestIndoctrination(parâmetros: 0)`
- `private SpawnPossessedFollower(parâmetros: 0)`
- `private SpawnShopKeeperChef(parâmetros: 0)`
- `private WaitForTileToLoad(parâmetros: 0)`

### `EnemyOnboarding+<<SpawnPossessedFollower>g__SlowMo|14_10>d`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <Progress>5__2`
- `public setZoom`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyOnboarding+<>c`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__14_0`
- `public static <>9__14_1`
- `public static <>9__14_2`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <SpawnPossessedFollower>b__14_0(parâmetros: 1)`
- `internal <SpawnPossessedFollower>b__14_1(parâmetros: 1)`
- `internal <SpawnPossessedFollower>b__14_2(parâmetros: 1)`

### `EnemyOnboarding+<>c__DisplayClass14_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public <>9__6`
- `public <>9__7`
- `public <>9__8`
- `public <>9__9`
- `public enemy`
- `public firstEncounter`
- `public spawnedFollower`
- `public waiting`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <SpawnPossessedFollower>b__3(parâmetros: 0)`
- `internal <SpawnPossessedFollower>b__4(parâmetros: 5)`
- `internal <SpawnPossessedFollower>b__6(parâmetros: 0)`
- `internal <SpawnPossessedFollower>b__7(parâmetros: 0)`
- `internal <SpawnPossessedFollower>b__8(parâmetros: 1)`
- `internal <SpawnPossessedFollower>b__9(parâmetros: 0)`

### `EnemyOnboarding+<>c__DisplayClass14_1`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public SinLoop`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <SpawnPossessedFollower>b__5(parâmetros: 0)`

### `EnemyOnboarding+<KilledPossessedEnemyIE>d__16`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`
- `private <Progress>5__3`
- `private <waiting>5__2`
- `public spawnedFollower`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyOnboarding+<SpawnPossessedFollower>d__14`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyPetSummoner`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `public Arrow`
- `public AttackVO`
- `public bombDuration`
- `public CircleCastOffset`
- `public CircleCastRadius`
- `private CircleCollider`
- `private cTeleporting`
- `public DeathVO`
- `public EndPoints`
- `public EndPointsLink`
- `public EnemyList`
- `private EnemySpawnerGO`
- `private FireBallDelay`
- `public FireBalls`
- `private FleeDelay`
- `public GetHitVO`
- `private HealDelay`
- `public HealOthers`
- `protected idleAnimation`
- `private isSpawnablesIncreasingDamageMultiplier`
- `public KnockbackSpeed`
- `private LoopedSound`
- `public LoopedSoundSFX`
- `protected static const maxBombRange`
- `protected static const minBombRange`
- `public Mortar`
- `private MortarDelay`
- `public MortarShotsToFire`
- `public NumToShoot`
- `public NumToSpawn`
- `private PlayerIsRolling`
- `public Points`
- `public PointsLink`
- `public projectilePrefab`
- `public Range`
- `public SeperationRadius`
- `public Shadow`
- `private Shooting`
- `public shorterTeleportSearch`
- `public shorterTeleportSteps`
- `public TeleportMinDistance`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <DoSummon>b__51_0(parâmetros: 1)`
- `private ChasePlayer(parâmetros: 0)`
- `private DoHealOthers(parâmetros: 0)`
- `private DoStunned(parâmetros: 0)`
- `private DoSummon(parâmetros: 0)`
- `private DoTeleport(parâmetros: 0)`
- `private DoThrowFireBall(parâmetros: 0)`
- `private DoThrowMortar(parâmetros: 0)`
- `private FindTargetToHeal(parâmetros: 0)`
- `private FireMortar(parâmetros: 0)`
- `private HandleAnimationStateEvent(parâmetros: 2)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private RemoveSpawned(parâmetros: 5)`
- `private Start(parâmetros: 0)`
- `private Teleport(parâmetros: 0)`
- `private WaitForTarget(parâmetros: 0)`

### `EnemySpiderMonster`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private active`
- `private Ammo`
- `private arc`
- `private AttackDashSpeed`
- `private AttackSpeedValue`
- `public BombPoint`
- `private bulletPrefab`
- `public CameraTarget`
- `private ChargeDelay`
- `private CloseRangeAttackDelay`
- `public Collider`
- `private cShrinkShadow`
- `private CurrentBombType`
- `private damageColliderCoroutine`
- `public damageColliderEvents`
- `private DontPlayHurtAnimation`
- `private EnemyHealth`
- `private FireWebsDelay`
- `private followerToSpawn`
- `private gravSpeed`
- `public interaction_MonsterHeart`
- `private juicedForm`
- `private JumpAroundAttacking`
- `private JumpAttacking`
- `public KnockbackSpeed`
- `public LandProjectilePattern`
- `public Mutated`
- `public numberOfShotsToFire`
- `public poisonBomb`
- `private randomArcOffset`
- `public Range`
- `private Roared`
- `public SeperationRadius`
- `public Shadow`
- `private ShadowSize`
- `private ShootBone`
- `private shootDistanceRange`
- `public simpleSpineAnimator`
- `private simpleSpineEventListener`
- `public simpleSpineFlash`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `private ChasePlayer(parâmetros: 0)`
- `private CloseRangeAttack(parâmetros: 0)`
- `private DelayAddCamera(parâmetros: 0)`
- `private Die(parâmetros: 0)`
- `private DoDamageAttack(parâmetros: 1)`
- `private DoDamageAttackTimed(parâmetros: 2)`
- `private FireWebs(parâmetros: 0)`
- `private GrowShadow(parâmetros: 0)`
- `private InitializeGrenadeBullets(parâmetros: 0)`
- `private InitializeMortarStrikes(parâmetros: 0)`
- `private JumpAround(parâmetros: 0)`
- `private JumpAttack(parâmetros: 0)`
- `private KillAllSpawnedEnemies(parâmetros: 0)`
- `private OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private OnSpineEvent(parâmetros: 1)`
- `public Play(parâmetros: 0)`
- `private Roar(parâmetros: 0)`
- `private ShrinkShadow(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private WaitForTarget(parâmetros: 0)`
- `private ZipAway(parâmetros: 0)`

### `EnemySpiderMonster+<Die>d__70`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <beatenLayer2>5__3`
- `private <Follower>5__5`
- `private <isDeathWithHeart>5__4`
- `private <time>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemySpiderMortar`

Assembly: `Assembly-CSharp.dll`  
Base: `EnemySpider`  
Modificadores: `public`

Campos relevantes:
- `private minDistanceToShoot`
- `private shootAnimation`
- `private shootAnticipation`
- `private shootAnticipationAnimation`
- `private shootAtTarget`
- `private shootCooldown`
- `private shootDuration`
- `private shootPrefab`
- `private shootTimestamp`
- `private timeBetweenShooting`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Shoot(parâmetros: 0)`
- `private ShootIE(parâmetros: 0)`
- `protected virtual ShouldAttack(parâmetros: 0)`
- `private ShouldShoot(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`

### `EnemySpiderShooter`

Assembly: `Assembly-CSharp.dll`  
Base: `EnemySpider`  
Modificadores: `public`

Campos relevantes:
- `private minDistanceToShoot`
- `private projectilePattern`
- `private shootAnimation`
- `private shootAnticipation`
- `private shootAnticipationAnimation`
- `private shootCooldown`
- `private shootDuration`
- `private shootTimestamp`
- `private timeBetweenShooting`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Shoot(parâmetros: 0)`
- `private ShootIE(parâmetros: 0)`
- `protected virtual ShouldAttack(parâmetros: 0)`
- `private ShouldShoot(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`

### `EnemySpiderSpawner`

Assembly: `Assembly-CSharp.dll`  
Base: `EnemySpider`  
Modificadores: `public`

Campos relevantes:
- `private isSpawnablesIncreasingDamageMultiplier`
- `private spawnable`
- `private spawnAnticipation`
- `private spawning`
- `private spawnMinDistance`
- `private spawnTimestamp`
- `private timeBetweenSpawn`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `protected virtual ShouldAttack(parâmetros: 0)`
- `private ShouldSpawn(parâmetros: 0)`
- `private SpawnIE(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`

### `EnemySummoner`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `public Arrow`
- `public AttackVO`
- `public bombDuration`
- `public CircleCastOffset`
- `public CircleCastRadius`
- `private CircleCollider`
- `private cTeleporting`
- `public DeathVO`
- `public EndPoints`
- `public EndPointsLink`
- `public EnemyList`
- `private EnemySpawnerGO`
- `private FireBallDelay`
- `public FireBalls`
- `private FleeDelay`
- `public GetHitVO`
- `private HealDelay`
- `public HealOthers`
- `protected idleAnimation`
- `private isSpawnablesIncreasingDamageMultiplier`
- `public KnockbackSpeed`
- `private LoopedSound`
- `public LoopedSoundSFX`
- `protected static const maxBombRange`
- `protected static const minBombRange`
- `public Mortar`
- `private MortarDelay`
- `public MortarShotsToFire`
- `public NumToShoot`
- `public NumToSpawn`
- `public Points`
- `public PointsLink`
- `public projectilePrefab`
- `public Range`
- `public SeperationRadius`
- `public Shadow`
- `private Shooting`
- `public shorterTeleportSearch`
- `public shorterTeleportSteps`
- `public ShowDebug`
- `public TeleportMinDistance`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <DoSummon>b__50_0(parâmetros: 1)`
- `private ChasePlayer(parâmetros: 0)`
- `private DoHealOthers(parâmetros: 0)`
- `private DoStunned(parâmetros: 0)`
- `private DoSummon(parâmetros: 0)`
- `private DoTeleport(parâmetros: 0)`
- `private DoThrowFireBall(parâmetros: 0)`
- `private DoThrowMortar(parâmetros: 0)`
- `private FindTargetToHeal(parâmetros: 0)`
- `private FireMortar(parâmetros: 0)`
- `private HandleAnimationStateEvent(parâmetros: 2)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private RemoveSpawned(parâmetros: 5)`
- `private Start(parâmetros: 0)`
- `private Teleport(parâmetros: 0)`
- `private WaitForTarget(parâmetros: 0)`

### `EnemySummonerLightning`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `public aimingIcon`
- `public Arrow`
- `public AttackLightningRingStart`
- `public AttackLongVO`
- `public AttackVO`
- `private static ATTACK_PARRY_WINDOW`
- `private canBeParried`
- `public CircleCastOffset`
- `public CircleCastRadius`
- `private CircleCollider`
- `private CloseCombatCooldown`
- `private cTeleporting`
- `private currentLightingVFX`
- `private currentMeleeAttacks`
- `public damageColliderEvents`
- `private damageColliderStartX`
- `public DeathVO`
- `public EndPoints`
- `public EndPointsLink`
- `public EnemyList`
- `private flashTickTimer`
- `private FleeDelay`
- `public GetHitVO`
- `public idleAnimation`
- `private indicatorColor`
- `private isRingLightning`
- `private isSpawnablesIncreasingDamageMultiplier`
- `public KnockbackSpeed`
- `public LightingAimingTime`
- `public LightingEnemyDamage`
- `public LightingPlayerDamage`
- `public LightingRadius`
- `public Lightning`
- `private lightningData`
- `private LightningDelay`
- `public LightningDelayMax`
- `public LightningDelayMin`
- `public LightningEnemyDamage`
- `public LightningExpansionSpeed`
- `private lightningHasLockedOn`
- `private LIGHTNING_DAMAGE_PLAYER`
- `public TeleportMinDistance`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `private ChaseTarget(parâmetros: 0)`
- `private DoCloseCombatAttack(parâmetros: 0)`
- `private DoLightningStrike(parâmetros: 0)`
- `private DoRingLightning(parâmetros: 0)`
- `private DoStunned(parâmetros: 0)`
- `private DoTeleport(parâmetros: 0)`
- `private GetAllTargets(parâmetros: 1)`
- `private HandleAnimationStateEvent(parâmetros: 2)`
- `private OnCloseCombatDamagerTriggerEnter(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private ResetMeleeAttacks(parâmetros: 0)`
- `public SpineEventWeaponSwing(parâmetros: 0)`
- `public SpineEventWeaponSwingReturn(parâmetros: 0)`
- `private StopAndClearCoroutines(parâmetros: 1)`
- `private Teleport(parâmetros: 0)`
- `private Update(parâmetros: 0)`
- `private WaitForTarget(parâmetros: 0)`

### `EnemyTentacleMonster`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private activated`
- `private attacking`
- `private blockingCollider`
- `private currentAttackRoutine`
- `private currentPhaseNumber`
- `private currentTarget`
- `private daggerAttackAnimation`
- `private daggerCollider`
- `private daggerOverrideIntervals`
- `private daggerOverrideMaxRadius`
- `private daggerOverrideMinRadius`
- `private enragedDuration`
- `private facePlayer`
- `private followerToSpawn`
- `private grenadeLoopingSoundInstance`
- `private hhgAnticipation`
- `private hhgEnemiesList`
- `private hhgMinDistance`
- `private hhgSpawnAmount`
- `private hhgSpawnDelay`
- `private hhgSpawnOffset`
- `private highestRoomPoint`
- `private holyHandGrenadeAnimation`
- `private holyHandGrenadeAnticipationAnimation`
- `private idleAnimation`
- `private interaction_MonsterHeart`
- `private isDead`
- `private isOptimizationsInitialized`
- `private juicedForm`
- `private loadedhhgEnemies`
- `private loadedrsEnemies`
- `private loadedssEnemies`
- `private lowestRoomPoint`
- `private lungeSpeed`
- `private m`
- `private p2HealthThreshold`
- `private physicsCollider`
- `private projectilePatternBeam`
- `private projectilePatternBeamAnticipation`
- `private projectilePatternBeamDuration`
- `private swordRetargetPlayerInterval`
- `private teleportMinDistanceToPlayer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <BeginPhase1>b__100_0(parâmetros: 0)`
- `private <Preload>b__93_0(parâmetros: 1)`
- `private <Preload>b__93_1(parâmetros: 1)`
- `private <Preload>b__93_2(parâmetros: 1)`
- `private <ShootProjectileRingsIE>b__128_0(parâmetros: 0)`
- `private <ShootProjectileRingsTripleIE>b__130_0(parâmetros: 0)`
- `private <SwordAttackIE>b__135_0(parâmetros: 0)`
- `private <SwordAttackIE>b__135_1(parâmetros: 1)`
- `public virtual Awake(parâmetros: 0)`
- `public BeginPhase1(parâmetros: 0)`
- `public BeginPhase2(parâmetros: 0)`
- `private CanSpawnEnemies(parâmetros: 0)`
- `private CombatAttack_OnTriggerEnterEvent(parâmetros: 1)`
- `public DaggerAttack(parâmetros: 0)`
- `private DaggerAttackIE(parâmetros: 1)`
- `private DaggerRapidAttackIE(parâmetros: 0)`
- `private DelayAddCamera(parâmetros: 0)`
- `private DelayCallback(parâmetros: 2)`
- `private Die(parâmetros: 0)`
- `private EnableCollider(parâmetros: 2)`
- `private EnragedIE(parâmetros: 0)`
- `private GetAngleToPlayer(parâmetros: 0)`
- `private GetAngleToTarget(parâmetros: 0)`
- `private GetPosition(parâmetros: 3)`
- `private GetPositionAwayFromPlayer(parâmetros: 0)`
- `private GetRandomPosition(parâmetros: 4)`
- `private special-name get_moving(parâmetros: 0)`
- `public HolyHandGrenade(parâmetros: 0)`
- `private HolyHandGrenadeIE(parâmetros: 0)`
- `private IncrementPhase(parâmetros: 0)`
- `private InitializeOptimizations(parâmetros: 0)`
- `private InitializeProjectilePatternRings(parâmetros: 0)`
- `private InitializeRoomBounds(parâmetros: 1)`
- `private KillAllSpawnedEnemies(parâmetros: 0)`
- `private LookAt(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public TeleportAwayFromPlayer(parâmetros: 0)`
- `private TeleportAwayFromPlayerIE(parâmetros: 2)`
- `public TeleportNearPlayer(parâmetros: 0)`
- `private TeleportNearPlayerIE(parâmetros: 1)`

### `EnemyTentacleMonster+<Die>d__155`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <beatenLayer2>5__3`
- `private <Follower>5__5`
- `private <isDeathWithHeart>5__4`
- `private <time>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyWolfGuardian`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private <TargetObject>k__BackingField`
- `public AirSlamSFX`
- `private airSlashCooldownCounter`
- `private attackCooldownTimer`
- `public AttackForce`
- `public AttackLongVO`
- `private attackSequence`
- `private attackSequenceIndex`
- `public AttackVO`
- `private beamAttackCooldownCounter`
- `public BossSwoopOutSFX`
- `private ChasingPlayer`
- `private circleCastOffset`
- `private circleCastRadius`
- `private collider2DList`
- `public damageColliderEvents`
- `public DashParticles`
- `public deadBodySliding`
- `public DeathVO`
- `public EaseInBackCurve`
- `public EaseOutBackCurve`
- `private EnemyHealth`
- `public FalseDeathAnimation`
- `public FalseDeathEndAnimation`
- `public FalseDeathStartAnimation`
- `public FlyDownTime`
- `public FlyHeight`
- `public FlyingAnticipationAnimation`
- `public FlyingLoopAnimation`
- `public FlyingStartAnimation`
- `public FlyingStopAnimation`
- `public FlyUpSFX`
- `public FlyUpTime`
- `public GetHitVO`
- `private GlobalAttackDelay`
- `private GlobalPatternAttackDelay`
- `private GlobalRingAttackDelay`
- `private groundSlamCooldownCounter`
- `private headDirectionManager`
- `private HealthCollider`
- `public JumpAwayMinDistance`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `protected CalculateFlyProgress(parâmetros: 5)`
- `protected CalculateJumpProgress(parâmetros: 5)`
- `protected virtual CleanupEventInstances(parâmetros: 0)`
- `private ClearKnocbackRoutine(parâmetros: 0)`
- `public virtual DoAttackEndEvent(parâmetros: 0)`
- `public virtual DoAttackHitEvent(parâmetros: 0)`
- `public DoJumpLandEvent(parâmetros: 0)`
- `public DoWingFlapEvent(parâmetros: 0)`
- `public ForceHeadLookAtTarget(parâmetros: 1)`
- `protected GetAnimationDuration(parâmetros: 1)`
- `public GetCurrentAttackType(parâmetros: 0)`
- `protected GetEmptySpaceInRange(parâmetros: 1)`
- `protected GetJumpMovementCurve(parâmetros: 3)`
- `public GetRecoveryAnimDuration(parâmetros: 0)`
- `public GetTauntAnimDuration(parâmetros: 0)`
- `public special-name get_TargetObject(parâmetros: 0)`
- `public virtual GoToActiveState(parâmetros: 0)`
- `public GoToFalseDeathRecoveryState(parâmetros: 0)`
- `public GoToFalseDeathState(parâmetros: 0)`
- `public GoToFlyInState(parâmetros: 4)`
- `public virtual GoToIdleState(parâmetros: 0)`
- `public virtual GoToInActiveState(parâmetros: 2)`
- `public GoToIntroPrepState(parâmetros: 1)`
- `protected virtual GoToMeleeAttackState(parâmetros: 0)`
- `protected virtual GoToRangedAttackState(parâmetros: 0)`
- `protected virtual GoToSpecialAttackState(parâmetros: 0)`
- `public GoToTauntState(parâmetros: 0)`
- `public GoToWaitStateForCutscene(parâmetros: 1)`
- `public IncrementAttackSequenceIndex(parâmetros: 0)`
- `public IsAttackInProgress(parâmetros: 1)`
- `protected IsCloseToMeleeAttackPosition(parâmetros: 0)`
- `public IsInFalseDeathState(parâmetros: 0)`
- `protected IsTargetWithinRange(parâmetros: 1)`
- `public LookAtPosition(parâmetros: 1)`
- `protected virtual LookAtTarget(parâmetros: 1)`
- `protected-internal LookAtTarget(parâmetros: 2)`
- `private OnDamaged(parâmetros: 5)`

### `EnemyWolfGuardianMiniboss`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private airSlashCooldownCounter`
- `public AttackForce`
- `public AttackForceIncrementPerPhase`
- `public AttackVO`
- `public AxeAttackAnimation`
- `private axeRangedRecoveryTime`
- `public AxeSpecialGroundSlamSpeed`
- `public AxeSpecialImpactParticles`
- `public AxeThrowReturnTime`
- `public AxeThrowSpreadAngle`
- `private beamAttackCooldownCounter`
- `private beamLoop`
- `public BeamLoopSFX`
- `private ChasingPlayer`
- `private circleCastOffset`
- `private circleCastRadius`
- `private collider2DList`
- `private currentPhase`
- `public damageColliderEvents`
- `public DashParticles`
- `public deadBodySliding`
- `public DelayBetweenSpawns`
- `private diveBombColliderDuration`
- `private EnemyHealth`
- `public FlyDownSFX`
- `private GlobalAttackDelay`
- `private GlobalPatternAttackDelay`
- `private GlobalRingAttackDelay`
- `private groundSlamCooldownCounter`
- `public GroundSlamCount`
- `private groundSlamDelta`
- `public GroundSlamSFX`
- `public GroundSlamTimeBetweenAttacks`
- `private HealthCollider`
- `public IdleAnimation`
- `public JumpAwayMaxDistance`
- `public JumpAwayMinDistance`
- `public JumpDuration`
- `public JumpHeight`
- `private loadedEnemyAddressable`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Preload>b__96_0(parâmetros: 1)`
- `public virtual Awake(parâmetros: 0)`
- `private BeamRangedAttackLogic(parâmetros: 0)`
- `private DoAxeRangedAttack(parâmetros: 0)`
- `private DoAxeRangedLogic(parâmetros: 0)`
- `private DoBeamAttack(parâmetros: 2)`
- `private DoBeamRangedAttack(parâmetros: 0)`
- `private DoBeamSpecialAttack(parâmetros: 0)`
- `private DoMeleeAttack(parâmetros: 0)`
- `private DoMeleeMainLogic(parâmetros: 0)`
- `private DoMeleeRecovery(parâmetros: 0)`
- `private DoMeleeSignpost(parâmetros: 0)`
- `private DoPhaseOne(parâmetros: 0)`
- `private DoPhaseTwo(parâmetros: 0)`
- `private DoPhaseZero(parâmetros: 0)`
- `private DoRangedAttackSignpost(parâmetros: 0)`
- `private DoSlamSpecialAttack(parâmetros: 0)`
- `private DoSlashRangedAttack(parâmetros: 0)`
- `private DoSlashSpecialAttack(parâmetros: 0)`
- `private FightPlayer(parâmetros: 0)`
- `protected virtual FixedUpdate(parâmetros: 0)`
- `private GetEmptySpaceInRange(parâmetros: 0)`
- `private GetPath(parâmetros: 0)`
- `private GroundSlamLogic(parâmetros: 0)`
- `private IsReadyForNextBossPhase(parâmetros: 0)`
- `private JumpToEmptySpace(parâmetros: 0)`
- `private LookAtTarget(parâmetros: 0)`
- `private MoveTowardsClosestPlayer(parâmetros: 0)`
- `private OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private OnSpineEvent(parâmetros: 1)`
- `private Preload(parâmetros: 0)`
- `private ReconsiderTarget(parâmetros: 0)`
- `private SetTargetObject(parâmetros: 0)`
- `private SlashProjectilRoutine(parâmetros: 1)`
- `private SpawnedEnemyKilled(parâmetros: 5)`

### `EnemyWolfGuardian_Axe`

Assembly: `Assembly-CSharp.dll`  
Base: `EnemyWolfGuardian`  
Modificadores: `public`

Campos relevantes:
- `public AttackMeleeGroundSlamSFX`
- `public AttackMeleeJabSFX`
- `public AxeAttackOneAnimation`
- `public AxeAttackTwoAnimation`
- `public AxeGroundSlamAnimation`
- `public AxeGroundSlamMovingAnimation`
- `public AxeGroundSlamStartAnimation`
- `public AxeSpecialAttackAnimation`
- `public AxeSpecialGroundSlamSpeed`
- `public AxeSpecialImpactParticles`
- `public chainLightningAttackDuration`
- `private currentIndicator`
- `public ImpactBone`
- `public indicatorPrefab`
- `public LightningAttackSFX`
- `public LightningEnemyDamage`
- `public LightningFollowsPlayer`
- `public LightningRingExpansionSpeed`
- `public LightningRingMaxRadius`
- `public lightningStartDistance`
- `public LightningStrikePrefab`
- `private static const LIGHTNING_DAMAGE_PLAYER`
- `private static loadedAddressableAssets`
- `private loadedLightningImpact`
- `private loadedSlamIndicator`
- `public spaceBetweenLightningStrikes`
- `public timeBetweenLightningStrikes`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <LoadAssets>b__28_0(parâmetros: 1)`
- `private <LoadAssets>b__28_1(parâmetros: 1)`
- `public virtual Awake(parâmetros: 0)`
- `private DisableMeleeDamageCollider(parâmetros: 0)`
- `public virtual DoAttackHitEvent(parâmetros: 0)`
- `private DoAxeImpactEffect(parâmetros: 0)`
- `public DoChainLightningAttack(parâmetros: 0)`
- `private EnableMeleeDamageCollider(parâmetros: 0)`
- `protected virtual GoToMeleeAttackState(parâmetros: 0)`
- `protected virtual GoToRangedAttackState(parâmetros: 0)`
- `protected virtual GoToSpecialAttackState(parâmetros: 0)`
- `protected LineLightningAttack(parâmetros: 0)`
- `private LoadAssets(parâmetros: 0)`
- `protected virtual SetupAnimArrays(parâmetros: 0)`

### `EnemyWolfGuardian_Staff`

Assembly: `Assembly-CSharp.dll`  
Base: `EnemyWolfGuardian`  
Modificadores: `public`

Campos relevantes:
- `public AttackMeleeFollowupSFX`
- `public AttackMeleeJabSFX`
- `public BeamDamageColliderEvents`
- `public BeamFlyingStartSFX`
- `public BeamGroundedStartSFX`
- `private beamLoopInstanceSFX`
- `public BeamLoopSFX`
- `public BeamThickness`
- `public chargeSparks`
- `public chargeSphere`
- `private currentBeams`
- `private currentImpactEffect`
- `private currentIndicator`
- `public DistanceBeforeSlam`
- `public GroundSlamAnimation`
- `public GroundSlamImpactParticles`
- `public GroundSlamMovingAnimation`
- `public GroundSlamSpeed`
- `public GroundSlamStartAnimation`
- `public IndicatorPrefabLarge`
- `private lerpTarget`
- `public LightningEnemyDamage`
- `private lightningImpact`
- `public LightningImpactPrefab`
- `public LightningRingExpansionSpeed`
- `public LightningRingMaxRadius`
- `private static const LIGHTNING_DAMAGE_PLAYER`
- `private static loadedAddressableAssets`
- `private loadedSlamIndicator`
- `private nextShotTime`
- `private OnBeamHit`
- `public StaffAttackOneAnimation`
- `public StaffAttackTwoAnimation`
- `public StaffBeamOrigin`
- `public StaffBeamTrackingSpeed`
- `public StaffRangedAttackDuration`
- `public StaffRangedLoopAnimation`
- `public StaffRangedStartAnimation`
- `public StaffRangedStopAnimation`
- `public StaffSpecialDuration`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <LoadAssets>b__49_0(parâmetros: 1)`
- `private <LoadAssets>b__49_1(parâmetros: 1)`
- `protected special-name add_OnBeamHit(parâmetros: 1)`
- `public virtual Awake(parâmetros: 0)`
- `private CalculateBeamPosition(parâmetros: 1)`
- `public virtual DoAttackEndEvent(parâmetros: 0)`
- `public virtual DoAttackHitEvent(parâmetros: 0)`
- `private DoBeamCleanup(parâmetros: 2)`
- `private GetColliderEventsForMeleeAttack(parâmetros: 0)`
- `protected virtual GoToRangedAttackState(parâmetros: 0)`
- `protected virtual GoToSpecialAttackState(parâmetros: 0)`
- `private LoadAssets(parâmetros: 0)`
- `protected virtual LookAtTarget(parâmetros: 1)`
- `private OnBeamTriggerEnter(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDieEarly(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `protected special-name remove_OnBeamHit(parâmetros: 1)`
- `private ResetLerpTarget(parâmetros: 1)`
- `protected virtual SetupAnimArrays(parâmetros: 0)`
- `public StartChargingEffect(parâmetros: 0)`
- `public virtual StopAttack(parâmetros: 0)`
- `public StopChargingEffect(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`
- `private UpdateBeamPosition(parâmetros: 3)`


## multiplayer-ownership

Termos: `coop`, `co-op`, `multiplayer`, `player`, `owner`, `slot`, `rewired`, `controller`, `input`

### `ActivateMiniMap`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Closest`
- `private DefaultLocation`
- `private Delay`
- `public static DisableTeleporting`
- `public static Instance`
- `public InventoryIcons`
- `public static IsPlaying`
- `public Marker`
- `public miniMap`
- `private miniMapRT`
- `public MoveCursorSpeedX`
- `public MoveCursorSpeedY`
- `public PanSpeed`
- `private playerState`
- `public SmallSize`
- `public SnapToClosestAcceleration`
- `private SnapToClosestSpeed`
- `public TargetSize`
- `public TeleportPrompt`
- `public Text`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private ChangeRoom(parâmetros: 0)`
- `private Close(parâmetros: 0)`
- `private DoChangeRoom(parâmetros: 0)`
- `public Init(parâmetros: 1)`
- `private ItemUpdated(parâmetros: 0)`
- `private MoveMap(parâmetros: 0)`
- `private NavigateMap(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private ReturnToStartingPositionAndSize(parâmetros: 0)`
- `private ScaleMap(parâmetros: 0)`
- `public static Show(parâmetros: 1)`

### `AmbientMusicController`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public static AmbientIsPlaying`
- `public audioMixerGroup`
- `public CustomCombatTrack`
- `public Tracks`
- `private static _Instance`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public static FadeAll(parâmetros: 1)`
- `public special-name get_AmbientTrack(parâmetros: 0)`
- `public special-name get_DefaultCombatTrack(parâmetros: 0)`
- `public static special-name get_Instance(parâmetros: 0)`
- `public special-name get_NatureTrack(parâmetros: 0)`
- `public static PlayAmbient(parâmetros: 1)`
- `public static PlayAmbientCombat(parâmetros: 0)`
- `public static PlayAmbientLayerByTag(parâmetros: 1)`
- `public static PlayAmbientSnake(parâmetros: 0)`
- `public static PlayCombat(parâmetros: 0)`
- `public static PlayCombat(parâmetros: 2)`
- `public static PlayNature(parâmetros: 1)`
- `public static PlayTrack(parâmetros: 3)`
- `public static StopAll(parâmetros: 0)`
- `public static StopAmbientCombat(parâmetros: 0)`
- `public static StopAmbientSnake(parâmetros: 0)`
- `public static StopCombat(parâmetros: 0)`
- `public static StopTrackAndResturnToAmbient(parâmetros: 0)`

### `AmbientMusicController+Track`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public audioClip`
- `private cDoPreRoll`
- `private cFadeIn`
- `private cFadeOut`
- `public DontFade`
- `public Layers`
- `public Permenant`
- `public preAudioClip`
- `public Tag`
- `public Volume`
- `private _audioSource`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 2)`
- `public static Create(parâmetros: 3)`
- `public static CreateAndPlay(parâmetros: 4)`
- `private DoFadeIn(parâmetros: 1)`
- `private DoFadeOut(parâmetros: 1)`
- `private DoPreRoll(parâmetros: 0)`
- `public FadeOut(parâmetros: 2)`
- `public special-name get_audioSource(parâmetros: 0)`
- `private special-name get_gameObject(parâmetros: 0)`
- `public special-name get_isPlaying(parâmetros: 0)`
- `public MatchTimeToTrack(parâmetros: 1)`
- `public Play(parâmetros: 3)`
- `public PlayLayer(parâmetros: 1)`
- `public SetVolume(parâmetros: 1)`
- `public special-name set_audioSource(parâmetros: 1)`
- `public Stop(parâmetros: 0)`
- `public StopLayer(parâmetros: 2)`

### `AmbientMusicController+Track+<DoFadeIn>d__27`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public Duration`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `AmbientMusicController+Track+<DoFadeOut>d__30`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public Duration`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `AmbientMusicController+Track+<DoPreRoll>d__26`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `AnalyticsLogger+AnalyticsEvent`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private`

Campos relevantes:
- `public eventType`
- `public gameDay`
- `public playerId`
- `public SteamUserName`
- `public value1`
- `public value2`
- `public value3`
- `public value4`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 5)`

### `AnimalInteractionModel`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static AreYouSureCommands(parâmetros: 0)`
- `public static AreYouSureNo(parâmetros: 0)`
- `public static AreYouSureYes(parâmetros: 0)`
- `public static Ascend(parâmetros: 0)`
- `public static Calm(parâmetros: 0)`
- `public static Clean(parâmetros: 0)`
- `public static EatSomething(parâmetros: 1)`
- `public static FeedBeetroot(parâmetros: 1)`
- `public static FeedBerry(parâmetros: 1)`
- `public static FeedCauliflower(parâmetros: 1)`
- `public static FeedChilli(parâmetros: 1)`
- `public static FeedFish(parâmetros: 1)`
- `public static FeedFishBig(parâmetros: 1)`
- `public static FeedFishBlowfish(parâmetros: 1)`
- `public static FeedFishCatfish(parâmetros: 1)`
- `public static FeedFishCod(parâmetros: 1)`
- `public static FeedFishCrab(parâmetros: 1)`
- `public static FeedFishLobster(parâmetros: 1)`
- `public static FeedFishOctopus(parâmetros: 1)`
- `public static FeedFishPike(parâmetros: 1)`
- `public static FeedFishSmall(parâmetros: 1)`
- `public static FeedFishSquid(parâmetros: 1)`
- `public static FeedFishSwordfish(parâmetros: 1)`
- `public static FeedFlowerRed(parâmetros: 1)`
- `public static FeedFollowerMeat(parâmetros: 1)`
- `public static FeedGrapes(parâmetros: 1)`
- `public static FeedGrass(parâmetros: 1)`
- `public static FeedHops(parâmetros: 1)`
- `public static FeedMeat(parâmetros: 1)`
- `public static FeedMeatMorsel(parâmetros: 1)`
- `public static FeedMushroom(parâmetros: 1)`
- `public static FeedPoop(parâmetros: 1)`
- `public static FeedPumpkin(parâmetros: 1)`
- `public static FeedYolk(parâmetros: 1)`
- `public static FollowPlayer(parâmetros: 0)`
- `public static Harvest(parâmetros: 0)`
- `public static Heal(parâmetros: 1)`
- `public static Interact(parâmetros: 0)`
- `public static Kill(parâmetros: 0)`
- `public static MilkAnimal(parâmetros: 0)`
- `public static StopFollowingPlayer(parâmetros: 0)`

### `AnimalInteractionModel+FollowPlayerItem`

Assembly: `Assembly-CSharp.dll`  
Base: `AnimalInteractionModel+AnimalCommandItem`  
Modificadores: `public`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual IsAvailable(parâmetros: 1)`

### `AnimalInteractionModel+StopFollowingPlayerItem`

Assembly: `Assembly-CSharp.dll`  
Base: `AnimalInteractionModel+AnimalCommandItem`  
Modificadores: `public`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual IsAvailable(parâmetros: 1)`

### `AnimateOnCollision`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Activated`
- `public ActivateDistance`
- `public ActivatedTimer`
- `private AnimationToChangTo`
- `private AnimationToChangToIfUp`
- `public Callback`
- `private DefaultAnimation`
- `public Distance`
- `public Duration`
- `public Force`
- `private foundPlayer`
- `public OnlyIfPlayerAttacked`
- `private p`
- `private player`
- `private PlayerCollision`
- `private Progress`
- `public PushForceMultiplier`
- `public Spine`
- `public UseCollider`
- `public UsePlayerPrisoner`
- `public VOtoPlay`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private FindPlayer(parâmetros: 0)`
- `private OnTriggerEnter2D(parâmetros: 1)`
- `public PushPlayer(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `AnimateOnTrigger`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Activated`
- `public ActivateDistance`
- `public ActivateOffset`
- `public EndOnAnimation`
- `public HideBeforeTriggered`
- `public InitialAnimation`
- `private Player`
- `public Spine`
- `private state`
- `public TriggeredAnimation`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `AnimationAdorationUI`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public animal`
- `public BarContainer`
- `public BarController`
- `public bc`
- `public CompleteContainer`
- `private IsPlaying`
- `private levelText`
- `public Sequence`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Hide>b__12_0(parâmetros: 0)`
- `private AddListener(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private EnableBarContainerGameobject(parâmetros: 0)`
- `public Hide(parâmetros: 1)`
- `public IncreaseAdorationIE(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `public SetObjects(parâmetros: 0)`
- `public Show(parâmetros: 1)`
- `private Start(parâmetros: 0)`

### `AOEStrikeAbility+<>c__DisplayClass3_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public allTargets`
- `public customImpactSFX`
- `public damage`
- `public owner`
- `public sequence`
- `public targets`
- `public targetTransforms`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <Play>g__Complete|1(parâmetros: 0)`
- `internal <Play>g__Impact|0(parâmetros: 2)`

### `AreaBurnTick`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public areaAffectsOwner`
- `private attackFlags`
- `public burnDuration`
- `private burnedEnemies`
- `public burnOwnerForDuration`
- `public canDamage`
- `private damageColliderEvents`
- `public ignoreOtherAreaBurnTick`
- `private isCollisionBased`
- `private ownerHealth`
- `public setActiveOnInitialize`
- `private team`
- `public tickDamage`
- `public tickIntervalPerEnemy`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public Cleanup(parâmetros: 0)`
- `public DisableDamage(parâmetros: 0)`
- `public EnableDamage(parâmetros: 4)`
- `public Initialize(parâmetros: 0)`
- `private ProcessDamageTick(parâmetros: 1)`
- `private RemoveBurn(parâmetros: 1)`
- `public SetOwner(parâmetros: 1)`
- `private TryAttackTarget(parâmetros: 1)`
- `private TryBurnTarget(parâmetros: 1)`
- `private TryDealDamage(parâmetros: 1)`

### `ArrowLightning+<>c__DisplayClass7_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public callback`
- `public damage`
- `public owner`
- `public target`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <CreateProjectiles>b__0(parâmetros: 0)`

### `ArrowLightning+<>c__DisplayClass8_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public callback`
- `public damage`
- `public duration`
- `public localPosition`
- `public owner`
- `public parent`
- `public useAltMaterial`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <CreateProjectiles>b__0(parâmetros: 1)`

### `ArrowLightningBeam`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private attackFlags`
- `public static Beams`
- `private disableCollision`
- `private duration`
- `private lineRenderer`
- `private static loadedAddressableAssets`
- `private static loadedBeamFire`
- `private static loadedBeamLightning`
- `private Origin`
- `private parentHealth`
- `private polygonCollider`
- `private signpostDuration`
- `private signpostWidth`
- `private startWidthAtZero`
- `private team`
- `private width`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <Configure>b__21_0(parâmetros: 0)`
- `private <Configure>b__21_1(parâmetros: 0)`
- `private <Configure>b__21_5(parâmetros: 0)`
- `public static ClearBeams(parâmetros: 0)`
- `public Configure(parâmetros: 0)`
- `private static ConvertPositions(parâmetros: 2)`
- `public static CreateBeam(parâmetros: 13)`
- `private static CreateBeam(parâmetros: 14)`
- `public static CreateBeamFire(parâmetros: 12)`
- `public ForceStop(parâmetros: 1)`
- `public virtual GetOwner(parâmetros: 0)`
- `private IsOwner(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `private OnTriggerStay2D(parâmetros: 1)`
- `public virtual SetOwner(parâmetros: 1)`
- `public UpdatePositions(parâmetros: 1)`
- `private WaitForSeconds(parâmetros: 2)`

### `AttachmentEffect`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const AttackRate`
- `public static const Burn`
- `public static const Critical`
- `public static const Damage`
- `public static const Dash`
- `public static const ElectricRing`
- `public static const Explode`
- `public static const ExtraSlots`
- `public static const Fervour`
- `public static const FervourOnHit`
- `public static const Fire`
- `public static const Godly`
- `public static const HealChance`
- `public static const IncreasedXPDrop`
- `public static const Invincibility`
- `public static const Lightning`
- `public static const MovementSpeed`
- `public static const Necromancy`
- `public static const NegateDamageChance`
- `public static const NeighbouringDamage`
- `public static const None`
- `public static const Poison`
- `public static const Projectile`
- `public static const Range`
- `public static const Scale`
- `public value__`

### `AudioManager`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private activeLoops`
- `private AtmosInstance`
- `private buildMenuSnapshot`
- `private cachedLoops`
- `private cachedLoopsCounter`
- `private currentMusicInstance`
- `private fmodBanksLoaded`
- `public footstepOverride`
- `private FreezeTimeSFXBus`
- `private gameManager`
- `private InstanceList`
- `private invalidEventInstance`
- `private listener`
- `private listenerPosBetweenCameraAndTarget`
- `private masterBusVolumeSnapshot`
- `private musicBusVolumeSnapshot`
- `public OnCreateLoop`
- `private oneShotCleanupCallback`
- `private oneShotEventInstances`
- `public OnReleaseLoop`
- `public playerFootstepOverride`
- `private queuedMusicPath`
- `private SetFilter`
- `private sfxBusVolumeSnapshot`
- `private SFXPauseBus`
- `private StingersPauseBus`
- `private voBusVolumeSnapshot`
- `private VOPauseBus`
- `private static _instance`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public AdjustAtmosParameter(parâmetros: 2)`
- `private Awake(parâmetros: 0)`
- `public CreateLoop(parâmetros: 3)`
- `public CreateLoop(parâmetros: 4)`
- `private CreateLoopInternal(parâmetros: 2)`
- `public CurrentEventInstanceIsPlaying(parâmetros: 1)`
- `public CurrentEventInstanceIsPlayingPath(parâmetros: 2)`
- `public CurrentEventIsPlaying(parâmetros: 1)`
- `public GetEventInstanceParameter(parâmetros: 2)`
- `public GetGroundType(parâmetros: 1)`
- `public GetVOBusVolume(parâmetros: 0)`
- `public special-name get_CurrentMusicInstance(parâmetros: 0)`
- `public static special-name get_Instance(parâmetros: 0)`
- `public special-name get_Listener(parâmetros: 0)`
- `public IsEventInstancePlaying(parâmetros: 1)`
- `public IsInstanceInActiveLoops(parâmetros: 1)`
- `public IsSoundPathValid(parâmetros: 1)`
- `private OnDisable(parâmetros: 0)`
- `private OneShotDelayed(parâmetros: 2)`
- `private OneShotDelayedTransform(parâmetros: 3)`
- `private static OneShotInstanceCleanup(parâmetros: 3)`
- `public PauseActiveLoops(parâmetros: 0)`
- `public PauseActiveLoopsAndSFX(parâmetros: 0)`
- `public PauseForFreezeTime(parâmetros: 0)`
- `private PauseSFXVOBusses(parâmetros: 0)`
- `public PlayAtmos(parâmetros: 1)`
- `public PlayCurrentAtmos(parâmetros: 0)`
- `public PlayFootstep(parâmetros: 1)`
- `public PlayFootstepPlayer(parâmetros: 1)`
- `public PlayLoop(parâmetros: 1)`
- `public PlayMusic(parâmetros: 2)`
- `public PlayOneShot(parâmetros: 1)`
- `public PlayOneShot(parâmetros: 2)`
- `public PlayOneShotAndSetParametersValue(parâmetros: 6)`
- `public PlayOneShotAndSetParametersValue(parâmetros: 7)`
- `public PlayOneShotAndSetParametersValue(parâmetros: 9)`
- `public PlayOneShotAndSetParameterValue(parâmetros: 4)`
- `public ResumeForFreezeTime(parâmetros: 0)`
- `public SetFollowersDance(parâmetros: 1)`
- `public SetFollowersSing(parâmetros: 1)`

### `BarController`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public checkSizeDifference`
- `private CurrentSize`
- `private static const DoubleSizeDecreaseIconBorder`
- `private static const DoubleSizeIncreaseIconBorder`
- `private faithDoubleDown`
- `private faithDoubleUp`
- `private faithDown`
- `private faithIcon`
- `private faithIconFadeDelay`
- `private faithIconFadeDuration`
- `private faithImage`
- `private faithUp`
- `private forceVisualArrows`
- `public IsPlaying`
- `public LockImage`
- `public Maximum`
- `public Minimum`
- `public MinimumDelta`
- `private playingSizeDiff`
- `public QueuedChanges`
- `public QueuedNotifications`
- `public RedBar`
- `private sequence`
- `private sequenceDuration`
- `private sequenceInterval`
- `public SetColor`
- `public Shake`
- `public useFaithDown`
- `public UseQueuing`
- `private warningImage`
- `public WhiteBar`
- `private _cacheBarSize`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Play>b__37_0(parâmetros: 0)`
- `private <Play>b__37_1(parâmetros: 0)`
- `private <Play>b__37_2(parâmetros: 0)`
- `private <ShrinkBarToEmpty>b__38_0(parâmetros: 0)`
- `private GetSizeFromLastChange(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public Play(parâmetros: 2)`
- `public SetBarSize(parâmetros: 4)`
- `public SetBarSizeForInfo(parâmetros: 3)`
- `public ShrinkBarToEmpty(parâmetros: 1)`
- `public Update(parâmetros: 0)`

### `BarControllerNonUI`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public checkSizeDifference`
- `private CurrentSize`
- `private static const DoubleSizeDecreaseIconBorder`
- `private static const DoubleSizeIncreaseIconBorder`
- `private faithDoubleDown`
- `private faithDoubleUp`
- `private faithDown`
- `private faithIcon`
- `private faithImage`
- `private faithUp`
- `public IsPlaying`
- `public LockImage`
- `public Maximum`
- `public Minimum`
- `public MinimumDelta`
- `private playingSizeDiff`
- `public QueuedChanges`
- `public QueuedNotifications`
- `public RedBar`
- `private sequence`
- `public SetColor`
- `public Shake`
- `public useFaithDown`
- `public UseQueuing`
- `private warningImage`
- `public WhiteBar`
- `private _cacheBarSize`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Play>b__32_0(parâmetros: 0)`
- `private <Play>b__32_1(parâmetros: 0)`
- `private <Play>b__32_2(parâmetros: 0)`
- `private <ShrinkBarToEmpty>b__33_0(parâmetros: 0)`
- `private GetSizeFromLastChange(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public Play(parâmetros: 2)`
- `public SetBarSize(parâmetros: 4)`
- `public SetBarSizeForInfo(parâmetros: 3)`
- `public ShrinkBarToEmpty(parâmetros: 1)`
- `public Update(parâmetros: 0)`

### `Barracks`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public SlotTargets`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`

### `BarrierAbility`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private absrobRadius`
- `private activeTime`
- `private activeTimer`
- `private barrierType`
- `private colldier`
- `private collidedProjectiles`
- `private health`
- `private owner`
- `private ownerHealth`
- `private particle`
- `private stompDamage`
- `private stompRadius`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Setup>b__16_0(parâmetros: 0)`
- `private AbsorbProjectile(parâmetros: 1)`
- `private CreateStomp(parâmetros: 0)`
- `private DeflectKockableMortar(parâmetros: 1)`
- `private DeflectProjectile(parâmetros: 1)`
- `private DeflectTennisBall(parâmetros: 1)`
- `private DestroyProjectile(parâmetros: 1)`
- `private FixedUpdate(parâmetros: 0)`
- `private FreeProjectile(parâmetros: 1)`
- `private FreeProjectiles(parâmetros: 0)`
- `public virtual GetOwner(parâmetros: 0)`
- `public special-name get_BarrierType(parâmetros: 0)`
- `private special-name get_showAbsorbParameters(parâmetros: 0)`
- `public IsActive(parâmetros: 0)`
- `private IsPositionWithinColliderBoundsAndHeight(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnDrawGizmosSelected(parâmetros: 0)`
- `public virtual SetOwner(parâmetros: 1)`
- `public Setup(parâmetros: 5)`
- `private Update(parâmetros: 0)`

### `BaseChainDoor`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Distance`
- `public Door1`
- `public Door2`
- `public Door3`
- `public Door4`
- `private DoorActive`
- `public static Instance`
- `public OffsetPosition`
- `public Spine`
- `private Used`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public BlockAllDoors(parâmetros: 0)`
- `private FadeSave(parâmetros: 0)`
- `private OnCollisionEnter2D(parâmetros: 1)`
- `private OnDrawGizmos(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private Play(parâmetros: 0)`
- `public PlayDoor1(parâmetros: 1)`
- `private PlayDoor1Routine(parâmetros: 1)`
- `private PlayRoutine(parâmetros: 0)`
- `private Test(parâmetros: 1)`
- `public UnblockAllDoors(parâmetros: 0)`
- `private WaitForPlayer(parâmetros: 0)`

### `BaseChainDoor+<WaitForPlayer>d__10`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <waiting>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BaseGoopDoor`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `private static <LockDoor>k__BackingField`
- `public Animator`
- `public BlockingCollider`
- `public static DLCDoor`
- `private doorLockedLabel`
- `private static doors`
- `private static doorUpContributors`
- `public IsDLCDoor`
- `public IsMainDoor`
- `public static IsOpen`
- `public IsWoolhavenDoor`
- `public static MainDoor`
- `private revealed`
- `public SimpleSetCamera`
- `private sIndoctrinateFollower`
- `private unlocked`
- `public static WoolhavenDoor`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `public static BlockGoopDoor(parâmetros: 1)`
- `public CanWoolhavenDoorOpen(parâmetros: 0)`
- `public CheckWoolhavenDoor(parâmetros: 0)`
- `public static DoorDown(parâmetros: 1)`
- `public static DoorUp(parâmetros: 2)`
- `public virtual EndIndicateHighlighted(parâmetros: 1)`
- `public virtual GetLabel(parâmetros: 0)`
- `public static special-name get_LockDoor(parâmetros: 0)`
- `public special-name get_woolhavenFollowerCountRequirement(parâmetros: 0)`
- `public virtual IndicateHighlighted(parâmetros: 1)`
- `private IsPlayerGameObject(parâmetros: 1)`
- `protected virtual OnDestroy(parâmetros: 0)`
- `protected virtual OnDisable(parâmetros: 0)`
- `public virtual OnDisableInteraction(parâmetros: 0)`
- `protected virtual OnEnable(parâmetros: 0)`
- `public virtual OnEnableInteraction(parâmetros: 0)`
- `private OnNewRecruit(parâmetros: 0)`
- `private OnTriggerEnter2D(parâmetros: 1)`
- `public PlayOpenDoorSequence(parâmetros: 1)`
- `private PlayOpenDoorSequenceRoutine(parâmetros: 1)`
- `public SetDoorUp(parâmetros: 1)`
- `public SetReveal(parâmetros: 1)`
- `public static special-name set_LockDoor(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `public static UnblockGoopDoor(parâmetros: 0)`
- `public virtual UpdateLocalisation(parâmetros: 0)`

### `BeholderEye`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `private BookTargetPosition`
- `private Delay`
- `public Image`
- `public static Instance`
- `private LabelName`
- `public Particles`
- `private Timer`
- `public type`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private DelayDoTween(parâmetros: 0)`
- `public virtual GetLabel(parâmetros: 0)`
- `public virtual OnDisableInteraction(parâmetros: 0)`
- `public virtual OnEnableInteraction(parâmetros: 0)`
- `public virtual OnInteract(parâmetros: 1)`
- `private PlayerPickUpBook(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `protected virtual Update(parâmetros: 0)`
- `public virtual UpdateLocalisation(parâmetros: 0)`

### `BeholderEye+<PlayerPickUpBook>d__16`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BigSpider`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private animator`
- `private IgnorePlayer`
- `public MonsterDen`
- `public RunSpeed`
- `private Stealing`
- `private TargetAngle`
- `private TargetWorshipper`
- `private Timer`
- `public WalkSpeed`
- `private worshipper`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private HideInDen(parâmetros: 0)`
- `private LookForDanger(parâmetros: 0)`
- `private OnCollisionStay2D(parâmetros: 1)`
- `public virtual OnDie(parâmetros: 5)`
- `private Start(parâmetros: 0)`
- `private StealPickUp(parâmetros: 0)`
- `private TrapHooman(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`
- `private WonderFreely(parâmetros: 0)`

### `Binding`

Assembly: `Assembly-CSharp.dll`  
Base: `System.ValueType`  
Modificadores: `public sealed`

Campos relevantes:
- `public Action`
- `public AxisContribution`
- `public AxisRange`
- `public AxisType`
- `public Category`
- `public ControllerType`
- `public ElementIdentifierID`
- `public KeyCode`

Métodos relevantes:
- `public ToElementAssigment(parâmetros: 0)`
- `public ToElementAssignment(parâmetros: 1)`

### `BiomeBaseManager`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <SpawnExistingRecruits>k__BackingField`
- `private animals`
- `private baseAtmosPath`
- `private baseNightAtmosPath`
- `private biomeAtmosInstance`
- `private cachedColliderPoints`
- `public Church`
- `private createdLoop`
- `private static readonly DepthThreshold`
- `public DLC_ShrineRoom`
- `public DLC_ShrineRoomEntrance`
- `public DLC_ShrineRoomPosition`
- `public DoorRoom`
- `public static EnterTemple`
- `public static HasLoadedData`
- `private iceOverlayLoopingSFX`
- `private iceShown`
- `private iceTween`
- `public LightingSettings`
- `public LoadData`
- `public Lumberjack`
- `public NorthBase`
- `public OnNewRecruitRevealed`
- `public overrideLightingProperties`
- `public PlayerGreetLocation`
- `public PlayerReturnFromDoorRoomLocation`
- `public PlayerReturnFromEndlessLocation`
- `public PlayerSpawnLocation`
- `public recruitParticles`
- `public RecruitSpawnLocation`
- `public Room`
- `public RunResults`
- `public SouthBase`
- `public static SpawnedAnimalIDs`
- `public SpiderShop`
- `public static Testing`
- `private tweening`
- `public static WalkedBack`
- `private wasNight`
- `private wolvesSucceeded`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <Update>b__62_11(parâmetros: 0)`
- `private <Update>b__62_15(parâmetros: 0)`
- `private <Update>b__62_3(parâmetros: 0)`
- `private <Update>b__62_7(parâmetros: 0)`
- `public ActivateChurch(parâmetros: 0)`
- `public ActivateChurch(parâmetros: 1)`
- `public ActivateDLCShrineRoom(parâmetros: 0)`
- `public ActivateDoorRoom(parâmetros: 0)`
- `public ActivateRoom(parâmetros: 1)`
- `public AddSpyFollower(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private BeatenLeaderIE(parâmetros: 0)`
- `public BeatenLeaderRoutine(parâmetros: 0)`
- `public BtnCreateFollower(parâmetros: 0)`
- `public BtnCreateRecruit(parâmetros: 0)`
- `public BtnFakeRunBerries(parâmetros: 0)`
- `public BtnFakeRunLog(parâmetros: 0)`
- `public BtnNextDay(parâmetros: 0)`
- `public BtnReset(parâmetros: 0)`
- `private CheckMusic(parâmetros: 0)`
- `public CombineDLCRoomColliders(parâmetros: 0)`
- `private EndConversationZoom(parâmetros: 0)`
- `private FrameDelayCallback(parâmetros: 1)`
- `private GetAddressable(parâmetros: 1)`
- `public GetCirclePosition(parâmetros: 2)`
- `private static GetEvenlyDistributedPositions(parâmetros: 3)`
- `private GetNextSpawnPosition(parâmetros: 2)`
- `private GetRandomSpawnPosition(parâmetros: 1)`
- `public special-name get_BiomeAtmosPath(parâmetros: 0)`
- `public special-name get_CachedColliderPoints(parâmetros: 0)`
- `public static special-name get_Instance(parâmetros: 0)`
- `public special-name get_IsInTemple(parâmetros: 0)`
- `public special-name get_NightBiomeAtmosPath(parâmetros: 0)`
- `public special-name get_SpawnExistingRecruits(parâmetros: 0)`
- `public InitMusic(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private PlacePlayer(parâmetros: 0)`
- `private RefreshCoopBlockers(parâmetros: 0)`
- `private WaitForPlayerToBeReady(parâmetros: 1)`

### `BiomeBaseManager+<WaitForPlayerToBeReady>d__55`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public callback`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BiomeConstants`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private amp`
- `public amplifyPostEffect`
- `public BlackHeartDamageIcon`
- `public blackSoulPrefab`
- `public BlockImpact`
- `public BlockImpactElectric`
- `public BlockImpactShield`
- `public BloodImpactPrefab`
- `public BloodSplatterGround`
- `private BloodSplatterGroundParticlesInitSize`
- `public bloom`
- `public burnAllSequenceData`
- `private burnVFX`
- `public charmAllSequenceData`
- `public chromaticAbberration`
- `public ChromaticAberrationDefaultValue`
- `public ColorBlindLUT`
- `public ConfettiVFX`
- `private coOpSpawnScreenEffect`
- `public craterVFX`
- `public DamageTextIcon`
- `public dawnColor`
- `public dayColor`
- `public DeadBodyExplodeVFX`
- `public defaultScale`
- `public depthoffield`
- `public DepthOfFieldDefaultLength`
- `private depthOfFieldRoutine`
- `public desaturateStencil`
- `public DisplacementPrefab`
- `public DungeonChallengeRatoo`
- `public duskColor`
- `private dustCloudParticles`
- `private dustCloudParticlesInitLifetime`
- `private dustCloudParticlesInitSize`
- `private DustCloudParticlesParams`
- `public EmitGroundSmashVFX`
- `private EmitGroundSmashVFXInitSize`
- `private emitParams`
- `public EmitRotRubbleHitFX`
- `public freezeAllSequenceData`
- `public freezeTimeSequenceData`
- `public interactionSmokeVFX`
- `private lastPlayerPosition`
- `public PlayerHitCritical`
- `public PlayerHitImpactPrefabDown`
- `public PlayerHitImpactPrefabDownRight`
- `public PlayerHitImpactPrefabUp`
- `public PlayerHitImpactPrefab_Ice`
- `public PlayerHitImpactPrefab_Poison`
- `public steppingInWaterParticles`
- `public UIDisplayCoop`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private BiomeGenerator_OnBiomeChangeRoom(parâmetros: 0)`
- `public BurnAllEnemies(parâmetros: 2)`
- `public CharmAllEnemies(parâmetros: 0)`
- `private ChromaticAbberationRoutine(parâmetros: 3)`
- `public ChromaticAbberationTween(parâmetros: 3)`
- `public CoOpScreenEffect(parâmetros: 0)`
- `public CreateBossPools(parâmetros: 0)`
- `public CreatePools(parâmetros: 0)`
- `private DelayedCallback(parâmetros: 2)`
- `private DepthOfFieldRoutine(parâmetros: 3)`
- `public DepthOfFieldTween(parâmetros: 5)`
- `public DesaturationStencil(parâmetros: 5)`
- `private DesaturationStencilRoutine(parâmetros: 5)`
- `public DesaturationStencilTween(parâmetros: 5)`
- `public DisableIndicators(parâmetros: 0)`
- `public EmitBlockElectricImpact(parâmetros: 4)`
- `public EmitBlockImpact(parâmetros: 4)`
- `public EmitBloodDieEffect(parâmetros: 3)`
- `public EmitBloodImpact(parâmetros: 5)`
- `public EmitBloodSplatter(parâmetros: 3)`
- `public EmitBloodSplatterGroundParticles(parâmetros: 5)`
- `public EmitBurnVFX(parâmetros: 1)`
- `public EmitConfettiVFX(parâmetros: 1)`
- `public EmitDeadBodyExplodeVFX(parâmetros: 1)`
- `public EmitDisplacementEffect(parâmetros: 1)`
- `public EmitDisplacementEffectScale(parâmetros: 2)`
- `public EmitDustCloudParticles(parâmetros: 4)`
- `public EmitFootprintsParticles(parâmetros: 3)`
- `public EmitGhostTwirlAttack(parâmetros: 2)`
- `public EmitGroundSmashVFXParticles(parâmetros: 2)`
- `public EmitHammerEffects(parâmetros: 3)`
- `public EmitHammerEffects(parâmetros: 7)`
- `public EmitHammerEffectsInstantiated(parâmetros: 8)`
- `public EmitHeartPickUpVFX(parâmetros: 5)`
- `public EmitHitFX_BlockedRedSmall(parâmetros: 3)`
- `public EmitHitImpactEffect(parâmetros: 3)`
- `public EmitHitVFX(parâmetros: 3)`
- `public EmitHitVFXSoul(parâmetros: 2)`
- `public EmitLightningStrike(parâmetros: 1)`
- `public EmitSmokeInteractionVFX(parâmetros: 2)`
- `public EmitSmokeInteractionVFXForDuration(parâmetros: 4)`
- `public EmitSteppingInWaterParticles(parâmetros: 2)`
- `public FreezeAllEnemies(parâmetros: 1)`
- `public FreezeAllEnemiesInstant(parâmetros: 1)`
- `public FreezeTime(parâmetros: 0)`
- `public PlayerEmitHitCriticalImpactEffect(parâmetros: 5)`
- `public PlayerEmitHitImpactEffect(parâmetros: 7)`
- `public ShakeCamera(parâmetros: 0)`
- `private SmokeInteractionVFXRoutine(parâmetros: 4)`

### `BlastPush`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private attackFlags`
- `private damageMultiplier`
- `private dealDamage`
- `private force`
- `private LifeTime`
- `private owner`
- `private radius`
- `private Timer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private DestroyProjectiles(parâmetros: 0)`
- `public virtual GetOwner(parâmetros: 0)`
- `private IsDeflectingProjectilesPush(parâmetros: 0)`
- `private IsFlamePush(parâmetros: 0)`
- `private IsIcePush(parâmetros: 0)`
- `private IsPoisonPush(parâmetros: 0)`
- `private KnockbackProjectiles(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private PushEnemies(parâmetros: 0)`
- `public SetDamageMultiplier(parâmetros: 1)`
- `public virtual SetOwner(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `BlizzardMonster`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private followerBones`
- `private lightOverride`
- `private snowmen`
- `private static const SNOWMEN_REQUIRED`
- `private spine`
- `private targetDistanceOffset`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public Configure(parâmetros: 3)`
- `private DestroyStructuresIE(parâmetros: 1)`
- `private EnterMonsterSequence(parâmetros: 3)`
- `private ExitMonsterSequence(parâmetros: 2)`
- `private static FadeIn(parâmetros: 0)`
- `private static FadeOut(parâmetros: 0)`
- `private FadeRedAway(parâmetros: 0)`
- `private FadeRedIn(parâmetros: 0)`
- `private HitPlayerIE(parâmetros: 0)`
- `private KillAnimalsIE(parâmetros: 1)`
- `private KillFollowersIE(parâmetros: 1)`
- `private PerformSequence(parâmetros: 3)`
- `private SecretIE(parâmetros: 3)`
- `private SpawnSnowmenIE(parâmetros: 3)`
- `private TakeDevotionIE(parâmetros: 0)`

### `BlizzardMonster+<>c__DisplayClass12_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public player`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <HitPlayerIE>b__0(parâmetros: 0)`

### `BlizzardMonster+<HitPlayerIE>d__12`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>7__wrap1`
- `private <>8__1`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private <>m__Finally1(parâmetros: 0)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BlizzardMonster+Params`

Assembly: `Assembly-CSharp.dll`  
Base: `System.ValueType`  
Modificadores: `public sealed`

Campos relevantes:
- `public AnimalsToKill`
- `public FollowersToKill`
- `public HitPlayer`
- `public StructuresToBreak`
- `public TakeDevotion`

### `BloodStoneStructure`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `private Activating`
- `public static BloodStones`
- `public BuildSiteProgressUIPrefab`
- `public DropLootOnDeath`
- `private Health`
- `public static PlayerActivatingEnd`
- `public static PlayerActivatingStart`
- `private ProgressUI`
- `private ShowTimer`
- `private sString`
- `public Structure`
- `private TotalHealth`
- `private tShakes`
- `public tToShake`
- `private _StructureInfo`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private DoBuild(parâmetros: 0)`
- `public virtual GetLabel(parâmetros: 0)`
- `public special-name get_StructureBrain(parâmetros: 0)`
- `public special-name get_StructureInfo(parâmetros: 0)`
- `private LateUpdate(parâmetros: 0)`
- `private OnBrainAssigned(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `public virtual OnDisableInteraction(parâmetros: 0)`
- `public virtual OnEnableInteraction(parâmetros: 0)`
- `public virtual OnInteract(parâmetros: 1)`
- `private OnRemovalProgressChanged(parâmetros: 1)`
- `public special-name set_StructureBrain(parâmetros: 1)`
- `public ShowUI(parâmetros: 0)`
- `private SimpleSpineAnimator_OnSpineEvent(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `protected virtual Update(parâmetros: 0)`
- `public virtual UpdateLocalisation(parâmetros: 0)`

### `BlunderAmmo`

Assembly: `Assembly-CSharp.dll`  
Base: `PlayerAmmo`  
Modificadores: `public`

Campos relevantes:
- `public blunderAmmo`
- `public blunderAmmoTotal`
- `private blunderJam`
- `private blunderRecharge`
- `private blunderRechargeTimerReload`
- `private currentReloadingImage`
- `public goldenBulletColor`
- `private isInitialized`
- `public radialChargeImage`
- `public standardBulletColor`
- `public swipe`
- `private swipeDark`
- `public swipeHeavy`
- `private swipeLight`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public AddAmmo(parâmetros: 0)`
- `protected virtual AmmoChanged(parâmetros: 0)`
- `public virtual CantAfford(parâmetros: 0)`
- `public EmptyAllAmmo(parâmetros: 0)`
- `public FixedUpdate(parâmetros: 0)`
- `public Init(parâmetros: 1)`
- `public JamBlunderbuss(parâmetros: 0)`
- `public OnEnable(parâmetros: 0)`
- `public SetBlunderAmmo(parâmetros: 1)`
- `public UseAmmo(parâmetros: 0)`

### `BombLightning`

Assembly: `Assembly-CSharp.dll`  
Base: `Bomb`  
Modificadores: `public`

Campos relevantes:
- `private lightningEnemyDamage`
- `private lightningExpansionSpeed`
- `private lightningStrikeRadius`
- `private static const LIGHTNING_DAMAGE_PLAYER`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public static CreateBomb(parâmetros: 4)`
- `protected virtual Update(parâmetros: 0)`

### `Book`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <IsMouse>k__BackingField`
- `public Animate`
- `public background`
- `public backgroundParent`
- `public bookPages`
- `public bookPagesMaterials`
- `private BookPanel`
- `public bookParentPanel`
- `private bookParentPanelStartPosition`
- `private bookParentPanelStartRotation`
- `private bookParentPanelStartScale`
- `private c`
- `public canvas`
- `public ClippingPlane`
- `private comicMenu`
- `private currentCoroutine`
- `public currentPage`
- `private delay`
- `public depthEffect`
- `public DoIntro`
- `public doneIntro`
- `private ebl`
- `private ebr`
- `public enableShadowEffect`
- `private f`
- `private flippingPage`
- `private horizontalInput`
- `public inputVector`
- `public interactable`
- `private lastInput`
- `public Left`
- `public LeftNext`
- `private loadedSprites`
- `private LoadingComic`
- `private mode`
- `public NextPageClip`
- `public OnFlip`
- `public OnIntroComplete`
- `public OnIntroStart`
- `public pageDragging`
- `private player`
- `private verticalInput`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <TweenBack>b__112_0(parâmetros: 0)`
- `private <TweenBack>b__112_1(parâmetros: 0)`
- `private <Update>b__80_3(parâmetros: 0)`
- `private <Update>b__80_4(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private CalcClipAngle(parâmetros: 3)`
- `private CalcCurlCriticalPoints(parâmetros: 0)`
- `private Calc_C_Position(parâmetros: 1)`
- `public DragLeftPageToPoint(parâmetros: 2)`
- `public DragRightPageToPoint(parâmetros: 1)`
- `public Flip(parâmetros: 1)`
- `private FlipLTR(parâmetros: 6)`
- `public FlipRightPage(parâmetros: 0)`
- `private FlipRTL(parâmetros: 5)`
- `public FlipToEnd(parâmetros: 1)`
- `private FlipToEndIE(parâmetros: 1)`
- `public GetBookPage(parâmetros: 1)`
- `public special-name get_EndBottomLeft(parâmetros: 0)`
- `public special-name get_EndBottomRight(parâmetros: 0)`
- `public special-name get_Height(parâmetros: 0)`
- `public special-name get_IsMouse(parâmetros: 0)`
- `public special-name get_TotalPageCount(parâmetros: 0)`
- `private Intro(parâmetros: 0)`
- `public IntroDone(parâmetros: 0)`
- `private LoadBookPages(parâmetros: 0)`
- `private LoadSprite(parâmetros: 1)`
- `private normalizeT1X(parâmetros: 3)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public OnMouseDragLeftPage(parâmetros: 0)`
- `public OnMouseRelease(parâmetros: 0)`
- `private OnSpriteLoaded(parâmetros: 3)`
- `private PerformTransformations(parâmetros: 2)`
- `public ReleasePage(parâmetros: 1)`
- `public ResetPosition(parâmetros: 1)`
- `public RotateBook(parâmetros: 0)`
- `public special-name set_IsMouse(parâmetros: 1)`
- `private Start(parâmetros: 0)`

### `BossRotHole`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `public animator`
- `private attackSequence`
- `private currentStateRoutine`
- `public damageColliderEvents`
- `public HoleMouthSprite`
- `public SelfControlled`
- `public shuffleGameObjects`
- `public shufflePositions`
- `public solidCollider`
- `public Weakpoint`
- `public WIPSpottedTarget`
- `public WIPWeakpointSprite`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private AddShufflePositions(parâmetros: 0)`
- `private ApproachPlayerState(parâmetros: 0)`
- `public virtual Awake(parâmetros: 0)`
- `private IdleState(parâmetros: 0)`
- `private OnDamageTriggerEnter(parâmetros: 1)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public playBiteAnimation(parâmetros: 0)`
- `public SetDangerous(parâmetros: 1)`
- `private ShowWeakpointState(parâmetros: 0)`
- `private StartState(parâmetros: 1)`

### `BossRotHole+<ApproachPlayerState>d__17`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <weakpointTime>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `Bouncer`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `protected bounceAnimation`
- `public bounceCurve`
- `private health`
- `protected idleAnimation`
- `private inflictsPoisonAmmount`
- `private isShrinkingOnRoomComplete`
- `private lastPoisonTime`
- `public OnBounceCallback`
- `public Spine`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <RoomLockController_OnRoomCleared>b__10_0(parâmetros: 0)`
- `public bounceUnit(parâmetros: 4)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDie(parâmetros: 5)`
- `private OnHit(parâmetros: 4)`
- `private OnTriggerEnter2D(parâmetros: 1)`
- `private RoomLockController_OnRoomCleared(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private UpdateBounceUnit(parâmetros: 4)`

### `BountyRoomController`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private barricadeLine`
- `private bountyText`
- `private canvas`
- `private difficulty`
- `private enemyRounds`
- `private onBountyBeaten`
- `private rewardChest`
- `private triggered`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private BeginBountyRoom(parâmetros: 0)`
- `private BountyCompleteIE(parâmetros: 0)`
- `private BountyFinishedIE(parâmetros: 1)`
- `private BountyRoomComplete(parâmetros: 0)`
- `private OnPlayerDied(parâmetros: 5)`
- `private OnTriggerEnter2D(parâmetros: 1)`
- `private RemoveBounty(parâmetros: 0)`

### `BountyRoomController+<BountyCompleteIE>d__12`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BountyRoomController+<BountyFinishedIE>d__13`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public success`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BreakTempleChain`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public PlayerPosition`
- `public RoomSwapManager`
- `public TempleChain`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private ChangeRoom(parâmetros: 0)`
- `private EnableRoutine(parâmetros: 0)`
- `private FadeRoutine(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`

### `BugInputField`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private _animator`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public ShowNormal(parâmetros: 0)`
- `public ShowSelected(parâmetros: 0)`

### `BuildingShrine`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `private Activating`
- `private addFuel`
- `public static AnimateSnowDLCTree`
- `private cFadeGlowMaterial`
- `private Delay`
- `private delayBetweenChecks`
- `private static const DELAY_DELTA`
- `public devotionCounterOverlay`
- `public DistanceToTriggerDeposits`
- `private emissionModule`
- `private flameLevels`
- `private godTearPrefab`
- `private hasUnlockAvailable`
- `private holdingDuration`
- `private nudismCeremonyObject`
- `private Player`
- `public psDevotion`
- `public ReceiveSoulPosition`
- `private ReduceDelay`
- `public static ShowingDLCTree`
- `public ShrineCanLevelUp`
- `public ShrineCantLevelUp`
- `public ShrineGlow`
- `public shrineLevelUpAnimator`
- `public static Shrines`
- `private spawnPositions`
- `private sResearch`
- `private sString`
- `public Structure`
- `public twitchLevelUpAnimator`
- `private wasFull`
- `public XPBar`
- `private _abilityScreenLoc`
- `private _collectAbilityLoc`
- `private _collectTearLoc`
- `private _doOnce`
- `private _isLabelCached`
- `private _isSecondaryLabelCached`
- `private _lastSoulCount`
- `private _unlockAvailable`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public CheckXP(parâmetros: 0)`
- `public virtual EndIndicateHighlighted(parâmetros: 1)`
- `private EndUpgradeRoutine(parâmetros: 1)`
- `private FadeGlowMaterial(parâmetros: 0)`
- `public virtual GetLabel(parâmetros: 0)`
- `public virtual GetSecondaryLabel(parâmetros: 0)`
- `public special-name get_SpawnPositions(parâmetros: 0)`
- `public special-name get_StructureBrain(parâmetros: 0)`
- `private GiveFollowerIE(parâmetros: 1)`
- `private GiveGodTearIE(parâmetros: 0)`
- `private GivePlayerSoul(parâmetros: 0)`
- `private GiveTwitchTotemReward(parâmetros: 0)`
- `public HideNudismDecos(parâmetros: 0)`
- `public virtual IndicateHighlighted(parâmetros: 1)`
- `private NewFollowerAndTutorial(parâmetros: 0)`
- `public virtual OnBecomeCurrent(parâmetros: 1)`
- `public virtual OnBecomeNotCurrent(parâmetros: 1)`
- `private OnBrainAssigned(parâmetros: 0)`
- `protected virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDisableInteraction(parâmetros: 0)`
- `public virtual OnEnableInteraction(parâmetros: 0)`
- `private OnFuelModified(parâmetros: 1)`
- `public virtual OnInteract(parâmetros: 1)`
- `public virtual OnSecondaryInteract(parâmetros: 1)`
- `private OnSoulsGained(parâmetros: 1)`
- `private OnStructuresPlaced(parâmetros: 0)`
- `private OnTotemUpdated(parâmetros: 1)`
- `private OnUpgradeUnlocked(parâmetros: 1)`
- `public ShowNudismDecos(parâmetros: 0)`
- `private Spawn(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private TwitchAuthentication_OnAuthenticated(parâmetros: 0)`
- `private TwitchTotem_TotemUpdated(parâmetros: 1)`
- `protected virtual Update(parâmetros: 0)`
- `public UpdateBar(parâmetros: 0)`
- `public virtual UpdateLocalisation(parâmetros: 0)`

### `BuildingShrine+<EndUpgradeRoutine>d__61`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BuildingShrinePassive`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `private Activating`
- `private addFuel`
- `private cShowRangeSprite`
- `private Delay`
- `public devotionCounterOverlay`
- `private Distance`
- `private distanceChanged`
- `private DistanceRadius`
- `public DistanceToTriggerDeposits`
- `private FadeOut`
- `private FrameIntervalOffset`
- `private InRange`
- `private Player`
- `private rangeCircle`
- `private RangeDistance`
- `public ReceiveSoulPosition`
- `private shrineEyes`
- `public static Shrines`
- `private spawnPositions`
- `private sString`
- `public Structure`
- `private UpdateInterval`
- `private XpBar`
- `private _updatePos`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetLabel(parâmetros: 0)`
- `public special-name get_SpawnPositions(parâmetros: 0)`
- `public special-name get_StructureBrain(parâmetros: 0)`
- `private GivePlayerSoul(parâmetros: 0)`
- `public virtual OnBecomeCurrent(parâmetros: 1)`
- `public virtual OnBecomeNotCurrent(parâmetros: 1)`
- `private OnBrainAssigned(parâmetros: 0)`
- `public virtual OnDisableInteraction(parâmetros: 0)`
- `public virtual OnEnableInteraction(parâmetros: 0)`
- `private OnFuelModified(parâmetros: 1)`
- `public virtual OnInteract(parâmetros: 1)`
- `private OnSoulsGained(parâmetros: 1)`
- `private OnStructuresPlaced(parâmetros: 0)`
- `private OnUpgradeUnlocked(parâmetros: 1)`
- `public ShowRangeSprite(parâmetros: 2)`
- `private Start(parâmetros: 0)`
- `protected virtual Update(parâmetros: 0)`
- `private UpdateBar(parâmetros: 0)`
- `public virtual UpdateLocalisation(parâmetros: 0)`

### `BuildMenuTutorial`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private list`
- `public mmControlPrompt`
- `public Offset`
- `private rectTransform`
- `public Target`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private special-name get_player(parâmetros: 0)`
- `private SetPosition(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `Buttons`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public Button`
- `public buttonTypes`
- `public canUse`
- `public Index`
- `public inputField`
- `public isSetting`
- `public nextButton`
- `public prevButton`
- `public selected`
- `public slider`
- `public SwitchButton`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`

### `buttons`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const HorizontalSelector`
- `public static const InputField`
- `public static const Null`
- `public static const Slider`
- `public static const Toggle`
- `public value__`

### `CameraControls`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public addDepth`
- `public AddDepthMaterial`
- `public invertTexture`
- `public lightingColor`
- `public material`
- `public renderTexture1`
- `public renderTexture2`
- `public shadowColor`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private FindPlayer(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnPreRender(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `CameraControls+<FindPlayer>d__13`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CameraFollowTarget`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <CurrentPosition>k__BackingField`
- `private <CurrentTargetCameraPosition>k__BackingField`
- `private <IsMoving>k__BackingField`
- `private <TargetCameraAnimationCurve>k__BackingField`
- `public angle`
- `public bounds`
- `public CameraLimitBounds`
- `private CamWobble`
- `private CamWobbleIntensity`
- `public CamWobbleSettings`
- `public ContainsMainPlayer`
- `private cResetTargetCamera`
- `private cSetTargetCamera`
- `public CurrentOffset`
- `private CurrentPositionMaxSpeed`
- `private CurrentPositionVelocity`
- `public DisablePlayerLook`
- `public distance`
- `private init`
- `public static Instance`
- `public IN_CONVERSATION`
- `private static const kIsMovingThreshold`
- `public Look`
- `public LookDistance`
- `private LookSpeed`
- `public MaxZoom`
- `public MaxZoomInConversation`
- `public MinZoom`
- `public MoveSpeed`
- `private PlayerState`
- `private SmoothZoom`
- `public SnappyMovement`
- `public target`
- `public TargetCamera`
- `private TargetCameraTransitionDuration`
- `public targetDistance`
- `public TargetOffset`
- `public targetPosition`
- `public targets`
- `public UseCameraLimit`
- `public ZoomLimiter`
- `public ZoomSpeed`
- `public ZoomSpeedConversation`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public AddTarget(parâmetros: 2)`
- `private Awake(parâmetros: 0)`
- `public CleanTargets(parâmetros: 0)`
- `public ClearAllTargets(parâmetros: 0)`
- `public Contains(parâmetros: 1)`
- `public ContainsAnyPlayer(parâmetros: 0)`
- `public DisableCameraLimits(parâmetros: 0)`
- `public ForceSnapTo(parâmetros: 1)`
- `public GetCameraTargetWorldPosition(parâmetros: 0)`
- `public GetCentrePoint(parâmetros: 0)`
- `public special-name get_CurrentPosition(parâmetros: 0)`
- `public special-name get_CurrentTargetCameraPosition(parâmetros: 0)`
- `public special-name get_IsMoving(parâmetros: 0)`
- `public special-name get_TargetCameraAnimationCurve(parâmetros: 0)`
- `private LateUpdate(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `private OnPostRender(parâmetros: 0)`
- `private OnPreRender(parâmetros: 0)`
- `public RemoveTarget(parâmetros: 1)`
- `public ResetTargetCamera(parâmetros: 1)`
- `private ResetTargetCameraRoutine(parâmetros: 0)`
- `public SetCameraLimits(parâmetros: 1)`
- `public SetOffset(parâmetros: 1)`
- `public SetTargetCamera(parâmetros: 3)`
- `private SetTargetCameraRoutine(parâmetros: 0)`
- `public special-name set_CurrentPosition(parâmetros: 1)`
- `public special-name set_CurrentTargetCameraPosition(parâmetros: 1)`
- `private special-name set_IsMoving(parâmetros: 1)`
- `private special-name set_TargetCameraAnimationCurve(parâmetros: 1)`
- `public SnapTo(parâmetros: 1)`
- `private Start(parâmetros: 0)`

### `CameraInclude`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public ActivateOffset`
- `public DisableInCoop`
- `public Distance`
- `public MaxZoom`
- `public MinZoom`
- `public TargetZoom`
- `public Weight`
- `private _Player`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private special-name get_OnCam(parâmetros: 0)`
- `private special-name get_Player(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `private special-name set_Player(parâmetros: 1)`
- `private Update(parâmetros: 0)`

### `CameraSubtleMovementOnInput`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public blockMovement`
- `public maxMovement`
- `public moveSpeed`
- `public springiness`
- `private startPosition`
- `private targetPosition`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private GetInput(parâmetros: 0)`
- `private GetPadID(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public Reset(parâmetros: 1)`
- `private Update(parâmetros: 0)`

### `CameraTrackedFloorRT_ParticleController`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public currentEffectIntensity`
- `private static readonly EffectIntensity`
- `private emission`
- `public emissionEnabled`
- `public movementSpeed`
- `private _lastPosition`
- `private _manager`
- `private _movementSpeedThreshold`
- `private _particles`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private ShouldEmitParticles(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`
- `private UpdateMovementSpeed(parâmetros: 0)`
- `private UpdateParticleEmission(parâmetros: 0)`

### `CameraWeatherVFX`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private enableFollowEffect`
- `private followerTarget`
- `private weatherSlots`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private AutoPopulateFromChildren(parâmetros: 0)`
- `private ForceUpdateMaterialProperties(parâmetros: 0)`
- `public ForceUpdateMaterialProperties(parâmetros: 1)`
- `private InitializeSlots(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`
- `private UpdateAllSlotMaterials(parâmetros: 0)`
- `private UpdateFollowerTarget(parâmetros: 0)`
- `private UpdateFollowPosition(parâmetros: 0)`
- `private UpdateParticleSystemShape(parâmetros: 2)`
- `private UpdateSlotMaterialProperties(parâmetros: 1)`

### `CameraWeatherVFX+WeatherVFXSlot`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public particleMaterialInstance`
- `public particleRenderer`
- `public particleSystem`
- `public propertyBlock`
- `public useFrustumScale`
- `public warpParticles`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`

### `CategoryInputSource`

Assembly: `Assembly-CSharp.dll`  
Base: `InputSource`  
Modificadores: `public abstract`

Campos relevantes:
- `private _defaultGamepadBindings`
- `private _defaultKeyboardBindings`
- `private _defaultMouseBindings`
- `private _gamepadMap`
- `private _keyboardMap`
- `private _mouseMap`

Métodos relevantes:
- `protected special-name .ctor(parâmetros: 0)`
- `public ApplyAllBindings(parâmetros: 0)`
- `public ApplyAllBindingsAllPlayers(parâmetros: 0)`
- `public ApplyBindings(parâmetros: 0)`
- `public GetControllerMap(parâmetros: 3)`
- `public GetControllerMap(parâmetros: 4)`
- `public GetControllerMaps(parâmetros: 1)`
- `public GetDefaultBindingsForControllerType(parâmetros: 1)`
- `protected abstract special-name get_Category(parâmetros: 0)`
- `private LoadAndBind(parâmetros: 1)`
- `protected virtual OnLastActiveControllerChanged(parâmetros: 2)`
- `private RecordDefaultBindings(parâmetros: 3)`
- `protected virtual UpdateRewiredPlayer(parâmetros: 0)`
- `private WaitAndRecord(parâmetros: 0)`

### `CategoryInputSource+<WaitAndRecord>d__9`

Assembly: `Assembly-CSharp.dll`  
Base: `System.ValueType`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>1__state`
- `public <>4__this`
- `public <>t__builder`
- `private <>u__1`

Métodos relevantes:
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual SetStateMachine(parâmetros: 1)`

### `ChainHook`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private animatedHide`
- `private attackFlags`
- `private attackType`
- `private bezierEllipseMovement`
- `private bezierScale`
- `private bloodTrail`
- `private canHurtFriendlyUnits`
- `private chain`
- `private chainCollider`
- `private chainColliderEvents`
- `private chainCollisionWidth`
- `private chainDamage`
- `private chainDamageMultiplier`
- `private colliderDisabledDelay`
- `private colliderEnabledDelay`
- `private currentTime`
- `private currentUnscaledTime`
- `private damage`
- `private damagedEnemies`
- `private delayHideTime`
- `private durationMultiplier`
- `private ellipseMovement`
- `private heavyAttackSprite`
- `private hideOnComplete`
- `private hideTime`
- `private hideTimeMultiplier`
- `private hiding`
- `private hook`
- `private hook2DContainer`
- `private hook2DVisual`
- `private hook3DContainer`
- `private hook3DVisual`
- `private hookCollider`
- `private hookColliderEvents`
- `private invertedMovement`
- `private isTargetSet`
- `private lineBreakSinLength`
- `private moveProgress`
- `private onComplete`
- `private onDamageCollision`
- `private owner`
- `private ownerHealth`
- `private ownerSpine`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Hide>b__70_0(parâmetros: 0)`
- `private <Hide>b__70_1(parâmetros: 0)`
- `private <HideThenDestroy>b__73_0(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private DealDamage(parâmetros: 2)`
- `private DelayedAction(parâmetros: 2)`
- `private FixedUpdate(parâmetros: 0)`
- `private GetEllipsePosition(parâmetros: 1)`
- `public GetHookPosition(parâmetros: 0)`
- `public virtual GetOwner(parâmetros: 0)`
- `public special-name get_HideTime(parâmetros: 0)`
- `public special-name get_Hook(parâmetros: 0)`
- `private HandleChainCollider(parâmetros: 0)`
- `private HandleHookRotation(parâmetros: 0)`
- `private HandleLineRendererPoints(parâmetros: 0)`
- `private Health_OnDie(parâmetros: 5)`
- `public Hide(parâmetros: 1)`
- `private HideRoutine(parâmetros: 1)`
- `public HideThenDestroy(parâmetros: 0)`
- `public Init(parâmetros: 15)`
- `public InvertMovmenet(parâmetros: 0)`
- `private OnChainCollision(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnHookCollision(parâmetros: 1)`
- `public PlayUpdatingTime(parâmetros: 0)`
- `private QuadraticBezierCurve(parâmetros: 4)`
- `public SetAttackType(parâmetros: 1)`
- `public SetCollidersActive(parâmetros: 1)`
- `public SetHeavyAttackVisuals(parâmetros: 0)`
- `public SetHideOnComplete(parâmetros: 1)`
- `public SetHideTimeMultiplier(parâmetros: 1)`
- `public SetHookTarget(parâmetros: 1)`
- `public SetHookTargetPosition(parâmetros: 1)`
- `public virtual SetOwner(parâmetros: 1)`
- `public SetVisuals(parâmetros: 1)`
- `public StopUpdatingTime(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `ChangeAnimationOnCollidePlayer`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public ChangeToAnimationName`
- `private CritterBee`
- `public NormalAnimationName`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `CheatAchievementController`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private C_achievement`
- `private C_AchievementCurrent`
- `public C_achievementLabelTextBox`
- `private C_AchievementMax`
- `public C_achievementTitleTextBox`
- `public DefaultButton`
- `private ForceSelections`
- `private previouslySelected`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`

### `CheatCode`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public cheatCode`
- `private CheatPanel`
- `public CheatUIToDisplay`
- `private countDown`
- `private downTime`
- `public FindCheatUI`
- `private index`
- `private pressTime`
- `public SendMessage`
- `public static UpdateSkeletonAnimation`
- `private upTime`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private special-name get_player(parâmetros: 0)`

### `CheatConsole`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public static AllBuildingsUnlocked`
- `public static AllMapNodesAttainable`
- `private autoCompleteItems`
- `public autoCompleteItemText`
- `public backgroundText`
- `public static BleatKillAll`
- `public static BuildingsFree`
- `public Cheats`
- `private CheatsKey`
- `public static CurrentPhase`
- `public static DemoBeginTime`
- `public static const DEMO_ATTRACT_MODE_TIMER`
- `public static const DEMO_HOLD_TO_RESET_TIMER`
- `public static const DEMO_INACTIVE_TIMER`
- `public static const DEMO_MAX_TIMER`
- `public static DoOverrideDungeonSeed`
- `public static FaithType`
- `public static ForceAutoAttractMode`
- `public static ForceBaal`
- `public static ForceBlessEnabled`
- `public static ForcedCustomObjective`
- `public static ForcedFollowerCursedState`
- `public static ForcedItem`
- `public static ForcedMiniBossIndex`
- `public static ForcedObjective`
- `public static ForcedRitualObjective`
- `public static ForceRatoo`
- `public static ForceRoom`
- `public static ForceRoomPath`
- `public static ForceSmoochEnabled`
- `public static ForceSpiderMiniBoss`
- `private static GrassBits`
- `private static GrassTufts`
- `private static HideUIObject`
- `public static HidingUI`
- `public static Instance`
- `private lastCheat`
- `private static LastKeyPressTime`
- `public static MAJOR_DLC_DISABLED`
- `public static OnHideUI`
- `public static OverrideDungeonSeed`
- `private static playerHidden`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private static AddHeart(parâmetros: 1)`
- `private static AddReturnToBlacksmithQuest(parâmetros: 0)`
- `private static AddReturnToDecoQuest(parâmetros: 0)`
- `private static AddReturnToFlockadeQuest(parâmetros: 0)`
- `private static AddReturnToGraveyardQuest(parâmetros: 0)`
- `private static AddReturnToRancherQuest(parâmetros: 0)`
- `private static AddReturnToTarotQuest(parâmetros: 0)`
- `private static AddTraitToAllFollowers(parâmetros: 1)`
- `private static AddTraitToClosestFollower(parâmetros: 1)`
- `private static AllBuildingsFree(parâmetros: 0)`
- `private static AllCurses(parâmetros: 0)`
- `private static AllTrinkets(parâmetros: 0)`
- `private static BlueHearts(parâmetros: 0)`
- `private static BossNodes(parâmetros: 0)`
- `private static BossRoom(parâmetros: 2)`
- `private static BuildAll(parâmetros: 0)`
- `private Cancel(parâmetros: 0)`
- `private CheatAccepted(parâmetros: 0)`
- `private static ClearRubble(parâmetros: 0)`
- `private static ClearWeed(parâmetros: 0)`
- `private static CombatNodes(parâmetros: 0)`
- `private static CompleteCurrentObjectives(parâmetros: 0)`
- `private static CompleteQuestGroupExcept(parâmetros: 2)`
- `private static CreateFollower(parâmetros: 3)`
- `private static CreateSnowmanFollower(parâmetros: 1)`
- `private static CustomObjective_Complete(parâmetros: 0)`
- `private static CustomObjective_Create(parâmetros: 0)`
- `private static Damage(parâmetros: 0)`
- `private static Damage5(parâmetros: 0)`
- `private static DebugInfo(parâmetros: 0)`
- `private static Die(parâmetros: 0)`
- `private static Die2(parâmetros: 0)`
- `private static Die3(parâmetros: 0)`
- `public DisplayText(parâmetros: 2)`
- `private static Down(parâmetros: 0)`
- `private static Egg(parâmetros: 0)`
- `private static EmptyFurnaceFuel(parâmetros: 0)`
- `private static EnableBlackSouls(parâmetros: 0)`
- `private static FollowerDebug(parâmetros: 0)`
- `private static FollowerToken(parâmetros: 0)`
- `private static FollowerTokens(parâmetros: 0)`
- `private static GetPossibleQuestFollowers(parâmetros: 0)`
- `private static KillFollowers(parâmetros: 0)`
- `private static KillRandomFollower(parâmetros: 0)`
- `private static KillRotFollower(parâmetros: 0)`

### `CheatConsole+<BossNodes>d__57`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <adventureMapOverlayController>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CheatConsole+<CombatNodes>d__50`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <adventureMapOverlayController>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CheatConsole+<RandomizeNodes>d__58`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <adventureMapOverlayController>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CheatConsole+<ResetMap>d__153`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <adventureMapOverlayController>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CheatConsole+<TeleportNode>d__59`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <adventureMapOverlayController>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `ChestLoader`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public CameraBone`
- `public DamageCollider`
- `public static Instance`
- `public Item`
- `public Lighting`
- `public PlayerPosition`
- `public Shadow`
- `public Spine`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`

### `ChurchFollower`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public AnimHoodDown`
- `public AnimHoodUp`
- `public AnimIdle`
- `public AnimPray`
- `public AnimWalking`
- `public AnimWorship`
- `private Callback`
- `public ColorGradient`
- `public Spine`
- `public wim`
- `public worshipperBubble`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public AnimateWhenPlayerNear(parâmetros: 2)`
- `private AnimateWhenPlayerNearRouitine(parâmetros: 2)`
- `public ApplySermonEffect(parâmetros: 2)`
- `public ApplySermonEffectRoutine(parâmetros: 2)`
- `public ArriveAtDevotionCircle(parâmetros: 0)`
- `private ArriveAtDevotionCircleRoutine(parâmetros: 0)`
- `public ArriveAtRitualCircle(parâmetros: 0)`
- `private ArriveAtRitualCircleRoutine(parâmetros: 0)`
- `public ArriveAtSermonAudience(parâmetros: 0)`
- `private ArriveAtSermonAudienceRoutine(parâmetros: 0)`
- `public Dance(parâmetros: 0)`
- `public DestroySelf(parâmetros: 0)`
- `public DevotionLoop(parâmetros: 0)`
- `public DevotionRefuseSoul(parâmetros: 0)`
- `public FacePosition(parâmetros: 1)`
- `public GoTo(parâmetros: 2)`
- `public GoToDoor(parâmetros: 0)`
- `private GoToRoutine(parâmetros: 1)`
- `public HoodOff(parâmetros: 1)`
- `public HoodOn(parâmetros: 2)`
- `private OnDisable(parâmetros: 0)`
- `public Pray(parâmetros: 0)`
- `private PutHoodOn(parâmetros: 1)`
- `private TakeHoodOff(parâmetros: 1)`
- `public TakeHoodOffAndGo(parâmetros: 2)`
- `private TakeHoodOffAndGoRoutine(parâmetros: 2)`
- `public Worship(parâmetros: 0)`
- `public WorshipUp(parâmetros: 0)`

### `ChurchFollower+<AnimateWhenPlayerNearRouitine>d__25`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public Animation`
- `public AnimationNear`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `ChurchFollowerManager`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public Altar`
- `public AltarPosition`
- `public ColorGradient`
- `public devotionCounterOverlay`
- `public DoorPosition`
- `public DrinkTable`
- `public FarmMud`
- `public FeastTable`
- `public FireOverlay`
- `public FirePit`
- `public GodRays`
- `public Goop`
- `public static Instance`
- `public Light`
- `public Mushrooms`
- `public NormalLightingVolume`
- `public PortalEffect`
- `public RanchableAnimal`
- `private randomNumber`
- `public RedLightingVolume`
- `public RedOverlay`
- `public Ring`
- `public RitualCameraPosition`
- `public RitualCenterPosition`
- `public RitualEffect`
- `public RitualOverlay`
- `public SacrificeOverlay`
- `public SacrificeTentacles`
- `public SermonEffect`
- `public SermonOverlay`
- `public Snow`
- `public Sparkles`
- `private studySlots`
- `public WatchSermonPosition`
- `public Water`
- `private _audienceMemberBrainIDs`
- `private _audiencePositions`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <EndFireOverlay>b__44_0(parâmetros: 0)`
- `public AddBrainToAudience(parâmetros: 1)`
- `private Awake(parâmetros: 0)`
- `public ClearAudienceBrains(parâmetros: 0)`
- `private DisableAllEffects(parâmetros: 0)`
- `public DisableAllOverlays(parâmetros: 0)`
- `public DoSacrificeRoutine(parâmetros: 3)`
- `private EffectComplete(parâmetros: 1)`
- `public EndFireOverlay(parâmetros: 0)`
- `public EndRitualOverlay(parâmetros: 0)`
- `public EndSermonEffect(parâmetros: 0)`
- `public EndSermonEffectClean(parâmetros: 0)`
- `public EndSermonOverlay(parâmetros: 0)`
- `public ExitAllFollowers(parâmetros: 0)`
- `public GetAudienceMemberPosition(parâmetros: 1)`
- `public GetCirclePosition(parâmetros: 1)`
- `public GetClosestSlotIndex(parâmetros: 1)`
- `public GetSlotPosition(parâmetros: 1)`
- `public special-name get_StudySlots(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OverlayComplete(parâmetros: 1)`
- `public PlayEffect(parâmetros: 2)`
- `public PlayOverlay(parâmetros: 4)`
- `public PlayPortalEffect(parâmetros: 0)`
- `public PlaySacrificePortalEffect(parâmetros: 0)`
- `private PortalEffectComplete(parâmetros: 1)`
- `public RemoveBrainFromAudience(parâmetros: 1)`
- `public SetOverlayCanvasOrder(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `public StartFireOverlay(parâmetros: 0)`
- `public StartRitualOverlay(parâmetros: 0)`
- `public StartSermonEffect(parâmetros: 0)`
- `public StartSermonEffectClean(parâmetros: 0)`
- `public StartSermonOverlay(parâmetros: 0)`
- `public StopPortalEffect(parâmetros: 0)`
- `public StopSacrificePortalEffect(parâmetros: 0)`
- `public UpdateChurch(parâmetros: 0)`

### `ClothingData`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.ScriptableObject`  
Modificadores: `public`

Campos relevantes:
- `public CanBeCrafted`
- `public ClothingType`
- `public Effects`
- `public ForSale`
- `public HideOnTailorMenu`
- `public IsCultist`
- `public IsDLC`
- `public IsHeretic`
- `public IsMajorDLC`
- `public IsPilgrim`
- `public IsSecret`
- `public IsSinful`
- `public ProtectionType`
- `public SkeletonData`
- `public SlotAndColours`
- `public SpecialClothing`
- `public Variants`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public ExportData(parâmetros: 0)`
- `public special-name get_Cost(parâmetros: 0)`

### `ColliderCulling2D`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public activationRadius`
- `public allColliders`
- `public checksPerFrame`
- `private currentIndex`
- `public players`
- `private timeSinceLastUpdate`
- `public updateInterval`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `CombatTestRoomManager`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public Player`
- `public roomToGenerate`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private Start(parâmetros: 0)`

### `CommentsDemo`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public commentsTextArea`
- `public videoIdInput`
- `private youtubeapi`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public GetComments(parâmetros: 0)`
- `private OnFinishLoadingComments(parâmetros: 1)`
- `private Start(parâmetros: 0)`

### `CompanionBaseArea`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public static AllCompanions`
- `public static AllHide`
- `private currentlyOnGatherPoint`
- `private currentSeekDistance`
- `public DigDownAnimation`
- `public DigUpAnimation`
- `public static EnteringFromBuilding`
- `public flipScaleX`
- `private followDuration`
- `private followTarget`
- `public static hasGhostTwins`
- `private hits`
- `public IdleAnimation`
- `public isTwinGhost`
- `public isYngaGhost`
- `private justSpawned`
- `private lastAnimName`
- `private lastFacingUpdateTime`
- `private lastFollowTime`
- `private lastShuffleByDistanceTime`
- `private oldFollowTarget`
- `private path`
- `public playerFollowDistance`
- `public RunAnimation`
- `public RunStopAnimation`
- `private seeker`
- `private shouldInstantSpawn`
- `private slotIndex`
- `public SpawnAnimation`
- `public Spines`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <OnEnable>b__23_1(parâmetros: 0)`
- `private <OnEnable>b__23_2(parâmetros: 0)`
- `private FaceTarget(parâmetros: 1)`
- `private GetFollowTarget(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private PathFound(parâmetros: 1)`
- `private PlayAnimation(parâmetros: 3)`
- `private PlayAnimationAndWait(parâmetros: 1)`
- `public static SpawnCompanionGhosts(parâmetros: 0)`
- `private static SpawnGhostTwins(parâmetros: 0)`
- `private static SpawnYngaGhosts(parâmetros: 0)`
- `private StickToFloor(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `CompanionCrusade`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public AccelerationTime`
- `public static AllCompanions`
- `public static AllHide`
- `private currentTarget`
- `private currentVelocity`
- `public debugBreadCrumbSphere`
- `public DigDelayRange`
- `public DigDownAnimation`
- `public DigUpAnimation`
- `public EnemySightDistance`
- `private facingUp`
- `public flipScaleX`
- `private FollowPlayerRoutineRef`
- `public HideCheckInterval`
- `private hideCheckTimer`
- `public hideSFX`
- `public IdleAnimation`
- `private ignoreObstacleTime`
- `private isHidden`
- `public isNowFollowing`
- `public isResurrecting`
- `public lastAnimLoop`
- `public lastAnimName`
- `private lastFacingUpdateTime`
- `private lastFollowTime`
- `private lastSavedPosition`
- `public MovementLockTimeAfterUnhide`
- `public MoveSpeed`
- `private ObstacleLayerMask`
- `public OnRoomClear`
- `public OnRoomEnter`
- `private player`
- `public revealSFX`
- `public RunAnimation`
- `public RunAnimationDown`
- `public RunAnimationUp`
- `public RunStopAnimation`
- `public RunStopAnimationUp`
- `private savedEnabler`
- `public SpawnAnimation`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private FaceTarget(parâmetros: 1)`
- `private FollowPlayerRoutine(parâmetros: 2)`
- `private GetFollowTarget(parâmetros: 0)`
- `private HasLineOfSight(parâmetros: 2)`
- `public init(parâmetros: 1)`
- `private IsEnemyRoundsFinished(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public PlayAnimation(parâmetros: 3)`
- `private PlayAnimationAndWait(parâmetros: 2)`
- `public RefreshParentAndPosition(parâmetros: 1)`
- `public static RefreshParentsAndPositions(parâmetros: 1)`
- `public static ResetCompanions(parâmetros: 1)`
- `public RestartFollow(parâmetros: 2)`
- `private Update(parâmetros: 0)`

### `CompanionCrusade+<FollowPlayerRoutine>d__51`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <target>5__2`
- `public enabler`
- `public playSpawnAnimation`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CompanionGatherPoint`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public activationRadius`
- `public affectTwinGhosts`
- `public affectYngaGhosts`
- `public delayActivationTime`
- `public destroyAfterTime`
- `private destroyed`
- `private destroyTime`
- `public enforceMinY`
- `public static GatherPoints`
- `public GatherSlots`
- `public minAllowedY`
- `public shouldInstantSpawn`
- `public spawnGhostsOnEnable`
- `private timeAlive`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private DelayedGhostSpawn(parâmetros: 0)`
- `public GetSlotForCompanion(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public ShouldActivateFor(parâmetros: 1)`
- `private Update(parâmetros: 0)`

### `CompleteOnboardingOnComplete+<AfterStateChange>d__0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.ValueType`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>1__state`
- `public <>4__this`
- `public <>t__builder`
- `private <>u__1`
- `public mapController`
- `public node`
- `public previousState`

Métodos relevantes:
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual SetStateMachine(parâmetros: 1)`

### `ControllerRecommendedSfx`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private deceasedWarning`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public OnEnable(parâmetros: 0)`
- `public PlayDing(parâmetros: 0)`

### `ControllerSupportApplet`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public static OnConfigurationChanged(parâmetros: 0)`

### `ControlMappings`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.ScriptableObject`  
Modificadores: `public`

Campos relevantes:
- `private static const kPCFontPath`
- `private static const kPlaystationFontPath`
- `private static const kPS5FontPath`
- `private static const kSwitchFontPath`
- `private static const kXboxFontPath`
- `private _fontController`
- `private static _PCFontAsset`
- `private static _ps4FontAsset`
- `private static _ps5FontAsset`
- `private static _switchFontAsset`
- `private static _xboxFontAsset`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private static DoLoadPlatformFonts(parâmetros: 0)`
- `public static GetControllerCodeFromID(parâmetros: 1)`
- `public GetFontForPlatform(parâmetros: 1)`
- `public static GetKeyboardCode(parâmetros: 2)`
- `public static GetMouseCode(parâmetros: 2)`
- `private static LoadFontAsset(parâmetros: 1)`
- `private static LoadPlatformFonts(parâmetros: 0)`
- `public static LocForAction(parâmetros: 1)`

### `ControlUtilities`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public static GetCurrentInputType(parâmetros: 1)`
- `public static GetCurrentInputTypeFromUnifyPlatform(parâmetros: 0)`
- `public static GetPlatformFromInputType(parâmetros: 1)`
- `public static GetPlatformFromUnifyPlatform(parâmetros: 0)`
- `private static InputTypeFromControlPromptSetting(parâmetros: 0)`
- `public static InputTypeFromSteamInputType(parâmetros: 1)`

### `CookingData`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const MaxIngredientSlots`
- `public static OnRecipeDiscovered`
- `private static const RecipeBalanceValue`
- `public static REQUIRES_LOC`
- `private static const SATIATION_PER_DAY`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private static BalanceValue(parâmetros: 1)`
- `public static CanMakeDrinks(parâmetros: 1)`
- `public static CanMakeMeal(parâmetros: 1)`
- `public static CanMakeMeals(parâmetros: 1)`
- `public static CanMakeMealUsingRecipe(parâmetros: 1)`
- `public static CookedMeal(parâmetros: 1)`
- `public static DetermineIngredientTypeLevel(parâmetros: 2)`
- `public static DoMealEffect(parâmetros: 2)`
- `private static DrawEffectChance(parâmetros: 2)`
- `private static DropLoot(parâmetros: 1)`
- `private static FrameDelay(parâmetros: 1)`
- `public static GetAllDrinks(parâmetros: 0)`
- `public static GetAllFoods(parâmetros: 0)`
- `public static GetAllGoodMeals(parâmetros: 0)`
- `public static GetAllGreatMeals(parâmetros: 0)`
- `public static GetAllMeals(parâmetros: 0)`
- `public static GetCookableRecipeAmount(parâmetros: 2)`
- `public static GetCookedMeal(parâmetros: 1)`
- `public static GetDaysOfFood(parâmetros: 2)`
- `public static GetDiscoveredMealTypes(parâmetros: 0)`
- `public static GetDrinksFromIngredients(parâmetros: 2)`
- `public static GetDrinkSkin(parâmetros: 1)`
- `public static GetEffectDescription(parâmetros: 2)`
- `public static GetFaithAmount(parâmetros: 1)`
- `public static GetFoodForDays(parâmetros: 3)`
- `public static GetGoodOrBetterMealsFromIngredients(parâmetros: 2)`
- `public static GetHighQualityFoods(parâmetros: 0)`
- `public static GetIcon(parâmetros: 1)`
- `public static GetIllnessAmount(parâmetros: 2)`
- `public static GetIngredientCategory(parâmetros: 1)`
- `public static GetIngredientFromInventory(parâmetros: 1)`
- `public static GetIngredientFromMealType(parâmetros: 1)`
- `public static GetIngredientType(parâmetros: 1)`
- `public static GetIngredientTypeWeight(parâmetros: 1)`
- `public static GetLeftoverFoodAfterDays(parâmetros: 3)`
- `public static GetLocalizedDescription(parâmetros: 1)`
- `public static GetLocalizedName(parâmetros: 1)`
- `public static GetLowQualityFoods(parâmetros: 0)`
- `public static GetMealCookDuration(parâmetros: 1)`
- `public static GetSatationAmountPlayer(parâmetros: 1)`
- `public static RecipeTypeFromFollowerCommand(parâmetros: 1)`
- `public static ThoughtDataForMeal(parâmetros: 1)`

### `CoopAssignInputOption`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public arrowDisplayObject`
- `private distanceFromCenterX`
- `public IconContainer`
- `public inputLock`
- `public padNumDisplay`
- `public selection`
- `public title`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private IsSelected(parâmetros: 0)`
- `private IsUnSelected(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnMouseClick(parâmetros: 0)`
- `public SetpadNumDisplay(parâmetros: 1)`
- `public SetSelection(parâmetros: 2)`
- `private Start(parâmetros: 0)`

### `CoopBlockerController`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Start(parâmetros: 0)`

### `CoopIndicatorIcon`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public static allIcons`
- `private animateIconOnDamaged`
- `public GoatIconContainer`
- `public GoatImage`
- `public isLambIcon`
- `public LambIconContainer`
- `public LambImage`
- `public UserName`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public static AnimateDamageOnIcons(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public SetIcon(parâmetros: 1)`
- `public SetUsername(parâmetros: 1)`
- `private UpdateIcon(parâmetros: 0)`

### `CoopIndicatorIcon+CoopIcon`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Goat`
- `public static const Lamb`
- `public value__`

### `CoopManager`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <LockedAddRemoveCoopPlayer>k__BackingField`
- `public static AddtionalUser`
- `public static AllPlayerGameObjects`
- `private AutoReviveBuffer`
- `public static CoopActive`
- `private static CoopBlockersEnabled`
- `public currentlyRemovingPlayer`
- `public despawnAnimationFx`
- `public disableCoopSpawnWhileButtonHeld`
- `private frameCount`
- `public static GoatController`
- `public static Instance`
- `public static LambController`
- `public static MainPlayerResetOnConversationEnd`
- `public OnKnockedPlayerAwoken`
- `public OnPlayerJoined`
- `public OnPlayerLeft`
- `public static Player2RewiredId`
- `public playerCount`
- `public playerPrefab`
- `public static PreventRecycleInCurrentRoom`
- `public static PreventWeaponSpawn`
- `public spawnAnimationFx`
- `public spawnSfxVolume`
- `public temporaryDisableRemoval`
- `public transferRelicOnRemovePlayer`
- `private WakeAllPlayersRoutine`
- `private WakeAllPlayersRoutineBackup`
- `public WakeUpKnockedOnRoomCompleteDelay`
- `private _isSpawningPlayer`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public static AddPlayerFromMenu(parâmetros: 0)`
- `public AnimateRemoveCoopPlayer(parâmetros: 2)`
- `private Awake(parâmetros: 0)`
- `private CheckClearDirection(parâmetros: 3)`
- `private static CleanKnockedPlayer(parâmetros: 0)`
- `public static ClearCoopMode(parâmetros: 0)`
- `public CoopHideEffects(parâmetros: 1)`
- `public CoopSpawnEffects(parâmetros: 1)`
- `public CreateCoopPlayer(parâmetros: 1)`
- `public static EnableCoopBlockers(parâmetros: 2)`
- `public ForceCoopWeapons(parâmetros: 0)`
- `public special-name get_IsSpawningOrRemovingPlayer(parâmetros: 0)`
- `public special-name get_IsSpawningPlayer(parâmetros: 0)`
- `public special-name get_LockedAddRemoveCoopPlayer(parâmetros: 0)`
- `private GiveCoopCards(parâmetros: 1)`
- `private GiveTarotCardsSequance(parâmetros: 2)`
- `private static HandleCoopCreation(parâmetros: 0)`
- `public static HandleSignOutDuringTransistions(parâmetros: 0)`
- `public static HideCoopPlayerTemporarily(parâmetros: 0)`
- `public static KnockOutPlayer(parâmetros: 1)`
- `public LockAddRemovePlayer(parâmetros: 0)`
- `private OnControllerConnected(parâmetros: 1)`
- `private OnConversationNew(parâmetros: 4)`
- `public OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private static OnPlayerGamePadChanged(parâmetros: 2)`
- `private static OnPlayerUserChanged(parâmetros: 3)`
- `public static RefreshCoopPlayerRewired(parâmetros: 0)`
- `public RemoveCoopPlayer(parâmetros: 4)`
- `public static RemoveCoopPlayerStatic(parâmetros: 4)`
- `public static RemovePlayerFromMenu(parâmetros: 0)`
- `public ResetCoopWeapons(parâmetros: 0)`
- `private ResetMainPlayerOnConversationEnd(parâmetros: 2)`
- `private RespawnInBase(parâmetros: 0)`
- `public ReviveSpawnEffects(parâmetros: 4)`
- `public SetWakeValues(parâmetros: 2)`
- `private special-name set_LockedAddRemoveCoopPlayer(parâmetros: 1)`
- `public SpawnCoopPlayer(parâmetros: 3)`
- `public SpawnCoopWeapons(parâmetros: 3)`
- `public static UnHideCoopPlayerTemporarily(parâmetros: 0)`
- `public UnlockAddRemovePlayer(parâmetros: 0)`
- `private WaitTillPlayersRady(parâmetros: 1)`
- `private WaitUntilPlayerIsInitialised(parâmetros: 2)`
- `public WakeAllKnockedOutPlayers(parâmetros: 0)`
- `private WakeAllKnockedOutPlayersRoutine(parâmetros: 1)`
- `public WakeAllKnockedOutPlayersWithHealth(parâmetros: 1)`
- `public static WakeKnockedOutPlayer(parâmetros: 5)`

### `CoopManager+<>c`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__42_1`
- `public static <>9__42_2`
- `public static <>9__57_0`
- `public static <>9__57_1`
- `public static <>9__59_4`
- `public static <>9__59_5`
- `public static <>9__63_0`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <AddPlayerFromMenu>b__63_0(parâmetros: 0)`
- `internal <CoopSpawnEffects>b__57_0(parâmetros: 0)`
- `internal <CoopSpawnEffects>b__57_1(parâmetros: 0)`
- `internal <ReviveSpawnEffects>b__59_4(parâmetros: 0)`
- `internal <ReviveSpawnEffects>b__59_5(parâmetros: 1)`
- `internal <WakeKnockedOutPlayer>b__42_1(parâmetros: 0)`
- `internal <WakeKnockedOutPlayer>b__42_2(parâmetros: 1)`

### `CoopManager+<>c__DisplayClass40_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public wakeUpHealth`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <WakeAllKnockedOutPlayersWithHealth>b__0(parâmetros: 0)`

### `CoopManager+<>c__DisplayClass41_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public playerFarming`
- `public prefix`
- `public suffix`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <KnockOutPlayer>b__0(parâmetros: 0)`

### `CoopManager+<>c__DisplayClass42_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public playerFarming`
- `public wakeUpHealth`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <WakeKnockedOutPlayer>b__0(parâmetros: 0)`

### `CoopManager+<>c__DisplayClass48_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public <>9__3`
- `public playEffects`
- `public slot`
- `public startingHealth`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <SpawnCoopPlayer>b__0(parâmetros: 0)`
- `internal <SpawnCoopPlayer>b__3(parâmetros: 0)`

### `CoopManager+<>c__DisplayClass48_1`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public CS$<>8__locals1`
- `public playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <SpawnCoopPlayer>b__1(parâmetros: 0)`
- `internal <SpawnCoopPlayer>b__2(parâmetros: 0)`

### `CoopManager+<>c__DisplayClass57_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public <>9__3`
- `public <>9__4`
- `public <>9__5`
- `public <>9__6`
- `public playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <CoopSpawnEffects>b__2(parâmetros: 0)`
- `internal <CoopSpawnEffects>b__3(parâmetros: 0)`
- `internal <CoopSpawnEffects>b__4(parâmetros: 0)`
- `internal <CoopSpawnEffects>b__5(parâmetros: 0)`
- `internal <CoopSpawnEffects>b__6(parâmetros: 0)`

### `CoopManager+<>c__DisplayClass59_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public <>9__2`
- `public <>9__3`
- `public delayAnimationTimeMultiplier`
- `public pauseTime`
- `public playerFarming`
- `public playerWhoIsReviving`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <ReviveSpawnEffects>b__0(parâmetros: 0)`
- `internal <ReviveSpawnEffects>b__1(parâmetros: 0)`
- `internal <ReviveSpawnEffects>b__2(parâmetros: 0)`
- `internal <ReviveSpawnEffects>b__3(parâmetros: 0)`

### `CoopManager+<>c__DisplayClass63_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public coopAssignMenu`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <AddPlayerFromMenu>b__1(parâmetros: 0)`

### `CoopManager+<AnimateRemoveCoopPlayer>d__74`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public disengagePlayer`
- `public playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CoopManager+<GiveCoopCards>d__50`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CoopManager+<GiveTarotCardsSequance>d__49`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public animationCallback`
- `public playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CoopManager+<SpawnCoopWeapons>d__70`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CoopManager+<StaggerSoulCustomTargerSpawns>d__60`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <i>5__2`
- `public spawnedPlayerGameObject`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CoopManager+<WaitTillPlayersRady>d__51`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public callback`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CoopManager+<WaitUntilPlayerIsInitialised>d__52`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public callback`
- `public playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CoopManager+<WakeAllKnockedOutPlayersRoutine>d__39`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public timeBeforeWake`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CoroutineQueue`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `private actions`
- `private m_InternalCoroutine`
- `private m_Owner`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `public EnqueueAction(parâmetros: 1)`
- `public special-name get_Actions(parâmetros: 0)`
- `private Process(parâmetros: 0)`
- `public StartLoop(parâmetros: 0)`
- `public StopLoop(parâmetros: 0)`

### `COTLMP.BaseFreedom.Camera.BaseCameraZoomController`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `System.Object`  
Modificadores: `internal sealed`

Campos relevantes:
- `private static const BaseScenePrefix`
- `private static const CameraControllerTypeName`
- `private static const CoopPlayerPrefix`
- `private static readonly InstanceFlags`
- `private static const MainPlayerName`
- `private static const MaximumCoopPlayerIndex`
- `private static const PollIntervalSeconds`
- `private static const StatusLogIntervalSeconds`
- `private static const VerticalSpreadWeight`
- `private _cameraController`
- `private readonly _config`
- `private _disablePlayerLookField`
- `private _lastLoggedPlayerCount`
- `private _lastLoggedTargetZoom`
- `private _lastPollAt`
- `private readonly _log`
- `private _maximumZoomField`
- `private _minimumZoomField`
- `private _nextPollAt`
- `private _nextStatusLogAt`
- `private _originalMaximumZoom`
- `private _originalMinimumZoom`
- `private _originalValuesCaptured`
- `private _overrideApplied`
- `private _targetCameraField`
- `private _targetField`
- `private _warnedControllerMissing`
- `private _warnedFieldsMissing`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `internal special-name .ctor(parâmetros: 2)`
- `private static AddPlayerIfActive(parâmetros: 3)`
- `private Apply(parâmetros: 3)`
- `private static CalculateSpread(parâmetros: 3)`
- `private ClearBinding(parâmetros: 0)`
- `private static CollectActivePlayers(parâmetros: 1)`
- `public virtual Dispose(parâmetros: 0)`
- `private EnsureCameraBinding(parâmetros: 1)`
- `private static Format(parâmetros: 1)`
- `private static HasNonNullValue(parâmetros: 2)`
- `private static IsBaseScene(parâmetros: 1)`
- `private IsSpecialCameraStateActive(parâmetros: 0)`
- `private Restore(parâmetros: 1)`
- `private static Sanitize(parâmetros: 1)`
- `internal Tick(parâmetros: 0)`
- `private static TryReadBool(parâmetros: 3)`
- `private static TryReadFloat(parâmetros: 3)`
- `private static TryWriteFloat(parâmetros: 3)`

### `COTLMP.BaseFreedom.Diagnostics.FocusedRuntimeDiagnostics`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `System.Object`  
Modificadores: `internal abstract sealed`

Campos relevantes:
- `private static readonly InterestingMemberTerms`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `private static DescribeInterestingMembers(parâmetros: 4)`
- `private static DescribeValue(parâmetros: 1)`
- `private static FindLoadedType(parâmetros: 1)`
- `private static Format(parâmetros: 1)`
- `private static FormatVector(parâmetros: 1)`
- `private static GetEnumerableMember(parâmetros: 2)`
- `private static GetHierarchyPath(parâmetros: 1)`
- `private static GetPlayerSortKey(parâmetros: 1)`
- `private static InvokeEnumerableMethod(parâmetros: 2)`
- `private static IsCameraControllerType(parâmetros: 1)`
- `private static IsLoadedRuntimeObject(parâmetros: 1)`
- `private static IsPlayerRootName(parâmetros: 1)`
- `private static LogCoopAssignOptions(parâmetros: 1)`
- `private static LogCoopManagerState(parâmetros: 2)`
- `private static LogCotlmpState(parâmetros: 2)`
- `private static LogPlayerRoots(parâmetros: 1)`
- `private static LogPrimaryCameraControllerState(parâmetros: 2)`
- `private static LogRewiredState(parâmetros: 2)`
- `internal static LogSnapshot(parâmetros: 2)`
- `private static MatchesInterestingTerm(parâmetros: 1)`
- `private static ReadMember(parâmetros: 4)`
- `private static Sanitize(parâmetros: 1)`
- `private static ToObjectList(parâmetros: 1)`

### `COTLMP.BaseFreedom.Diagnostics.FocusedRuntimeDiagnostics+<>c`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__12_0`
- `public static <>9__12_1`
- `public static <>9__12_2`
- `public static <>9__2_0`
- `public static <>9__2_1`
- `public static <>9__2_2`
- `public static <>9__2_3`
- `public static <>9__2_4`
- `public static <>9__2_5`
- `public static <>9__2_6`
- `public static <>9__2_7`
- `public static <>9__2_8`
- `public static <>9__3_0`
- `public static <>9__3_1`
- `public static <>9__3_2`
- `public static <>9__3_3`
- `public static <>9__5_0`
- `public static <>9__5_1`
- `public static <>9__5_2`
- `public static <>9__7_0`
- `public static <>9__7_1`
- `public static <>9__7_10`
- `public static <>9__7_2`
- `public static <>9__7_3`
- `public static <>9__7_4`
- `public static <>9__7_5`
- `public static <>9__7_6`
- `public static <>9__7_7`
- `public static <>9__7_8`
- `public static <>9__7_9`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <DescribeInterestingMembers>b__12_0(parâmetros: 1)`
- `internal <DescribeInterestingMembers>b__12_1(parâmetros: 1)`
- `internal <DescribeInterestingMembers>b__12_2(parâmetros: 1)`
- `internal <LogCoopAssignOptions>b__3_0(parâmetros: 1)`
- `internal <LogCoopAssignOptions>b__3_1(parâmetros: 1)`
- `internal <LogCoopAssignOptions>b__3_2(parâmetros: 1)`
- `internal <LogCoopAssignOptions>b__3_3(parâmetros: 1)`
- `internal <LogCoopManagerState>b__5_0(parâmetros: 1)`
- `internal <LogCoopManagerState>b__5_1(parâmetros: 1)`
- `internal <LogCoopManagerState>b__5_2(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_0(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_1(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_2(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_3(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_4(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_5(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_6(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_7(parâmetros: 1)`
- `internal <LogPlayerRoots>b__2_8(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_0(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_1(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_10(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_2(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_3(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_4(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_5(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_6(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_7(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_8(parâmetros: 1)`
- `internal <LogPrimaryCameraControllerState>b__7_9(parâmetros: 1)`

### `COTLMP.BaseFreedom.Diagnostics.FocusedRuntimeDiagnostics+<>O`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `System.Object`  
Modificadores: `private abstract sealed`

Campos relevantes:
- `public static <0>__Sanitize`
- `public static <1>__GetPlayerSortKey`

### `COTLMP.BaseFreedom.Diagnostics.RuntimeDiagnostics`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `System.Object`  
Modificadores: `internal sealed`

Campos relevantes:
- `private static const MaximumLoggedPlayerCandidates`
- `private static readonly PlayerTerms`
- `private _cameraInventoryLoggedInCurrentScene`
- `private readonly _config`
- `private readonly _log`
- `private _nextSnapshotAt`
- `private _snapshotsInCurrentScene`
- `private _started`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `internal special-name .ctor(parâmetros: 2)`
- `private CaptureSnapshot(parâmetros: 1)`
- `public virtual Dispose(parâmetros: 0)`
- `private static Format(parâmetros: 1)`
- `private static FormatRect(parâmetros: 1)`
- `private static FormatVector(parâmetros: 1)`
- `private static GetHierarchyPath(parâmetros: 1)`
- `private static IsRuntimeCamera(parâmetros: 1)`
- `private LogCamera(parâmetros: 1)`
- `private LogCameras(parâmetros: 1)`
- `private LogPlayerCandidates(parâmetros: 0)`
- `private static MatchesPlayerTerm(parâmetros: 1)`
- `private OnActiveSceneChanged(parâmetros: 2)`
- `private static Sanitize(parâmetros: 1)`
- `internal Start(parâmetros: 0)`
- `internal Tick(parâmetros: 0)`

### `COTLMP.BaseFreedom.Diagnostics.RuntimeDiagnostics+<>c`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__14_1`
- `public static <>9__14_2`
- `public static <>9__14_3`
- `public static <>9__15_0`
- `public static <>9__15_1`
- `public static <>9__15_2`
- `public static <>9__16_0`
- `public static <>9__16_1`
- `public static <>9__16_2`
- `public static <>9__16_3`
- `public static <>9__16_4`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <LogCamera>b__15_0(parâmetros: 1)`
- `internal <LogCamera>b__15_1(parâmetros: 1)`
- `internal <LogCamera>b__15_2(parâmetros: 1)`
- `internal <LogCameras>b__14_1(parâmetros: 1)`
- `internal <LogCameras>b__14_2(parâmetros: 1)`
- `internal <LogCameras>b__14_3(parâmetros: 1)`
- `internal <LogPlayerCandidates>b__16_0(parâmetros: 1)`
- `internal <LogPlayerCandidates>b__16_1(parâmetros: 1)`
- `internal <LogPlayerCandidates>b__16_2(parâmetros: 1)`
- `internal <LogPlayerCandidates>b__16_3(parâmetros: 1)`
- `internal <LogPlayerCandidates>b__16_4(parâmetros: 1)`

### `COTLMP.BaseFreedom.Diagnostics.RuntimeDiagnostics+<>c__DisplayClass18_0`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public value`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <MatchesPlayerTerm>b__0(parâmetros: 1)`

### `COTLMP.BaseFreedom.Plugin`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `BepInEx.BaseUnityPlugin`  
Modificadores: `public sealed`

Campos relevantes:
- `private static <Log>k__BackingField`
- `private static <Settings>k__BackingField`
- `public static const PluginGuid`
- `public static const PluginName`
- `public static const PluginVersion`
- `private _baseCameraZoomController`
- `private _harmony`
- `private _runtimeDiagnostics`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `internal static special-name get_Log(parâmetros: 0)`
- `internal static special-name get_Settings(parâmetros: 0)`
- `private LateUpdate(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private static special-name set_Log(parâmetros: 1)`
- `private static special-name set_Settings(parâmetros: 1)`
- `private Update(parâmetros: 0)`

### `COTLMP.BaseFreedom.PluginConfig`

Assembly: `COTLMP.BaseFreedom.dll`  
Base: `System.Object`  
Modificadores: `internal sealed`

Campos relevantes:
- `private readonly <CameraEnabled>k__BackingField`
- `private readonly <CameraMaximumDistance>k__BackingField`
- `private readonly <CameraSeparationDeadZone>k__BackingField`
- `private readonly <CameraZoomInSpeed>k__BackingField`
- `private readonly <CameraZoomOutSpeed>k__BackingField`
- `private readonly <CameraZoomPerUnit>k__BackingField`
- `private readonly <DiagnosticsEnabled>k__BackingField`
- `private readonly <LogAllCamerasEverySnapshot>k__BackingField`
- `private readonly <LogFocusedRuntimeState>k__BackingField`
- `private readonly <LogGenericPlayerCandidates>k__BackingField`
- `private readonly <LogTypeInventory>k__BackingField`
- `private readonly <MaximumSnapshotsPerScene>k__BackingField`
- `private readonly <SnapshotIntervalSeconds>k__BackingField`

Métodos relevantes:
- `private special-name .ctor(parâmetros: 13)`
- `internal static Bind(parâmetros: 1)`
- `internal special-name get_CameraEnabled(parâmetros: 0)`
- `internal special-name get_CameraMaximumDistance(parâmetros: 0)`
- `internal special-name get_CameraSeparationDeadZone(parâmetros: 0)`
- `internal special-name get_CameraZoomInSpeed(parâmetros: 0)`
- `internal special-name get_CameraZoomOutSpeed(parâmetros: 0)`
- `internal special-name get_CameraZoomPerUnit(parâmetros: 0)`
- `internal special-name get_DiagnosticsEnabled(parâmetros: 0)`
- `internal special-name get_LogAllCamerasEverySnapshot(parâmetros: 0)`
- `internal special-name get_LogFocusedRuntimeState(parâmetros: 0)`
- `internal special-name get_LogGenericPlayerCandidates(parâmetros: 0)`
- `internal special-name get_LogTypeInventory(parâmetros: 0)`
- `internal special-name get_MaximumSnapshotsPerScene(parâmetros: 0)`
- `internal special-name get_SnapshotIntervalSeconds(parâmetros: 0)`

### `COTLMultiplayerEnemySpawnScaling.EnemySpawnPatches`

Assembly: `COTLMP - Enemy Spawn Scaling.dll`  
Base: `System.Object`  
Modificadores: `internal abstract sealed`

Campos relevantes:
- `private static readonly DemonType`
- `private static readonly DungeonLeaderMechanicsType`
- `private static readonly FriendlyEnemyType`
- `private static _allowRoomCompletePassThrough`
- `private static readonly _cloneSweep`
- `private static _deferredDoorsDown`
- `private static _deferredRoomCompletionQueued`
- `private static _extraSpawnCarry`
- `private static _nextHookLogAt`
- `private static _nextRejectLogAt`
- `private static _nextSkipLogAt`
- `private static _roomToken`
- `private static readonly _scaledBossHealthIds`
- `private static readonly _scaledEncounterInstanceIds`
- `private static readonly _scaledSpawnInstanceIds`
- `private static _spawningScaledCopy`
- `private static readonly _trackedScaledClones`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `private static CountAliveTrackedScaledClones(parâmetros: 0)`
- `private static DeferredRoomCompletionRoutine(parâmetros: 0)`
- `public static EnemyEncounterChanceEvents_AssignShieldsAndGroups_Postfix(parâmetros: 1)`
- `public static EnemyRoundsBase_AddEnemyToRound_Postfix(parâmetros: 1)`
- `public static EnemyRoundsBase_RoundStarted_Prefix(parâmetros: 2)`
- `public static EnemySpawner_CreateWithAndInit_Postfix(parâmetros: 3)`
- `public static EnemySpawner_Create_Postfix(parâmetros: 3)`
- `public static EnemySpawner_InitAndInstantiate_Postfix(parâmetros: 2)`
- `public static EnemySpawner_Init_Postfix(parâmetros: 2)`
- `private static GetCoopStateForLog(parâmetros: 0)`
- `private static GetEnemyName(parâmetros: 1)`
- `private static GetExtraSpawnsForThisEnemy(parâmetros: 0)`
- `private static GetNearbySpawnPoint(parâmetros: 2)`
- `private static GetRoomExtraCount(parâmetros: 1)`
- `private static HasComponentInChildren(parâmetros: 2)`
- `private static IsEligibleEnemyPrefab(parâmetros: 1)`
- `private static IsHealthScaleOnlyEnemy(parâmetros: 1)`
- `private static LogHookSeen(parâmetros: 1)`
- `private static LogReject(parâmetros: 1)`
- `private static LogSkip(parâmetros: 1)`
- `public static RoomLockController_RoomCompleted_Postfix(parâmetros: 2)`
- `public static RoomLockController_RoomCompleted_Prefix(parâmetros: 2)`
- `private static SanitizeClone(parâmetros: 1)`
- `private static ShouldScaleDungeonSpawns(parâmetros: 1)`
- `private static TryScaleBossLikeHealth(parâmetros: 2)`
- `private static TrySpawnScaledCopies(parâmetros: 4)`

### `COTLMultiplayerEnemySpawnScaling.EnemySpawnPatches+<DeferredRoomCompletionRoutine>d__43`

Assembly: `COTLMP - Enemy Spawn Scaling.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <deadline>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerEnemySpawnScaling.EnemySpawnPatches+SpawnScaleCloneMarker`

Assembly: `COTLMP - Enemy Spawn Scaling.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `private sealed`

Campos relevantes:
- `public RoomToken`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`

### `COTLMultiplayerEnemySpawnScaling.EnemySpawnScalingPlugin`

Assembly: `COTLMP - Enemy Spawn Scaling.dll`  
Base: `BepInEx.BaseUnityPlugin`  
Modificadores: `public sealed`

Campos relevantes:
- `internal static DuplicateMiniBosses`
- `internal static Instance`
- `internal static Log`
- `private _harmony`
- `private _heartbeatLogged`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private PatchIfFound(parâmetros: 4)`
- `private Update(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Campos relevantes:
- `private static const AutoRemoveSuppressSeconds`
- `private static const BoostedWakeHealthThreshold`
- `private static const DelayedReviveRespawnInitialDelay`
- `private static const DelayedReviveRespawnMaxDuration`
- `private static const DelayedReviveRespawnPollInterval`
- `private static const PostReviveRaceGuardPollInterval`
- `private static const PostReviveRaceGuardSeconds`
- `private static const SacrificialReviveWindowSeconds`
- `private static readonly SpawnOffsets`
- `private static _autoRemoveSuppressedUntil`
- `private static _autoRespawnRoutineRunning`
- `private static readonly _cachedHaloSprites`
- `private static readonly _cachedHaloSR`
- `private static _cachedHealthReflectionType`
- `private static readonly _cachedSprites`
- `private static readonly _cachedTextImages`
- `private static readonly _clearRubbleActivatingPlayersField`
- `private static readonly _clearRubbleButtonDownField`
- `private static readonly _coopIndicatorAnimateOnDamagedField`
- `private static _delayedRespawnAfterReviveQueued`
- `private static readonly _desiredExtraSlots`
- `private static readonly _digitBitmaps`
- `private static _dungeonIntroProtectUntil`
- `private static _dungeonRoomStabilizeRunning`
- `private static readonly _extraHeartBars`
- `private static _faithAmmoDumped`
- `private static readonly _faithAmmoUpdateBar`
- `private static readonly _haloLogged`
- `private static readonly _haloSpriteNames`
- `private static _healthClearAllStasisEffectsMethod`
- `private static _healthIgnoreProjectilesField`
- `private static _healthIgnoreProjectilesProperty`
- `private static _healthInvincibleField`
- `private static _healthMaxHpField`
- `private static _healthMaxHpProperty`
- `private static _healthTotalHpField`
- `private static _healthTotalHpProperty`
- `private static _healthUntouchableField`
- `private static readonly _hudHeartsClearHealthEvents`
- `private static _lastLoggedDungeonRoomPath`
- `private static _nextControllerHealHeartbeatAt`
- `private static readonly _pendingSpawnSlots`
- `private static readonly _playerControllerImmuneToProjectilesTimerField`
- `private static readonly _playerControllerInvincibleTimerField`
- `private static readonly _playerControllerUntouchableTimerField`
- `private static readonly _playerControllerUntouchableTimerFlashField`
- `private static readonly _podiumOwnerSlotByInstanceId`
- `private static readonly _postReviveHardResetSlots`
- `private static _removingPlayer`
- `private static _savedExtraSlotCount`
- `private static readonly _templeAltarCoopPlayerFrozenField`
- `private static readonly _twoPlayerListScopes`
- `private static readonly _warnedOrphanSlotObjects`

Métodos relevantes:
- `public static AddPlayerFromMenu(parâmetros: 0)`
- `private static AggressiveControllerOwnershipHeartbeat(parâmetros: 1)`
- `private static AnyNonLambPlayerNeedsWakeRecovery(parâmetros: 0)`
- `private static AutoRespawnMissingSlotsRoutine(parâmetros: 2)`
- `private static BeginTwoPlayerListScope(parâmetros: 1)`
- `public static CoopAssign_OnShowStarted(parâmetros: 1)`
- `public static CoopIndicatorIcon_AnimateDamageOnIcons_Prefix(parâmetros: 1)`
- `public static CoopManager_Awake(parâmetros: 0)`
- `public static CoopManager_ResetMainPlayerOnConversationEnd_Postfix(parâmetros: 2)`
- `public static CoopManager_Start_Postfix(parâmetros: 0)`
- `public static CoopManager_Start_Postfix_Inner(parâmetros: 0)`
- `public static CoopManager_WakeAllKnockedOutPlayersWithHealth_Postfix(parâmetros: 1)`
- `public static CoopManager_WakeAllKnockedOutPlayers_Postfix(parâmetros: 0)`
- `public static CoopManager_WakeKnockedOutPlayer_Postfix(parâmetros: 3)`
- `private static DeferredEnsurePodiumOwner(parâmetros: 2)`
- `private static DeferredPositionAllPlayers(parâmetros: 3)`
- `private static EndTwoPlayerListScope(parâmetros: 0)`
- `private static EnforceKeyboardOwnership(parâmetros: 0)`
- `private static EnsureAllExtraPlayersUnlocked(parâmetros: 1)`
- `private static EnsureAllPlayersAwake(parâmetros: 1)`
- `private static EnsurePlayerAwakeAfterRespawn(parâmetros: 2)`
- `private static EnsurePlayerClearRubbleCapacity(parâmetros: 2)`
- `private static EnsurePlayerWorkButtonCapacity(parâmetros: 2)`
- `private static EnsurePodiumCloneOwner(parâmetros: 4)`
- `private static FindActivePlayerBySlot(parâmetros: 1)`
- `private static FindJoystickOwnerSlot(parâmetros: 1)`
- `public static FishingTwoPlayerCount_Transpiler(parâmetros: 1)`
- `public static FishingTwoPlayerScope_Finalizer(parâmetros: 1)`
- `public static FishingTwoPlayerScope_Prefix(parâmetros: 0)`
- `private static GetActiveExtraSlotsForPodiums(parâmetros: 0)`
- `public static GetClearRubblePlayerIndex(parâmetros: 2)`
- `private static GetMissingSpawnableExtraSlots(parâmetros: 0)`
- `private static GetPlayerListIndex(parâmetros: 1)`
- `private static HasExtraTemplePlayers(parâmetros: 0)`
- `private static HasLockedExtraTemplePlayer(parâmetros: 0)`
- `public static HUDActiveTrinketsCoOp_OnRomanNumeralSettingChanged_Prefix(parâmetros: 2)`
- `public static HUDActiveTrinketsCoOp_OnTrinketsChanged_Prefix(parâmetros: 2)`
- `public static InteractionFishing_BlockExtraPlayers_Prefix(parâmetros: 1)`
- `private static IsExtraTemplePlayer(parâmetros: 1)`
- `private static IsLiveFaithAmmoForOwner(parâmetros: 1)`
- `private static IsSlotExpectedToKeepJoystick(parâmetros: 2)`
- `private static IsTempleSinOrConversationFlowActive(parâmetros: 0)`
- `private static MarkDesiredExtraSlot(parâmetros: 2)`
- `public static OnControllerConnected(parâmetros: 1)`
- `public static OnCoopButtonPressed(parâmetros: 1)`
- `public static PlayerClearRubblePlayerIndex_Transpiler(parâmetros: 1)`
- `public static PlayerClearRubble_DoBuildMoveNext_Prefix(parâmetros: 1)`
- `public static PlayerClearRubble_DoBuild_Prefix(parâmetros: 2)`
- `public static PlayerClearRubble_Finalizer(parâmetros: 2)`
- `public static PlayerClearRubble_OnInteract_Prefix(parâmetros: 2)`
- `public static PlayerClearRubble_Update_Prefix(parâmetros: 1)`
- `public static PlayerFarming_OnEnable_Prefix(parâmetros: 1)`
- `public static PlayerFarming_Update_Camera(parâmetros: 1)`
- `public static PlayerWork_Finalizer(parâmetros: 2)`
- `public static PlayerWork_MoveNext_Prefix(parâmetros: 1)`
- `public static PlayerWork_OnInteract_Prefix(parâmetros: 2)`
- `public static PlayerWork_Update_Prefix(parâmetros: 1)`
- `public static PositionAllPlayers_Prefix(parâmetros: 2)`
- `private static PruneClearRubbleActivatingPlayers(parâmetros: 1)`
- `private static PrunePendingSpawnSlots(parâmetros: 0)`
- `private static PrunePlayerWorkActivatingPlayers(parâmetros: 1)`
- `private static RecoverClearRubblePlayer(parâmetros: 1)`
- `private static RecoverPlayerWorkPlayer(parâmetros: 1)`
- `private static RecoverTeleporterPlayerState(parâmetros: 1)`
- `public static RefreshCoopPlayerRewired(parâmetros: 0)`
- `public static RefreshCoopText(parâmetros: 1)`
- `private static RefreshDesiredExtraSlotsFromActivePlayers(parâmetros: 0)`
- `public static RefreshPlayersCount_Postfix(parâmetros: 0)`
- `private static RelaxPodiumAffinityFor3PlusPlayers(parâmetros: 1)`
- `private static ReleaseTempleExtraPlayers(parâmetros: 1)`
- `public static RemovePlayerFromMenu(parâmetros: 0)`
- `private static ResolveClearRubblePlayerFromStateMachine(parâmetros: 1)`
- `private static ResolveCoroutineOwner(parâmetros: 1)`
- `private static ResolveCoroutinePlayer(parâmetros: 1)`
- `private static ResolveTeleporterSlot(parâmetros: 1)`
- `private static RespawnExtraSlots(parâmetros: 1)`
- `private static ShouldUseCoopSafeSinOnboarding(parâmetros: 0)`
- `private static SlotHasJoystick(parâmetros: 1)`
- `private static SnapSpawnedPlayerToAwakeIdle(parâmetros: 2)`
- `public static SpawnCoopPlayer_Postfix(parâmetros: 1)`

### `COTLMultiplayerExpansion.Patches+<>c`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__102_0`
- `public static <>9__105_0`
- `public static <>9__107_0`
- `public static <>9__162_0`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <AddPlayerFromMenu>b__102_0(parâmetros: 0)`
- `internal <ConfirmSpawnButtonPress>b__105_0(parâmetros: 0)`
- `internal <PrunePendingSpawnSlots>b__162_0(parâmetros: 1)`
- `internal <RemovePlayerFromMenu>b__107_0(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+<>c__DisplayClass189_0`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public icon`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <AnimateIndicatorDamageSingle>b__0(parâmetros: 0)`
- `internal <AnimateIndicatorDamageSingle>b__1(parâmetros: 1)`
- `internal <AnimateIndicatorDamageSingle>b__2(parâmetros: 0)`
- `internal <AnimateIndicatorDamageSingle>b__3(parâmetros: 1)`

### `COTLMultiplayerExpansion.Patches+<>c__DisplayClass222_0`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <NormalizeTemplePresentation>b__0(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+<ApplyVisualDelayed>d__114`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <inDungeon>5__5`
- `private <meshR>5__6`
- `private <player>5__2`
- `private <useAnimatedSpawn>5__4`
- `private <w>5__8`
- `private <waited>5__3`
- `private <waitLimit>5__7`
- `public slot`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+<AutoRespawnMissingSlotsRoutine>d__184`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <>7__wrap3`
- `private <allowDuringReviveFlow>5__2`
- `private <interSpawnDelay>5__3`
- `private <slot>5__5`
- `private <spawnWait>5__6`
- `public missingSlots`
- `public reason`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private <>m__Finally1(parâmetros: 0)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+<BiomeConstants_BiomeGenerator_OnBiomeChangeRoom_Transpiler>d__307`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>3__instructions`
- `private <>7__wrap7`
- `private <>l__initialThreadId`
- `private <clearNoArgs>5__2`
- `private <clearWithChildren>5__3`
- `private <replacedNoArgs>5__6`
- `private <replacedWithChildren>5__7`
- `private <safeNoArgs>5__4`
- `private <safeWithChildren>5__5`
- `private instructions`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private <>m__Finally1(parâmetros: 0)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual System.Collections.Generic.IEnumerable<HarmonyLib.CodeInstruction>.GetEnumerator(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<HarmonyLib.CodeInstruction>.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerable.GetEnumerator(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+<DeferredEnsurePodiumOwner>d__268`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <waited>5__2`
- `public podium`
- `public slot`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+<DeferredPositionAllPlayers>d__275`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <waited>5__2`
- `public expectedTotal`
- `public increment`
- `public pos`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+<DelayedRespawnAfterReviveRoutine>d__171`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <allowDuringReviveFlow>5__2`
- `private <attempts>5__4`
- `private <deadline>5__3`
- `private <i>5__5`
- `public reason`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private <>m__Finally1(parâmetros: 0)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+<DungeonRoomTransitionStabilizeRoutine>d__282`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <i>5__2`
- `public reason`
- `public roomId`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private <>m__Finally1(parâmetros: 0)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+<EnsureP2DungeonEntranceNotStuckRoutine>d__263`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <waited>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private <>m__Finally1(parâmetros: 0)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+<PostReviveHardResetRoutine>d__146`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <i>5__3`
- `private <settledTicks>5__2`
- `public reason`
- `public slot`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private <>m__Finally1(parâmetros: 0)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+<ReassignHudHeartsNextFrame>d__285`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public hearts`
- `public p`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+<RespawnExtraSlots>d__110`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <inDungeon>5__2`
- `private <s>5__5`
- `private <spawnWait>5__6`
- `private <timeout>5__3`
- `private <waited>5__4`
- `public count`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private <>m__Finally1(parâmetros: 0)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+<TempleAltarCoopSafeSinOnboardingRoutine>d__211`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public altar`
- `public callback`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+<TempleCancelExitCheckRoutine>d__219`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public altar`
- `public reason`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+<TempleExtraReleaseRoutine>d__217`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public reason`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+<TemplePresentationNormalizeRoutine>d__221`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public reason`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches+PlayerListScopeState`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public HiddenPlayers`
- `public SavedPlayersCount`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`

### `COTLMultiplayerExpansion.Plugin`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `BepInEx.BaseUnityPlugin`  
Modificadores: `public`

Campos relevantes:
- `public static readonly GoatColors`
- `public static readonly IndicatorColors`
- `public static Log`
- `public static const MAX_PLAYERS`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`

### `COTLMultiplayerRoomSizeScaling.GenerateRoomGetRandomEncounterIslandPatch`

Assembly: `COTLMP - Room Size Scaling.dll`  
Base: `System.Object`  
Modificadores: `internal abstract sealed`

Métodos relevantes:
- `private static CollectAvailableCandidates(parâmetros: 1)`
- `private static GetArea(parâmetros: 1)`
- `private static IsAvailableOnCurrentLayer(parâmetros: 1)`
- `private static Postfix(parâmetros: 2)`
- `private static TargetMethod(parâmetros: 0)`

### `COTLMultiplayerRoomSizeScaling.RoomSizeScalingPlugin`

Assembly: `COTLMP - Room Size Scaling.dll`  
Base: `BepInEx.BaseUnityPlugin`  
Modificadores: `public sealed`

Campos relevantes:
- `private static <Instance>k__BackingField`
- `internal BiasStrength`
- `internal BiasStrength3P`
- `internal BiasStrength4P`
- `internal DebugLogging`
- `internal Enabled`
- `internal KeepVanillaChance`
- `internal KeepVanillaChance3P`
- `internal KeepVanillaChance4P`
- `internal MinAreaGainPct`
- `public static const PluginGuid`
- `public static const PluginName`
- `public static const PluginVersion`
- `private _harmony`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `internal static special-name get_Instance(parâmetros: 0)`
- `internal static special-name get_Log(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private static special-name set_Instance(parâmetros: 1)`

### `COTLMultiplayerTarotAddon.TarotAddonPlugin`

Assembly: `COTLMP - Tarot Addon.dll`  
Base: `BepInEx.BaseUnityPlugin`  
Modificadores: `public sealed`

Campos relevantes:
- `internal static Log`
- `private _harmony`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private PatchIfFound(parâmetros: 4)`

### `COTLMultiplayerTarotAddon.TarotPatches`

Assembly: `COTLMP - Tarot Addon.dll`  
Base: `System.Object`  
Modificadores: `internal abstract sealed`

Campos relevantes:
- `private static const CardsOnlyTarotRoomPath`
- `private static const ChestTarotFallbackRadius`
- `private static const ClauneckTarotRoomPath`
- `private static readonly InteractionChestRewardField`
- `private static IsSpawningExtraChestTarot`
- `private static PendingChestTarotAnyExpiry`
- `private static readonly PendingChestTarotExpiryByChest`
- `private static PendingChestTarotExtraAny`
- `private static readonly PendingChestTarotExtraByChest`
- `private static PendingChestTarotSourceChestId`
- `private static readonly PendingShrineTarotQueueByInstance`
- `private static readonly PendingTarotQueueByInstance`
- `private static RecentChestRewardAnyExpiry`
- `private static readonly RecentChestRewardPositionByChest`
- `private static RecentChestRewardSourceChestId`
- `private static readonly RecentChestRewardWindowByChest`
- `private static const RecentChestRewardWindowSeconds`
- `private static readonly ShrineTarotOwnerByInstance`
- `private static readonly TarotCardOwnerByInstance`
- `private static readonly TarotOwnerByInstance`
- `private static VERBOSE_LOGS`
- `private static readonly WarnedSuppressedDiscardByInstance`
- `private static readonly WarnedSuppressedShrineDiscardByInstance`
- `private static _loggedTarotRoomPolicy`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public static BiomeGenerator_Generate_Prefix(parâmetros: 1)`
- `private static BuildTarotQueue(parâmetros: 1)`
- `private static CleanupInteractionState(parâmetros: 1)`
- `private static CleanupShrineTarotState(parâmetros: 1)`
- `private static CleanupTarotCardState(parâmetros: 1)`
- `private static ClearPendingChestTarot(parâmetros: 1)`
- `private static ClearPendingChestTarotAny(parâmetros: 0)`
- `private static ClearRecentChestRewardState(parâmetros: 1)`
- `private static CountRelaxedActivePlayerSlots(parâmetros: 0)`
- `private static EnqueueSlotIfActive(parâmetros: 2)`
- `internal static EnsureClauneckTarotRoomsOnly(parâmetros: 2)`
- `private static GetActivePlayerBySlot(parâmetros: 1)`
- `private static GetEffectivePlayerCountForChestTarot(parâmetros: 0)`
- `private static GetPreferredVanillaOwnerSlot(parâmetros: 1)`
- `private static GetTrackedShrineTarotOwner(parâmetros: 1)`
- `private static GetTrackedTarotOwner(parâmetros: 1)`
- `private static HasInputAssignedToSlot(parâmetros: 1)`
- `private static HasUsableInput(parâmetros: 1)`
- `public static InteractionChest_OnDisableInteraction_Postfix(parâmetros: 1)`
- `public static InteractionChest_SelectReward_Postfix(parâmetros: 1)`
- `public static InteractionTarotCard_DelayEffectsRoutine_Prefix(parâmetros: 2)`
- `public static InteractionTarotCard_DoRoutine_Prefix(parâmetros: 1)`
- `public static InteractionTarotCard_OnDisable_Postfix(parâmetros: 1)`
- `public static InteractionTarotCard_OnInteract_Prefix(parâmetros: 2)`
- `public static InteractionTarot_DelayEffectsRoutine_Postfix(parâmetros: 5)`
- `public static InteractionTarot_DelayEffectsRoutine_Prefix(parâmetros: 5)`
- `public static InteractionTarot_DoRoutine_Prefix(parâmetros: 1)`
- `public static InteractionTarot_OnDisable_Postfix(parâmetros: 1)`
- `public static InteractionTarot_OnInteract_Prefix(parâmetros: 2)`
- `public static InventoryItem_Spawn_Prefix(parâmetros: 5)`
- `private static IsDisallowedTarotRoomPath(parâmetros: 1)`
- `private static NormalizeRoomPath(parâmetros: 1)`
- `private static RemoveDisallowedTarotRoomPaths(parâmetros: 1)`
- `private static ResolvePlayerFromState(parâmetros: 1)`
- `private static SafeMoveNext(parâmetros: 1)`
- `private static SetInteractionContext(parâmetros: 3)`
- `public static Shrines_DelayEffectsRoutine_Postfix(parâmetros: 5)`
- `public static Shrines_DelayEffectsRoutine_Prefix(parâmetros: 5)`
- `public static Shrines_DrawCardRoutine_Prefix(parâmetros: 2)`
- `private static TriggerNextShrineTarotInteraction(parâmetros: 2)`
- `private static TriggerNextTarotInteraction(parâmetros: 2)`
- `private static TryResolveInteractionPlayer(parâmetros: 1)`
- `private static TryResolveInteractionState(parâmetros: 1)`
- `private static TrySetAllowedInputPlayer(parâmetros: 1)`
- `private static TrySetInteractionPlayer(parâmetros: 2)`
- `private static TrySetInteractionState(parâmetros: 2)`

### `COTLMultiplayerTarotAddon.TarotPatches+<SuppressedDelayRoutine>d__68`

Assembly: `COTLMP - Tarot Addon.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public delay`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerTarotAddon.TarotPatches+<WrapAndAdvanceShrineTarotQueue>d__56`

Assembly: `COTLMP - Tarot Addon.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <id>5__2`
- `private <queue>5__3`
- `public original`
- `public owner`
- `public shrine`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerTarotAddon.TarotPatches+<WrapAndAdvanceTarotQueue>d__54`

Assembly: `COTLMP - Tarot Addon.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <id>5__2`
- `private <queue>5__3`
- `public interaction`
- `public original`
- `public owner`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `Cower`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public AIScriptToDisable`
- `public CanCower`
- `private CoweringActivated`
- `private cStaggeredRoutine`
- `private CurrentStaggerHits`
- `private destroyOnDeath`
- `public EnableAIScriptOnKnocbackDeath`
- `public fallDownSFX`
- `public getUpSFX`
- `private health`
- `public HeavyAttackEndsStagger`
- `public HitsNeededToEndStagger`
- `public KnockBackEnd`
- `public KnockBackLoop`
- `public KnockBackOnMelee`
- `public KnockBackStart`
- `private OnFinishDeath`
- `private OnFinishKnockback`
- `private Player`
- `public preventStandardStagger`
- `private rb2d`
- `private ShieldDontCower`
- `private ShowHPBar`
- `private SpawnDeadBodyOnDeath`
- `private Speed`
- `public Spine`
- `public StaggerBegun`
- `private Staggered`
- `public StaggerEnd`
- `public StaggerEnded`
- `public StaggerLoop`
- `public StaggerStart`
- `public staggerVO`
- `private StartingEnemies`
- `private state`
- `private unitObject`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private CowerRoutine(parâmetros: 0)`
- `private EndStaggered(parâmetros: 0)`
- `private FinishDeath(parâmetros: 2)`
- `private FinishKnockback(parâmetros: 0)`
- `private Health_OnDie(parâmetros: 5)`
- `public Health_OnHit(parâmetros: 4)`
- `private Health_OnHitEarly(parâmetros: 4)`
- `private KnockbackRoutine(parâmetros: 2)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private StaggerRoutine(parâmetros: 1)`
- `private Start(parâmetros: 0)`

### `Critter`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `public DangerDistance`
- `public EatGrass`
- `public FleeNearEnemies`
- `private IgnorePlayer`
- `public RunSpeed`
- `private TargetAngle`
- `private Timer`
- `public WalkSpeed`
- `public WonderAround`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private LookForDanger(parâmetros: 0)`
- `private OnCollisionStay2D(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`
- `private WonderFreely(parâmetros: 0)`

### `CritterBaseBird`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <EatChance>k__BackingField`
- `private <FlipTimerIntervals>k__BackingField`
- `private <ManualControl>k__BackingField`
- `private Angle`
- `public bird`
- `public static Birds`
- `private createdLoop`
- `public CurrentState`
- `private Duration`
- `private FlipTimer`
- `public FlyOutPosition`
- `private health`
- `private loopingSoundInstance`
- `private PrevPosition`
- `private Progress`
- `private RandomDelay`
- `public skeletonAnimationLODManager`
- `public TargetPosition`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private CheckForPlayer(parâmetros: 0)`
- `public FlyOut(parâmetros: 0)`
- `public special-name get_EatChance(parâmetros: 0)`
- `public special-name get_FlipTimerIntervals(parâmetros: 0)`
- `public special-name get_ManualControl(parâmetros: 0)`
- `private NewFlyOutPosition(parâmetros: 1)`
- `private OnBecameInvisible(parâmetros: 0)`
- `public OnBecameVisible(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnNewPhaseStarted(parâmetros: 0)`
- `public PrepareForSpawn(parâmetros: 0)`
- `public special-name set_EatChance(parâmetros: 1)`
- `public special-name set_FlipTimerIntervals(parâmetros: 1)`
- `public special-name set_ManualControl(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `CritterBee`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Angle`
- `public angleNoiseAmplitude`
- `public angleNoiseFrequency`
- `public AnimationDuration`
- `public AnimationName`
- `public AvoidPlayer`
- `public AvoidPlayerAccelerationSpeed`
- `public AvoidPlayerCooldownSpeed`
- `private AvoidPlayerDirection`
- `public AvoidPlayerDistance`
- `public AvoidPlayerSafetyDistance`
- `public AvoidPosition`
- `public AvoidPositionAccelerationSpeed`
- `public AvoidPositionCooldownSpeed`
- `private AvoidPositionDirection`
- `public AvoidPositionDistance`
- `public AvoidPositionSafetyDistance`
- `public AvoidPositionSpeed`
- `public AvoidPositionVector`
- `public AvoidSpeed`
- `public AvoidWall`
- `private AvoidWallDirection`
- `public AvoidWallSpeed`
- `public BaseHeight`
- `public static Bees`
- `public BounceFromObstacles`
- `public BounceLayersToCheck`
- `public BounceRayDistance`
- `public static ButterFlys`
- `public CanMove`
- `private changeDirectionTimestamp`
- `private CurrentState`
- `public DirectionChangeDelay`
- `public static FireFlys`
- `private FlyInDuration`
- `public FlyInSpeed`
- `public FlyOutPosition`
- `public FlyOutSpeed`
- `public Frame1`
- `public Frame2`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <SetSpeedWithAcceleration>b__78_0(parâmetros: 0)`
- `private <SetSpeedWithAcceleration>b__78_1(parâmetros: 1)`
- `public FlyAway(parâmetros: 0)`
- `private FlyIn(parâmetros: 0)`
- `private LateUpdate(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnNewPhaseStarted(parâmetros: 0)`
- `public SetAvoidPlayer(parâmetros: 1)`
- `public SetRandomPos(parâmetros: 1)`
- `public SetSpeedWithAcceleration(parâmetros: 1)`
- `public Setup(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `CritterRat`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private DangerDistance`
- `private EatGrass`
- `private EscapeTimer`
- `private FleeIntoGround`
- `private FleeNearEnemies`
- `private FleeTimer`
- `private IgnorePlayer`
- `private initialSkins`
- `private Interaction_CatchRat`
- `public IsCurrent`
- `private RunSpeed`
- `private spine`
- `private TargetAngle`
- `private Timer`
- `private WalkSpeed`
- `private WonderAround`
- `private _prevState`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private HandleEvent(parâmetros: 2)`
- `private LookForDanger(parâmetros: 0)`
- `private OnCollisionStay2D(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`
- `private WonderFreely(parâmetros: 0)`

### `CritterSpawner`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public BeesPrefab`
- `public BeesToSpawn`
- `public BirdsPrefab`
- `public BirdsToSpawn`
- `public ButterfliesToSpawn`
- `public ButterflyPrefab`
- `public FireFliesPrefab`
- `public FireFliesToSpawn`
- `public halloweenGhost`
- `public Polygon`
- `private SpawnedDayCritters`
- `public SpawnParent`
- `public SpiderPrefab`
- `public SpidersToSpawn`
- `private waitForPlayerNewPhase`
- `private waitForPlayerNewWeather`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <OnNewPhaseStarted>b__21_0(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnNewPhaseStarted(parâmetros: 0)`
- `private OnStructureAdded(parâmetros: 1)`
- `private OnWeatherBegan(parâmetros: 1)`
- `private OnWeatherEnded(parâmetros: 1)`
- `private RandomPointInCollider(parâmetros: 0)`
- `private RecycleNightCritters(parâmetros: 0)`
- `private SpawnBirds(parâmetros: 0)`
- `private SpawnDayCritters(parâmetros: 0)`
- `public SpawnFireFly(parâmetros: 1)`
- `private SpawnHalloweenGhosts(parâmetros: 0)`
- `private SpawnNightCritters(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private WaitForPlayerInBase(parâmetros: 1)`

### `CritterSpawner+<WaitForPlayerInBase>d__29`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public callback`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CritterSpider`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private <CanTeleport>k__BackingField`
- `private <IsPet>k__BackingField`
- `private <TargetHost>k__BackingField`
- `private animator`
- `public idleAnimName`
- `private IgnorePlayer`
- `public Inventory`
- `private isSleeping`
- `public runAnimName`
- `public RunSpeed`
- `public sleepAnimName`
- `public static Spiders`
- `public Spine`
- `private Stealing`
- `private TargetAngle`
- `private TargetPickUp`
- `private Timer`
- `public WalkSpeed`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private ArriveAtPickUp(parâmetros: 0)`
- `private FollowerHost(parâmetros: 0)`
- `public special-name get_CanTeleport(parâmetros: 0)`
- `public special-name get_IsPet(parâmetros: 0)`
- `public special-name get_IsSleeping(parâmetros: 0)`
- `public special-name get_TargetHost(parâmetros: 0)`
- `public Initialise(parâmetros: 0)`
- `private LookForDanger(parâmetros: 0)`
- `private OnCollisionStay2D(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public special-name set_CanTeleport(parâmetros: 1)`
- `public special-name set_IsPet(parâmetros: 1)`
- `public special-name set_IsSleeping(parâmetros: 1)`
- `public special-name set_TargetHost(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `private StealPickUp(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`
- `private WonderFreely(parâmetros: 0)`

### `CritterSquirrel`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private static const AmountForSkin`
- `public DangerDistance`
- `public EatGrass`
- `public EscapeTimer`
- `public FleeIntoGround`
- `public FleeNearEnemies`
- `public FleeTimer`
- `private IgnorePlayer`
- `public RunSpeed`
- `public spine`
- `private TargetAngle`
- `private Timer`
- `public WalkSpeed`
- `public WonderAround`
- `private _prevState`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private HandleEvent(parâmetros: 2)`
- `private LookForDanger(parâmetros: 0)`
- `private OnCollisionStay2D(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private Start(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`
- `private WonderFreely(parâmetros: 0)`

### `CropController`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public BumperCropObject`
- `public CropGrowerIcon`
- `public CropStates`
- `public GrowRateIcons`
- `public growth`
- `public SeedType`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public static CropGrowthTimes(parâmetros: 1)`
- `public static CropStatesForSeedType(parâmetros: 1)`
- `public static GetHarvestsPerSeedRange(parâmetros: 1)`
- `public Harvest(parâmetros: 0)`
- `public HideAll(parâmetros: 0)`
- `public SetCropGrowerIcons(parâmetros: 1)`
- `public SetCropImage(parâmetros: 3)`
- `public SetGrowRateIcons(parâmetros: 1)`

### `CrownStatueController`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public CameraPosition`
- `public Container`
- `public CrownStatue`
- `public EnterEndlessMode`
- `private static readonly FillAlpha`
- `public static Instance`
- `private LightingObject`
- `private LoopedSound`
- `public Portal`
- `private UberShaderRef`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public EndlessModeOnboarded(parâmetros: 1)`
- `private EndlessModeOnboardRoutine(parâmetros: 1)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private ShakeCameraWithRampUp(parâmetros: 0)`

### `CrownStatueController+<EndlessModeOnboardRoutine>d__13`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <oldMat>5__3`
- `private <spriteRenderers>5__2`
- `public callback`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CrownStatueController+<ShakeCameraWithRampUp>d__14`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `private <t>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CultFaithManager`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private activatedLock`
- `public BarController`
- `public CanvasGroup`
- `public Container`
- `private delay`
- `private faithImageDefaultSprite`
- `private faithImageHolder`
- `private faithImageWinterSprite`
- `private faithLock`
- `private flash`
- `public static Instance`
- `public static const LOW_FAITH`
- `public static const MAX_FAITH`
- `public static const MIN_FAITH`
- `public static OnPulse`
- `private OnThoughtAdded`
- `private OnThoughtModified`
- `private static OnUpdateFaith`
- `private PulseSequence`
- `private sequence`
- `private showing`
- `private static const STARTING_FAITH`
- `private static targetedFollowers`
- `public WhitePulse`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <Update>b__63_0(parâmetros: 0)`
- `public static AddThought(parâmetros: 4)`
- `public special-name add_OnThoughtAdded(parâmetros: 1)`
- `public special-name add_OnThoughtModified(parâmetros: 1)`
- `private Awake(parâmetros: 0)`
- `private static DelayGetFaith(parâmetros: 1)`
- `private Flash(parâmetros: 0)`
- `public static GetFaith(parâmetros: 7)`
- `private static GetNotificationFlair(parâmetros: 1)`
- `public static special-name get_CultFaithNormalised(parâmetros: 0)`
- `public static special-name get_CurrentFaith(parâmetros: 0)`
- `private static special-name get_makeDissenterDeltaTime(parâmetros: 0)`
- `public static special-name get_StaticFaith(parâmetros: 0)`
- `public static special-name get_TrackedThoughts(parâmetros: 0)`
- `public static HasThought(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnSeasonChanged(parâmetros: 1)`
- `private Pulse(parâmetros: 4)`
- `private ReadThoughts(parâmetros: 0)`
- `public static RemoveThought(parâmetros: 1)`
- `public special-name remove_OnThoughtAdded(parâmetros: 1)`
- `public special-name remove_OnThoughtModified(parâmetros: 1)`
- `public Reveal(parâmetros: 0)`
- `private RevealRoutine(parâmetros: 0)`
- `public static special-name set_CurrentFaith(parâmetros: 1)`
- `public static special-name set_StaticFaith(parâmetros: 1)`
- `public static special-name set_TrackedThoughts(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `private TurnFaithLockOff(parâmetros: 0)`
- `private TurnFaithLockOn(parâmetros: 0)`
- `private Update(parâmetros: 0)`
- `private UpdateBar(parâmetros: 2)`
- `public static UpdateSimulation(parâmetros: 1)`
- `public static UpdateThoughts(parâmetros: 1)`

### `CurrentCurse`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Background`
- `private Curse`
- `private icon`
- `private Level`
- `private LevelText`
- `public playerFarming`
- `public scaleMultiplier`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private HighlightCurse(parâmetros: 2)`
- `public Init(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnRomanNumeralSettingChanged(parâmetros: 1)`
- `private SetCurse(parâmetros: 3)`

### `CurrentRelic`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Background`
- `private barController`
- `private buttonPrompt`
- `private cacheRelic`
- `private chargedRelicCG`
- `public fragileIcon`
- `public icon`
- `public iconOutline`
- `private iconStartingPos`
- `private playedChargedSFX`
- `public playerFarming`
- `public relic`
- `private requiresItemIcon`
- `private requiresItemIconStartPos`
- `private storedScale`
- `private SubIcon`
- `private SubIconCanvasGroup`
- `private SubIconOutline`
- `public transition`
- `public unchargedIcon`
- `private unchargedRelicCG`
- `private _cantUseRelics`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <OnRelicCantUse>b__23_0(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `public Init(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `public OnEnable(parâmetros: 0)`
- `private OnRelicCantUse(parâmetros: 2)`
- `private OnRelicChargeModified(parâmetros: 2)`
- `private OnRelicConsumed(parâmetros: 2)`
- `private SetRelic(parâmetros: 2)`
- `private SetRelic(parâmetros: 3)`
- `private SetSubIcon(parâmetros: 2)`
- `private UpdateFragileIcon(parâmetros: 2)`

### `CurrentWeapon`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Background`
- `private icon`
- `private Level`
- `private LevelText`
- `public playerFarming`
- `private playing`
- `private scaleMultiplier`
- `private Weapon`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private Highlighting(parâmetros: 0)`
- `private HighlightWeapon(parâmetros: 2)`
- `public Init(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `public OnEnable(parâmetros: 0)`
- `private OnRomanNumeralSettingChanged(parâmetros: 1)`
- `private SetWeapon(parâmetros: 3)`

### `CustomScene_BaseDemo`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Player`
- `public PlayerStartPosition`
- `private PlayerState`
- `private Timer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private ConvertPlayer(parâmetros: 0)`
- `public Play(parâmetros: 0)`

### `CustomScene_BaseDemo+<ConvertPlayer>d__5`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DamageCollider`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public AttackFlags`
- `public AttackType`
- `public BreakArmor`
- `public Damage`
- `public damageCollider`
- `public DamageToObstacles`
- `public DealDamageToAllNonEnemyHealth`
- `public DeflectBullets`
- `public DestroyBullets`
- `private health`
- `private hitEnemies`
- `private hitProjectiles`
- `public IgnorePlayer`
- `public Knockback`
- `public PlayersOnly`
- `public UseTriggerCollisionWithProjectiles`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private DamageProjetile(parâmetros: 1)`
- `private DeflectProjectile(parâmetros: 1)`
- `private OnTriggerEnter2D(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `public TriggerCheckCollision(parâmetros: 0)`

### `DataManager`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public AssignedFollowersOutfits`
- `public CanReadMinds`
- `public ChoreXPLevel_Coop`
- `public ChoreXP_Coop`
- `public ChoreXP_Coop_Temp_Gained`
- `public CompletedMidasFollowerQuest`
- `public CompletedQuestFollowerIDs`
- `public COOP_PLAYER_BLACK_HEARTS`
- `public COOP_PLAYER_BLUE_HEARTS`
- `public COOP_PLAYER_FIRE_HEARTS`
- `public COOP_PLAYER_ICE_HEARTS`
- `public COOP_PLAYER_REMOVED_HEARTS`
- `public COOP_PLAYER_SPIRIT_HEARTS`
- `public COOP_PLAYER_SPIRIT_TOTAL_HEARTS`
- `public static CultistDLCSkins`
- `public static CultistDLCStructures`
- `public Cultist_DLC_Clothing`
- `public CurrentOnboardingFollowerID`
- `public CurrentOnboardingFollowerTerm`
- `public CurrentOnboardingFollowerType`
- `public CurrentPlayerUpgradeTreeTier`
- `public damnedConversation`
- `public damnedFightConversation`
- `public DaySinseLastMutatedFollower`
- `public DeathCatConversationLastRun`
- `public DepositedFollowerRewardsClaimed`
- `public DepositedFollowers`
- `public DepositFinalFollowerNPC`
- `public DepositFollowerTargetTraits`
- `public DessentingFollowerChoiceQuestionIndex`
- `public DifficultyReminded`
- `public DLC_Cultist_Pack`
- `public Doctrine_PlayerUpgrade_Level`
- `public Doctrine_PlayerUpgrade_XP`
- `public ExecutionerFollowerNoteGiverID`
- `public FirstFollowerRescue`
- `public FirstFollowerSpawnInteraction`
- `public FirstRotFollowerAilmentAvoided`
- `public FirstTimeFertilizing`
- `public FirstTimeSeedMarketplace`
- `public FollowerForSale`
- `public FollowerID`
- `public FollowerKnucklebonesMatch`
- `public FollowerOnboardedAutumnComing`
- `public FollowerOnboardedBlizzard`
- `public FollowerOnboardedFreezing`
- `public FollowerOnboardedOverheating`
- `public FollowerOnboardedRanchChoppingBlock`
- `public FollowerOnboardedTyphoon`
- `public FollowerOnboardedWinterAlmostHere`
- `public FollowerOnboardedWinterComing`
- `public FollowerOnboardedWinterHere`
- `public FollowerOnboardedWoolyShack`
- `public followerRecruitWaiting`
- `public Followers`
- `public FollowerShopUses`
- `public FollowerSkinsBlacklist`
- `public FollowerSkinsUnlocked`
- `public FollowersPlayedKnucklebonesToday`
- `public FollowersRecruitedInNodes`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public static ActivateCultistDLC(parâmetros: 0)`
- `public static ActivateHereticDLC(parâmetros: 0)`
- `public static ActivateMajorDLC(parâmetros: 0)`
- `public static ActivatePAXDLC(parâmetros: 0)`
- `public static ActivatePilgrimDLC(parâmetros: 0)`
- `public static ActivatePlushBonusDLC(parâmetros: 0)`
- `public static ActivatePrePurchaseDLC(parâmetros: 0)`
- `public static ActivateSinfulDLC(parâmetros: 0)`
- `public static ActivateSupportStreamer(parâmetros: 0)`
- `public static ActivateTwitchDrop1(parâmetros: 0)`
- `public static ActivateTwitchDrop10(parâmetros: 0)`
- `public static ActivateTwitchDrop11(parâmetros: 0)`
- `public static ActivateTwitchDrop12(parâmetros: 0)`
- `public static ActivateTwitchDrop13(parâmetros: 0)`
- `public static ActivateTwitchDrop14(parâmetros: 0)`
- `public static ActivateTwitchDrop15(parâmetros: 0)`
- `public static ActivateTwitchDrop16(parâmetros: 0)`
- `public static ActivateTwitchDrop17(parâmetros: 0)`
- `public static ActivateTwitchDrop18(parâmetros: 0)`
- `public static ActivateTwitchDrop19(parâmetros: 0)`
- `public static ActivateTwitchDrop2(parâmetros: 0)`
- `public static ActivateTwitchDrop20(parâmetros: 0)`
- `public static ActivateTwitchDrop3(parâmetros: 0)`
- `public static ActivateTwitchDrop4(parâmetros: 0)`
- `public static ActivateTwitchDrop5(parâmetros: 0)`
- `public static ActivateTwitchDrop6(parâmetros: 0)`
- `public static ActivateTwitchDrop7(parâmetros: 0)`
- `public static ActivateTwitchDrop8(parâmetros: 0)`
- `public static ActivateTwitchDrop9(parâmetros: 0)`
- `public AddCurse(parâmetros: 1)`
- `public AddDungeonLayer(parâmetros: 1)`
- `public AddEncounteredEnemy(parâmetros: 1)`
- `public AddEnemyKilled(parâmetros: 1)`
- `public AddKilledBoss(parâmetros: 1)`
- `public AddLegendaryWeaponToUnlockQueue(parâmetros: 1)`
- `public AddNewClothes(parâmetros: 1)`
- `public AddNewDungeonSeed(parâmetros: 1)`
- `public AddToCompletedQuestHistory(parâmetros: 1)`
- `public static DeactivateCultistDLC(parâmetros: 0)`
- `public static GetFollowerSkinUnlocked(parâmetros: 1)`
- `public GetItemSelectorCategory(parâmetros: 1)`
- `public GetRottingFollowers(parâmetros: 0)`
- `public special-name get_PlayerDamageDealt(parâmetros: 0)`
- `public special-name get_PlayerDamageReceived(parâmetros: 0)`
- `public special-name get_PLAYER_STARTING_HEALTH(parâmetros: 0)`
- `public HasDeathCatFollower(parâmetros: 0)`
- `public PlayerFoundTrinketsAdd(parâmetros: 2)`
- `public PlayerFoundTrinketsContains(parâmetros: 2)`
- `public PlayerRunTrinketsAdd(parâmetros: 2)`
- `public PlayerRunTrinketsContains(parâmetros: 2)`
- `public PlayerTrinketsRemove(parâmetros: 2)`
- `public static RemoveUnlockedFollowerSkin(parâmetros: 1)`
- `public static SetFollowerSkinUnlocked(parâmetros: 1)`
- `public special-name set_PlayerDamageDealt(parâmetros: 1)`
- `public special-name set_PlayerDamageReceived(parâmetros: 1)`
- `public static TryGetFollowerInfoByID(parâmetros: 2)`

### `DataManager+Variables`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const AssignedFollowersOutfits`
- `public static const BaalAndAymSpecialEncounterd`
- `public static const BaalNeedsRescue`
- `public static const BaalRescued`
- `public static const BeatenDeathCat`
- `public static const BeatenDungeon1`
- `public static const BeatenDungeon2`
- `public static const BeatenDungeon3`
- `public static const BeatenDungeon4`
- `public static const BeatenDungeon5`
- `public static const BeatenDungeon6`
- `public static const BeatenExecutioner`
- `public static const BeatenFirstMiniBoss`
- `public static const BeatenFourDungeons`
- `public static const BeatenOneDungeons`
- `public static const BeatenThreeDungeons`
- `public static const BeatenTwoDungeons`
- `public static const BeatenWitnessDungeon1`
- `public static const BeatenWitnessDungeon2`
- `public static const BeatenWitnessDungeon3`
- `public static const BeatenWitnessDungeon4`
- `public static const BeatenWolf`
- `public static const BeatenYngya`
- `public static const BirdConvo`
- `public static const BlacksmithShopFixed`
- `public static const BlacksmithSpokeAboutBrokenShop`
- `public static const BlizzardOfferedThisWinter`
- `public static const BlizzardOfferingsCompleted`
- `public static const BlizzardOfferingsGiven`
- `public static const CanBuildShrine`
- `public static const CanFindLeaderRelic`
- `public static const CanFindTarotCards`
- `public static const CanShowExecutionerRoom1`
- `public static const CanShowExecutionerRoom2`
- `public static const CanUnlockRelics`
- `public static const ChefShopDoublePrices`
- `public static const ChemachOnboardedSin`
- `public static const CompletedBlacksmithJobBoard`
- `public static const CompletedDecoJobBoard`
- `public static const CompletedFlockadeJobBoard`
- `public static const DepositFinalFollowerNPC`
- `public static const FirstFollowerRescue`
- `public static const FirstTimeSeedMarketplace`
- `public static const FollowerShopUses`
- `public static const GetFirstFollower`
- `public static const GivenFreeDungeonFollower`
- `public static const HaroConversationCompleted`
- `public static const OnboardedDepositFollowerNPC`
- `public static const OnboardedRotHelobFollowers`
- `public static const PlayerHasFollowers`
- `public static const PromoteFollowerExplained`
- `public static const RatauExplainsFollowers`
- `public static const SeedMarketPlacePostGame`
- `public static const ShowLoyaltyBars`

### `DeathCatClone`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private <IsFake>k__BackingField`
- `private acceleration`
- `private appearAnimation`
- `private attackTimestamp`
- `private bounceMask`
- `private bouncers`
- `private breakAnimation1`
- `private breakAnimation2`
- `private breakAnimation3`
- `private brokenAnimation`
- `public Chain4Spine`
- `private Chain5`
- `public Chain5Spine`
- `public Chain6Spine`
- `private Chain7`
- `public Chain7Spine`
- `public Chain8Spine`
- `private Chain9`
- `public Chain9Spine`
- `private circles`
- `private circlesFast`
- `private count`
- `private countSinceTeleport`
- `private crackedAnimation`
- `private crackingAnimation`
- `public crossTraps`
- `private currentAttackRoutine`
- `private deathCatBoss`
- `private DetectEnemyRange`
- `private disappearAnimation`
- `private distanceRange`
- `private distortionObject`
- `private groundCrackSoundInstance`
- `public GroundCracksSpine`
- `private hurtAnimation`
- `private hurtLoopAnimation`
- `private idleAnimation`
- `private IdleWait`
- `private idleWaitRange`
- `private initialised`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <DamagedRoutineIE>b__135_0(parâmetros: 0)`
- `private <OnEnable>b__73_0(parâmetros: 0)`
- `private <ShootProjectileRingsTripleIE>b__104_0(parâmetros: 0)`
- `private ActiveRoutine(parâmetros: 0)`
- `public Attack(parâmetros: 1)`
- `public virtual Awake(parâmetros: 0)`
- `private DamagedRoutine(parâmetros: 1)`
- `private DamagedRoutineIE(parâmetros: 3)`
- `private DamageEnemies(parâmetros: 1)`
- `private DieIE(parâmetros: 0)`
- `private FrameDelay(parâmetros: 1)`
- `private GetAngleToPlayer(parâmetros: 0)`
- `public GetNewTarget(parâmetros: 0)`
- `public GetNewTargetPosition(parâmetros: 0)`
- `private GetPositionAwayFromPlayer(parâmetros: 0)`
- `private GetRandomPosition(parâmetros: 0)`
- `public special-name get_IsFake(parâmetros: 0)`
- `public Hide(parâmetros: 0)`
- `private HideIE(parâmetros: 0)`
- `private InitializeProjectileCross(parâmetros: 0)`
- `private InitializeProjectilePatternRings(parâmetros: 0)`
- `private InitializeTraps(parâmetros: 0)`
- `private OnCollisionEnter2D(parâmetros: 1)`
- `public virtual OnDestroy(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnDisable(parâmetros: 0)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private OnLanguageChanged(parâmetros: 0)`
- `private RandomAttack(parâmetros: 0)`
- `private Reveal(parâmetros: 0)`
- `public RevealIE(parâmetros: 0)`
- `public SetFake(parâmetros: 0)`
- `public SetReal(parâmetros: 0)`
- `private special-name set_IsFake(parâmetros: 1)`
- `private ShootProjectileBouncers(parâmetros: 0)`
- `private ShootProjectileBouncersIE(parâmetros: 0)`
- `private ShootProjectileCircles(parâmetros: 0)`
- `private ShootProjectileCirclesFast(parâmetros: 0)`
- `public TrapPatternChasePlayer(parâmetros: 0)`
- `private TrapPatternChasePlayerIE(parâmetros: 0)`

### `DeathCatClone+<>c__DisplayClass135_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public awaitKnockedPlayer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <DamagedRoutineIE>b__1(parâmetros: 0)`

### `DeathCatClone+<DamagedRoutineIE>d__135`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`
- `public playStopHurt`
- `public teleportAfter`
- `public wakeKnockedPlayers`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DeathCatClone+<TrapPatternChasePlayerIE>d__107`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <Dist>5__4`
- `private <i>5__3`
- `private <Position>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DeathCatController`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <DroppingFervour>k__BackingField`
- `private backgroundBreak1Animation`
- `private backgroundBreak2Animation`
- `private backgroundBreak3Animation`
- `private backgroundBreak4Animation`
- `public BChain1Spine`
- `public BChain2Spine`
- `public BChain3Spine`
- `public BChain4Spine`
- `private blackFade`
- `private breakAnimation`
- `private brokenAnimation`
- `private cagedFollowers`
- `private cages`
- `public Chain1Spine`
- `public Chain2Spine`
- `public Chain3Spine`
- `private chainedFollowers`
- `public conversation0`
- `public conversation0_B`
- `public conversation0_C`
- `public conversation1`
- `public conversation2`
- `public conversation3`
- `public conversation4`
- `public conversation5`
- `public conversation6_A`
- `public conversation6_B`
- `private static count`
- `private deathCatBig`
- `private deathCatClone`
- `private deathCatCloneCamera`
- `private deathCatLighting`
- `private distortionObject`
- `private eyeBones`
- `private eyes`
- `private eyesManager`
- `private fervourTimeDropInterval`
- `private followerChains`
- `private followerChainsParent`
- `private followerSpawn`
- `private followerToSpawn`
- `private static const MAX_FOLLOWERS`
- `private playerBehind`
- `private playerBehindTargetPosition`
- `private playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <DeathCatBigTransformIE>b__90_0(parâmetros: 0)`
- `private <DeathCatBigTransformIE>b__90_1(parâmetros: 0)`
- `private <DeathCatBigTransformIE>b__90_2(parâmetros: 0)`
- `private <DeathCatBigTransformIE>g__SpawnChainedFollower|90_3(parâmetros: 2)`
- `private <IKneelCallback>b__73_3(parâmetros: 0)`
- `private <OnSpineEvent>b__76_0(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `public DeathCatBigTransform(parâmetros: 0)`
- `private DeathCatBigTransformIE(parâmetros: 0)`
- `public DeathCatCloneTransform(parâmetros: 0)`
- `private DeathCatCloneTransformIE(parâmetros: 0)`
- `public DeathCatKilled(parâmetros: 0)`
- `private DeathCatKilledIE(parâmetros: 0)`
- `private DelayCallback(parâmetros: 2)`
- `private DoSlowMo(parâmetros: 0)`
- `private DropFollower(parâmetros: 2)`
- `private GetFollowerPosition(parâmetros: 1)`
- `public special-name get_DroppingFervour(parâmetros: 0)`
- `private Guardian1_OnDie(parâmetros: 5)`
- `private IKneelCallback(parâmetros: 0)`
- `private InitializeFollowers(parâmetros: 0)`
- `public InitPlayerWalking(parâmetros: 0)`
- `private IntroIE(parâmetros: 0)`
- `public KneelCallback(parâmetros: 0)`
- `private LateUpdate(parâmetros: 0)`
- `private MurderDeathCat(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnLanguageChanged(parâmetros: 0)`
- `private OnSpineEvent(parâmetros: 1)`
- `public Play(parâmetros: 0)`
- `public RefuseToKneel(parâmetros: 0)`
- `private RefuseToKneelRoutine(parâmetros: 0)`
- `private ResetPlayerWalking(parâmetros: 0)`
- `private Save(parâmetros: 0)`
- `public special-name set_DroppingFervour(parâmetros: 1)`
- `private SkipIntro(parâmetros: 0)`
- `public SoundTrigger1(parâmetros: 0)`
- `private SpawnFollowersInCage(parâmetros: 0)`
- `private SpawnFollowersInCageIE(parâmetros: 0)`

### `DeathCatController+<<DeathCatBigTransformIE>g__SpawnChainedFollower|90_3>d`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public delay`
- `public index`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DeathCatController+<>c`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__73_0`
- `public static <>9__73_1`
- `public static <>9__93_1`
- `public static <>9__93_11`
- `public static <>9__93_2`
- `public static <>9__93_3`
- `public static <>9__93_4`
- `public static <>9__93_5`
- `public static <>9__93_6`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <DeathCatKilledIE>b__93_1(parâmetros: 0)`
- `internal <DeathCatKilledIE>b__93_11(parâmetros: 0)`
- `internal <DeathCatKilledIE>b__93_2(parâmetros: 1)`
- `internal <DeathCatKilledIE>b__93_3(parâmetros: 0)`
- `internal <DeathCatKilledIE>b__93_4(parâmetros: 1)`
- `internal <DeathCatKilledIE>b__93_5(parâmetros: 0)`
- `internal <DeathCatKilledIE>b__93_6(parâmetros: 1)`
- `internal <IKneelCallback>b__73_0(parâmetros: 0)`
- `internal <IKneelCallback>b__73_1(parâmetros: 1)`

### `DeathCatController+<>c__DisplayClass73_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public f`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <IKneelCallback>b__2(parâmetros: 0)`

### `DeathCatController+<>c__DisplayClass86_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public f`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <DeathCatCloneTransformIE>b__0(parâmetros: 0)`

### `DeathCatController+<>c__DisplayClass93_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public waiting`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <DeathCatKilledIE>b__0(parâmetros: 0)`
- `internal <DeathCatKilledIE>b__10(parâmetros: 0)`
- `internal <DeathCatKilledIE>b__7(parâmetros: 0)`

### `DeathCatController+<>c__DisplayClass93_1`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public convert`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <DeathCatKilledIE>b__8(parâmetros: 0)`
- `internal <DeathCatKilledIE>b__9(parâmetros: 0)`

### `DeathCatController+<>c__DisplayClass95_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public Waiting`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <MurderDeathCat>b__0(parâmetros: 0)`

### `DeathCatController+<>c__DisplayClass98_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public follower`
- `public waiting`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <DropFollower>b__0(parâmetros: 0)`

### `DeathCatController+<DeathCatBigTransformIE>d__90`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <i>5__3`
- `private <time>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DeathCatController+<DeathCatCloneTransformIE>d__86`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DeathCatController+<DeathCatKilledIE>d__93`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`
- `private <>8__2`
- `private <choice>5__4`
- `private <Follower>5__2`
- `private <g>5__3`
- `private <i>5__5`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DeathCatController+<DelayCallback>d__87`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public callback`
- `public delay`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DeathCatController+<DoSlowMo>d__96`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DeathCatController+<DropFollower>d__98`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`
- `public follower`
- `public index`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`


## planting

Termos: `plant`, `seed`, `farm`, `crop`, `plot`, `soil`, `fertil`, `harvest`, `water`, `sow`

### `AnimalInteractionModel`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static AreYouSureCommands(parâmetros: 0)`
- `public static AreYouSureNo(parâmetros: 0)`
- `public static AreYouSureYes(parâmetros: 0)`
- `public static Ascend(parâmetros: 0)`
- `public static Calm(parâmetros: 0)`
- `public static Clean(parâmetros: 0)`
- `public static EatSomething(parâmetros: 1)`
- `public static FeedBeetroot(parâmetros: 1)`
- `public static FeedBerry(parâmetros: 1)`
- `public static FeedCauliflower(parâmetros: 1)`
- `public static FeedChilli(parâmetros: 1)`
- `public static FeedFish(parâmetros: 1)`
- `public static FeedFishBig(parâmetros: 1)`
- `public static FeedFishBlowfish(parâmetros: 1)`
- `public static FeedFishCatfish(parâmetros: 1)`
- `public static FeedFishCod(parâmetros: 1)`
- `public static FeedFishCrab(parâmetros: 1)`
- `public static FeedFishLobster(parâmetros: 1)`
- `public static FeedFishOctopus(parâmetros: 1)`
- `public static FeedFishPike(parâmetros: 1)`
- `public static FeedFishSmall(parâmetros: 1)`
- `public static FeedFishSquid(parâmetros: 1)`
- `public static FeedFishSwordfish(parâmetros: 1)`
- `public static FeedFlowerRed(parâmetros: 1)`
- `public static FeedFollowerMeat(parâmetros: 1)`
- `public static FeedGrapes(parâmetros: 1)`
- `public static FeedGrass(parâmetros: 1)`
- `public static FeedHops(parâmetros: 1)`
- `public static FeedMeat(parâmetros: 1)`
- `public static FeedMeatMorsel(parâmetros: 1)`
- `public static FeedMushroom(parâmetros: 1)`
- `public static FeedPoop(parâmetros: 1)`
- `public static FeedPumpkin(parâmetros: 1)`
- `public static FeedYolk(parâmetros: 1)`
- `public static FollowPlayer(parâmetros: 0)`
- `public static Harvest(parâmetros: 0)`
- `public static Heal(parâmetros: 1)`
- `public static Interact(parâmetros: 0)`
- `public static Kill(parâmetros: 0)`
- `public static MilkAnimal(parâmetros: 0)`
- `public static StopFollowingPlayer(parâmetros: 0)`

### `AnimalInteractionModel+HarvestItem`

Assembly: `Assembly-CSharp.dll`  
Base: `AnimalInteractionModel+AnimalCommandItem`  
Modificadores: `private`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetDescription(parâmetros: 1)`
- `public virtual GetLockedDescription(parâmetros: 1)`
- `public virtual GetTitle(parâmetros: 1)`
- `public virtual IsAvailable(parâmetros: 1)`

### `AreaBurnTick`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public areaAffectsOwner`
- `private attackFlags`
- `public burnDuration`
- `private burnedEnemies`
- `public burnOwnerForDuration`
- `public canDamage`
- `private damageColliderEvents`
- `public ignoreOtherAreaBurnTick`
- `private isCollisionBased`
- `private ownerHealth`
- `public setActiveOnInitialize`
- `private team`
- `public tickDamage`
- `public tickIntervalPerEnemy`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public Cleanup(parâmetros: 0)`
- `public DisableDamage(parâmetros: 0)`
- `public EnableDamage(parâmetros: 4)`
- `public Initialize(parâmetros: 0)`
- `private ProcessDamageTick(parâmetros: 1)`
- `private RemoveBurn(parâmetros: 1)`
- `public SetOwner(parâmetros: 1)`
- `private TryAttackTarget(parâmetros: 1)`
- `private TryBurnTarget(parâmetros: 1)`
- `private TryDealDamage(parâmetros: 1)`

### `ArrowLightningBeam`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private attackFlags`
- `public static Beams`
- `private disableCollision`
- `private duration`
- `private lineRenderer`
- `private static loadedAddressableAssets`
- `private static loadedBeamFire`
- `private static loadedBeamLightning`
- `private Origin`
- `private parentHealth`
- `private polygonCollider`
- `private signpostDuration`
- `private signpostWidth`
- `private startWidthAtZero`
- `private team`
- `private width`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <Configure>b__21_0(parâmetros: 0)`
- `private <Configure>b__21_1(parâmetros: 0)`
- `private <Configure>b__21_5(parâmetros: 0)`
- `public static ClearBeams(parâmetros: 0)`
- `public Configure(parâmetros: 0)`
- `private static ConvertPositions(parâmetros: 2)`
- `public static CreateBeam(parâmetros: 13)`
- `private static CreateBeam(parâmetros: 14)`
- `public static CreateBeamFire(parâmetros: 12)`
- `public ForceStop(parâmetros: 1)`
- `public virtual GetOwner(parâmetros: 0)`
- `private IsOwner(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `private OnTriggerStay2D(parâmetros: 1)`
- `public virtual SetOwner(parâmetros: 1)`
- `public UpdatePositions(parâmetros: 1)`
- `private WaitForSeconds(parâmetros: 2)`

### `BiomeConstants`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private amp`
- `public amplifyPostEffect`
- `public BlackHeartDamageIcon`
- `public blackSoulPrefab`
- `public BlockImpact`
- `public BlockImpactElectric`
- `public BlockImpactShield`
- `public BloodImpactPrefab`
- `public BloodSplatterGround`
- `private BloodSplatterGroundParticlesInitSize`
- `public bloom`
- `public burnAllSequenceData`
- `private burnVFX`
- `public charmAllSequenceData`
- `public chromaticAbberration`
- `public ChromaticAberrationDefaultValue`
- `public ColorBlindLUT`
- `public ConfettiVFX`
- `private coOpSpawnScreenEffect`
- `public craterVFX`
- `public DamageTextIcon`
- `public dawnColor`
- `public dayColor`
- `public DeadBodyExplodeVFX`
- `public defaultScale`
- `public depthoffield`
- `public DepthOfFieldDefaultLength`
- `private depthOfFieldRoutine`
- `public desaturateStencil`
- `public DisplacementPrefab`
- `public DungeonChallengeRatoo`
- `public duskColor`
- `private dustCloudParticles`
- `private dustCloudParticlesInitLifetime`
- `private dustCloudParticlesInitSize`
- `private DustCloudParticlesParams`
- `public EmitGroundSmashVFX`
- `private EmitGroundSmashVFXInitSize`
- `private emitParams`
- `public EmitRotRubbleHitFX`
- `public freezeAllSequenceData`
- `public freezeTimeSequenceData`
- `public interactionSmokeVFX`
- `private lastPlayerPosition`
- `public PlayerHitCritical`
- `public PlayerHitImpactPrefabDown`
- `public PlayerHitImpactPrefabDownRight`
- `public PlayerHitImpactPrefabUp`
- `public PlayerHitImpactPrefab_Ice`
- `public PlayerHitImpactPrefab_Poison`
- `public steppingInWaterParticles`
- `public UIDisplayCoop`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private BiomeGenerator_OnBiomeChangeRoom(parâmetros: 0)`
- `public BurnAllEnemies(parâmetros: 2)`
- `public CharmAllEnemies(parâmetros: 0)`
- `private ChromaticAbberationRoutine(parâmetros: 3)`
- `public ChromaticAbberationTween(parâmetros: 3)`
- `public CoOpScreenEffect(parâmetros: 0)`
- `public CreateBossPools(parâmetros: 0)`
- `public CreatePools(parâmetros: 0)`
- `private DelayedCallback(parâmetros: 2)`
- `private DepthOfFieldRoutine(parâmetros: 3)`
- `public DepthOfFieldTween(parâmetros: 5)`
- `public DesaturationStencil(parâmetros: 5)`
- `private DesaturationStencilRoutine(parâmetros: 5)`
- `public DesaturationStencilTween(parâmetros: 5)`
- `public DisableIndicators(parâmetros: 0)`
- `public EmitBlockElectricImpact(parâmetros: 4)`
- `public EmitBlockImpact(parâmetros: 4)`
- `public EmitBloodDieEffect(parâmetros: 3)`
- `public EmitBloodImpact(parâmetros: 5)`
- `public EmitBloodSplatter(parâmetros: 3)`
- `public EmitBloodSplatterGroundParticles(parâmetros: 5)`
- `public EmitBurnVFX(parâmetros: 1)`
- `public EmitConfettiVFX(parâmetros: 1)`
- `public EmitDeadBodyExplodeVFX(parâmetros: 1)`
- `public EmitDisplacementEffect(parâmetros: 1)`
- `public EmitDisplacementEffectScale(parâmetros: 2)`
- `public EmitDustCloudParticles(parâmetros: 4)`
- `public EmitFootprintsParticles(parâmetros: 3)`
- `public EmitGhostTwirlAttack(parâmetros: 2)`
- `public EmitGroundSmashVFXParticles(parâmetros: 2)`
- `public EmitHammerEffects(parâmetros: 3)`
- `public EmitHammerEffects(parâmetros: 7)`
- `public EmitHammerEffectsInstantiated(parâmetros: 8)`
- `public EmitHeartPickUpVFX(parâmetros: 5)`
- `public EmitHitFX_BlockedRedSmall(parâmetros: 3)`
- `public EmitHitImpactEffect(parâmetros: 3)`
- `public EmitHitVFX(parâmetros: 3)`
- `public EmitHitVFXSoul(parâmetros: 2)`
- `public EmitLightningStrike(parâmetros: 1)`
- `public EmitSmokeInteractionVFX(parâmetros: 2)`
- `public EmitSmokeInteractionVFXForDuration(parâmetros: 4)`
- `public EmitSteppingInWaterParticles(parâmetros: 2)`
- `public FreezeAllEnemies(parâmetros: 1)`
- `public FreezeAllEnemiesInstant(parâmetros: 1)`
- `public FreezeTime(parâmetros: 0)`
- `public PlayerEmitHitCriticalImpactEffect(parâmetros: 5)`
- `public PlayerEmitHitImpactEffect(parâmetros: 7)`
- `public ShakeCamera(parâmetros: 0)`
- `private SmokeInteractionVFXRoutine(parâmetros: 4)`

### `BuildingShrine+<EndUpgradeRoutine>d__61`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BuildPlotPlacer`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public static BuildPlotPlacers`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`

### `BuildSitePlot`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public Bounds`
- `public static BuildSitePlots`
- `private cBuildSmokeRoutine`
- `public CentrePosition`
- `public Interaction`
- `private particleSystems`
- `public PlacementSquare`
- `public RotatedObject`
- `private SmokeObject`
- `public SmokePrefab`
- `public Structure`
- `public Worshippers`
- `private _StructureInfo`
- `public _uiProgressIndicator`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <UpdateBar>b__25_0(parâmetros: 0)`
- `private AutoBuild(parâmetros: 0)`
- `private BuildSmokeRoutine(parâmetros: 0)`
- `private CheckTutorialRoutine(parâmetros: 0)`
- `public virtual special-name get_StructureBrain(parâmetros: 0)`
- `public special-name get_StructureInfo(parâmetros: 0)`
- `private OnBrainAssigned(parâmetros: 0)`
- `private OnBuildProgressChanged(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnDrawGizmos(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public virtual special-name set_StructureBrain(parâmetros: 1)`
- `private SpawnTiles(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `public static StructureOfTypeUnderConstruction(parâmetros: 1)`
- `public UpdateBar(parâmetros: 0)`

### `BuildSitePlot+<>c`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public static readonly <>9`
- `public static <>9__23_0`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `internal <CheckTutorialRoutine>b__23_0(parâmetros: 0)`

### `BuildSitePlot+<AutoBuild>d__22`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BuildSitePlot+<BuildSmokeRoutine>d__29`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BuildSitePlot+<CheckTutorialRoutine>d__23`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BuildSitePlotProgressUI`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public static BuildSiteProgressUI`
- `private camera`
- `private canvas`
- `public canvasGroup`
- `private cFadeOutRoutine`
- `public image`
- `public Offset`
- `private Scale`
- `private ScaleSpeed`
- `private TargetScale`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private FadeOutRoutine(parâmetros: 0)`
- `private FixedUpdate(parâmetros: 0)`
- `public Hide(parâmetros: 0)`
- `public static HideAll(parâmetros: 0)`
- `private LateUpdate(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public SetPosition(parâmetros: 1)`
- `public Show(parâmetros: 0)`
- `public UpdateProgress(parâmetros: 1)`

### `BuildSitePlotProgressUI+<FadeOutRoutine>d__14`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <Duration>5__3`
- `private <Progress>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `BuildSitePlotProject`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public Bounds`
- `public static BuildSitePlots`
- `private cBuildSmokeRoutine`
- `public CentrePosition`
- `public Interaction`
- `private particleSystems`
- `public PlacementSquare`
- `public RotatedObject`
- `private SmokeObject`
- `public SmokePrefab`
- `public Structure`
- `public Worshippers`
- `private _StructureInfo`
- `private _uiProgressIndicator`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <UpdateBar>b__23_0(parâmetros: 0)`
- `private BuildSmokeRoutine(parâmetros: 0)`
- `public virtual special-name get_StructureBrain(parâmetros: 0)`
- `public special-name get_StructureInfo(parâmetros: 0)`
- `private OnBrainAssigned(parâmetros: 0)`
- `private OnBuildProgressChanged(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public virtual special-name set_StructureBrain(parâmetros: 1)`
- `private SpawnTiles(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `public static StructureOfTypeUnderConstruction(parâmetros: 1)`
- `private UpdateBar(parâmetros: 0)`

### `BuildSitePlotProject+<BuildSmokeRoutine>d__27`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CheatConsole`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public static AllBuildingsUnlocked`
- `public static AllMapNodesAttainable`
- `private autoCompleteItems`
- `public autoCompleteItemText`
- `public backgroundText`
- `public static BleatKillAll`
- `public static BuildingsFree`
- `public Cheats`
- `private CheatsKey`
- `public static CurrentPhase`
- `public static DemoBeginTime`
- `public static const DEMO_ATTRACT_MODE_TIMER`
- `public static const DEMO_HOLD_TO_RESET_TIMER`
- `public static const DEMO_INACTIVE_TIMER`
- `public static const DEMO_MAX_TIMER`
- `public static DoOverrideDungeonSeed`
- `public static FaithType`
- `public static ForceAutoAttractMode`
- `public static ForceBaal`
- `public static ForceBlessEnabled`
- `public static ForcedCustomObjective`
- `public static ForcedFollowerCursedState`
- `public static ForcedItem`
- `public static ForcedMiniBossIndex`
- `public static ForcedObjective`
- `public static ForcedRitualObjective`
- `public static ForceRatoo`
- `public static ForceRoom`
- `public static ForceRoomPath`
- `public static ForceSmoochEnabled`
- `public static ForceSpiderMiniBoss`
- `private static GrassBits`
- `private static GrassTufts`
- `private static HideUIObject`
- `public static HidingUI`
- `public static Instance`
- `private lastCheat`
- `private static LastKeyPressTime`
- `public static MAJOR_DLC_DISABLED`
- `public static OnHideUI`
- `public static OverrideDungeonSeed`
- `private static playerHidden`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private static AddHeart(parâmetros: 1)`
- `private static AddReturnToBlacksmithQuest(parâmetros: 0)`
- `private static AddReturnToDecoQuest(parâmetros: 0)`
- `private static AddReturnToFlockadeQuest(parâmetros: 0)`
- `private static AddReturnToGraveyardQuest(parâmetros: 0)`
- `private static AddReturnToRancherQuest(parâmetros: 0)`
- `private static AddReturnToTarotQuest(parâmetros: 0)`
- `private static AddTraitToAllFollowers(parâmetros: 1)`
- `private static AddTraitToClosestFollower(parâmetros: 1)`
- `private static AllBuildingsFree(parâmetros: 0)`
- `private static AllCurses(parâmetros: 0)`
- `private static AllTrinkets(parâmetros: 0)`
- `private static BlueHearts(parâmetros: 0)`
- `private static BossNodes(parâmetros: 0)`
- `private static BossRoom(parâmetros: 2)`
- `private static BuildAll(parâmetros: 0)`
- `private Cancel(parâmetros: 0)`
- `private CheatAccepted(parâmetros: 0)`
- `private static ClearRubble(parâmetros: 0)`
- `private static ClearWeed(parâmetros: 0)`
- `private static CombatNodes(parâmetros: 0)`
- `private static CompleteCurrentObjectives(parâmetros: 0)`
- `private static CompleteQuestGroupExcept(parâmetros: 2)`
- `private static CreateFollower(parâmetros: 3)`
- `private static CreateSnowmanFollower(parâmetros: 1)`
- `private static CustomObjective_Complete(parâmetros: 0)`
- `private static CustomObjective_Create(parâmetros: 0)`
- `private static Damage(parâmetros: 0)`
- `private static Damage5(parâmetros: 0)`
- `private static DebugInfo(parâmetros: 0)`
- `private static Die(parâmetros: 0)`
- `private static Die2(parâmetros: 0)`
- `private static Die3(parâmetros: 0)`
- `public DisplayText(parâmetros: 2)`
- `private static Down(parâmetros: 0)`
- `private static Egg(parâmetros: 0)`
- `private static EmptyFurnaceFuel(parâmetros: 0)`
- `private static EnableBlackSouls(parâmetros: 0)`
- `private static FollowerDebug(parâmetros: 0)`
- `private static FollowerToken(parâmetros: 0)`
- `private static FollowerTokens(parâmetros: 0)`
- `private static GetPossibleQuestFollowers(parâmetros: 0)`
- `private static KillFollowers(parâmetros: 0)`
- `private static KillRandomFollower(parâmetros: 0)`
- `private static KillRotFollower(parâmetros: 0)`

### `ChurchFollowerManager`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public Altar`
- `public AltarPosition`
- `public ColorGradient`
- `public devotionCounterOverlay`
- `public DoorPosition`
- `public DrinkTable`
- `public FarmMud`
- `public FeastTable`
- `public FireOverlay`
- `public FirePit`
- `public GodRays`
- `public Goop`
- `public static Instance`
- `public Light`
- `public Mushrooms`
- `public NormalLightingVolume`
- `public PortalEffect`
- `public RanchableAnimal`
- `private randomNumber`
- `public RedLightingVolume`
- `public RedOverlay`
- `public Ring`
- `public RitualCameraPosition`
- `public RitualCenterPosition`
- `public RitualEffect`
- `public RitualOverlay`
- `public SacrificeOverlay`
- `public SacrificeTentacles`
- `public SermonEffect`
- `public SermonOverlay`
- `public Snow`
- `public Sparkles`
- `private studySlots`
- `public WatchSermonPosition`
- `public Water`
- `private _audienceMemberBrainIDs`
- `private _audiencePositions`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <EndFireOverlay>b__44_0(parâmetros: 0)`
- `public AddBrainToAudience(parâmetros: 1)`
- `private Awake(parâmetros: 0)`
- `public ClearAudienceBrains(parâmetros: 0)`
- `private DisableAllEffects(parâmetros: 0)`
- `public DisableAllOverlays(parâmetros: 0)`
- `public DoSacrificeRoutine(parâmetros: 3)`
- `private EffectComplete(parâmetros: 1)`
- `public EndFireOverlay(parâmetros: 0)`
- `public EndRitualOverlay(parâmetros: 0)`
- `public EndSermonEffect(parâmetros: 0)`
- `public EndSermonEffectClean(parâmetros: 0)`
- `public EndSermonOverlay(parâmetros: 0)`
- `public ExitAllFollowers(parâmetros: 0)`
- `public GetAudienceMemberPosition(parâmetros: 1)`
- `public GetCirclePosition(parâmetros: 1)`
- `public GetClosestSlotIndex(parâmetros: 1)`
- `public GetSlotPosition(parâmetros: 1)`
- `public special-name get_StudySlots(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OverlayComplete(parâmetros: 1)`
- `public PlayEffect(parâmetros: 2)`
- `public PlayOverlay(parâmetros: 4)`
- `public PlayPortalEffect(parâmetros: 0)`
- `public PlaySacrificePortalEffect(parâmetros: 0)`
- `private PortalEffectComplete(parâmetros: 1)`
- `public RemoveBrainFromAudience(parâmetros: 1)`
- `public SetOverlayCanvasOrder(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `public StartFireOverlay(parâmetros: 0)`
- `public StartRitualOverlay(parâmetros: 0)`
- `public StartSermonEffect(parâmetros: 0)`
- `public StartSermonEffectClean(parâmetros: 0)`
- `public StartSermonOverlay(parâmetros: 0)`
- `public StopPortalEffect(parâmetros: 0)`
- `public StopSacrificePortalEffect(parâmetros: 0)`
- `public UpdateChurch(parâmetros: 0)`

### `CoopManager+<>c__DisplayClass41_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public playerFarming`
- `public prefix`
- `public suffix`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <KnockOutPlayer>b__0(parâmetros: 0)`

### `CoopManager+<>c__DisplayClass42_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public playerFarming`
- `public wakeUpHealth`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <WakeKnockedOutPlayer>b__0(parâmetros: 0)`

### `CoopManager+<>c__DisplayClass48_1`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public CS$<>8__locals1`
- `public playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <SpawnCoopPlayer>b__1(parâmetros: 0)`
- `internal <SpawnCoopPlayer>b__2(parâmetros: 0)`

### `CoopManager+<>c__DisplayClass57_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public <>9__3`
- `public <>9__4`
- `public <>9__5`
- `public <>9__6`
- `public playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <CoopSpawnEffects>b__2(parâmetros: 0)`
- `internal <CoopSpawnEffects>b__3(parâmetros: 0)`
- `internal <CoopSpawnEffects>b__4(parâmetros: 0)`
- `internal <CoopSpawnEffects>b__5(parâmetros: 0)`
- `internal <CoopSpawnEffects>b__6(parâmetros: 0)`

### `CoopManager+<>c__DisplayClass59_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public <>9__2`
- `public <>9__3`
- `public delayAnimationTimeMultiplier`
- `public pauseTime`
- `public playerFarming`
- `public playerWhoIsReviving`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <ReviveSpawnEffects>b__0(parâmetros: 0)`
- `internal <ReviveSpawnEffects>b__1(parâmetros: 0)`
- `internal <ReviveSpawnEffects>b__2(parâmetros: 0)`
- `internal <ReviveSpawnEffects>b__3(parâmetros: 0)`

### `CoopManager+<AnimateRemoveCoopPlayer>d__74`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public disengagePlayer`
- `public playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CoopManager+<GiveTarotCardsSequance>d__49`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `public animationCallback`
- `public playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `CoopManager+<WaitUntilPlayerIsInitialised>d__52`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public callback`
- `public playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `COTLMultiplayerExpansion.Patches`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Campos relevantes:
- `private static const AutoRemoveSuppressSeconds`
- `private static const BoostedWakeHealthThreshold`
- `private static const DelayedReviveRespawnInitialDelay`
- `private static const DelayedReviveRespawnMaxDuration`
- `private static const DelayedReviveRespawnPollInterval`
- `private static const PostReviveRaceGuardPollInterval`
- `private static const PostReviveRaceGuardSeconds`
- `private static const SacrificialReviveWindowSeconds`
- `private static readonly SpawnOffsets`
- `private static _autoRemoveSuppressedUntil`
- `private static _autoRespawnRoutineRunning`
- `private static readonly _cachedHaloSprites`
- `private static readonly _cachedHaloSR`
- `private static _cachedHealthReflectionType`
- `private static readonly _cachedSprites`
- `private static readonly _cachedTextImages`
- `private static readonly _clearRubbleActivatingPlayersField`
- `private static readonly _clearRubbleButtonDownField`
- `private static readonly _coopIndicatorAnimateOnDamagedField`
- `private static _delayedRespawnAfterReviveQueued`
- `private static readonly _desiredExtraSlots`
- `private static readonly _digitBitmaps`
- `private static _dungeonIntroProtectUntil`
- `private static _dungeonRoomStabilizeRunning`
- `private static readonly _extraHeartBars`
- `private static _faithAmmoDumped`
- `private static readonly _faithAmmoUpdateBar`
- `private static readonly _haloLogged`
- `private static readonly _haloSpriteNames`
- `private static _healthClearAllStasisEffectsMethod`
- `private static _healthIgnoreProjectilesField`
- `private static _healthIgnoreProjectilesProperty`
- `private static _healthInvincibleField`
- `private static _healthMaxHpField`
- `private static _healthMaxHpProperty`
- `private static _healthTotalHpField`
- `private static _healthTotalHpProperty`
- `private static _healthUntouchableField`
- `private static readonly _hudHeartsClearHealthEvents`
- `private static _lastLoggedDungeonRoomPath`
- `private static _nextControllerHealHeartbeatAt`
- `private static readonly _pendingSpawnSlots`
- `private static readonly _playerControllerImmuneToProjectilesTimerField`
- `private static readonly _playerControllerInvincibleTimerField`
- `private static readonly _playerControllerUntouchableTimerField`
- `private static readonly _playerControllerUntouchableTimerFlashField`
- `private static readonly _podiumOwnerSlotByInstanceId`
- `private static readonly _postReviveHardResetSlots`
- `private static _removingPlayer`
- `private static _savedExtraSlotCount`
- `private static readonly _templeAltarCoopPlayerFrozenField`
- `private static readonly _twoPlayerListScopes`
- `private static readonly _warnedOrphanSlotObjects`

Métodos relevantes:
- `public static AddPlayerFromMenu(parâmetros: 0)`
- `private static AggressiveControllerOwnershipHeartbeat(parâmetros: 1)`
- `private static AnyNonLambPlayerNeedsWakeRecovery(parâmetros: 0)`
- `private static AutoRespawnMissingSlotsRoutine(parâmetros: 2)`
- `private static BeginTwoPlayerListScope(parâmetros: 1)`
- `public static CoopAssign_OnShowStarted(parâmetros: 1)`
- `public static CoopIndicatorIcon_AnimateDamageOnIcons_Prefix(parâmetros: 1)`
- `public static CoopManager_Awake(parâmetros: 0)`
- `public static CoopManager_ResetMainPlayerOnConversationEnd_Postfix(parâmetros: 2)`
- `public static CoopManager_Start_Postfix(parâmetros: 0)`
- `public static CoopManager_Start_Postfix_Inner(parâmetros: 0)`
- `public static CoopManager_WakeAllKnockedOutPlayersWithHealth_Postfix(parâmetros: 1)`
- `public static CoopManager_WakeAllKnockedOutPlayers_Postfix(parâmetros: 0)`
- `public static CoopManager_WakeKnockedOutPlayer_Postfix(parâmetros: 3)`
- `private static DeferredEnsurePodiumOwner(parâmetros: 2)`
- `private static DeferredPositionAllPlayers(parâmetros: 3)`
- `private static EndTwoPlayerListScope(parâmetros: 0)`
- `private static EnforceKeyboardOwnership(parâmetros: 0)`
- `private static EnsureAllExtraPlayersUnlocked(parâmetros: 1)`
- `private static EnsureAllPlayersAwake(parâmetros: 1)`
- `private static EnsurePlayerAwakeAfterRespawn(parâmetros: 2)`
- `private static EnsurePlayerClearRubbleCapacity(parâmetros: 2)`
- `private static EnsurePlayerWorkButtonCapacity(parâmetros: 2)`
- `private static EnsurePodiumCloneOwner(parâmetros: 4)`
- `private static FindActivePlayerBySlot(parâmetros: 1)`
- `private static FindJoystickOwnerSlot(parâmetros: 1)`
- `public static FishingTwoPlayerCount_Transpiler(parâmetros: 1)`
- `public static FishingTwoPlayerScope_Finalizer(parâmetros: 1)`
- `public static FishingTwoPlayerScope_Prefix(parâmetros: 0)`
- `private static GetActiveExtraSlotsForPodiums(parâmetros: 0)`
- `public static GetClearRubblePlayerIndex(parâmetros: 2)`
- `private static GetMissingSpawnableExtraSlots(parâmetros: 0)`
- `private static GetPlayerListIndex(parâmetros: 1)`
- `private static HasExtraTemplePlayers(parâmetros: 0)`
- `private static HasLockedExtraTemplePlayer(parâmetros: 0)`
- `public static HUDActiveTrinketsCoOp_OnRomanNumeralSettingChanged_Prefix(parâmetros: 2)`
- `public static HUDActiveTrinketsCoOp_OnTrinketsChanged_Prefix(parâmetros: 2)`
- `public static InteractionFishing_BlockExtraPlayers_Prefix(parâmetros: 1)`
- `private static IsExtraTemplePlayer(parâmetros: 1)`
- `private static IsLiveFaithAmmoForOwner(parâmetros: 1)`
- `private static IsSlotExpectedToKeepJoystick(parâmetros: 2)`
- `private static IsTempleSinOrConversationFlowActive(parâmetros: 0)`
- `private static MarkDesiredExtraSlot(parâmetros: 2)`
- `public static OnControllerConnected(parâmetros: 1)`
- `public static OnCoopButtonPressed(parâmetros: 1)`
- `public static PlayerClearRubblePlayerIndex_Transpiler(parâmetros: 1)`
- `public static PlayerClearRubble_DoBuildMoveNext_Prefix(parâmetros: 1)`
- `public static PlayerClearRubble_DoBuild_Prefix(parâmetros: 2)`
- `public static PlayerClearRubble_Finalizer(parâmetros: 2)`
- `public static PlayerClearRubble_OnInteract_Prefix(parâmetros: 2)`
- `public static PlayerClearRubble_Update_Prefix(parâmetros: 1)`
- `public static PlayerFarming_OnEnable_Prefix(parâmetros: 1)`
- `public static PlayerFarming_Update_Camera(parâmetros: 1)`
- `public static PlayerWork_Finalizer(parâmetros: 2)`
- `public static PlayerWork_MoveNext_Prefix(parâmetros: 1)`
- `public static PlayerWork_OnInteract_Prefix(parâmetros: 2)`
- `public static PlayerWork_Update_Prefix(parâmetros: 1)`
- `public static PositionAllPlayers_Prefix(parâmetros: 2)`
- `private static PruneClearRubbleActivatingPlayers(parâmetros: 1)`
- `private static PrunePendingSpawnSlots(parâmetros: 0)`
- `private static PrunePlayerWorkActivatingPlayers(parâmetros: 1)`
- `private static RecoverClearRubblePlayer(parâmetros: 1)`
- `private static RecoverPlayerWorkPlayer(parâmetros: 1)`
- `private static RecoverTeleporterPlayerState(parâmetros: 1)`
- `public static RefreshCoopPlayerRewired(parâmetros: 0)`
- `public static RefreshCoopText(parâmetros: 1)`
- `private static RefreshDesiredExtraSlotsFromActivePlayers(parâmetros: 0)`
- `public static RefreshPlayersCount_Postfix(parâmetros: 0)`
- `private static RelaxPodiumAffinityFor3PlusPlayers(parâmetros: 1)`
- `private static ReleaseTempleExtraPlayers(parâmetros: 1)`
- `public static RemovePlayerFromMenu(parâmetros: 0)`
- `private static ResolveClearRubblePlayerFromStateMachine(parâmetros: 1)`
- `private static ResolveCoroutineOwner(parâmetros: 1)`
- `private static ResolveCoroutinePlayer(parâmetros: 1)`
- `private static ResolveTeleporterSlot(parâmetros: 1)`
- `private static RespawnExtraSlots(parâmetros: 1)`
- `private static ShouldUseCoopSafeSinOnboarding(parâmetros: 0)`
- `private static SlotHasJoystick(parâmetros: 1)`
- `private static SnapSpawnedPlayerToAwakeIdle(parâmetros: 2)`
- `public static SpawnCoopPlayer_Postfix(parâmetros: 1)`

### `COTLMultiplayerExpansion.Patches+<>c__DisplayClass222_0`

Assembly: `COTLMP - Multiplayer Expansion.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <NormalizeTemplePresentation>b__0(parâmetros: 0)`

### `Crop`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public a`
- `private animator`
- `private CropInfo`
- `public static Crops`
- `private delay`
- `private health`
- `public image`
- `private progress`
- `public Reserved`
- `private rotateSpeedY`
- `private rotateY`
- `public sprites`
- `public WorkCompleted`
- `private WorkRequired`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public DoWork(parâmetros: 1)`
- `private special-name get_Progress(parâmetros: 0)`
- `private onDestroy(parâmetros: 0)`
- `private OnDie(parâmetros: 5)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnTriggerEnter2D(parâmetros: 1)`
- `private OnTriggerExit2D(parâmetros: 1)`
- `public SetImage(parâmetros: 0)`
- `private special-name set_Progress(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `CropController`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public BumperCropObject`
- `public CropGrowerIcon`
- `public CropStates`
- `public GrowRateIcons`
- `public growth`
- `public SeedType`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public static CropGrowthTimes(parâmetros: 1)`
- `public static CropStatesForSeedType(parâmetros: 1)`
- `public static GetHarvestsPerSeedRange(parâmetros: 1)`
- `public Harvest(parâmetros: 0)`
- `public HideAll(parâmetros: 0)`
- `public SetCropGrowerIcons(parâmetros: 1)`
- `public SetCropImage(parâmetros: 3)`
- `public SetGrowRateIcons(parâmetros: 1)`

### `CurrentCurse`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Background`
- `private Curse`
- `private icon`
- `private Level`
- `private LevelText`
- `public playerFarming`
- `public scaleMultiplier`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private HighlightCurse(parâmetros: 2)`
- `public Init(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnRomanNumeralSettingChanged(parâmetros: 1)`
- `private SetCurse(parâmetros: 3)`

### `CurrentRelic`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Background`
- `private barController`
- `private buttonPrompt`
- `private cacheRelic`
- `private chargedRelicCG`
- `public fragileIcon`
- `public icon`
- `public iconOutline`
- `private iconStartingPos`
- `private playedChargedSFX`
- `public playerFarming`
- `public relic`
- `private requiresItemIcon`
- `private requiresItemIconStartPos`
- `private storedScale`
- `private SubIcon`
- `private SubIconCanvasGroup`
- `private SubIconOutline`
- `public transition`
- `public unchargedIcon`
- `private unchargedRelicCG`
- `private _cantUseRelics`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <OnRelicCantUse>b__23_0(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `public Init(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `public OnEnable(parâmetros: 0)`
- `private OnRelicCantUse(parâmetros: 2)`
- `private OnRelicChargeModified(parâmetros: 2)`
- `private OnRelicConsumed(parâmetros: 2)`
- `private SetRelic(parâmetros: 2)`
- `private SetRelic(parâmetros: 3)`
- `private SetSubIcon(parâmetros: 2)`
- `private UpdateFragileIcon(parâmetros: 2)`

### `CurrentWeapon`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Background`
- `private icon`
- `private Level`
- `private LevelText`
- `public playerFarming`
- `private playing`
- `private scaleMultiplier`
- `private Weapon`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private Highlighting(parâmetros: 0)`
- `private HighlightWeapon(parâmetros: 2)`
- `public Init(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `public OnEnable(parâmetros: 0)`
- `private OnRomanNumeralSettingChanged(parâmetros: 1)`
- `private SetWeapon(parâmetros: 3)`

### `DataManager`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public AssignedFollowersOutfits`
- `public CanReadMinds`
- `public ChoreXPLevel_Coop`
- `public ChoreXP_Coop`
- `public ChoreXP_Coop_Temp_Gained`
- `public CompletedMidasFollowerQuest`
- `public CompletedQuestFollowerIDs`
- `public COOP_PLAYER_BLACK_HEARTS`
- `public COOP_PLAYER_BLUE_HEARTS`
- `public COOP_PLAYER_FIRE_HEARTS`
- `public COOP_PLAYER_ICE_HEARTS`
- `public COOP_PLAYER_REMOVED_HEARTS`
- `public COOP_PLAYER_SPIRIT_HEARTS`
- `public COOP_PLAYER_SPIRIT_TOTAL_HEARTS`
- `public static CultistDLCSkins`
- `public static CultistDLCStructures`
- `public Cultist_DLC_Clothing`
- `public CurrentOnboardingFollowerID`
- `public CurrentOnboardingFollowerTerm`
- `public CurrentOnboardingFollowerType`
- `public CurrentPlayerUpgradeTreeTier`
- `public damnedConversation`
- `public damnedFightConversation`
- `public DaySinseLastMutatedFollower`
- `public DeathCatConversationLastRun`
- `public DepositedFollowerRewardsClaimed`
- `public DepositedFollowers`
- `public DepositFinalFollowerNPC`
- `public DepositFollowerTargetTraits`
- `public DessentingFollowerChoiceQuestionIndex`
- `public DifficultyReminded`
- `public DLC_Cultist_Pack`
- `public Doctrine_PlayerUpgrade_Level`
- `public Doctrine_PlayerUpgrade_XP`
- `public ExecutionerFollowerNoteGiverID`
- `public FirstFollowerRescue`
- `public FirstFollowerSpawnInteraction`
- `public FirstRotFollowerAilmentAvoided`
- `public FirstTimeFertilizing`
- `public FirstTimeSeedMarketplace`
- `public FollowerForSale`
- `public FollowerID`
- `public FollowerKnucklebonesMatch`
- `public FollowerOnboardedAutumnComing`
- `public FollowerOnboardedBlizzard`
- `public FollowerOnboardedFreezing`
- `public FollowerOnboardedOverheating`
- `public FollowerOnboardedRanchChoppingBlock`
- `public FollowerOnboardedTyphoon`
- `public FollowerOnboardedWinterAlmostHere`
- `public FollowerOnboardedWinterComing`
- `public FollowerOnboardedWinterHere`
- `public FollowerOnboardedWoolyShack`
- `public followerRecruitWaiting`
- `public Followers`
- `public FollowerShopUses`
- `public FollowerSkinsBlacklist`
- `public FollowerSkinsUnlocked`
- `public FollowersPlayedKnucklebonesToday`
- `public FollowersRecruitedInNodes`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public static ActivateCultistDLC(parâmetros: 0)`
- `public static ActivateHereticDLC(parâmetros: 0)`
- `public static ActivateMajorDLC(parâmetros: 0)`
- `public static ActivatePAXDLC(parâmetros: 0)`
- `public static ActivatePilgrimDLC(parâmetros: 0)`
- `public static ActivatePlushBonusDLC(parâmetros: 0)`
- `public static ActivatePrePurchaseDLC(parâmetros: 0)`
- `public static ActivateSinfulDLC(parâmetros: 0)`
- `public static ActivateSupportStreamer(parâmetros: 0)`
- `public static ActivateTwitchDrop1(parâmetros: 0)`
- `public static ActivateTwitchDrop10(parâmetros: 0)`
- `public static ActivateTwitchDrop11(parâmetros: 0)`
- `public static ActivateTwitchDrop12(parâmetros: 0)`
- `public static ActivateTwitchDrop13(parâmetros: 0)`
- `public static ActivateTwitchDrop14(parâmetros: 0)`
- `public static ActivateTwitchDrop15(parâmetros: 0)`
- `public static ActivateTwitchDrop16(parâmetros: 0)`
- `public static ActivateTwitchDrop17(parâmetros: 0)`
- `public static ActivateTwitchDrop18(parâmetros: 0)`
- `public static ActivateTwitchDrop19(parâmetros: 0)`
- `public static ActivateTwitchDrop2(parâmetros: 0)`
- `public static ActivateTwitchDrop20(parâmetros: 0)`
- `public static ActivateTwitchDrop3(parâmetros: 0)`
- `public static ActivateTwitchDrop4(parâmetros: 0)`
- `public static ActivateTwitchDrop5(parâmetros: 0)`
- `public static ActivateTwitchDrop6(parâmetros: 0)`
- `public static ActivateTwitchDrop7(parâmetros: 0)`
- `public static ActivateTwitchDrop8(parâmetros: 0)`
- `public static ActivateTwitchDrop9(parâmetros: 0)`
- `public AddCurse(parâmetros: 1)`
- `public AddDungeonLayer(parâmetros: 1)`
- `public AddEncounteredEnemy(parâmetros: 1)`
- `public AddEnemyKilled(parâmetros: 1)`
- `public AddKilledBoss(parâmetros: 1)`
- `public AddLegendaryWeaponToUnlockQueue(parâmetros: 1)`
- `public AddNewClothes(parâmetros: 1)`
- `public AddNewDungeonSeed(parâmetros: 1)`
- `public AddToCompletedQuestHistory(parâmetros: 1)`
- `public static DeactivateCultistDLC(parâmetros: 0)`
- `public static GetFollowerSkinUnlocked(parâmetros: 1)`
- `public GetItemSelectorCategory(parâmetros: 1)`
- `public GetRottingFollowers(parâmetros: 0)`
- `public special-name get_PlayerDamageDealt(parâmetros: 0)`
- `public special-name get_PlayerDamageReceived(parâmetros: 0)`
- `public special-name get_PLAYER_STARTING_HEALTH(parâmetros: 0)`
- `public HasDeathCatFollower(parâmetros: 0)`
- `public PlayerFoundTrinketsAdd(parâmetros: 2)`
- `public PlayerFoundTrinketsContains(parâmetros: 2)`
- `public PlayerRunTrinketsAdd(parâmetros: 2)`
- `public PlayerRunTrinketsContains(parâmetros: 2)`
- `public PlayerTrinketsRemove(parâmetros: 2)`
- `public static RemoveUnlockedFollowerSkin(parâmetros: 1)`
- `public static SetFollowerSkinUnlocked(parâmetros: 1)`
- `public special-name set_PlayerDamageDealt(parâmetros: 1)`
- `public special-name set_PlayerDamageReceived(parâmetros: 1)`
- `public static TryGetFollowerInfoByID(parâmetros: 2)`

### `DataManager+LocationSeedsData`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public Location`
- `public Seed`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`

### `DataManager+Variables`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const AssignedFollowersOutfits`
- `public static const BaalAndAymSpecialEncounterd`
- `public static const BaalNeedsRescue`
- `public static const BaalRescued`
- `public static const BeatenDeathCat`
- `public static const BeatenDungeon1`
- `public static const BeatenDungeon2`
- `public static const BeatenDungeon3`
- `public static const BeatenDungeon4`
- `public static const BeatenDungeon5`
- `public static const BeatenDungeon6`
- `public static const BeatenExecutioner`
- `public static const BeatenFirstMiniBoss`
- `public static const BeatenFourDungeons`
- `public static const BeatenOneDungeons`
- `public static const BeatenThreeDungeons`
- `public static const BeatenTwoDungeons`
- `public static const BeatenWitnessDungeon1`
- `public static const BeatenWitnessDungeon2`
- `public static const BeatenWitnessDungeon3`
- `public static const BeatenWitnessDungeon4`
- `public static const BeatenWolf`
- `public static const BeatenYngya`
- `public static const BirdConvo`
- `public static const BlacksmithShopFixed`
- `public static const BlacksmithSpokeAboutBrokenShop`
- `public static const BlizzardOfferedThisWinter`
- `public static const BlizzardOfferingsCompleted`
- `public static const BlizzardOfferingsGiven`
- `public static const CanBuildShrine`
- `public static const CanFindLeaderRelic`
- `public static const CanFindTarotCards`
- `public static const CanShowExecutionerRoom1`
- `public static const CanShowExecutionerRoom2`
- `public static const CanUnlockRelics`
- `public static const ChefShopDoublePrices`
- `public static const ChemachOnboardedSin`
- `public static const CompletedBlacksmithJobBoard`
- `public static const CompletedDecoJobBoard`
- `public static const CompletedFlockadeJobBoard`
- `public static const DepositFinalFollowerNPC`
- `public static const FirstFollowerRescue`
- `public static const FirstTimeSeedMarketplace`
- `public static const FollowerShopUses`
- `public static const GetFirstFollower`
- `public static const GivenFreeDungeonFollower`
- `public static const HaroConversationCompleted`
- `public static const OnboardedDepositFollowerNPC`
- `public static const OnboardedRotHelobFollowers`
- `public static const PlayerHasFollowers`
- `public static const PromoteFollowerExplained`
- `public static const RatauExplainsFollowers`
- `public static const SeedMarketPlacePostGame`
- `public static const ShowLoyaltyBars`

### `DeathCatController`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <DroppingFervour>k__BackingField`
- `private backgroundBreak1Animation`
- `private backgroundBreak2Animation`
- `private backgroundBreak3Animation`
- `private backgroundBreak4Animation`
- `public BChain1Spine`
- `public BChain2Spine`
- `public BChain3Spine`
- `public BChain4Spine`
- `private blackFade`
- `private breakAnimation`
- `private brokenAnimation`
- `private cagedFollowers`
- `private cages`
- `public Chain1Spine`
- `public Chain2Spine`
- `public Chain3Spine`
- `private chainedFollowers`
- `public conversation0`
- `public conversation0_B`
- `public conversation0_C`
- `public conversation1`
- `public conversation2`
- `public conversation3`
- `public conversation4`
- `public conversation5`
- `public conversation6_A`
- `public conversation6_B`
- `private static count`
- `private deathCatBig`
- `private deathCatClone`
- `private deathCatCloneCamera`
- `private deathCatLighting`
- `private distortionObject`
- `private eyeBones`
- `private eyes`
- `private eyesManager`
- `private fervourTimeDropInterval`
- `private followerChains`
- `private followerChainsParent`
- `private followerSpawn`
- `private followerToSpawn`
- `private static const MAX_FOLLOWERS`
- `private playerBehind`
- `private playerBehindTargetPosition`
- `private playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <DeathCatBigTransformIE>b__90_0(parâmetros: 0)`
- `private <DeathCatBigTransformIE>b__90_1(parâmetros: 0)`
- `private <DeathCatBigTransformIE>b__90_2(parâmetros: 0)`
- `private <DeathCatBigTransformIE>g__SpawnChainedFollower|90_3(parâmetros: 2)`
- `private <IKneelCallback>b__73_3(parâmetros: 0)`
- `private <OnSpineEvent>b__76_0(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `public DeathCatBigTransform(parâmetros: 0)`
- `private DeathCatBigTransformIE(parâmetros: 0)`
- `public DeathCatCloneTransform(parâmetros: 0)`
- `private DeathCatCloneTransformIE(parâmetros: 0)`
- `public DeathCatKilled(parâmetros: 0)`
- `private DeathCatKilledIE(parâmetros: 0)`
- `private DelayCallback(parâmetros: 2)`
- `private DoSlowMo(parâmetros: 0)`
- `private DropFollower(parâmetros: 2)`
- `private GetFollowerPosition(parâmetros: 1)`
- `public special-name get_DroppingFervour(parâmetros: 0)`
- `private Guardian1_OnDie(parâmetros: 5)`
- `private IKneelCallback(parâmetros: 0)`
- `private InitializeFollowers(parâmetros: 0)`
- `public InitPlayerWalking(parâmetros: 0)`
- `private IntroIE(parâmetros: 0)`
- `public KneelCallback(parâmetros: 0)`
- `private LateUpdate(parâmetros: 0)`
- `private MurderDeathCat(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnLanguageChanged(parâmetros: 0)`
- `private OnSpineEvent(parâmetros: 1)`
- `public Play(parâmetros: 0)`
- `public RefuseToKneel(parâmetros: 0)`
- `private RefuseToKneelRoutine(parâmetros: 0)`
- `private ResetPlayerWalking(parâmetros: 0)`
- `private Save(parâmetros: 0)`
- `public special-name set_DroppingFervour(parâmetros: 1)`
- `private SkipIntro(parâmetros: 0)`
- `public SoundTrigger1(parâmetros: 0)`
- `private SpawnFollowersInCage(parâmetros: 0)`
- `private SpawnFollowersInCageIE(parâmetros: 0)`

### `DeathCatRoomManager+<PlayRoutine>d__61`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <playerFarming>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DecorationCustomTarget`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Activating`
- `private c`
- `private Callback`
- `public DecorationType`
- `private static const Path`
- `private pFarming`
- `public SpriteRenderer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Play>b__10_0(parâmetros: 0)`
- `private BackToIdle(parâmetros: 0)`
- `private BackToIdleRoutine(parâmetros: 0)`
- `public static Create(parâmetros: 5)`
- `public static Create(parâmetros: 6)`
- `private DelayEffectsRoutine(parâmetros: 0)`
- `private special-name get_state(parâmetros: 0)`
- `private OpenMenu(parâmetros: 0)`
- `public Play(parâmetros: 4)`

### `DemoWatermark`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public static Instance`
- `public Text`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private GetTime(parâmetros: 0)`
- `public static Play(parâmetros: 0)`
- `private Update(parâmetros: 0)`

### `DoctrineUpgradeSystem+DoctrineType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Category_Afterlife`
- `public static const Category_Food`
- `public static const Category_LawAndOrder`
- `public static const Category_Possession`
- `public static const Category_WorkAndWorship`
- `public static const Count`
- `public static const DeathSacrifice_BuildingGoodGraves`
- `public static const DeathSacrifice_BuildingReturnToEarth`
- `public static const DeathSacrifice_Funeral`
- `public static const DeathSacrifice_RessurectionRitual`
- `public static const DeathSacrifice_TraitDesensitisedToDeath`
- `public static const DeathSacrifice_TraitOldDieYoung`
- `public static const DeathSacrifice_TraitRespectElders`
- `public static const DeathSacrifice_TraitSacrificeEnthusiast`
- `public static const LawOrder_AscendFollower`
- `public static const LawOrder_AssignFaithEnforcerRitual`
- `public static const LawOrder_AssignTaxCollectorRitual`
- `public static const LawOrder_FightPitRitual`
- `public static const LawOrder_JudgementRitual`
- `public static const LawOrder_MurderFollower`
- `public static const LawOrder_TraitDisciplinarian`
- `public static const LawOrder_TraitLibertarian`
- `public static const None`
- `public static const Pleasure_Allegiance`
- `public static const Pleasure_AtoneSin`
- `public static const Pleasure_Cannibal`
- `public static const Pleasure_Doctrinal_Extremist`
- `public static const Pleasure_Fertility`
- `public static const Pleasure_Nudist`
- `public static const Pleasure_Purge`
- `public static const Pleasure_Violent_Extremist`
- `public static const Possessions_AlmsToPoorRitual`
- `public static const Possessions_Bribe`
- `public static const Possessions_DonationRitual`
- `public static const Possessions_ExtortTithes`
- `public static const Possessions_MoreFaithFromHomes`
- `public static const Possessions_MoreFaithFromRituals`
- `public static const Possessions_TraitFalseIdols`
- `public static const Possessions_TraitMaterialistic`
- `public static const Special_BecomeDisciple`
- `public static const Special_ReadMind`
- `public static const Sustenance_TraitHarvestRitual`
- `public static const Winter_Follower_Wedding_Ritual`
- `public static const Winter_FurnaceFollower`
- `public static const Winter_RanchHarvest`
- `public static const WorkWorship_Inspire`
- `public static const WorkWorship_Intimidate`

### `Door+<>c__DisplayClass26_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public <>9__4`
- `public playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <OnTriggerEnter2D>b__1(parâmetros: 0)`
- `internal <OnTriggerEnter2D>b__3(parâmetros: 0)`
- `internal <OnTriggerEnter2D>b__4(parâmetros: 0)`

### `DoorRoomLocationManager+<>c__DisplayClass20_1`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public CS$<>8__locals1`
- `public playerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <DeathCatRelicSequenceIE>b__2(parâmetros: 0)`

### `DropMultipleLootOnDeath`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public chanceToDropLoot`
- `private health`
- `public IsNaturalResource`
- `public lootTargetPosition`
- `public LootToDrop`
- `private playerFarming`
- `public RandomAmountToDrop`
- `public StartSpeed`
- `public useGenericForestEnemyLoot`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private OnDie(parâmetros: 5)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `public spawnLoot(parâmetros: 0)`

### `DungeonLeaderMechanics+<GiveFoodIE>d__98`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <i>5__6`
- `private <increment>5__5`
- `private <playerFarming>5__2`
- `private <sootAmount>5__4`
- `private <t>5__3`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonLeaderMechanics+<GiveFoodPrecentageIE>d__102`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <foodToSpawn>5__6`
- `private <minFoodToSpawn>5__4`
- `private <playerFarming>5__2`
- `private <unqiueFoodItems>5__3`
- `private <x>5__5`
- `private <y>5__7`
- `public daysOfFood`
- `public endConvo`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonLeaderMechanics+<GiveHealthIE>d__106`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <playerFarming>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonLeaderMechanics+<GiveHealthPermanentIE>d__103`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <>8__1`
- `private <playerFarming>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonLeaderMechanics+<GiveRotstoneIE>d__96`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <i>5__5`
- `private <increment>5__4`
- `private <playerFarming>5__2`
- `private <sootAmount>5__3`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `DungeonMissionaryFollower+<HiddenInBushSequence>d__9`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <follower>5__2`
- `private <playerFarming>5__3`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnemyBatBurpSwarm`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `private activeProjectiles`
- `private anticipation`
- `private attackCoolDownDuration`
- `private attacking`
- `private attackTimestamp`
- `private beamAmount`
- `private beamSetTargetTime`
- `private beamTimeBetween`
- `private circleAmount`
- `private circleSetTargetTime`
- `private circleTimeBetween`
- `private previousAttackType`
- `private projectilePrefab`
- `private radius`
- `private scatterAmount`
- `private scatterSetTargetTime`
- `private scatterTimeBetween`
- `private spriteRenderer`
- `private targetPlayerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Attack(parâmetros: 0)`
- `private Circle(parâmetros: 0)`
- `private CircleIE(parâmetros: 0)`
- `public virtual OnDie(parâmetros: 5)`
- `public virtual OnEnable(parâmetros: 0)`
- `public virtual OnHit(parâmetros: 4)`
- `private Scatter(parâmetros: 0)`
- `private ScatterIE(parâmetros: 0)`
- `private ShouldAttack(parâmetros: 0)`
- `private SingleBeam(parâmetros: 0)`
- `private SingleBeamIE(parâmetros: 0)`
- `private SpawnProjectile(parâmetros: 3)`
- `public virtual Update(parâmetros: 0)`

### `EnemyTrapLayer`

Assembly: `Assembly-CSharp.dll`  
Base: `UnitObject`  
Modificadores: `public`

Campos relevantes:
- `public damageColliderEvents`
- `public FleeDistance`
- `public IdleAnimation`
- `public LayTrapAnimation`
- `private logicStateMachine`
- `public MaxTraps`
- `public MovingAnimation`
- `private randomDirection`
- `public SimpleSpineFlash`
- `public Spine`
- `public TimeBetweenTrapPlant`
- `private trapPlantBuffer`
- `public TrapPrefab`
- `public TrapTriggerDelay`
- `private turningArc`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `public GetNewFleePosition(parâmetros: 1)`
- `public GetNewWanderPosition(parâmetros: 1)`
- `private ResetTrapPlantTimer(parâmetros: 0)`
- `private SetupStateMachine(parâmetros: 0)`
- `public virtual Update(parâmetros: 0)`

### `EnemyYngyaBoss+<OnDieIE>d__171`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <conv>5__3`
- `private <Follower>5__5`
- `private <followerSpawn>5__4`
- `private <i>5__6`
- `private <playerFarming>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `EnterBuilding`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public blocker`
- `public Destination`
- `private facingAngle`
- `public HideCanvasConstants`
- `private lastVisitTime`
- `private overrideFacingAngle`
- `private placedPlayer`
- `private Player`
- `protected playerFarming`
- `public ShowCanvasConstants`
- `public Trigger`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <OnTriggerEnter2D>b__11_0(parâmetros: 0)`
- `private CheckToEnsurePositioned(parâmetros: 0)`
- `protected virtual DoTrigger(parâmetros: 0)`
- `protected virtual OnTriggerEnter2D(parâmetros: 1)`
- `private Update(parâmetros: 0)`

### `FaithAmmo`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <DoFlash>k__BackingField`
- `public AmmoGlow`
- `private AmmoGlowGoat`
- `private AmmoGlowLamb`
- `public AmmoText`
- `public Background`
- `public Colours`
- `public Container`
- `private containerGoat`
- `private containerLamb`
- `private containerSpriteRenderer`
- `private IsOnTotalAmmoShakePerformed`
- `public OnAmmoChanged`
- `public OnAmmoCountChanged`
- `public OnCantAfford`
- `private outOfAmmoBG`
- `public playerFarming`
- `public ProgressBar`
- `public RedGlow`
- `private redGlowImage`
- `private transition`
- `public WhiteFlash`
- `private _Ammo`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <UpdateBar>b__44_0(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `public CanAfford(parâmetros: 1)`
- `private DoShake(parâmetros: 0)`
- `public Flash(parâmetros: 0)`
- `public special-name get_Ammo(parâmetros: 0)`
- `public special-name get_DoFlash(parâmetros: 0)`
- `public special-name get_Total(parâmetros: 0)`
- `public Init(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnGetSoul(parâmetros: 2)`
- `public Reload(parâmetros: 0)`
- `public SetUnlimited(parâmetros: 1)`
- `private SetUnlimitedIE(parâmetros: 1)`
- `public special-name set_Ammo(parâmetros: 1)`
- `public special-name set_DoFlash(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `private UpdateBar(parâmetros: 0)`
- `public UseAmmo(parâmetros: 2)`
- `private WhiteFlashRoutine(parâmetros: 0)`

### `Farm`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public static FarmTileSize`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`

### `FarmPlot`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `private <_activeCropController>k__BackingField`
- `public AllowedItemTypesToFertilize`
- `public AllowedItemTypesToPlant`
- `private beingMoved`
- `public Bird`
- `private BirdHasLanded`
- `private BirdIsPlaying`
- `public BirdPrefab`
- `private cBirdRoutine`
- `public CropParent`
- `public CropPrefabs`
- `private Delay`
- `public DevotionBar`
- `public DirtTransform`
- `public static FarmPlots`
- `private FertilizedDevotionObject`
- `private FertilizedGlowObject`
- `private FertilizedGoldObject`
- `private FertilizedObject`
- `private FertilizedRainbowObject`
- `private FrozenGroundObject`
- `private g`
- `private loopedSound`
- `private Player`
- `private RandomPosition`
- `public ScareCrowSymbol`
- `public SeedIndicatorPrefab`
- `private sFertilize`
- `private sFrozenGround`
- `private sPlant`
- `public Structure`
- `private sWater`
- `private ToDeposit`
- `private UnWateredGameObject`
- `private UnWateredRotGameObject`
- `private WateredGameObject`
- `private WateredRotGameObject`
- `private wateringIndicator`
- `private WateringTime`
- `private static const WATERING_DURATION_SECONDS`
- `private _cropPrefabsBySeedType`
- `private _fertilizedDevotionObjectTemplate`
- `private _fertilizedGlowObjectTemplate`
- `private _fertilizedGoldObjectTemplate`
- `private _fertilizedObjectTemplate`
- `private _fertilizedRainbowObjectTemplate`
- `private _isCurrentInteraction`
- `private _isWateringActivated`
- `private _unWateredGameObjectTemplate`
- `private _unWateredRotGameObjectTemplate`
- `private _watered`
- `private _wateredGameObjectTemplate`
- `private _wateredRotGameObjectTemplate`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <UpdateScareCrowSymbol>b__86_0(parâmetros: 0)`
- `private AddFertiliser(parâmetros: 1)`
- `private AddFertilizer(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private BirdRoutine(parâmetros: 0)`
- `private CheckState(parâmetros: 0)`
- `private checkWaterIndicator(parâmetros: 0)`
- `public static GetFarmPlot(parâmetros: 1)`
- `public virtual GetLabel(parâmetros: 0)`
- `public special-name get_StructureBrain(parâmetros: 0)`
- `public special-name get_StructureInfo(parâmetros: 0)`
- `public special-name get__activeCropController(parâmetros: 0)`
- `public Harvested(parâmetros: 0)`
- `private IsEnoughFertilizerEnRoute(parâmetros: 0)`
- `private LandedBird(parâmetros: 0)`
- `public virtual OnBecomeCurrent(parâmetros: 1)`
- `public virtual OnBecomeNotCurrent(parâmetros: 1)`
- `public OnBirdAttack(parâmetros: 0)`
- `private OnBrainAssigned(parâmetros: 0)`
- `private OnBuildingBeganMoving(parâmetros: 1)`
- `private OnBuildingPlaced(parâmetros: 1)`
- `protected virtual OnDestroy(parâmetros: 0)`
- `private OnDie(parâmetros: 5)`
- `protected virtual OnDisable(parâmetros: 0)`
- `public virtual OnDisableInteraction(parâmetros: 0)`
- `protected virtual OnEnable(parâmetros: 0)`
- `public virtual OnEnableInteraction(parâmetros: 0)`
- `private OnFarmCropGrowerRotate(parâmetros: 1)`
- `public virtual OnInteract(parâmetros: 1)`
- `private OnStructureAdded(parâmetros: 1)`
- `private OnStructuresMoved(parâmetros: 1)`
- `private OnStructuresPlaced(parâmetros: 0)`
- `private PlantSeed(parâmetros: 0)`
- `public special-name set_StructureBrain(parâmetros: 1)`
- `private special-name set__activeCropController(parâmetros: 1)`
- `public ShowSoil(parâmetros: 0)`
- `protected virtual Update(parâmetros: 0)`
- `public virtual UpdateCropImage(parâmetros: 0)`
- `private UpdateFertilizerStatus(parâmetros: 3)`
- `private UpdateWatered(parâmetros: 0)`
- `private WaterRoutine(parâmetros: 0)`

### `FarmPlot+<>c__DisplayClass75_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public playerFarming`
- `public state`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <OnInteract>b__0(parâmetros: 1)`
- `internal <OnInteract>b__2(parâmetros: 1)`

### `FarmPlot+<>c__DisplayClass75_1`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public CS$<>8__locals1`
- `public itemSelector`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <OnInteract>b__1(parâmetros: 0)`

### `FarmPlot+<>c__DisplayClass75_2`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public CS$<>8__locals2`
- `public itemSelector`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <OnInteract>b__3(parâmetros: 0)`

### `FarmPlot+<BirdRoutine>d__101`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `FarmPlot+<LandedBird>d__102`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <EatingTimer>5__2`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `FarmPlot+<WaterRoutine>d__78`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `FarmStation`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `public static Centre`
- `private Distance`
- `private distanceChanged`
- `private DistanceRadius`
- `private FadeOut`
- `public static FarmStations`
- `private FrameIntervalOffset`
- `private playerMask`
- `public RangeSprite`
- `private sMoreActions`
- `private sRequireLevel2`
- `public Structure`
- `private UpdateInterval`
- `public WorshipperPosition`
- `private _StructureInfo`
- `private _updatePos`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public virtual GetLabel(parâmetros: 0)`
- `public virtual GetSecondaryLabel(parâmetros: 0)`
- `public special-name get_StructureBrain(parâmetros: 0)`
- `public special-name get_StructureInfo(parâmetros: 0)`
- `public virtual OnDisableInteraction(parâmetros: 0)`
- `protected virtual OnEnable(parâmetros: 0)`
- `public virtual OnEnableInteraction(parâmetros: 0)`
- `public virtual OnSecondaryInteract(parâmetros: 1)`
- `public special-name set_StructureBrain(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `protected virtual Update(parâmetros: 0)`
- `public virtual UpdateLocalisation(parâmetros: 0)`

### `FarmStationSozo`

Assembly: `Assembly-CSharp.dll`  
Base: `FarmPlot`  
Modificadores: `public`

Campos relevantes:
- `public MushroomGrowthStates`
- `public Spine`
- `public SpineArms`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public virtual UpdateCropImage(parâmetros: 0)`

### `Flockade.FlockadePlayerBase`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public abstract`

Campos relevantes:
- `private <Core>k__BackingField`
- `private <Opponent>k__BackingField`
- `private <PlayerFarming>k__BackingField`
- `protected _bag`
- `private _blessingLinks`
- `private _blessings`
- `private static const _BLESSINGS_CONTAINER`
- `private static const _CANCEL_SELECTION_SOUND`
- `private _canvasGroup`
- `private static const _CONFIRM_PLACEMENT_SOUND`
- `protected _controlPrompts`
- `protected _gameBoard`
- `private static const _HIGHLIGHT_DURATION`
- `private static const _HIGHLIGHT_EASING`
- `private _inactiveOverlay`
- `protected _name`
- `private _nameAnimator`
- `private _originAnchoredPosition`
- `private _parent`
- `private _placingGamePiece`
- `private _pointCounter`
- `private _rectTransform`
- `private _selectedChoice`
- `private _selectedTile`
- `private _shouldTryShiftBlessings`
- `private _targetedTile`
- `private _victoryCounter`

Métodos relevantes:
- `protected special-name .ctor(parâmetros: 0)`
- `public virtual Animate(parâmetros: 1)`
- `protected virtual Awake(parâmetros: 0)`
- `public BindBlessing(parâmetros: 1)`
- `protected Configure(parâmetros: 5)`
- `public Enter(parâmetros: 0)`
- `private Exit(parâmetros: 0)`
- `public GetAcceptButtonDown(parâmetros: 0)`
- `public GetBoundBlessing(parâmetros: 1)`
- `public GetFastForwardButtonHeld(parâmetros: 0)`
- `public GetSkipButtonDown(parâmetros: 0)`
- `public abstract special-name get_Avatar(parâmetros: 0)`
- `public special-name get_CanPerformTurn(parâmetros: 0)`
- `public virtual special-name get_Core(parâmetros: 0)`
- `public abstract special-name get_Highlight(parâmetros: 0)`
- `public special-name get_Name(parâmetros: 0)`
- `public special-name get_Opponent(parâmetros: 0)`
- `public special-name get_PlayerFarming(parâmetros: 0)`
- `public special-name get_Points(parâmetros: 0)`
- `protected special-name get_SelectedTile(parâmetros: 0)`
- `public virtual special-name get_Side(parâmetros: 0)`
- `public special-name get_Victories(parâmetros: 0)`
- `public abstract special-name get_VictorySentence(parâmetros: 0)`
- `public virtual LateConfigure(parâmetros: 1)`
- `protected virtual LateUpdate(parâmetros: 0)`
- `public virtual OnBeforeTurn(parâmetros: 0)`
- `public PlaceGamePiece(parâmetros: 1)`
- `protected abstract PlaceGamePiece(parâmetros: 2)`
- `public abstract PrefocusChoice(parâmetros: 1)`
- `public SelectGamePiece(parâmetros: 0)`
- `protected abstract SelectGamePiece(parâmetros: 1)`
- `protected virtual SetConfirmPhaseControlsVisible(parâmetros: 2)`
- `private SetHighlighted(parâmetros: 1)`
- `public virtual SetTurn(parâmetros: 2)`
- `private special-name set_Core(parâmetros: 1)`
- `public special-name set_Opponent(parâmetros: 1)`
- `private special-name set_PlayerFarming(parâmetros: 1)`
- `protected special-name set_SelectedTile(parâmetros: 1)`
- `private TryShiftBlessings(parâmetros: 0)`
- `public UnbindBlessing(parâmetros: 1)`

### `FlockadeJobBoardManager+<GiveJobReward>d__7`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <flockadePieces>5__5`
- `private <playerFarming>5__3`
- `private <rewardPieces>5__4`
- `private <s>5__2`
- `public objective`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `FlyingCrown`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public Acceleration`
- `private Active`
- `private Angle`
- `public CrownAttachment`
- `public CrownAttachmentSlot`
- `public CrownEyeAttachment`
- `public CrownEyeAttachmentSlot`
- `private Delay`
- `private FlyingTransform`
- `private Hiding`
- `public MaxSpeed`
- `public ParentTransform`
- `public playerFarming`
- `public PlayerSpine`
- `private Speed`
- `public Spine`
- `public SpineMeshRenderer`
- `public StartingAcceleration`
- `public StartingDelay`
- `public StartingMaxSpeed`
- `public StartingSpeed`
- `public StartingTurnAcceleration`
- `public StartingTurnSpeed`
- `private StartingZPosition`
- `public StartingZSpeed`
- `public StartPosition`
- `private TargetAngle`
- `public TargetDistance`
- `public TargetPosition`
- `private Timer`
- `public TurnAcceleration`
- `private TurnSpeed`
- `private ZPosition`
- `public ZSpeed`
- `private ZTime`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private AnimateAndClose(parâmetros: 0)`
- `public Close(parâmetros: 0)`
- `public static Distance(parâmetros: 2)`
- `private HandleAnimationStateEvent(parâmetros: 2)`
- `public Hide(parâmetros: 0)`
- `private HideCrown(parâmetros: 0)`
- `private InitPlay(parâmetros: 0)`
- `private Lerp(parâmetros: 3)`
- `private OnDestroy(parâmetros: 0)`
- `public Play(parâmetros: 0)`
- `private PlayWeapon(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `public Update(parâmetros: 0)`

### `FollowerBrain`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `private <LeftCult>k__BackingField`
- `private <ShouldReconsiderTask>k__BackingField`
- `public static AdorationsAndActions`
- `public static AllBrains`
- `private bathroomOffset`
- `private cachedKitchens`
- `private cachedMeals`
- `private cachedToilets`
- `public static DEBUG_TESTING_POOP_TYPE`
- `public DesiredLocation`
- `public Info`
- `public LeftCultWithReason`
- `private ModifierTotal`
- `private static MultipleSpouseFaith`
- `public OnAdoration`
- `public OnBecomeDissenter`
- `public static OnBrainAdded`
- `public static OnBrainRemoved`
- `private OnCursedStateRemoved`
- `public static OnDwellingAssigned`
- `public static OnDwellingAssignedAwaitClaim`
- `public static OnDwellingCleared`
- `public OnGetXP`
- `public OnNewThought`
- `private OnPleasureAdded`
- `public OnStateChanged`
- `public OnTaskChanged`
- `public PendingTask`
- `public static PleasureAndActions`
- `private ReactionDictionary`
- `private ReturnString`
- `public SpeakersInRange`
- `public Stats`
- `private targetedFollowers`
- `public static readonly TemporaryHats`
- `public TemporaryOutfitStore`
- `private timer`
- `private static _brainsByID`
- `private _currentState`
- `private _currentTask`
- `private _followingPlayer`

Métodos relevantes:
- `public static AddMarriageThoughts(parâmetros: 0)`
- `public AddRandomThoughtFromList(parâmetros: 1)`
- `public AddThought(parâmetros: 2)`
- `public AddThought(parâmetros: 3)`
- `public static AllAvailableFollowerBrains(parâmetros: 0)`
- `public static CanFollowerGiveQuest(parâmetros: 1)`
- `public CanFreeze(parâmetros: 0)`
- `public CanFreezeExcludingScarf(parâmetros: 0)`
- `public CheckForInteraction(parâmetros: 2)`
- `public CheckForInteraction(parâmetros: 2)`
- `public CheckForLambInteraction(parâmetros: 1)`
- `public CheckForLockedFollowerInteraction(parâmetros: 2)`
- `public CheckForSimInteraction(parâmetros: 1)`
- `private CheckNonWinterThoughts(parâmetros: 0)`
- `private CheckWinterThoughts(parâmetros: 0)`
- `public ClearThought(parâmetros: 1)`
- `public GetDwellingAndSlot(parâmetros: 0)`
- `private GetFollowerState(parâmetros: 0)`
- `public GetThought(parâmetros: 1)`
- `public GetThoughtString(parâmetros: 1)`
- `public static GetTopPriorityFollowerTasks(parâmetros: 2)`
- `public static GetTopPriorityFollowerTasks(parâmetros: 2)`
- `public special-name get_FollowingPlayer(parâmetros: 0)`
- `public special-name get_ResourceHarvestingMultiplier(parâmetros: 0)`
- `public special-name get_SavedFollowerTaskDestination(parâmetros: 0)`
- `public special-name get_SavedFollowerTaskLocation(parâmetros: 0)`
- `public special-name get_SavedFollowerTaskType(parâmetros: 0)`
- `public HasThought(parâmetros: 1)`
- `public static RandomAvailableBrainToFreeze(parâmetros: 0)`
- `public RemoveThought(parâmetros: 2)`
- `public static SetFollowerCostume(parâmetros: 5)`
- `public static SetFollowerCostume(parâmetros: 12)`
- `public special-name set_FollowingPlayer(parâmetros: 1)`
- `public special-name set_SavedFollowerTaskDestination(parâmetros: 1)`
- `public special-name set_SavedFollowerTaskLocation(parâmetros: 1)`
- `public special-name set_SavedFollowerTaskType(parâmetros: 1)`
- `public ThoughtExists(parâmetros: 1)`
- `public ThoughtGroupExists(parâmetros: 1)`
- `public static UpdateInactiveFollowersThought(parâmetros: 1)`
- `private UpdateThoughts(parâmetros: 0)`

### `FollowerBrain+PleasureActions`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Cannibal`
- `public static const ConfessionBooth`
- `public static const DeathTrait`
- `public static const DestroyStructure`
- `public static const DoctrinalExtremist`
- `public static const DrinkingFestival`
- `public static const Drink_Beer`
- `public static const Drink_Chilli`
- `public static const Drink_Cocktail`
- `public static const Drink_Eggnog`
- `public static const Drink_Gin`
- `public static const Drink_Grass`
- `public static const Drink_Lightning`
- `public static const Drink_Mushroom_Juice`
- `public static const Drink_Poop_Juice`
- `public static const Drink_Sin`
- `public static const Drink_Wine`
- `public static const DrumCircle`
- `public static const FertilityTrait`
- `public static const GroupSpa`
- `public static const Masochistic`
- `public static const Murderer`
- `public static const NudismDrunk`
- `public static const NudismWinner`
- `public static const Purge`
- `public static const PurgeDissenter`
- `public static const RemovedDissent`
- `public static const Single`
- `public static const SinNPC`
- `public static const Testing`
- `public static const Testing_Half`
- `public static const Twitch`
- `public value__`
- `public static const ViolentExtremist`
- `public static const Zero`

### `FollowerBrainStats`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `private followerBrain`
- `public static OnAflameChanged`
- `public static OnAflameStateChanged`
- `public static OnBathroomChanged`
- `public static OnBathroomStateChanged`
- `public static OnDevotionChanged`
- `public static OnDevotionGivenChanged`
- `public static OnDrunkChanged`
- `public static OnDrunkStateChanged`
- `public static OnExhaustionChanged`
- `public static OnExhaustionStateChanged`
- `public static OnFearLoveChanged`
- `public static OnFreezingChanged`
- `public static OnFreezingStateChanged`
- `public static OnHappinessStateChanged`
- `public static OnHPChanged`
- `public static OnIllnessChanged`
- `public static OnIllnessStateChanged`
- `public static OnInjuredChanged`
- `public static OnInjuredStateChanged`
- `public static OnLevelUp`
- `public static OnMaxHPChanged`
- `public static OnMotivatedChanged`
- `public static OnOverheatingChanged`
- `public static OnOverheatingStateChanged`
- `public static OnReeducationChanged`
- `public OnReeducationComplete`
- `public static OnReeducationStateChanged`
- `public static OnRestChanged`
- `public static OnRestStateChanged`
- `public static OnSatiationChanged`
- `public static OnSatiationStateChanged`
- `public static OnSoakingChanged`
- `public static OnSoakingStateChanged`
- `public static OnStarvationChanged`
- `public static OnStarvationStateChanged`
- `private _followerID`
- `private _info`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 2)`
- `public Brainwash(parâmetros: 1)`
- `public GetDevotionGeneration(parâmetros: 0)`
- `public special-name get_Adoration(parâmetros: 0)`
- `public special-name get_Aflame(parâmetros: 0)`
- `public special-name get_Bathroom(parâmetros: 0)`
- `public special-name get_BathroomFillRate(parâmetros: 0)`
- `public special-name get_BlessedToday(parâmetros: 0)`
- `public static special-name get_BrainWashed(parâmetros: 0)`
- `public special-name get_Bribed(parâmetros: 0)`
- `public special-name get_CachedLumber(parâmetros: 0)`
- `public special-name get_CachedLumberjackStationID(parâmetros: 0)`
- `public special-name get_Cuddled(parâmetros: 0)`
- `public special-name get_DevotionGiven(parâmetros: 0)`
- `public special-name get_DissentGold(parâmetros: 0)`
- `public special-name get_Drunk(parâmetros: 0)`
- `public special-name get_Exhaustion(parâmetros: 0)`
- `public static special-name get_Fasting(parâmetros: 0)`
- `public special-name get_FearLove(parâmetros: 0)`
- `public special-name get_Freezing(parâmetros: 0)`
- `public special-name get_GivenDissentWarning(parâmetros: 0)`
- `public special-name get_GuaranteedGoodInteractions(parâmetros: 0)`
- `public special-name get_GuaranteedGoodInteractionsUntil(parâmetros: 0)`
- `public special-name get_HadSermonYesterday(parâmetros: 0)`
- `public special-name get_Happiness(parâmetros: 0)`
- `public special-name get_HasLevelledUp(parâmetros: 0)`
- `public special-name get_HP(parâmetros: 0)`
- `public special-name get_Illness(parâmetros: 0)`
- `public special-name get_IncreasedDevotionOutput(parâmetros: 0)`
- `public special-name get_IncreasedDevotionOutputUntil(parâmetros: 0)`
- `public special-name get_Injured(parâmetros: 0)`
- `public special-name get_Inspired(parâmetros: 0)`
- `public special-name get_InteractionCoolDemandDevotion(parâmetros: 0)`
- `public special-name get_InteractionCoolDownEnergizing(parâmetros: 0)`
- `public special-name get_InteractionCoolDownFasting(parâmetros: 0)`
- `public special-name get_InteractionCoolDownMotivational(parâmetros: 0)`
- `public special-name get_Intimidated(parâmetros: 0)`
- `public static special-name get_IsBloodMoon(parâmetros: 0)`
- `public static special-name get_IsConstruction(parâmetros: 0)`
- `public static special-name get_IsEnlightened(parâmetros: 0)`
- `public static special-name get_IsRanchHarvest(parâmetros: 0)`
- `public special-name get_LastBlessing(parâmetros: 0)`
- `public special-name get_ReceivedBlessing(parâmetros: 0)`
- `public special-name get_Thoughts(parâmetros: 0)`
- `public OnThoughtsChanged(parâmetros: 3)`
- `public special-name set_GuaranteedGoodInteractionsUntil(parâmetros: 1)`
- `public special-name set_Inspired(parâmetros: 1)`
- `public special-name set_InteractionCoolDemandDevotion(parâmetros: 1)`
- `public special-name set_InteractionCoolDownEnergizing(parâmetros: 1)`
- `public special-name set_InteractionCoolDownFasting(parâmetros: 1)`
- `public special-name set_InteractionCoolDownMotivational(parâmetros: 1)`
- `public special-name set_Intimidated(parâmetros: 1)`
- `public special-name set_LastBlessing(parâmetros: 1)`
- `public special-name set_ReceivedBlessing(parâmetros: 1)`
- `public special-name set_Thoughts(parâmetros: 1)`

### `FollowerCommandItems`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public sealed`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public static AreYouSureNo(parâmetros: 0)`
- `public static AreYouSureYes(parâmetros: 0)`
- `public static BedRest(parâmetros: 0)`
- `public static Bless(parâmetros: 0)`
- `public static Brew(parâmetros: 0)`
- `public static Bribe(parâmetros: 0)`
- `public static Builder(parâmetros: 0)`
- `public static Bully(parâmetros: 0)`
- `public static ClearRubble(parâmetros: 0)`
- `public static CollectTax(parâmetros: 0)`
- `public static Cook(parâmetros: 0)`
- `public static CuddleBaby(parâmetros: 0)`
- `public static CutTrees(parâmetros: 0)`
- `public static Dance(parâmetros: 0)`
- `public static DrinkBeer(parâmetros: 0)`
- `public static DrinkChilli(parâmetros: 0)`
- `public static DrinkCocktail(parâmetros: 0)`
- `public static DrinkEggnog(parâmetros: 0)`
- `public static DrinkGin(parâmetros: 0)`
- `public static DrinkGrass(parâmetros: 0)`
- `public static DrinkLightning(parâmetros: 0)`
- `public static DrinkMilkshake(parâmetros: 0)`
- `public static DrinkMushroomJuice(parâmetros: 0)`
- `public static DrinkPoopJuice(parâmetros: 0)`
- `public static DrinkSin(parâmetros: 0)`
- `public static DrinkSomething(parâmetros: 1)`
- `public static DrinkWine(parâmetros: 0)`
- `public static EatSomething(parâmetros: 1)`
- `public static Extort(parâmetros: 0)`
- `public static Farmer(parâmetros: 0)`
- `public static ForageBerries(parâmetros: 0)`
- `public static Gift(parâmetros: 1)`
- `public static Gift_Medium(parâmetros: 0)`
- `public static Gift_Necklace1(parâmetros: 0)`
- `public static Gift_Necklace2(parâmetros: 0)`
- `public static Gift_Necklace3(parâmetros: 0)`
- `public static Gift_Necklace4(parâmetros: 0)`
- `public static Gift_Necklace5(parâmetros: 0)`
- `public static Gift_Necklace_Dark(parâmetros: 0)`
- `public static Gift_Necklace_Loyalty(parâmetros: 0)`
- `public static Intimidate(parâmetros: 0)`
- `public static MealFollowerMeat(parâmetros: 0)`
- `public static PetFollower(parâmetros: 0)`

### `FollowerCommands`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const AreYouSure`
- `public static const AreYouSureNo`
- `public static const AreYouSureYes`
- `public static const Ascend`
- `public static const BedRest`
- `public static const BeNice`
- `public static const Bless`
- `public static const Brew`
- `public static const Bribe`
- `public static const Build`
- `public static const Bully`
- `public static const Calm`
- `public static const ChangeRole`
- `public static const Clean`
- `public static const ClearRubble`
- `public static const ClearWeeds`
- `public static const CollectTax`
- `public static const Cook_2`
- `public static const CuddleBaby`
- `public static const CutTrees`
- `public static const Dance`
- `public static const DemandDevotion`
- `public static const DemandLoyalty`
- `public static const DrinkBeer`
- `public static const DrinkChilli`
- `public static const DrinkCocktail`
- `public static const DrinkEggnog`
- `public static const DrinkGin`
- `public static const DrinkGrass`
- `public static const DrinkLightning`
- `public static const DrinkMilkshake`
- `public static const DrinkMushroomJuice`
- `public static const DrinkPoopJuice`
- `public static const DrinkSin`
- `public static const DrinkSomething`
- `public static const DrinkWine`
- `public static const EatSomething`
- `public static const ExtortMoney`
- `public static const FaithEnforcer`
- `public static const Farmer_2`
- `public static const FeedFollowerMeat`
- `public static const FollowPlayer`
- `public static const Gift_Necklace_Loyalty`
- `public static const Harvest`
- `public static const Intimidate`
- `public static const MealFollowerMeat`
- `public static const PetFollower`
- `public static const StopFollowingPlayer`

### `FollowerHatType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Bartender`
- `public static const Chef`
- `public static const Enforcer`
- `public static const FaithEnforcer`
- `public static const Farm`
- `public static const Handyman`
- `public static const Hooded`
- `public static const Lumberjack`
- `public static const Medic`
- `public static const Miner`
- `public static const None`
- `public static const NudistWinner`
- `public static const OldAge`
- `public static const Ranch`
- `public static const Refinery`
- `public value__`

### `FollowerInfo`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public Adoration`
- `public static const ADULTHOOD_AGE`
- `public static const AFLAME_GAME_MINUTES_TO_REMOVE`
- `public Age`
- `public BabyIgnored`
- `public BastardCounter`
- `public static const BATHRHOOM_THRESHOLD`
- `public BathroomFillRate`
- `public static const BATHROOM_GAME_MINUTES_TO_FULL`
- `public BornInCult`
- `public BrainwashedUntil`
- `public Bribed`
- `public BurntToDeath`
- `public CachedLumber`
- `public CachedLumberjackStationID`
- `public Clothing`
- `public ClothingPreviousVariant`
- `public ClothingVariant`
- `public ComplainingAboutNoHouse`
- `public ComplainingNeedBetterHouse`
- `public static const CRITICAL_FAITH_THRESHOLD`
- `public static const CRITICAL_HAPPINESS_THRESHOLD`
- `public Cuddled`
- `public CuddledAmount`
- `public CurrentOverrideStructureType`
- `public CurrentOverrideTaskType`
- `public CursedState`
- `public CursedStateVariant`
- `public Customisation`
- `public DayBecameMutated`
- `public DayJoined`
- `public DaysSleptOutside`
- `public DevotionGiven`
- `public static const DEVOTION_PER_GAME_DAY`
- `public DiedFromDeadlyDish`
- `public DiedFromLightning`
- `public DiedFromMissionary`
- `public DiedFromMurder`
- `public DiedFromOverheating`
- `public DiedFromRot`
- `public DwellingSlot`
- `public FirstTimeSpeakingToPlayer`
- `public FollowerRole`
- `public FollowersFought`
- `public FollowersReeducatedToday`
- `public follower_pitch`
- `public follower_vibrato`
- `public GuaranteedGoodInteractionsUntil`
- `public Inspired`
- `public InteractionCoolDemandDevotion`
- `public InteractionCoolDownEnergizing`
- `public InteractionCoolDownFasting`
- `public InteractionCoolDownMotivational`
- `public static const INTERACTIONCOOLDOWN_DEMAND_DEVOTION`
- `public static const INTERACTIONCOOLDOWN_ENERGISING_SPEECH`
- `public static const INTERACTIONCOOLDOWN_FAST`
- `public static const INTERACTIONCOOLDOWN_MOTIVATIONAL_SPEECH`
- `public Intimidated`
- `public LastBlessing`
- `public RandomSeed`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `private special-name .ctor(parâmetros: 0)`
- `public CompletelyNewRandomisedTraits(parâmetros: 2)`
- `public static GenerateName(parâmetros: 0)`
- `public GetDeathText(parâmetros: 2)`
- `public GetDemonLevel(parâmetros: 0)`
- `public static GetInfoByID(parâmetros: 2)`
- `public static GetInfoByViewerID(parâmetros: 2)`
- `public GetNameFormatted(parâmetros: 0)`
- `public special-name get_Aflame(parâmetros: 0)`
- `public special-name get_Bathroom(parâmetros: 0)`
- `public special-name get_CurrentPlayerQuest(parâmetros: 0)`
- `public special-name get_Dissent(parâmetros: 0)`
- `public special-name get_Drunk(parâmetros: 0)`
- `public special-name get_Exhaustion(parâmetros: 0)`
- `public special-name get_Faith(parâmetros: 0)`
- `public special-name get_FearLove(parâmetros: 0)`
- `public special-name get_Freezing(parâmetros: 0)`
- `public special-name get_Happiness(parâmetros: 0)`
- `public special-name get_HP(parâmetros: 0)`
- `public special-name get_Illness(parâmetros: 0)`
- `public special-name get_Injured(parâmetros: 0)`
- `public special-name get_IsDrunk(parâmetros: 0)`
- `public special-name get_MaxHP(parâmetros: 0)`
- `public special-name get_MemberDuration(parâmetros: 0)`
- `public special-name get_Name(parâmetros: 0)`
- `public special-name get_Overheating(parâmetros: 0)`
- `public special-name get_Reeducation(parâmetros: 0)`
- `public special-name get_Rest(parâmetros: 0)`
- `public special-name get_SacrificialValue(parâmetros: 0)`
- `public special-name get_Satiation(parâmetros: 0)`
- `public special-name get_Soaking(parâmetros: 0)`
- `public special-name get_Social(parâmetros: 0)`
- `public special-name get_Starvation(parâmetros: 0)`
- `public special-name get_TargetBathroom(parâmetros: 0)`
- `public special-name get_Vomit(parâmetros: 0)`
- `public special-name get_WorkThroughNight(parâmetros: 0)`
- `public HasThought(parâmetros: 1)`
- `public HasTraitFromNecklace(parâmetros: 1)`
- `public static ILLNESS_THRESHOLD_TRAIT(parâmetros: 1)`

### `FollowerOutfitCustomTarget`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Activating`
- `private c`
- `private Callback`
- `private DrawnCard`
- `private static const Path`
- `private pFarming`
- `public PickedOutfit`
- `public SpriteRenderer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Play>b__11_0(parâmetros: 0)`
- `private BackToIdle(parâmetros: 0)`
- `private BackToIdleRoutine(parâmetros: 0)`
- `public static Create(parâmetros: 5)`
- `public static Create(parâmetros: 6)`
- `private DelayEffectsRoutine(parâmetros: 0)`
- `private special-name get_state(parâmetros: 0)`
- `private OpenMenu(parâmetros: 0)`
- `public Play(parâmetros: 4)`

### `FollowerRole`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Bartender`
- `public static const Berries`
- `public static const Builder`
- `public static const Chef`
- `public static const Farmer`
- `public static const Forager`
- `public static const Handyman`
- `public static const Janitor`
- `public static const Logistics`
- `public static const Lumberjack`
- `public static const Medic`
- `public static const Monk`
- `public static const Rancher`
- `public static const Refiner`
- `public static const RotstoneMiner`
- `public static const StoneMiner`
- `public static const TraitManipulator`
- `public static const Undertaker`
- `public value__`
- `public static const Worker`
- `public static const Worshipper`

### `FollowerSkinCustomTarget`

Assembly: `Assembly-CSharp.dll`  
Base: `UnityEngine.MonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private Activating`
- `private c`
- `private Callback`
- `private DrawnCard`
- `public FollowerSkinForceSelection`
- `private FollowerSkinsAvailable`
- `public Menu`
- `private static const Path`
- `private pFarming`
- `public PickedSkin`
- `public Spine`
- `public SpriteRenderer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private <Play>b__15_0(parâmetros: 0)`
- `private BackToIdle(parâmetros: 0)`
- `private BackToIdleRoutine(parâmetros: 0)`
- `public static Create(parâmetros: 5)`
- `public static Create(parâmetros: 6)`
- `private DelayEffectsRoutine(parâmetros: 0)`
- `private special-name get_state(parâmetros: 0)`
- `private OpenMenu(parâmetros: 0)`
- `public Play(parâmetros: 4)`

### `FollowerTaskType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Aflame`
- `public static const AssistRitual`
- `public static const AttendTeaching`
- `public static const AwaitConsuming`
- `public static const AwaitInstructions`
- `public static const Bathroom`
- `public static const Blacksmith`
- `public static const BreakFollowerFromPrison`
- `public static const BreakUpFight`
- `public static const Brew`
- `public static const Build`
- `public static const Bump`
- `public static const BuryBody`
- `public static const ChangeLocation`
- `public static const ChaseFollower`
- `public static const ChaseWolf`
- `public static const Chat`
- `public static const Child`
- `public static const ChildZombie`
- `public static const ChopTrees`
- `public static const ChosenChild`
- `public static const ClaimDwelling`
- `public static const CleanWaste`
- `public static const ClearRubble`
- `public static const ClearRubbleBig`
- `public static const ClearWeeds`
- `public static const CollectDevotion`
- `public static const CollectScarf`
- `public static const Cook`
- `public static const DanceCircleFollow`
- `public static const DanceCircleLead`
- `public static const DanceFirePit`
- `public static const DepositWood`
- `public static const DestroyStructure`
- `public static const Dissent`
- `public static const DissentListen`
- `public static const Drinking`
- `public static const Drunk`
- `public static const EatFeastTable`
- `public static const EatMeal`
- `public static const Farm`
- `public static const FightFollower`
- `public static const FollowPlayer`
- `public static const GetPlayerAttention`
- `public static const GreetPlayer`
- `public static const HuddleForWarmthFollower`
- `public static const HuggingFollower`
- `public static const ReactFollowerSteal`
- `public static const RunFromPlayer`
- `public static const StealFromFollowers`
- `public static const StealFromPlayer`
- `public static const ZombieKillFollower`

### `FollowerTask_Build`

Assembly: `Assembly-CSharp.dll`  
Base: `FollowerTask`  
Modificadores: `public`

Campos relevantes:
- `private follower`
- `private _buildSite`
- `private _buildSiteID`
- `private _gameTimeSinceLastProgress`
- `private _helpingPlayer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `public virtual ClaimReservations(parâmetros: 0)`
- `public virtual Cleanup(parâmetros: 1)`
- `private FindPlot(parâmetros: 0)`
- `public virtual GetPriorityCategory(parâmetros: 3)`
- `protected virtual GetSubTaskCode(parâmetros: 0)`
- `public virtual special-name get_BlockReactTasks(parâmetros: 0)`
- `public virtual special-name get_BlockTaskChanges(parâmetros: 0)`
- `public virtual special-name get_Location(parâmetros: 0)`
- `public virtual special-name get_Priorty(parâmetros: 0)`
- `public virtual special-name get_Type(parâmetros: 0)`
- `public virtual special-name get_UsingStructureID(parâmetros: 0)`
- `private HandleAnimationStateEvent(parâmetros: 2)`
- `private OnBuildComplete(parâmetros: 0)`
- `protected virtual OnComplete(parâmetros: 0)`
- `public virtual OnDoingBegin(parâmetros: 1)`
- `private OnPlayerActivatingEnd(parâmetros: 1)`
- `protected virtual OnStart(parâmetros: 0)`
- `public virtual ProgressTask(parâmetros: 0)`
- `public virtual ReleaseReservations(parâmetros: 0)`
- `public virtual Setup(parâmetros: 1)`
- `protected virtual TaskTick(parâmetros: 1)`
- `protected virtual UpdateDestination(parâmetros: 1)`

### `FollowerTask_BuildProject`

Assembly: `Assembly-CSharp.dll`  
Base: `FollowerTask`  
Modificadores: `public`

Campos relevantes:
- `private _buildSite`
- `private _buildSiteID`
- `private _gameTimeSinceLastProgress`
- `private _helpingPlayer`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `public virtual ClaimReservations(parâmetros: 0)`
- `public virtual Cleanup(parâmetros: 1)`
- `private FindPlot(parâmetros: 0)`
- `public virtual GetPriorityCategory(parâmetros: 3)`
- `protected virtual GetSubTaskCode(parâmetros: 0)`
- `public virtual special-name get_BlockReactTasks(parâmetros: 0)`
- `public virtual special-name get_BlockTaskChanges(parâmetros: 0)`
- `public virtual special-name get_Location(parâmetros: 0)`
- `public virtual special-name get_Priorty(parâmetros: 0)`
- `public virtual special-name get_Type(parâmetros: 0)`
- `public virtual special-name get_UsingStructureID(parâmetros: 0)`
- `private HandleAnimationStateEvent(parâmetros: 2)`
- `private OnBuildComplete(parâmetros: 0)`
- `protected virtual OnComplete(parâmetros: 0)`
- `public virtual OnDoingBegin(parâmetros: 1)`
- `public virtual OnGoingToBegin(parâmetros: 1)`
- `private OnPlayerActivatingEnd(parâmetros: 1)`
- `protected virtual OnStart(parâmetros: 0)`
- `public virtual ProgressTask(parâmetros: 0)`
- `public virtual ReleaseReservations(parâmetros: 0)`
- `public virtual Setup(parâmetros: 1)`
- `protected virtual TaskTick(parâmetros: 1)`
- `protected virtual UpdateDestination(parâmetros: 1)`

### `FollowerTask_Farm`

Assembly: `Assembly-CSharp.dll`  
Base: `FollowerTask`  
Modificadores: `public`

Campos relevantes:
- `private busy`
- `private currentCrop`
- `private fertiliserBucket`
- `public static const FERTILIZING_DURATION_GAME_MINUTES`
- `private holdingPoop`
- `private holdingSeeds`
- `private itemsBeingCarried`
- `private seedBucket`
- `public static const SEEDING_DURATION_GAME_MINUTES`
- `private seedTypeToPlant`
- `private targetFarmerStation`
- `public static const WATERING_DURATION_GAME_MINUTES`
- `private _cropID`
- `private _farmerStation`
- `private _farmerStationID`
- `private _farmPlotID`
- `private _follower`
- `private _gameTimeSinceLastProgress`
- `private _previousSiloFertiziler`
- `private _previousSiloSeeder`
- `private _progress`
- `private _siloFertiziler`
- `private _siloSeeder`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private <DoingBegin>b__59_2(parâmetros: 0)`
- `private <DoingBegin>b__59_3(parâmetros: 0)`
- `private <DoingBegin>b__59_4(parâmetros: 0)`
- `public virtual ClaimReservations(parâmetros: 0)`
- `public virtual Cleanup(parâmetros: 1)`
- `private DoingBegin(parâmetros: 1)`
- `private FindFarmPlot(parâmetros: 0)`
- `private FindFarmStation(parâmetros: 0)`
- `private GetDepositFoodAnim(parâmetros: 0)`
- `private GetFertiliserAnim(parâmetros: 1)`
- `private GetMovementAnim(parâmetros: 0)`
- `public virtual GetPriorityCategory(parâmetros: 3)`
- `private GetRunPoopAnim(parâmetros: 1)`
- `protected virtual GetSubTaskCode(parâmetros: 0)`
- `public virtual special-name get_BlockReactTasks(parâmetros: 0)`
- `public virtual special-name get_Location(parâmetros: 0)`
- `public virtual special-name get_Priorty(parâmetros: 0)`
- `public virtual special-name get_Type(parâmetros: 0)`
- `public virtual special-name get_UsingStructureID(parâmetros: 0)`
- `private Loop(parâmetros: 0)`
- `private NextTarget(parâmetros: 1)`
- `protected virtual OnAbort(parâmetros: 0)`
- `protected virtual OnComplete(parâmetros: 0)`
- `public virtual OnDoingBegin(parâmetros: 1)`
- `protected virtual OnEnd(parâmetros: 0)`
- `public virtual OnGoingToBegin(parâmetros: 1)`
- `protected virtual OnStart(parâmetros: 0)`
- `public virtual ProgressTask(parâmetros: 0)`
- `private RefundPoop(parâmetros: 0)`
- `private RefundSeed(parâmetros: 0)`
- `private RefundSeeds(parâmetros: 0)`
- `public virtual ReleaseReservations(parâmetros: 0)`
- `public virtual Setup(parâmetros: 1)`
- `public virtual SimCleanup(parâmetros: 1)`
- `public virtual SimDoingBegin(parâmetros: 1)`
- `protected virtual TaskTick(parâmetros: 1)`
- `protected virtual UpdateDestination(parâmetros: 1)`
- `private UpdatePlot(parâmetros: 0)`

### `FollowerTask_Farm+<>c__DisplayClass40_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public plot`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <ProgressTask>b__0(parâmetros: 0)`

### `FollowerTask_Farm+<>c__DisplayClass59_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public siloFertiliser`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <DoingBegin>b__0(parâmetros: 0)`

### `FollowerTask_Farm+<>c__DisplayClass59_1`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public siloSeeder`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <DoingBegin>b__1(parâmetros: 0)`

### `FollowerTask_FarmCropGrowerPorter`

Assembly: `Assembly-CSharp.dll`  
Base: `FollowerTask_FuelPorter`  
Modificadores: `public`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 3)`

### `FollowerTask_SiloSeedPorter`

Assembly: `Assembly-CSharp.dll`  
Base: `FollowerTask_LogisticsPorter`  
Modificadores: `public`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 3)`
- `protected virtual CollectItemsFromStructure(parâmetros: 1)`
- `protected virtual DepositItems(parâmetros: 1)`
- `protected virtual Loop(parâmetros: 1)`

### `FollowerTask_TrippingBalls`

Assembly: `Assembly-CSharp.dll`  
Base: `FollowerTask`  
Modificadores: `public`

Campos relevantes:
- `private cachedBerryBushes`
- `private progress`
- `private targetShrooms`
- `private _follower`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private AnimationState_Event(parâmetros: 2)`
- `public virtual Cleanup(parâmetros: 1)`
- `public GetNextShroomCrop(parâmetros: 0)`
- `protected virtual GetSubTaskCode(parâmetros: 0)`
- `public virtual special-name get_Location(parâmetros: 0)`
- `public virtual special-name get_Type(parâmetros: 0)`
- `public virtual OnDoingBegin(parâmetros: 1)`
- `protected virtual OnStart(parâmetros: 0)`
- `public virtual ReleaseReservations(parâmetros: 0)`
- `public virtual Setup(parâmetros: 1)`
- `public virtual SimDoingBegin(parâmetros: 1)`
- `protected virtual TaskTick(parâmetros: 1)`
- `protected virtual UpdateDestination(parâmetros: 1)`

### `FollowerTask_Undertaker`

Assembly: `Assembly-CSharp.dll`  
Base: `FollowerTask`  
Modificadores: `public`

Campos relevantes:
- `private carryingBody`
- `private droppedBody`
- `private harvestMeat`
- `private pickedUpBody`
- `private _deadBody`
- `private _morgue`
- `private _morgueID`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private AnimationState_Event(parâmetros: 2)`
- `public virtual ClaimReservations(parâmetros: 0)`
- `public virtual Cleanup(parâmetros: 1)`
- `private DropBody(parâmetros: 0)`
- `private FindBody(parâmetros: 1)`
- `private FindMorgue(parâmetros: 0)`
- `private GetNextStructure(parâmetros: 0)`
- `public virtual GetPriorityCategory(parâmetros: 3)`
- `public GetStructure(parâmetros: 1)`
- `protected virtual GetSubTaskCode(parâmetros: 0)`
- `public virtual special-name get_BlockReactTasks(parâmetros: 0)`
- `public virtual special-name get_BlockSocial(parâmetros: 0)`
- `public virtual special-name get_Location(parâmetros: 0)`
- `public virtual special-name get_Type(parâmetros: 0)`
- `private Loop(parâmetros: 0)`
- `protected virtual OnAbort(parâmetros: 0)`
- `protected virtual OnArrive(parâmetros: 0)`
- `public virtual OnDoingBegin(parâmetros: 1)`
- `protected virtual OnEnd(parâmetros: 0)`
- `protected virtual OnStart(parâmetros: 0)`
- `private PickUpBody(parâmetros: 0)`
- `public virtual ReleaseReservations(parâmetros: 0)`
- `private RemoveBodyFromExistence(parâmetros: 0)`
- `public virtual Setup(parâmetros: 1)`
- `public virtual SimDoingBegin(parâmetros: 1)`
- `protected virtual TaskTick(parâmetros: 1)`
- `protected virtual UpdateDestination(parâmetros: 1)`

### `FollowerTrait+TraitType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Aestivation`
- `public static const AgainstSacrifice`
- `public static const Allegiance`
- `public static const AnimalLover`
- `public static const Argumentative`
- `public static const Asceticism`
- `public static const Bastard`
- `public static const BishopOfCult`
- `public static const Blind`
- `public static const BornToTheRot`
- `public static const Cannibal`
- `public static const Celibate`
- `public static const Chionophile`
- `public static const ChosenOne`
- `public static const ColdBlooded`
- `public static const ColdEnthusiast`
- `public static const ConstructionEnthusiast`
- `public static const Coprophiliac`
- `public static const CriminalEvangelizing`
- `public static const CriminalHardened`
- `public static const CriminalReformed`
- `public static const CriminalScarred`
- `public static const Cynical`
- `public static const DeepSleeper`
- `public static const DesensitisedToDeath`
- `public static const Disciple`
- `public static const Disciplinarian`
- `public static const DoctrinalExtremist`
- `public static const DontStarve`
- `public static const Drowsy`
- `public static const EmbraceRot`
- `public static const ExCultLeader`
- `public static const ExistentialDread`
- `public static const Faithful`
- `public static const Faithless`
- `public static const FalseIdols`
- `public static const Fashionable`
- `public static const FearOfDeath`
- `public static const FearOfSickPeople`
- `public static const Fertility`
- `public static const FreezeImmune`
- `public static const FurnaceFollower`
- `public static const LockedLoyal`
- `public static const MissionaryInspired`

### `FontImageNames`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public`

Campos relevantes:
- `public static const Aflame`
- `public static const Ammo`
- `public static const AnimalCow`
- `public static const AnimalCrab`
- `public static const AnimalGoat`
- `public static const AnimalLlama`
- `public static const Animals`
- `public static const AnimalSnail`
- `public static const AnimalSpider`
- `public static const AnimalTurtle`
- `public static const BadTrait`
- `public static const Beetroot`
- `public static const BeholderEye`
- `public static const BeholderEyeRot`
- `public static const Berries`
- `public static const BlackGold`
- `public static const BlackSoul`
- `public static const Blue_Heart`
- `public static const Blue_Heart_Half`
- `public static const Bones`
- `public static const Bop`
- `public static const Brambles`
- `public static const Bribe`
- `public static const BrokenWeaponBlunderbuss`
- `public static const BrokenWeaponChains`
- `public static const BrokenWeaponDagger`
- `public static const BrokenWeaponGauntlets`
- `public static const BrokenWeaponHammer`
- `public static const BrokenWeaponSword`
- `public static const Bully`
- `public static const Cauliflower`
- `public static const ChallengeGold`
- `public static const Charcoal`
- `public static const Chilli`
- `public static const ChopWood`
- `public static const CoinsWhite`
- `public static const Cotton`
- `public static const Crystal`
- `public static const CrystalDoctrineStone`
- `public static const Daycare`
- `public static const FollowerMeat`
- `public static const FollowerMeatRotten`
- `public static const Followers`
- `public static const Followers_Fundementalist`
- `public static const Followers_Misfit`
- `public static const Followers_Utopianist`
- `public static const Harvest`
- `public static const MealFollowerMeat`
- `public static const Necklace_Loyalty`
- `public static const PetFollower`
- `public static const Seed`
- `public static const SeedBeetroot`
- `public static const SeedCauliflower`
- `public static const SeedChilli`
- `public static const SeedCotton`
- `public static const SeedFlowerRed`
- `public static const SeedFlowerWhite`
- `public static const SeedGrapes`
- `public static const SeedHops`
- `public static const SeedMushroom`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public static GetIconByFaction(parâmetros: 1)`
- `public static GetIconByType(parâmetros: 1)`
- `public static GetIconWhiteByType(parâmetros: 1)`
- `public static IconForCommand(parâmetros: 1)`
- `public static IconForRole(parâmetros: 1)`

### `FontImageNames+FollowerCommand`

Assembly: `Assembly-CSharp.dll`  
Base: `System.ValueType`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const AreYouSure`
- `public static const AreYouSureNo`
- `public static const AreYouSureYes`
- `public static const Ascend`
- `public static const BedRest`
- `public static const BeNice`
- `public static const Bless`
- `public static const Brew`
- `public static const Bribe`
- `public static const Build`
- `public static const Bully`
- `public static const ChangeRole`
- `public static const Clean`
- `public static const ClearRubble`
- `public static const ClearWeeds`
- `public static const Cook`
- `public static const CuddleBaby`
- `public static const CutTrees`
- `public static const Dance`
- `public static const DemandDevotion`
- `public static const DemandLoyalty`
- `public static const DrinkSomething`
- `public static const EatSomething`
- `public static const ExtortMoney`
- `public static const Farmer`
- `public static const FavouriteFood`
- `public static const FollowPlayer`
- `public static const ForageBerries`
- `public static const Gift`
- `public static const GiveItem`
- `public static const GiveWorkerCommand`
- `public static const GodTear`
- `public static const Harvest`
- `public static const Hide`
- `public static const Imprison`
- `public static const Intimidate`
- `public static const Janitor`
- `public static const LevelUp`
- `public static const Logistics`
- `public static const MakeDemand`
- `public static const MealFollowerMeat`
- `public static const PetFollower`

### `GetColorPalette`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public MyColor`
- `public UnderwaterColor`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`

### `GroundType`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Enum`  
Modificadores: `public sealed`

Campos relevantes:
- `public static const Bush`
- `public static const Grass`
- `public static const Hard`
- `public static const Ice`
- `public static const None`
- `public static const Sand`
- `public static const Snow`
- `public value__`
- `public static const Water`
- `public static const Woodland`

### `HarvestTotem`

Assembly: `Assembly-CSharp.dll`  
Base: `Interaction`  
Modificadores: `public`

Campos relevantes:
- `private Activating`
- `public static Centre`
- `private static currentInstanceIndex`
- `private Delay`
- `public DevotionReady`
- `private Distance`
- `private distanceChanged`
- `private DistanceRadius`
- `public DistanceToTriggerDeposits`
- `public static EFFECTIVE_DISTANCE`
- `private FadeOut`
- `private FrameIntervalOffset`
- `private static HarvestTotems`
- `private instanceIndex`
- `private static instances`
- `private static isUpdateRunning`
- `private static readonly lockObject`
- `private playerMask`
- `public RangeSprite`
- `public ReceiveSoulPosition`
- `private sString`
- `private Structure`
- `private UpdateInterval`
- `private XpBar`
- `private _updatePos`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `public virtual EndIndicateHighlighted(parâmetros: 1)`
- `public virtual GetLabel(parâmetros: 0)`
- `public special-name get_StructureBrain(parâmetros: 0)`
- `private GivePlayerSoul(parâmetros: 0)`
- `public virtual IndicateHighlighted(parâmetros: 1)`
- `private OnBrainAssigned(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `protected virtual OnDisable(parâmetros: 0)`
- `public virtual OnDisableInteraction(parâmetros: 0)`
- `public virtual OnDrawGizmos(parâmetros: 0)`
- `protected virtual OnEnable(parâmetros: 0)`
- `public virtual OnEnableInteraction(parâmetros: 0)`
- `public virtual OnInteract(parâmetros: 1)`
- `private OnSoulsGained(parâmetros: 1)`
- `private OnStructuresPlaced(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `protected virtual Update(parâmetros: 0)`
- `private UpdateBar(parâmetros: 0)`
- `public virtual UpdateLocalisation(parâmetros: 0)`

### `HazardRiver`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private static readonly AnimatedOffsetUVX1`
- `public bankEdgePath`
- `public bankPath`
- `public colliderWidthMultiplier`
- `public dressingGap`
- `public dressingOffset`
- `public dressingScaleMin`
- `public dressingScaleRange`
- `public dressingXRange`
- `public dressingYRange`
- `public edgeDressingPrefab`
- `private foundPlayer`
- `public generateEdgeDressing`
- `private inTrigger`
- `private loopedSound`
- `private MaxDistanceSFX`
- `public playerInWater`
- `public riverPath`
- `private riverPathPositions`
- `private riverPathTransform`
- `public SFXIntensity`
- `private soundOffset`
- `public waterInteractionRiver`
- `public waterScrollAnimator`
- `private waterSpeed`
- `private _riverDriedUp`
- `private _waterSpeedMultiplier`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <RoomLockController_OnRoomCleared>b__38_0(parâmetros: 0)`
- `private <RoomLockController_OnRoomCleared>b__38_1(parâmetros: 1)`
- `private <RoomLockController_OnRoomCleared>b__38_2(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private FixedUpdate(parâmetros: 0)`
- `private special-name get_riverDriedUp(parâmetros: 0)`
- `private special-name get_waterSpeedMultiplier(parâmetros: 0)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnTriggerEnter2D(parâmetros: 1)`
- `private OnTriggerExit2D(parâmetros: 1)`
- `private OnTriggerStay2D(parâmetros: 1)`
- `private RoomLockController_OnRoomCleared(parâmetros: 0)`
- `private special-name set_riverDriedUp(parâmetros: 1)`
- `private special-name set_waterSpeedMultiplier(parâmetros: 1)`
- `private Start(parâmetros: 0)`
- `private WaitForPlayerLoop(parâmetros: 0)`

### `HealingWaterFade`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public BlackWater`
- `public BlueWater`
- `public HealingComponent`
- `public HeartGem`
- `public HeartGemBroken`
- `public SplashComponent`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `public CrossFade(parâmetros: 0)`
- `private CrossFadeRoutine(parâmetros: 0)`

### `HealingWaterFade+<CrossFadeRoutine>d__7`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `private <>1__state`
- `private <>2__current`
- `public <>4__this`
- `private <CurrentColor>5__2`
- `private <Duration>5__5`
- `private <Progress>5__4`
- `private <TargetColor>5__3`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 1)`
- `private virtual MoveNext(parâmetros: 0)`
- `private virtual special-name System.Collections.Generic.IEnumerator<System.Object>.get_Current(parâmetros: 0)`
- `private virtual special-name System.Collections.IEnumerator.get_Current(parâmetros: 0)`
- `private virtual System.Collections.IEnumerator.Reset(parâmetros: 0)`
- `private virtual System.IDisposable.Dispose(parâmetros: 0)`

### `Health`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private <BurnImmune>k__BackingField`
- `private <BurnParticles>k__BackingField`
- `private <burnTickDuration>k__BackingField`
- `private <burnTimer>k__BackingField`
- `private <CanBeFreezedInCustscene>k__BackingField`
- `private <CharmImmune>k__BackingField`
- `private <charmParticles>k__BackingField`
- `private <charmTimer>k__BackingField`
- `private <ElectrifiedImmune>k__BackingField`
- `private <electrifiedParticles>k__BackingField`
- `private <electrifiedTickDuration>k__BackingField`
- `private <electrifiedTimer>k__BackingField`
- `private <enemyBurnDamage>k__BackingField`
- `private <enemyElectrifiedDamage>k__BackingField`
- `private <enemyPoisonDamage>k__BackingField`
- `private <IceImmune>k__BackingField`
- `private <iceParticles>k__BackingField`
- `private <iceTimer>k__BackingField`
- `private <IsHidden>k__BackingField`
- `private <IsImmuneToAllStasis>k__BackingField`
- `private <poisonedParticles>k__BackingField`
- `private <PoisonImmune>k__BackingField`
- `private <poisonTickDuration>k__BackingField`
- `private <poisonTimer>k__BackingField`
- `public static allUnits`
- `public ArmoredFront`
- `public ArrowAttackVulnerability`
- `public attackers`
- `public AttackerToBlock`
- `public AttackPositions`
- `public autoAimAttractionFactor`
- `public BlackSoulOnHit`
- `public bloodColor`
- `public BloodOnDie`
- `public BloodOnDieParticlesAmount`
- `public BloodOnDieParticlesMultiplyer`
- `public BloodOnHit`
- `private burnAttacker`
- `protected burnCounter`
- `private BurnLoopInstance`
- `private cachedSpineComponentsForFreeze`
- `private EffectFreezeLoopSFX`
- `private EffectFreezeStartSFX`
- `private EffectFreezeStopSFX`
- `private EffectPlayerBurnReminderSFX`
- `public followers`
- `private FreezeLoopInstance`
- `public ImmuneToPlayer`
- `public static isGlobalTimeFreeze`
- `public isPlayer`
- `public isPlayerAlly`
- `private OnFreezeTime`
- `private OnFreezeTimeCleared`
- `private playerBurnStartSFXTimer`
- `public playerFarming`
- `public static playerTeam`
- `private playerWeapon`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <AddBurn>b__435_0(parâmetros: 1)`
- `private <AddCharm>b__324_0(parâmetros: 1)`
- `private <AddIce>b__348_0(parâmetros: 1)`
- `private <AddPoison>b__293_0(parâmetros: 1)`
- `internal static <DealDamage>g__DamageEnemy|228_1(parâmetros: 1)`
- `private <PlayElectrifiedParticles>b__399_0(parâmetros: 1)`
- `public AddBurn(parâmetros: 3)`
- `public AddCharm(parâmetros: 0)`
- `public AddElectrified(parâmetros: 1)`
- `public AddFreezeTime(parâmetros: 1)`
- `public AddIce(parâmetros: 1)`
- `public AddPoison(parâmetros: 2)`
- `public static AddToTeam(parâmetros: 2)`
- `public special-name add_OnAddCharm(parâmetros: 1)`
- `public special-name add_OnBurned(parâmetros: 1)`
- `public special-name add_OnBurnedFailed(parâmetros: 1)`
- `public special-name add_OnBurnHit(parâmetros: 1)`
- `public special-name add_OnCharmed(parâmetros: 1)`
- `public special-name add_OnDamaged(parâmetros: 1)`
- `public special-name add_OnDamageNegated(parâmetros: 1)`
- `public special-name add_OnDie(parâmetros: 1)`
- `public static special-name add_OnDieAny(parâmetros: 1)`
- `public special-name add_OnDieEarly(parâmetros: 1)`
- `public special-name add_OnElectrified(parâmetros: 1)`
- `public special-name add_OnFreezeTime(parâmetros: 1)`
- `public special-name add_OnFreezeTimeCleared(parâmetros: 1)`
- `public special-name add_OnHit(parâmetros: 1)`
- `public special-name add_OnHitEarly(parâmetros: 1)`
- `public special-name add_OnHitForceBossHUD(parâmetros: 1)`
- `public special-name add_OnIced(parâmetros: 1)`
- `public special-name add_OnInitHP(parâmetros: 1)`
- `public special-name add_OnPenetrationHit(parâmetros: 1)`
- `public special-name add_OnPoisoned(parâmetros: 1)`
- `public special-name add_OnPoisonedHit(parâmetros: 1)`
- `public special-name add_OnStasisCleared(parâmetros: 1)`
- `private ApplyHeartEffects(parâmetros: 1)`
- `private ApplyIceSpeed(parâmetros: 0)`
- `public ApplyStasisImmunity(parâmetros: 0)`
- `public ClearFreezeTime(parâmetros: 0)`
- `public static GetSpellOwner(parâmetros: 1)`
- `public special-name get_CanBeFreezedInCustscene(parâmetros: 0)`
- `protected virtual special-name get_playerBurnDamage(parâmetros: 0)`
- `protected virtual special-name get_playerElectrifiedDamage(parâmetros: 0)`
- `protected virtual special-name get_playerPoisonDamage(parâmetros: 0)`
- `public special-name remove_OnFreezeTime(parâmetros: 1)`
- `public special-name remove_OnFreezeTimeCleared(parâmetros: 1)`
- `public special-name set_CanBeFreezedInCustscene(parâmetros: 1)`

### `Health+<>c__DisplayClass228_0`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `private sealed`

Campos relevantes:
- `public <>4__this`
- `public attackerPlayerFarming`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `internal <DealDamage>b__2(parâmetros: 0)`

### `HUD_ActiveTrinkets`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public static activeTrinkets`
- `private activeTrinketsId`
- `public animationCurve`
- `public CardPrefab`
- `public movePosition`
- `public playerFarming`
- `private _cards`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private CardAnimateDestroy(parâmetros: 1)`
- `private CardAnimateIn(parâmetros: 1)`
- `public Init(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnTrinketAdded(parâmetros: 2)`
- `private OnTrinketRemoved(parâmetros: 2)`
- `private OnTrinketsChanged(parâmetros: 1)`

### `HUD_ActiveTrinketsCoOp`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public static activeTrinkets`
- `private activeTrinketsId`
- `public animationCurve`
- `public CardPrefab`
- `public movePosition`
- `public playerFarming`
- `private wasOff`
- `private _cards`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private CardAnimateIn(parâmetros: 1)`
- `public Init(parâmetros: 1)`
- `private OnDestroy(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnRomanNumeralSettingChanged(parâmetros: 1)`
- `private OnTrinketAdded(parâmetros: 2)`
- `private OnTrinketRemoved(parâmetros: 2)`
- `private OnTrinketsChanged(parâmetros: 1)`

### `HUD_BlackSoul`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `private canvasGroup`
- `public ConversationEntryTutorial`
- `public FollowerTokensObject`
- `public HUD_BlackSoulNotification`
- `public ParseTokens`
- `public particleSystem`
- `public playerFarming`
- `public ProgressBar`
- `public ProgressBarInstant`
- `public RingsObject`
- `public TokenText`
- `public TutorialObject`
- `private TutorialRectTransform`
- `public static UpgradeTargets`

Métodos relevantes:
- `private static special-name .cctor(parâmetros: 0)`
- `public special-name .ctor(parâmetros: 0)`
- `private <DoTutorial>b__15_0(parâmetros: 0)`
- `public DoTutorial(parâmetros: 0)`
- `private EndTutorial(parâmetros: 0)`
- `private EndTutorialRoutine(parâmetros: 0)`
- `private ExitTutorialRoutine(parâmetros: 0)`
- `public GetUpgradeTarget(parâmetros: 0)`
- `public Init(parâmetros: 1)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnGetBlackSoul(parâmetros: 2)`
- `private OnGetFollowerToken(parâmetros: 0)`
- `private ScaleProgressBarRoutine(parâmetros: 0)`
- `private SmoothStepRoutine(parâmetros: 0)`
- `private Start(parâmetros: 0)`
- `private StartTutorialRoutine(parâmetros: 0)`
- `private UpdateProgressBar(parâmetros: 0)`

### `HUD_Hearts`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public activeTrinkets`
- `public activeTrinketsCoOp`
- `public coopIndicatorIcon`
- `private count`
- `private createdloop`
- `public currentCurse`
- `public currentRelic`
- `public currentWeapon`
- `public faithAmmo`
- `public faithAmmoContainer`
- `public HeartIcons`
- `private heartsSpacer`
- `public isLamb`
- `private loopedSound`
- `public playerFarming`
- `private swordCurseContainer`
- `public _health`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private Awake(parâmetros: 0)`
- `private CheckCoOp(parâmetros: 0)`
- `private ClearHealthEvents(parâmetros: 0)`
- `public GetNextPosition(parâmetros: 0)`
- `public InitBase(parâmetros: 1)`
- `public InitDungeon(parâmetros: 1)`
- `private lowHealthCheck(parâmetros: 0)`
- `public LowHealthCheckUpdate(parâmetros: 0)`
- `private lowHealthEffect(parâmetros: 2)`
- `private OnDestroy(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnHPUpdated(parâmetros: 1)`
- `private OnTotalHPUpdated(parâmetros: 1)`
- `private PlayerRelicOnOnRelicConsumed(parâmetros: 2)`
- `private PlayerRelicOnOnRelicEquipped(parâmetros: 2)`
- `private SetCurse(parâmetros: 3)`
- `private SetWeapon(parâmetros: 3)`
- `public StopLoopedSound(parâmetros: 0)`
- `private UpdateHearts(parâmetros: 2)`

### `HUD_SoulsBlack`

Assembly: `Assembly-CSharp.dll`  
Base: `BaseMonoBehaviour`  
Modificadores: `public`

Campos relevantes:
- `public Count`
- `private Delay`
- `public Delta`
- `private DeltaColor`
- `private DeltaFade`
- `private FadeDelay`
- `public playerFarming`
- `private _currentCount`
- `private _currentdelta`

Métodos relevantes:
- `public special-name .ctor(parâmetros: 0)`
- `private special-name get_CurrentCount(parâmetros: 0)`
- `public special-name get_CurrentDelta(parâmetros: 0)`
- `private OnDisable(parâmetros: 0)`
- `private OnEnable(parâmetros: 0)`
- `private OnGetSoul(parâmetros: 2)`
- `private OnResetBlackSouls(parâmetros: 1)`
- `private special-name set_CurrentCount(parâmetros: 1)`
- `public special-name set_CurrentDelta(parâmetros: 1)`
- `private Update(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Conversation_NPC_FollowerOnboarding`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_BuildFarm(parâmetros: 0)`
- `public static special-name get_BuildHouse(parâmetros: 0)`
- `public static special-name get_BuildRefinery(parâmetros: 0)`
- `public static special-name get_BuildResourceYard(parâmetros: 0)`
- `public static special-name get_CleanUpBase(parâmetros: 0)`
- `public static special-name get_CureDissenter(parâmetros: 0)`
- `public static special-name get_MakeMoreFood(parâmetros: 0)`
- `public static special-name get_NameCult(parâmetros: 0)`
- `public static special-name get_NameCult2(parâmetros: 0)`
- `public static special-name get_SickFollower(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Conversation_NPC_SeedMarketPlace_PostGame`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get__0(parâmetros: 0)`
- `public static special-name get__1(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+DoctrineUpgradeSystem`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Afterlife(parâmetros: 0)`
- `public static special-name get_Afterlife1(parâmetros: 0)`
- `public static special-name get_Afterlife2(parâmetros: 0)`
- `public static special-name get_Afterlife3(parâmetros: 0)`
- `public static special-name get_Afterlife4(parâmetros: 0)`
- `public static special-name get_Allegiance(parâmetros: 0)`
- `public static special-name get_Asceticism(parâmetros: 0)`
- `public static special-name get_BASE_GAME(parâmetros: 0)`
- `public static special-name get_DeathSacrifice_BuildingGoodGraves(parâmetros: 0)`
- `public static special-name get_DeathSacrifice_BuildingReturnToEarth(parâmetros: 0)`
- `public static special-name get_DeathSacrifice_Funeral(parâmetros: 0)`
- `public static special-name get_DeathSacrifice_RessurectionRitual(parâmetros: 0)`
- `public static special-name get_DeathSacrifice_TraitDesensitisedToDeath(parâmetros: 0)`
- `public static special-name get_DeathSacrifice_TraitOldDieYoung(parâmetros: 0)`
- `public static special-name get_DeathSacrifice_TraitRespectElders(parâmetros: 0)`
- `public static special-name get_DeathSacrifice_TraitSacrificeEnthusiast(parâmetros: 0)`
- `public static special-name get_DeclareDoctrine(parâmetros: 0)`
- `public static special-name get_DELETED(parâmetros: 0)`
- `public static special-name get_DoctrinalDecision(parâmetros: 0)`
- `public static special-name get_DoctrineUnlocked(parâmetros: 0)`
- `public static special-name get_Food(parâmetros: 0)`
- `public static special-name get_Food1(parâmetros: 0)`
- `public static special-name get_Food2(parâmetros: 0)`
- `public static special-name get_Food3(parâmetros: 0)`
- `public static special-name get_Food4(parâmetros: 0)`
- `public static special-name get_Hedonism(parâmetros: 0)`
- `public static special-name get_LawAndOrder(parâmetros: 0)`
- `public static special-name get_LawAndOrder1(parâmetros: 0)`
- `public static special-name get_LawAndOrder2(parâmetros: 0)`
- `public static special-name get_LawAndOrder3(parâmetros: 0)`
- `public static special-name get_LawAndOrder4(parâmetros: 0)`
- `public static special-name get_LawOrder_AscendFollower(parâmetros: 0)`
- `public static special-name get_LawOrder_AssignFaithEnforcerRitual(parâmetros: 0)`
- `public static special-name get_LawOrder_AssignTaxCollectorRitual(parâmetros: 0)`
- `public static special-name get_LawOrder_FightPitRitual(parâmetros: 0)`
- `public static special-name get_LawOrder_JudgementRitual(parâmetros: 0)`
- `public static special-name get_LawOrder_MurderFollower(parâmetros: 0)`
- `public static special-name get_LawOrder_TraitDisciplinarian(parâmetros: 0)`
- `public static special-name get_LawOrder_TraitLibertarian(parâmetros: 0)`
- `public static special-name get_Pleasure(parâmetros: 0)`
- `public static special-name get_Pleasure_Fertility(parâmetros: 0)`
- `public static special-name get_Special_ReadMind(parâmetros: 0)`
- `public static special-name get_Sustenance_TraitHarvestRitual(parâmetros: 0)`
- `public static special-name get_UnlockType_FollowerAbility(parâmetros: 0)`
- `public static special-name get_Winter_Follower_Wedding_Ritual(parâmetros: 0)`
- `public static special-name get_Winter_FurnaceFollower(parâmetros: 0)`
- `public static special-name get_Winter_RanchHarvest(parâmetros: 0)`
- `public static special-name get_WorkWorship_Inspire(parâmetros: 0)`
- `public static special-name get_WorkWorship_Intimidate(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+DoctrineUpgradeSystem_Pleasure_Fertility`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+DoctrineUpgradeSystem_Sustenance_TraitHarvestRitual`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Description_WINTER(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+DoctrineUpgradeSystem_Winter_RanchHarvest`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerInteractions`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_AbortGivingQuest_0_Abort(parâmetros: 0)`
- `public static special-name get_AbortGivingQuest_1_Abort(parâmetros: 0)`
- `public static special-name get_AbortGivingQuest_2_Abort(parâmetros: 0)`
- `public static special-name get_AbortGivingQuest_3_Abort(parâmetros: 0)`
- `public static special-name get_AbortGivingQuest_4_Abort(parâmetros: 0)`
- `public static special-name get_AbortGivingQuest_5_Abort(parâmetros: 0)`
- `public static special-name get_AbortGivingQuest_6_Abort(parâmetros: 0)`
- `public static special-name get_AbortGivingQuest_7_Abort(parâmetros: 0)`
- `public static special-name get_AcceptQuest(parâmetros: 0)`
- `public static special-name get_AlreadyBribed(parâmetros: 0)`
- `public static special-name get_AlreadyGivenBlessing(parâmetros: 0)`
- `public static special-name get_AlreadyGivenSermon(parâmetros: 0)`
- `public static special-name get_AlreadyHaveNecklace(parâmetros: 0)`
- `public static special-name get_AlreadyHavePet(parâmetros: 0)`
- `public static special-name get_AlreadyInspired(parâmetros: 0)`
- `public static special-name get_AlreadyIntimidated(parâmetros: 0)`
- `public static special-name get_AlreadyPaidTithes(parâmetros: 0)`
- `public static special-name get_AlreadyReeducated(parâmetros: 0)`
- `public static special-name get_AlreadySmooched(parâmetros: 0)`
- `public static special-name get_AreYouSure(parâmetros: 0)`
- `public static special-name get_AreYouSureNo(parâmetros: 0)`
- `public static special-name get_AreYouSureYes(parâmetros: 0)`
- `public static special-name get_BackToWork(parâmetros: 0)`
- `public static special-name get_BASE_GAME(parâmetros: 0)`
- `public static special-name get_BedRest(parâmetros: 0)`
- `public static special-name get_Bless(parâmetros: 0)`
- `public static special-name get_BreakUpFight(parâmetros: 0)`
- `public static special-name get_Brew(parâmetros: 0)`
- `public static special-name get_Bribe(parâmetros: 0)`
- `public static special-name get_Build(parâmetros: 0)`
- `public static special-name get_Bully(parâmetros: 0)`
- `public static special-name get_Calm(parâmetros: 0)`
- `public static special-name get_CantEatFasting(parâmetros: 0)`
- `public static special-name get_CantSendToNursery(parâmetros: 0)`
- `public static special-name get_ChanceToCauseFeral(parâmetros: 0)`
- `public static special-name get_ChanceToCauseStinky(parâmetros: 0)`
- `public static special-name get_Clean(parâmetros: 0)`
- `public static special-name get_ClearRubble(parâmetros: 0)`
- `public static special-name get_CollectTax(parâmetros: 0)`
- `public static special-name get_CompletedQuest_0(parâmetros: 0)`
- `public static special-name get_Farmer(parâmetros: 0)`
- `public static special-name get_Farmer_2(parâmetros: 0)`
- `public static special-name get_FeedFollowerMeat(parâmetros: 0)`
- `public static special-name get_FOLLOWER_QUESTS(parâmetros: 0)`
- `public static special-name get_FollowPlayer(parâmetros: 0)`
- `public static special-name get_GENERAL_FOLLOWER_INTERACTIONS(parâmetros: 0)`
- `public static special-name get_Harvest(parâmetros: 0)`
- `public static special-name get_Intimidate(parâmetros: 0)`
- `public static special-name get_MealFollowerMeat(parâmetros: 0)`
- `public static special-name get_NoFollowers(parâmetros: 0)`
- `public static special-name get_NoFollowersAvailable(parâmetros: 0)`
- `public static special-name get_PetFollower(parâmetros: 0)`
- `public static special-name get_StopFollowingPlayer(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerInteractions_Farmer`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerInteractions_Farmer_2`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerInteractions_GiveQuest_PerformRitual`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Ritual_AlmsToPoor(parâmetros: 0)`
- `public static special-name get_Ritual_AssignFaithEnforcer(parâmetros: 0)`
- `public static special-name get_Ritual_AssignTaxCollector(parâmetros: 0)`
- `public static special-name get_Ritual_Brainwashing(parâmetros: 0)`
- `public static special-name get_Ritual_Cannibal(parâmetros: 0)`
- `public static special-name get_Ritual_ConsumeFollower(parâmetros: 0)`
- `public static special-name get_Ritual_DonationRitual(parâmetros: 0)`
- `public static special-name get_Ritual_DrinkingFestival(parâmetros: 0)`
- `public static special-name get_Ritual_Enlightenment(parâmetros: 0)`
- `public static special-name get_Ritual_Fast(parâmetros: 0)`
- `public static special-name get_Ritual_FasterBuilding(parâmetros: 0)`
- `public static special-name get_Ritual_Feast(parâmetros: 0)`
- `public static special-name get_Ritual_Fightpit(parâmetros: 0)`
- `public static special-name get_Ritual_FishingRitual(parâmetros: 0)`
- `public static special-name get_Ritual_FollowerWedding(parâmetros: 0)`
- `public static special-name get_Ritual_Funeral(parâmetros: 0)`
- `public static special-name get_Ritual_HarvestRitual(parâmetros: 0)`
- `public static special-name get_Ritual_Holiday(parâmetros: 0)`
- `public static special-name get_Ritual_RanchHarvest(parâmetros: 0)`
- `public static special-name get_Ritual_RanchMeat(parâmetros: 0)`
- `public static special-name get_Ritual_Ressurect(parâmetros: 0)`
- `public static special-name get_Ritual_Sacrifice(parâmetros: 0)`
- `public static special-name get_Ritual_Snowman(parâmetros: 0)`
- `public static special-name get_Ritual_Wedding(parâmetros: 0)`
- `public static special-name get_Ritual_WorkThroughNight(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerInteractions_GiveQuest_PerformRitual_Ritual_HarvestRitual`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Heket(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerInteractions_GiveQuest_PerformRitual_Ritual_HarvestRitual_Heket`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Complete(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerInteractions_GiveQuest_PerformRitual_Ritual_RanchHarvest`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Complete(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerInteractions_Harvest`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_NotAvailable(parâmetros: 0)`
- `public static special-name get_NotReady(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerInteractions_Harvest_Crystals`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerInteractions_Harvest_Milk`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerInteractions_Harvest_Seeds`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerInteractions_Harvest_Silk`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerInteractions_Harvest_Wood`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerInteractions_Harvest_Wool`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerThoughts`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Aestivation(parâmetros: 0)`
- `public static special-name get_AfterHibernation(parâmetros: 0)`
- `public static special-name get_AfterHoliday(parâmetros: 0)`
- `public static special-name get_AlmsToThePoorRitual(parâmetros: 0)`
- `public static special-name get_AlmsToThePoorRitual_Midas(parâmetros: 0)`
- `public static special-name get_AngryAboutFasting(parâmetros: 0)`
- `public static special-name get_AteBadMealFish(parâmetros: 0)`
- `public static special-name get_AteFollowerMeal(parâmetros: 0)`
- `public static special-name get_AteFollowerMealCannibal(parâmetros: 0)`
- `public static special-name get_AteGoodMeal(parâmetros: 0)`
- `public static special-name get_AteGoodMealFish(parâmetros: 0)`
- `public static special-name get_AteGrassMealGrassEater(parâmetros: 0)`
- `public static special-name get_AteMeal(parâmetros: 0)`
- `public static special-name get_AtePoopMeal(parâmetros: 0)`
- `public static special-name get_AteRawFood(parâmetros: 0)`
- `public static special-name get_AteRottenFollowerMeal(parâmetros: 0)`
- `public static special-name get_AteRottenFollowerMealCannibal(parâmetros: 0)`
- `public static special-name get_AteRottenMeal(parâmetros: 0)`
- `public static special-name get_AteSpecialMealBad(parâmetros: 0)`
- `public static special-name get_AteSpecialMealGood(parâmetros: 0)`
- `public static special-name get_AttendedEnemyFuneral(parâmetros: 0)`
- `public static special-name get_AttendedFriendFuneral(parâmetros: 0)`
- `public static special-name get_AttendedStrangerFuneral(parâmetros: 0)`
- `public static special-name get_AttendedWedding(parâmetros: 0)`
- `public static special-name get_AttendedWeddingSpouse(parâmetros: 0)`
- `public static special-name get_BadChat(parâmetros: 0)`
- `public static special-name get_BASE_GAME___ALL_UPDATES(parâmetros: 0)`
- `public static special-name get_Bastard_1(parâmetros: 0)`
- `public static special-name get_Bastard_2(parâmetros: 0)`
- `public static special-name get_Bastard_3(parâmetros: 0)`
- `public static special-name get_BathroomOuthouse(parâmetros: 0)`
- `public static special-name get_BathroomOuthouse2(parâmetros: 0)`
- `public static special-name get_BathroomOutside(parâmetros: 0)`
- `public static special-name get_BecomeStarving(parâmetros: 0)`
- `public static special-name get_BeforeHibernation(parâmetros: 0)`
- `public static special-name get_BiggestNeed_BrokenBed(parâmetros: 0)`
- `public static special-name get_BiggestNeed_Dissenter(parâmetros: 0)`
- `public static special-name get_BiggestNeed_Exhausted(parâmetros: 0)`
- `public static special-name get_BiggestNeed_Homeless(parâmetros: 0)`
- `public static special-name get_BiggestNeed_Hungry(parâmetros: 0)`
- `public static special-name get_FollowerAscended(parâmetros: 0)`
- `public static special-name get_FollowerBrainwashed(parâmetros: 0)`
- `public static special-name get_FollowerBrainwashedSubstanceBanned(parâmetros: 0)`
- `public static special-name get_FollowerBrainwashedSubstanceEncouraged(parâmetros: 0)`
- `public static special-name get_FollowerIsElderlyHateElderly(parâmetros: 0)`
- `public static special-name get_FollowerIsElderlyLoveElderly(parâmetros: 0)`
- `public static special-name get_FollowerWeddingRitual(parâmetros: 0)`
- `public static special-name get_FollowerWedding_1(parâmetros: 0)`
- `public static special-name get_FollowerWedding_2(parâmetros: 0)`
- `public static special-name get_FollowerWedding_3(parâmetros: 0)`
- `public static special-name get_FurnaceFollower(parâmetros: 0)`
- `public static special-name get_GaveConfessionAnnoyed(parâmetros: 0)`
- `public static special-name get_GaveConfessionAnxious(parâmetros: 0)`
- `public static special-name get_GaveConfessionDivine(parâmetros: 0)`
- `public static special-name get_GaveConfessionEcstatic(parâmetros: 0)`
- `public static special-name get_GaveConfessionHappy(parâmetros: 0)`
- `public static special-name get_GaveConfessionHonoured(parâmetros: 0)`
- `public static special-name get_HappyToSeeDeadBody(parâmetros: 0)`
- `public static special-name get_Inspired_0(parâmetros: 0)`
- `public static special-name get_Inspired_1(parâmetros: 0)`
- `public static special-name get_Inspired_2(parâmetros: 0)`
- `public static special-name get_Inspired_3(parâmetros: 0)`
- `public static special-name get_Inspired_4(parâmetros: 0)`
- `public static special-name get_Intimidated(parâmetros: 0)`
- `public static special-name get_LeaderMurderedAFollower(parâmetros: 0)`
- `public static special-name get_LeaderMurderedAFollowerHateElderly(parâmetros: 0)`
- `public static special-name get_LeaderMurderedAFollowerLoveElderly(parâmetros: 0)`
- `public static special-name get_RanchHarvest(parâmetros: 0)`
- `public static special-name get_SacrificedOldFollower(parâmetros: 0)`
- `public static special-name get_SawYouButcheringDeadFollower(parâmetros: 0)`
- `public static special-name get_SawYouButcheringDeadFollowerCannibalTrait(parâmetros: 0)`
- `public static special-name get_SleptThroughYouButcheringDeadFollower(parâmetros: 0)`
- `public static special-name get_WinterInspired_1(parâmetros: 0)`
- `public static special-name get_WinterInspired_2(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerThoughts_HappyToSeeDeadBody`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+FollowerThoughts_RanchHarvest`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Interactions`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_AbilityScreen(parâmetros: 0)`
- `public static special-name get_AbsolveSin(parâmetros: 0)`
- `public static special-name get_AddAnimals(parâmetros: 0)`
- `public static special-name get_AddFuel(parâmetros: 0)`
- `public static special-name get_AddIngredients(parâmetros: 0)`
- `public static special-name get_AlreadyPlayedToday(parâmetros: 0)`
- `public static special-name get_AlreadyTakenConfession(parâmetros: 0)`
- `public static special-name get_ALTCorruptedShrine7(parâmetros: 0)`
- `public static special-name get_ALTCorruptedShrine8(parâmetros: 0)`
- `public static special-name get_AnimalSacrifice(parâmetros: 0)`
- `public static special-name get_BaseChest(parâmetros: 0)`
- `public static special-name get_BASE_GAME___ALL_UPDATES(parâmetros: 0)`
- `public static special-name get_BeginDrinking(parâmetros: 0)`
- `public static special-name get_BloodSacrafice(parâmetros: 0)`
- `public static special-name get_BreakIce(parâmetros: 0)`
- `public static special-name get_Brew(parâmetros: 0)`
- `public static special-name get_Build(parâmetros: 0)`
- `public static special-name get_BuildSnowman(parâmetros: 0)`
- `public static special-name get_BurnAnimal(parâmetros: 0)`
- `public static special-name get_BurnBody(parâmetros: 0)`
- `public static special-name get_Bury(parâmetros: 0)`
- `public static special-name get_BuryBody(parâmetros: 0)`
- `public static special-name get_Buy(parâmetros: 0)`
- `public static special-name get_BuyCrownAbility(parâmetros: 0)`
- `public static special-name get_BuyRobeDesign(parâmetros: 0)`
- `public static special-name get_Call(parâmetros: 0)`
- `public static special-name get_Cancel(parâmetros: 0)`
- `public static special-name get_CantAfford(parâmetros: 0)`
- `public static special-name get_CantBeResurrected(parâmetros: 0)`
- `public static special-name get_Catch(parâmetros: 0)`
- `public static special-name get_CatchCritter(parâmetros: 0)`
- `public static special-name get_CatchGhost(parâmetros: 0)`
- `public static special-name get_Challenge(parâmetros: 0)`
- `public static special-name get_Choose(parâmetros: 0)`
- `public static special-name get_ChooseMissionary(parâmetros: 0)`
- `public static special-name get_ChooseRecipe(parâmetros: 0)`
- `public static special-name get_ChopWood(parâmetros: 0)`
- `public static special-name get_Claim(parâmetros: 0)`
- `public static special-name get_Clean(parâmetros: 0)`
- `public static special-name get_CleanBurntFood(parâmetros: 0)`
- `public static special-name get_CoopRevive(parâmetros: 0)`
- `public static special-name get_CoopReviveCannotAfford(parâmetros: 0)`
- `public static special-name get_DepositAllSeeds(parâmetros: 0)`
- `public static special-name get_FarmFertilize(parâmetros: 0)`
- `public static special-name get_FarmPlant(parâmetros: 0)`
- `public static special-name get_FarmWater(parâmetros: 0)`
- `public static special-name get_FollowersMating(parâmetros: 0)`
- `public static special-name get_HarvestMeat(parâmetros: 0)`
- `public static special-name get_HarvestRottenMeat(parâmetros: 0)`
- `public static special-name get_IndoctrinateFollowerBeforeBuilding(parâmetros: 0)`
- `public static special-name get_InviteFollowers(parâmetros: 0)`
- `public static special-name get_NoFollowers(parâmetros: 0)`
- `public static special-name get_PickSozoSeed(parâmetros: 0)`
- `public static special-name get_PickWitheredCrop(parâmetros: 0)`
- `public static special-name get_ReIndoctrinateFollower(parâmetros: 0)`
- `public static special-name get_RemindHint(parâmetros: 0)`
- `public static special-name get_RequiresMoreFollowers(parâmetros: 0)`
- `public static special-name get_SacrificeFollower(parâmetros: 0)`
- `public static special-name get_SacrificeFollowerSubtitle(parâmetros: 0)`
- `public static special-name get_SacrificeFollowerToOpen(parâmetros: 0)`
- `public static special-name get_SeedShop(parâmetros: 0)`
- `public static special-name get_TakeConfession(parâmetros: 0)`
- `public static special-name get_WaterFrozen(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Inventory`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_ANIMAL_COW(parâmetros: 0)`
- `public static special-name get_ANIMAL_CRAB(parâmetros: 0)`
- `public static special-name get_ANIMAL_GOAT(parâmetros: 0)`
- `public static special-name get_ANIMAL_LLAMA(parâmetros: 0)`
- `public static special-name get_ANIMAL_SNAIL(parâmetros: 0)`
- `public static special-name get_ANIMAL_SPIDER(parâmetros: 0)`
- `public static special-name get_ANIMAL_TURTLE(parâmetros: 0)`
- `public static special-name get_BASE_GAME(parâmetros: 0)`
- `public static special-name get_BEETROOT(parâmetros: 0)`
- `public static special-name get_BEHOLDER_EYE(parâmetros: 0)`
- `public static special-name get_BEHOLDER_EYE_ROT(parâmetros: 0)`
- `public static special-name get_BERRY(parâmetros: 0)`
- `public static special-name get_BLACK_GOLD(parâmetros: 0)`
- `public static special-name get_BLACK_HEART(parâmetros: 0)`
- `public static special-name get_BLUE_HEART(parâmetros: 0)`
- `public static special-name get_BONE(parâmetros: 0)`
- `public static special-name get_BOP(parâmetros: 0)`
- `public static special-name get_BROKEN_WEAPON_AXE(parâmetros: 0)`
- `public static special-name get_BROKEN_WEAPON_BLUDNERBUSS(parâmetros: 0)`
- `public static special-name get_BROKEN_WEAPON_CHAIN(parâmetros: 0)`
- `public static special-name get_BROKEN_WEAPON_DAGGER(parâmetros: 0)`
- `public static special-name get_BROKEN_WEAPON_GAUNTLETS(parâmetros: 0)`
- `public static special-name get_BROKEN_WEAPON_HAMMER(parâmetros: 0)`
- `public static special-name get_BROKEN_WEAPON_SWORD(parâmetros: 0)`
- `public static special-name get_CAULIFLOWER(parâmetros: 0)`
- `public static special-name get_CHARCOAL(parâmetros: 0)`
- `public static special-name get_CHILLI(parâmetros: 0)`
- `public static special-name get_COTTON(parâmetros: 0)`
- `public static special-name get_CRYSTAL(parâmetros: 0)`
- `public static special-name get_CRYSTAL_DOCTRINE_STONE(parâmetros: 0)`
- `public static special-name get_DELETED(parâmetros: 0)`
- `public static special-name get_DOCTRINE_STONE(parâmetros: 0)`
- `public static special-name get_ELECTRIFIED_MAGMA(parâmetros: 0)`
- `public static special-name get_FIRE_HEART(parâmetros: 0)`
- `public static special-name get_FISH(parâmetros: 0)`
- `public static special-name get_FISHING_ROD(parâmetros: 0)`
- `public static special-name get_FISH_BIG(parâmetros: 0)`
- `public static special-name get_FISH_BLOWFISH(parâmetros: 0)`
- `public static special-name get_FISH_CRAB(parâmetros: 0)`
- `public static special-name get_FISH_LOBSTER(parâmetros: 0)`
- `public static special-name get_FOLLOWERS(parâmetros: 0)`
- `public static special-name get_FOLLOWER_MEAT(parâmetros: 0)`
- `public static special-name get_FOLLOWER_MEAT_ROTTEN(parâmetros: 0)`
- `public static special-name get_FOUND_ITEM_FOLLOWERSKIN(parâmetros: 0)`
- `public static special-name get_Necklace_Loyalty(parâmetros: 0)`
- `public static special-name get_SEED(parâmetros: 0)`
- `public static special-name get_SEED_BEETROOT(parâmetros: 0)`
- `public static special-name get_SEED_CAULIFLOWER(parâmetros: 0)`
- `public static special-name get_SEED_CHILLI(parâmetros: 0)`
- `public static special-name get_SEED_COTTON(parâmetros: 0)`
- `public static special-name get_SEED_FLOWER_RED(parâmetros: 0)`
- `public static special-name get_SEED_GRAPES(parâmetros: 0)`
- `public static special-name get_SEED_HOPS(parâmetros: 0)`
- `public static special-name get_SEED_MUSHROOM(parâmetros: 0)`
- `public static special-name get_SEED_PUMPKIN(parâmetros: 0)`
- `public static special-name get_SEED_SNOW_FRUIT(parâmetros: 0)`
- `public static special-name get_SEED_SOZO(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Inventory_SEED`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Lore(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Inventory_SEED_BEETROOT`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Lore(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Inventory_SEED_CAULIFLOWER`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Lore(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Inventory_SEED_CHILLI`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Lore(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Inventory_SEED_COTTON`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Lore(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Inventory_SEED_FLOWER_RED`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Lore(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Inventory_SEED_GRAPES`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Lore(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Inventory_SEED_HOPS`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Lore(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Inventory_SEED_MUSHROOM`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Lore(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Inventory_SEED_PUMPKIN`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Lore(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Inventory_SEED_SNOW_FRUIT`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Lore(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Inventory_SEED_SOZO`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Lore(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Manipulations`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_AbominationFollower(parâmetros: 0)`
- `public static special-name get_AllFollowersPoopOrVomit(parâmetros: 0)`
- `public static special-name get_BefuddledFollowers(parâmetros: 0)`
- `public static special-name get_ChildFollower(parâmetros: 0)`
- `public static special-name get_CropsInstantlyFertilised(parâmetros: 0)`
- `public static special-name get_CureCursedFollowers(parâmetros: 0)`
- `public static special-name get_CursedFollower(parâmetros: 0)`
- `public static special-name get_features_config_sections_followerMessageModeration_1(parâmetros: 0)`
- `public static special-name get_features_config_sections_followerMessageModeration_2(parâmetros: 0)`
- `public static special-name get_features_config_sections_followerMessageModeration_3(parâmetros: 0)`
- `public static special-name get_features_config_sections_followerMessageModeration_4(parâmetros: 0)`
- `public static special-name get_features_config_sections_followerMessageModeration_5(parâmetros: 0)`
- `public static special-name get_features_followerGallery_noFollowersText(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_1(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_10(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_11(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_12(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_13(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_14(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_15(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_16(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_17(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_18(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_19(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_2(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_20(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_21(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_22(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_23(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_24(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_25(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_26(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_27(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_3(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_4(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_5(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_6(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_7(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_8(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_by_9(parâmetros: 0)`
- `public static special-name get_features_followerGallery_selection_event_prompt_fa(parâmetros: 0)`
- `public static special-name get_features_followerGallery_title(parâmetros: 0)`
- `public static special-name get_features_liveConfig_sections_followerMessageModera_1(parâmetros: 0)`
- `public static special-name get_features_liveConfig_sections_followerMessageModera_2(parâmetros: 0)`
- `public static special-name get_features_liveConfig_sections_followerMessageModera_3(parâmetros: 0)`
- `public static special-name get_features_liveConfig_sections_followerMessageModera_4(parâmetros: 0)`
- `public static special-name get_features_liveConfig_sections_followerMessageModera_5(parâmetros: 0)`
- `public static special-name get_features_liveConfig_sections_followerMessageModera_6(parâmetros: 0)`
- `public static special-name get_features_mobile_navigation_CREATE_FOLLOWER(parâmetros: 0)`
- `public static special-name get_features_mobile_navigation_FOLLOWER_GALLERY(parâmetros: 0)`
- `public static special-name get_features_mobile_navigation_FOLLOWER_RAFFLE(parâmetros: 0)`
- `public static special-name get_FollowerInstantlyLevelled(parâmetros: 0)`
- `public static special-name get_FollowerLosesLevel(parâmetros: 0)`
- `public static special-name get_FollowerSin(parâmetros: 0)`
- `public static special-name get_FreezeEnemies(parâmetros: 0)`
- `public static special-name get_FreezeTime(parâmetros: 0)`
- `public static special-name get_JerkFollower(parâmetros: 0)`
- `public static special-name get_KillRandomFollower(parâmetros: 0)`
- `public static special-name get_PossessedFollower(parâmetros: 0)`
- `public static special-name get_ResurrectBuriedFollower(parâmetros: 0)`
- `public static special-name get_SleepFollowers(parâmetros: 0)`
- `public static special-name get_SnorerFollower(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Manipulations_CropsInstantlyFertilised`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Notification(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Notifications_Cult_HarvestRitual_Notification`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_On(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Notifications_Cult_RanchHarvest_Notification`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Off(parâmetros: 0)`
- `public static special-name get_On(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Objectives_Custom`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_AddFuelToCookingFire(parâmetros: 0)`
- `public static special-name get_BishopsOfTheOldFaith1(parâmetros: 0)`
- `public static special-name get_BishopsOfTheOldFaith2(parâmetros: 0)`
- `public static special-name get_BishopsOfTheOldFaith3(parâmetros: 0)`
- `public static special-name get_BishopsOfTheOldFaith4(parâmetros: 0)`
- `public static special-name get_BlessAFollower(parâmetros: 0)`
- `public static special-name get_BlizzardOffering(parâmetros: 0)`
- `public static special-name get_BringBopToBerith(parâmetros: 0)`
- `public static special-name get_BringLegenaryWeaponToKudaai(parâmetros: 0)`
- `public static special-name get_BringSozoMushrooms(parâmetros: 0)`
- `public static special-name get_BringSozoMushrooms2(parâmetros: 0)`
- `public static special-name get_BuildBlacksmithShop(parâmetros: 0)`
- `public static special-name get_BuildDecoShop(parâmetros: 0)`
- `public static special-name get_BuildFlockadeShop(parâmetros: 0)`
- `public static special-name get_BuildGoodSnowman(parâmetros: 0)`
- `public static special-name get_BuildGraveyardShop(parâmetros: 0)`
- `public static special-name get_BuildRancherShop(parâmetros: 0)`
- `public static special-name get_BuildTarotShop(parâmetros: 0)`
- `public static special-name get_BuryBody(parâmetros: 0)`
- `public static special-name get_BuryLostGhost(parâmetros: 0)`
- `public static special-name get_CatchCrab(parâmetros: 0)`
- `public static special-name get_CatchFish(parâmetros: 0)`
- `public static special-name get_CatchLobster(parâmetros: 0)`
- `public static special-name get_CatchOctopus(parâmetros: 0)`
- `public static special-name get_CatchSquid(parâmetros: 0)`
- `public static special-name get_ChangeTraits(parâmetros: 0)`
- `public static special-name get_ChargeRelic(parâmetros: 0)`
- `public static special-name get_ClaimBed(parâmetros: 0)`
- `public static special-name get_CollectDivineInspiration(parâmetros: 0)`
- `public static special-name get_CookFirstMeal(parâmetros: 0)`
- `public static special-name get_CrisisOfFaith(parâmetros: 0)`
- `public static special-name get_CrystalForLighthouse(parâmetros: 0)`
- `public static special-name get_CureDissenter(parâmetros: 0)`
- `public static special-name get_DeclareDoctrine(parâmetros: 0)`
- `public static special-name get_DeclareDoctrine_WINTER(parâmetros: 0)`
- `public static special-name get_DepositFollower(parâmetros: 0)`
- `public static special-name get_DepositFollower1(parâmetros: 0)`
- `public static special-name get_DepositFollower2(parâmetros: 0)`
- `public static special-name get_DepositFollower3(parâmetros: 0)`
- `public static special-name get_DepositGhosts(parâmetros: 0)`
- `public static special-name get_FollowerRecoverIllness(parâmetros: 0)`
- `public static special-name get_GetFollowerUpgradePoint(parâmetros: 0)`
- `public static special-name get_GetNewFollowersFromDungeon(parâmetros: 0)`
- `public static special-name get_GiveFollowerToHole(parâmetros: 0)`
- `public static special-name get_IntimidateFollower(parâmetros: 0)`
- `public static special-name get_KillFollower(parâmetros: 0)`
- `public static special-name get_KillFollowersSpouse(parâmetros: 0)`
- `public static special-name get_LoyaltyCollectReward(parâmetros: 0)`
- `public static special-name get_MurderFollower(parâmetros: 0)`
- `public static special-name get_MurderFollowerAtNight(parâmetros: 0)`
- `public static special-name get_PlantCrops(parâmetros: 0)`
- `public static special-name get_ReadMind(parâmetros: 0)`
- `public static special-name get_SendFollowerOnMissionary(parâmetros: 0)`
- `public static special-name get_SendFollowerToMatingTent(parâmetros: 0)`
- `public static special-name get_SendFollowerToPrison(parâmetros: 0)`
- `public static special-name get_WaterCrops(parâmetros: 0)`
- `public static special-name get_WinterChoice(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Objectives_GroupTitles`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_BerithAndBop(parâmetros: 0)`
- `public static special-name get_BishopsOfTheOldFaith(parâmetros: 0)`
- `public static special-name get_BlizzardOffering(parâmetros: 0)`
- `public static special-name get_BonesAndRitual(parâmetros: 0)`
- `public static special-name get_BuildCookingFire(parâmetros: 0)`
- `public static special-name get_BuildFarm(parâmetros: 0)`
- `public static special-name get_BuildHouse(parâmetros: 0)`
- `public static special-name get_BuildRanch(parâmetros: 0)`
- `public static special-name get_BuildResourceYard(parâmetros: 0)`
- `public static special-name get_BuildShop(parâmetros: 0)`
- `public static special-name get_BuryDead(parâmetros: 0)`
- `public static special-name get_BuryLostGhost(parâmetros: 0)`
- `public static special-name get_CatchFish(parâmetros: 0)`
- `public static special-name get_Challenge(parâmetros: 0)`
- `public static special-name get_ClauneckRelic(parâmetros: 0)`
- `public static special-name get_CleanUpBase(parâmetros: 0)`
- `public static special-name get_CollectDivineInspiration(parâmetros: 0)`
- `public static special-name get_CookFirstMeal(parâmetros: 0)`
- `public static special-name get_CrisisOfFaith(parâmetros: 0)`
- `public static special-name get_CrystalForLighthouse(parâmetros: 0)`
- `public static special-name get_CureDissenter(parâmetros: 0)`
- `public static special-name get_DeclareDoctrine(parâmetros: 0)`
- `public static special-name get_DepositGhosts(parâmetros: 0)`
- `public static special-name get_Disciple(parâmetros: 0)`
- `public static special-name get_DLCDungeon(parâmetros: 0)`
- `public static special-name get_Executioner(parâmetros: 0)`
- `public static special-name get_ExpandBase(parâmetros: 0)`
- `public static special-name get_Faith(parâmetros: 0)`
- `public static special-name get_FeedHole(parâmetros: 0)`
- `public static special-name get_FindRelic(parâmetros: 0)`
- `public static special-name get_FindRotstone(parâmetros: 0)`
- `public static special-name get_FishingQuest(parâmetros: 0)`
- `public static special-name get_FixTheLighthouse(parâmetros: 0)`
- `public static special-name get_Flockade(parâmetros: 0)`
- `public static special-name get_Food(parâmetros: 0)`
- `public static special-name get_FreezingFollower(parâmetros: 0)`
- `public static special-name get_GameOver(parâmetros: 0)`
- `public static special-name get_GetFlute(parâmetros: 0)`
- `public static special-name get_GiveRelic(parâmetros: 0)`
- `public static special-name get_GoToDLCDungeonFirstTime(parâmetros: 0)`
- `public static special-name get_RecruitCursedFollowers(parâmetros: 0)`
- `public static special-name get_RecruitFollower(parâmetros: 0)`
- `public static special-name get_SickFollower(parâmetros: 0)`
- `public static special-name get_WinterChoice(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Objectives_PerformRitual`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Ritual_AlmsToPoor(parâmetros: 0)`
- `public static special-name get_Ritual_AssignFaithEnforcer(parâmetros: 0)`
- `public static special-name get_Ritual_AssignTaxCollector(parâmetros: 0)`
- `public static special-name get_Ritual_BecomeDisciple(parâmetros: 0)`
- `public static special-name get_Ritual_Brainwashing(parâmetros: 0)`
- `public static special-name get_Ritual_Cannibal(parâmetros: 0)`
- `public static special-name get_Ritual_ConsumeFollower(parâmetros: 0)`
- `public static special-name get_Ritual_ConvertToRot(parâmetros: 0)`
- `public static special-name get_Ritual_Divorce(parâmetros: 0)`
- `public static special-name get_Ritual_DonationRitual(parâmetros: 0)`
- `public static special-name get_Ritual_DrinkingFestival(parâmetros: 0)`
- `public static special-name get_Ritual_Enlightenment(parâmetros: 0)`
- `public static special-name get_Ritual_Fast(parâmetros: 0)`
- `public static special-name get_Ritual_FasterBuilding(parâmetros: 0)`
- `public static special-name get_Ritual_Feast(parâmetros: 0)`
- `public static special-name get_Ritual_Fightpit(parâmetros: 0)`
- `public static special-name get_Ritual_FirePit_2(parâmetros: 0)`
- `public static special-name get_Ritual_FishingRitual(parâmetros: 0)`
- `public static special-name get_Ritual_FollowerWedding(parâmetros: 0)`
- `public static special-name get_Ritual_Funeral(parâmetros: 0)`
- `public static special-name get_Ritual_Halloween(parâmetros: 0)`
- `public static special-name get_Ritual_HarvestRitual(parâmetros: 0)`
- `public static special-name get_Ritual_Holiday(parâmetros: 0)`
- `public static special-name get_Ritual_Nudism(parâmetros: 0)`
- `public static special-name get_Ritual_Purge(parâmetros: 0)`
- `public static special-name get_Ritual_RanchHarvest(parâmetros: 0)`
- `public static special-name get_Ritual_RanchMeat(parâmetros: 0)`
- `public static special-name get_Ritual_Ressurect(parâmetros: 0)`
- `public static special-name get_Ritual_Sacrifice(parâmetros: 0)`
- `public static special-name get_Ritual_Snowman(parâmetros: 0)`
- `public static special-name get_Ritual_Wedding(parâmetros: 0)`
- `public static special-name get_Ritual_WorkThroughNight(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Objectives_Unlock`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Blacksmith_Legendary_Axe(parâmetros: 0)`
- `public static special-name get_Blacksmith_Legendary_Blunderbuss(parâmetros: 0)`
- `public static special-name get_Blacksmith_Legendary_Chain(parâmetros: 0)`
- `public static special-name get_Blacksmith_Legendary_Dagger(parâmetros: 0)`
- `public static special-name get_Blacksmith_Legendary_Gauntlets(parâmetros: 0)`
- `public static special-name get_Blacksmith_Legendary_Hammer(parâmetros: 0)`
- `public static special-name get_Blacksmith_Legendary_Sword(parâmetros: 0)`
- `public static special-name get_Building_Beds(parâmetros: 0)`
- `public static special-name get_Building_BodyPit(parâmetros: 0)`
- `public static special-name get_Building_Decorations2(parâmetros: 0)`
- `public static special-name get_Building_Farms(parâmetros: 0)`
- `public static special-name get_Building_Furnace(parâmetros: 0)`
- `public static special-name get_Building_Ranch(parâmetros: 0)`
- `public static special-name get_Building_RanchChoppingBlock(parâmetros: 0)`
- `public static special-name get_Building_Sacrifice_Table(parâmetros: 0)`
- `public static special-name get_Building_Shrine_Pleasure(parâmetros: 0)`
- `public static special-name get_Building_Tailor(parâmetros: 0)`
- `public static special-name get_Building_Volcanic_Spa(parâmetros: 0)`
- `public static special-name get_Building_Wolf_Trap(parâmetros: 0)`
- `public static special-name get_Economy_Lumberyard(parâmetros: 0)`
- `public static special-name get_Economy_Mine(parâmetros: 0)`
- `public static special-name get_Economy_Mine_OLD(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_APPLE_EXCLUSIVE_FOR_MOBILE(parâmetros: 0)`
- `public static special-name get_BASE_GAME(parâmetros: 0)`
- `public static special-name get_BED(parâmetros: 0)`
- `public static special-name get_BED_2(parâmetros: 0)`
- `public static special-name get_BED_3(parâmetros: 0)`
- `public static special-name get_BLOODSTONE_MINE(parâmetros: 0)`
- `public static special-name get_BLOODSTONE_MINE_2(parâmetros: 0)`
- `public static special-name get_BLOOD_MOON(parâmetros: 0)`
- `public static special-name get_BODY_PIT(parâmetros: 0)`
- `public static special-name get_CHOPPING_SHRINE(parâmetros: 0)`
- `public static special-name get_COMPOST_BIN(parâmetros: 0)`
- `public static special-name get_COMPOST_BIN_DEAD_BODY(parâmetros: 0)`
- `public static special-name get_CONFESSION_BOOTH(parâmetros: 0)`
- `public static special-name get_COOKING_FIRE(parâmetros: 0)`
- `public static special-name get_CRYPT_1(parâmetros: 0)`
- `public static special-name get_CRYPT_2(parâmetros: 0)`
- `public static special-name get_CRYPT_3(parâmetros: 0)`
- `public static special-name get_DANCING_FIREPIT(parâmetros: 0)`
- `public static special-name get_DAYCARE(parâmetros: 0)`
- `public static special-name get_DEAD_WORSHIPPER(parâmetros: 0)`
- `public static special-name get_DECORATIONS(parâmetros: 0)`
- `public static special-name get_DECORATION_APPLE_BUSH(parâmetros: 0)`
- `public static special-name get_DECORATION_APPLE_LANTERN(parâmetros: 0)`
- `public static special-name get_DECORATION_APPLE_STATUE(parâmetros: 0)`
- `public static special-name get_DECORATION_APPLE_VASE(parâmetros: 0)`
- `public static special-name get_DECORATION_APPLE_WELL(parâmetros: 0)`
- `public static special-name get_DECORATION_BARROW(parâmetros: 0)`
- `public static special-name get_DECORATION_BELL_SMALL(parâmetros: 0)`
- `public static special-name get_DECORATION_BELL_STATUE(parâmetros: 0)`
- `public static special-name get_DECORATION_BONE_ARCH(parâmetros: 0)`
- `public static special-name get_DECORATION_BONE_BARREL(parâmetros: 0)`
- `public static special-name get_DECORATION_BONE_CANDLE(parâmetros: 0)`
- `public static special-name get_DECORATION_BONE_FLAG(parâmetros: 0)`
- `public static special-name get_DECORATION_BONE_LANTERN(parâmetros: 0)`
- `public static special-name get_DECORATION_BONE_PILLAR(parâmetros: 0)`
- `public static special-name get_DECORATION_BONE_SCULPTURE(parâmetros: 0)`
- `public static special-name get_DECORATION_BONE_SKULL_BIG(parâmetros: 0)`
- `public static special-name get_DECORATION_BONE_SKULL_PILE(parâmetros: 0)`
- `public static special-name get_DECORATION_BOSS_TROPHY(parâmetros: 0)`
- `public static special-name get_DECORATION_BOSS_TROPHY_1(parâmetros: 0)`
- `public static special-name get_DECORATION_DLC_STEAMPUNK_PLANT(parâmetros: 0)`
- `public static special-name get_DECORATION_DLC_WOLF_CULTIST1(parâmetros: 0)`
- `public static special-name get_DECORATION_DLC_WOLF_CULTIST2(parâmetros: 0)`
- `public static special-name get_DECORATION_GOAT_PLANT(parâmetros: 0)`
- `public static special-name get_DECORATION_PALWORLD_PLANT(parâmetros: 0)`
- `public static special-name get_DECORATION_WATERINGCAN(parâmetros: 0)`
- `public static special-name get_FARM_CROP_GROWER(parâmetros: 0)`
- `public static special-name get_FARM_PLOT(parâmetros: 0)`
- `public static special-name get_FARM_PLOT_SIGN(parâmetros: 0)`
- `public static special-name get_FARM_STATION(parâmetros: 0)`
- `public static special-name get_FARM_STATION_II(parâmetros: 0)`
- `public static special-name get_HARVEST_TOTEM(parâmetros: 0)`
- `public static special-name get_HARVEST_TOTEM_2(parâmetros: 0)`
- `public static special-name get_SEED_BUCKET(parâmetros: 0)`
- `public static special-name get_SILO_FERTILISER(parâmetros: 0)`
- `public static special-name get_SILO_SEED(parâmetros: 0)`
- `public static special-name get_TILE_WATER(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_DECORATION_DLC_STEAMPUNK_PLANT`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_DECORATION_GOAT_PLANT`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_DECORATION_PALWORLD_PLANT`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_DECORATION_WATERINGCAN`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_FARM_CROP_GROWER`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_FARM_PLOT`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_FARM_PLOT_SIGN`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_FARM_STATION`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_FARM_STATION_II`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_FARM_STATION_OLD`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_HARVEST_TOTEM`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_HARVEST_TOTEM_2`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_Logistics_FARM_STATION`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_COMPOST_BIN(parâmetros: 0)`
- `public static special-name get_KITCHEN(parâmetros: 0)`
- `public static special-name get_MEDIC(parâmetros: 0)`
- `public static special-name get_PUB(parâmetros: 0)`
- `public static special-name get_RANCH_TROUGH(parâmetros: 0)`
- `public static special-name get_SEED_BUCKET(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_Logistics_LIGHTNING_ROD_2`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_FARM_CROP_GROWER(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_Logistics_RANCH`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_REFINERY(parâmetros: 0)`
- `public static special-name get_SEED_BUCKET(parâmetros: 0)`
- `public static special-name get_WOOLY_SHACK(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_SEED_BUCKET`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_SILO_FERTILISER`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_SILO_SEED`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Structures_TILE_WATER`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Traits`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Aestivation(parâmetros: 0)`
- `public static special-name get_AgainstSacrifice(parâmetros: 0)`
- `public static special-name get_Allegiance(parâmetros: 0)`
- `public static special-name get_AnimalLover(parâmetros: 0)`
- `public static special-name get_Argumentative(parâmetros: 0)`
- `public static special-name get_Asceticism(parâmetros: 0)`
- `public static special-name get_BASE_GAME___RELICS_OF_THE_OLD_FAITH(parâmetros: 0)`
- `public static special-name get_Bastard(parâmetros: 0)`
- `public static special-name get_BishopOfCult(parâmetros: 0)`
- `public static special-name get_Blind(parâmetros: 0)`
- `public static special-name get_BornToTheRot(parâmetros: 0)`
- `public static special-name get_Cannibal(parâmetros: 0)`
- `public static special-name get_Celibate(parâmetros: 0)`
- `public static special-name get_Chionophile(parâmetros: 0)`
- `public static special-name get_ChosenOne(parâmetros: 0)`
- `public static special-name get_ColdBlooded(parâmetros: 0)`
- `public static special-name get_ColdEnthusiast(parâmetros: 0)`
- `public static special-name get_ConstructionEnthusiast(parâmetros: 0)`
- `public static special-name get_Coprophiliac(parâmetros: 0)`
- `public static special-name get_CriminalHardened(parâmetros: 0)`
- `public static special-name get_CriminalReformed(parâmetros: 0)`
- `public static special-name get_CriminalScarred(parâmetros: 0)`
- `public static special-name get_Cynical(parâmetros: 0)`
- `public static special-name get_DeepSleeper(parâmetros: 0)`
- `public static special-name get_DesensitisedToDeath(parâmetros: 0)`
- `public static special-name get_Disciple(parâmetros: 0)`
- `public static special-name get_Disciplinarian(parâmetros: 0)`
- `public static special-name get_DoctrinalExtremist(parâmetros: 0)`
- `public static special-name get_DontStarve(parâmetros: 0)`
- `public static special-name get_Drowsy(parâmetros: 0)`
- `public static special-name get_EmbraceRot(parâmetros: 0)`
- `public static special-name get_ExCultLeader(parâmetros: 0)`
- `public static special-name get_ExistentialDread(parâmetros: 0)`
- `public static special-name get_Faithful(parâmetros: 0)`
- `public static special-name get_Faithless(parâmetros: 0)`
- `public static special-name get_FalseIdols(parâmetros: 0)`
- `public static special-name get_Farmer(parâmetros: 0)`
- `public static special-name get_Fashionable(parâmetros: 0)`
- `public static special-name get_FearOfDeath(parâmetros: 0)`
- `public static special-name get_FearOfSickPeople(parâmetros: 0)`
- `public static special-name get_Fertility(parâmetros: 0)`
- `public static special-name get_FreezeImmune(parâmetros: 0)`
- `public static special-name get_FurnaceFollower(parâmetros: 0)`
- `public static special-name get_LockedLoyal(parâmetros: 0)`
- `public static special-name get_MissionaryInspired(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Traits_Farmer`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Decription(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+Traits_Fertility`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UI_DeadFollowerSelect_Popup_ConfirmHarvest`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Header(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UI_DeadFollowerSelect_Popup_ConfirmWrapHarvest`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Header(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UI_ItemSelector_Context`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Add(parâmetros: 0)`
- `public static special-name get_AddFertiliser(parâmetros: 0)`
- `public static special-name get_Bury(parâmetros: 0)`
- `public static special-name get_Buy(parâmetros: 0)`
- `public static special-name get_Give(parâmetros: 0)`
- `public static special-name get_Plant(parâmetros: 0)`
- `public static special-name get_Repair(parâmetros: 0)`
- `public static special-name get_Sell(parâmetros: 0)`
- `public static special-name get_SetLabel(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UI_RanchMenu`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_AddAnimal(parâmetros: 0)`
- `public static special-name get_AnimalPlotCapacity(parâmetros: 0)`
- `public static special-name get_AnimalRanch(parâmetros: 0)`
- `public static special-name get_AvailableSlot(parâmetros: 0)`
- `public static special-name get_BiggerRanchInfo(parâmetros: 0)`
- `public static special-name get_Header(parâmetros: 0)`
- `public static special-name get_LevelBonus(parâmetros: 0)`
- `public static special-name get_NoAnimals(parâmetros: 0)`
- `public static special-name get_Overcrowded(parâmetros: 0)`
- `public static special-name get_RanchRitualHarvestActive(parâmetros: 0)`
- `public static special-name get_RanchRitualMeatActive(parâmetros: 0)`
- `public static special-name get_RanchSize(parâmetros: 0)`
- `public static special-name get_RequiresBiggerRanch(parâmetros: 0)`
- `public static special-name get_SelectAnimal(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UI_RanchMenu_AnimalData`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Age(parâmetros: 0)`
- `public static special-name get_Drops(parâmetros: 0)`
- `public static special-name get_Harvest(parâmetros: 0)`
- `public static special-name get_Speed(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UpgradeSystem_Building_AdvancedFarming`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Name(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UpgradeSystem_Building_Farms`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Name(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UpgradeSystem_Building_FarmStationII`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Name(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UpgradeSystem_Building_Farm_Crop_Grower`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Name(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UpgradeSystem_Building_FollowerFarming`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Name(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UpgradeSystem_Building_FollowerFarming_OLD`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Name(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UpgradeSystem_Building_HarvestTotem`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Name(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UpgradeSystem_Building_HarvestTotem2`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Name(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UpgradeSystem_Building_SeedBucket`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Name(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UpgradeSystem_Building_SiloFertiliser`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Name(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UpgradeSystem_Building_SiloSeed`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Name(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UpgradeSystem_Ritual_HarvestRitual`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Name(parâmetros: 0)`

### `I2.Loc.ScriptLocalization+UpgradeSystem_Ritual_RanchHarvest`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Métodos relevantes:
- `public static special-name get_Description(parâmetros: 0)`
- `public static special-name get_Name(parâmetros: 0)`

### `I2.Loc.ScriptTerms+Conversation_NPC_FollowerOnboarding`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Campos relevantes:
- `public static const BuildFarm`
- `public static const BuildHouse`
- `public static const BuildRefinery`
- `public static const BuildResourceYard`
- `public static const CleanUpBase`
- `public static const CureDissenter`
- `public static const MakeMoreFood`
- `public static const NameCult`
- `public static const NameCult2`
- `public static const SickFollower`

### `I2.Loc.ScriptTerms+Conversation_NPC_SeedMarketPlace_PostGame`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Campos relevantes:
- `public static const _0`
- `public static const _1`

### `I2.Loc.ScriptTerms+DoctrineUpgradeSystem`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Campos relevantes:
- `public static const Afterlife`
- `public static const Afterlife1`
- `public static const Afterlife2`
- `public static const Afterlife3`
- `public static const Afterlife4`
- `public static const Allegiance`
- `public static const Asceticism`
- `public static const BASE_GAME`
- `public static const DeathSacrifice_BuildingGoodGraves`
- `public static const DeathSacrifice_BuildingReturnToEarth`
- `public static const DeathSacrifice_Funeral`
- `public static const DeathSacrifice_RessurectionRitual`
- `public static const DeathSacrifice_TraitDesensitisedToDeath`
- `public static const DeathSacrifice_TraitOldDieYoung`
- `public static const DeathSacrifice_TraitRespectElders`
- `public static const DeathSacrifice_TraitSacrificeEnthusiast`
- `public static const DeclareDoctrine`
- `public static const DELETED`
- `public static const DoctrinalDecision`
- `public static const DoctrineUnlocked`
- `public static const Food`
- `public static const Food1`
- `public static const Food2`
- `public static const Food3`
- `public static const Food4`
- `public static const Hedonism`
- `public static const LawAndOrder`
- `public static const LawAndOrder1`
- `public static const LawAndOrder2`
- `public static const LawAndOrder3`
- `public static const LawAndOrder4`
- `public static const LawOrder_AscendFollower`
- `public static const LawOrder_AssignFaithEnforcerRitual`
- `public static const LawOrder_AssignTaxCollectorRitual`
- `public static const LawOrder_FightPitRitual`
- `public static const LawOrder_JudgementRitual`
- `public static const LawOrder_MurderFollower`
- `public static const LawOrder_TraitDisciplinarian`
- `public static const LawOrder_TraitLibertarian`
- `public static const Pleasure`
- `public static const Pleasure_Fertility`
- `public static const Special_ReadMind`
- `public static const Sustenance_TraitHarvestRitual`
- `public static const UnlockType_FollowerAbility`
- `public static const Winter_Follower_Wedding_Ritual`
- `public static const Winter_FurnaceFollower`
- `public static const Winter_RanchHarvest`
- `public static const WorkWorship_Inspire`
- `public static const WorkWorship_Intimidate`

### `I2.Loc.ScriptTerms+DoctrineUpgradeSystem_Pleasure_Fertility`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Campos relevantes:
- `public static const Description`

### `I2.Loc.ScriptTerms+DoctrineUpgradeSystem_Sustenance_TraitHarvestRitual`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Campos relevantes:
- `public static const Description`
- `public static const Description_WINTER`

### `I2.Loc.ScriptTerms+DoctrineUpgradeSystem_Winter_RanchHarvest`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Campos relevantes:
- `public static const Description`

### `I2.Loc.ScriptTerms+FollowerInteractions`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Campos relevantes:
- `public static const AbortGivingQuest_0_Abort`
- `public static const AbortGivingQuest_1_Abort`
- `public static const AbortGivingQuest_2_Abort`
- `public static const AbortGivingQuest_3_Abort`
- `public static const AbortGivingQuest_4_Abort`
- `public static const AbortGivingQuest_5_Abort`
- `public static const AbortGivingQuest_6_Abort`
- `public static const AbortGivingQuest_7_Abort`
- `public static const AcceptQuest`
- `public static const AlreadyBribed`
- `public static const AlreadyGivenBlessing`
- `public static const AlreadyGivenSermon`
- `public static const AlreadyHaveNecklace`
- `public static const AlreadyHavePet`
- `public static const AlreadyInspired`
- `public static const AlreadyIntimidated`
- `public static const AlreadyPaidTithes`
- `public static const AlreadyReeducated`
- `public static const AlreadySmooched`
- `public static const AreYouSure`
- `public static const AreYouSureNo`
- `public static const AreYouSureYes`
- `public static const BackToWork`
- `public static const BASE_GAME`
- `public static const BedRest`
- `public static const Bless`
- `public static const BreakUpFight`
- `public static const Brew`
- `public static const Bribe`
- `public static const Build`
- `public static const Bully`
- `public static const Calm`
- `public static const CantEatFasting`
- `public static const CantSendToNursery`
- `public static const ChanceToCauseFeral`
- `public static const ChanceToCauseStinky`
- `public static const Clean`
- `public static const ClearRubble`
- `public static const CollectTax`
- `public static const CompletedQuest_0`
- `public static const Farmer`
- `public static const Farmer_2`
- `public static const FeedFollowerMeat`
- `public static const FOLLOWER_QUESTS`
- `public static const FollowPlayer`
- `public static const GENERAL_FOLLOWER_INTERACTIONS`
- `public static const Harvest`
- `public static const Intimidate`
- `public static const MealFollowerMeat`
- `public static const NoFollowers`
- `public static const NoFollowersAvailable`
- `public static const PetFollower`
- `public static const StopFollowingPlayer`

### `I2.Loc.ScriptTerms+FollowerInteractions_Farmer`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Campos relevantes:
- `public static const Description`

### `I2.Loc.ScriptTerms+FollowerInteractions_Farmer_2`

Assembly: `Assembly-CSharp.dll`  
Base: `System.Object`  
Modificadores: `public abstract sealed`

Campos relevantes:
- `public static const Description`

