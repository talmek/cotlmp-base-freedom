using System;
using BepInEx;
using BepInEx.Logging;
using COTLMP.BaseFreedom.Camera;
using COTLMP.BaseFreedom.Coop;
using COTLMP.BaseFreedom.Diagnostics;
using COTLMP.BaseFreedom.Followers;
using COTLMP.BaseFreedom.Planting;
using HarmonyLib;

namespace COTLMP.BaseFreedom;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string PluginGuid = "com.kauay.cotlmp.basefreedom";
    public const string PluginName = "COTLMP Base Freedom";
    public const string PluginVersion = "0.19.10";

    internal static ManualLogSource Log { get; private set; } = null!;
    internal static PluginConfig Settings { get; private set; } = null!;

    private Harmony? _harmony;
    private RuntimeDiagnostics? _runtimeDiagnostics;
    private InteractionRecorder? _interactionRecorder;
    private TargetedMethodTracer? _targetedMethodTracer;
    private IndependentPlantingController? _independentPlantingController;
    private IndependentPlantingNavigationControllerV2? _independentPlantingNavigationController;
    private IndependentPlantingLayoutController? _independentPlantingLayoutController;
    private FollowerInteractionRuntimeController? _followerInteractionRuntimeController;
    private IndependentFollowerInteractionController? _independentFollowerInteractionController;
    private FollowerInteractionRadialIsolationController? _followerInteractionRadialIsolationController;
    private FollowerConversationSerializationController? _followerConversationSerializationController;
    private FollowerGlobalModalOwnershipController? _followerGlobalModalOwnershipController;
    private FollowerInteractionWheelLayoutController? _followerInteractionWheelLayoutController;
    private FollowerWheelCloseLayoutRetentionController? _followerWheelCloseLayoutRetentionController;
    private FollowerSceneTransitionController? _followerSceneTransitionController;
    private BaseCameraZoomController? _baseCameraZoomController;
    private BaseFreedomRuntimeContext? _coopContext;

    private void Awake()
    {
        Log = Logger;
        Settings = PluginConfig.Bind(Config);
        OperationalLog.Bind(Settings);
        Log.LogInfo($"Carregando {PluginName} v{PluginVersion}.");
        RuntimeEnvironmentValidator.Validate(Log);
        _harmony = new Harmony(PluginGuid);
        // Every patch in this assembly is applied imperatively by its owning controller, so there
        // are no [HarmonyPatch] attributes for PatchAll to discover. The call was a no-op and has
        // been removed; reintroduce it only alongside actual declarative patches.
        _baseCameraZoomController = new BaseCameraZoomController(Log, Settings);

        if (Settings.IndependentPlantingEnabled.Value)
        {
            _independentPlantingController = new IndependentPlantingController(_harmony, Log, Settings);
            _independentPlantingController.Start();
            _independentPlantingNavigationController = new IndependentPlantingNavigationControllerV2(_harmony, Log, Settings);
            _independentPlantingNavigationController.Start();
            _independentPlantingLayoutController = new IndependentPlantingLayoutController(Log, Settings);
            _independentPlantingLayoutController.Start();
        }

        if (Settings.IndependentFollowerInteractionsEnabled.Value)
        {
            // Bound first: every controller that writes navigator ownership routes through the
            // coordinator, and the coordinator must know the game contract before they start.
            NavigatorOwnershipCoordinator.Bind(Log);
            FollowerRoutineScopeConfigurator.Configure(_harmony, Log);
            _followerInteractionRuntimeController = new FollowerInteractionRuntimeController(_harmony, Log);
            _followerInteractionRuntimeController.Start();
            _independentFollowerInteractionController = new IndependentFollowerInteractionController(_harmony, Log, Settings);
            _independentFollowerInteractionController.Start();
            FollowerInteractionBaseOwnerGuardPatch.Install(_harmony, Log, Settings);
            _followerInteractionRadialIsolationController = new FollowerInteractionRadialIsolationController(_harmony, Log, Settings);
            _followerInteractionRadialIsolationController.Start();
            _followerConversationSerializationController = new FollowerConversationSerializationController(_harmony, Log, Settings);
            _followerConversationSerializationController.Start();
            _followerGlobalModalOwnershipController = new FollowerGlobalModalOwnershipController(_harmony, Log, Settings);
            _followerGlobalModalOwnershipController.Start();
            _followerInteractionWheelLayoutController = new FollowerInteractionWheelLayoutController(Log, Settings);
            _followerInteractionWheelLayoutController.Start();
            _followerWheelCloseLayoutRetentionController = new FollowerWheelCloseLayoutRetentionController(_harmony, Log, Settings);
            _followerWheelCloseLayoutRetentionController.Start();

            // Started last so it can hold direct references to every controller it must tear down
            // when the game changes scene.
            _followerSceneTransitionController = new FollowerSceneTransitionController(_harmony, Log, Settings);
            _followerSceneTransitionController.Bind(
                _independentFollowerInteractionController,
                _followerInteractionRadialIsolationController,
                _followerGlobalModalOwnershipController,
                _followerWheelCloseLayoutRetentionController,
                _followerInteractionWheelLayoutController);
            _followerSceneTransitionController.Start();
        }

        // Cooperative expansion. Every module is off by default and each one disables only itself
        // when its game contract is missing.
        _coopContext = new BaseFreedomRuntimeContext(_harmony, Log, Settings);
        _coopContext.Bind();
        RegisterCoopFeatures(_coopContext);
        _coopContext.LogStartupSummary();

        // Typed hook rather than reflection: the transition boundary now tears down expansion state
        // as well as follower state, in the same pass and before the generation advances.
        BaseFreedomRuntimeContext coopContext = _coopContext;
        _followerSceneTransitionController?.BindExpansion(coopContext.ReleaseForSceneTransition);

        if (Settings.DiagnosticsEnabled.Value)
        {
            _runtimeDiagnostics = new RuntimeDiagnostics(Log, Settings);
            _runtimeDiagnostics.Start();
        }

        if (Settings.InteractionRecorderEnabled.Value)
        {
            _interactionRecorder = new InteractionRecorder(Log, Settings);
            _interactionRecorder.Start();
            _targetedMethodTracer = new TargetedMethodTracer(_harmony, Log);
            _targetedMethodTracer.Start();
        }

        Log.LogInfo($"{PluginName} carregado com sucesso.");
    }

    /// <summary>
    /// Registration order for the cooperative expansion. Kept explicit and in one place so the
    /// dependency direction stays reviewable: recovery observes the others, so it goes last.
    /// </summary>
    private static void RegisterCoopFeatures(BaseFreedomRuntimeContext context)
    {
        context.Register(new CoopPromptFeature(context));
        context.Register(new CoopBuildingFeature(context));
        context.Register(new CoopBaseWorkFeature(context));
        context.Register(new CoopOwnershipIndicatorFeature(context));
        context.Register(new CoopPingFeature(context));
        context.Register(new SmartCameraAssistFeature(context));
        context.Register(new BaseFreedomRecoveryController(context));
    }

    private void Update()
    {
        // First in the frame: a transition detected here must invalidate sessions before any other
        // controller reads them.
        _followerSceneTransitionController?.Tick();
        _coopContext?.Tick();
        _runtimeDiagnostics?.Tick();
        _interactionRecorder?.Tick();
        _independentPlantingController?.Tick();
        _followerInteractionRuntimeController?.Tick();
        _independentFollowerInteractionController?.Tick();
        _followerInteractionRadialIsolationController?.Tick();
        _followerGlobalModalOwnershipController?.Tick();
    }

    private void LateUpdate()
    {
        _baseCameraZoomController?.Tick();
        _independentPlantingLayoutController?.Tick();
        // FollowerInteractionWheelLayoutController already applies in Canvas.willRenderCanvases.
        // Avoiding a second pass here removes duplicate reflection and UI writes every frame.
        _followerWheelCloseLayoutRetentionController?.Tick();
    }

    private void OnDestroy()
    {
        try
        {
            _coopContext?.Dispose();
            _coopContext = null;
            _baseCameraZoomController?.Dispose();
            _baseCameraZoomController = null;
            _followerSceneTransitionController?.Dispose();
            _followerSceneTransitionController = null;
            _followerWheelCloseLayoutRetentionController?.Dispose();
            _followerWheelCloseLayoutRetentionController = null;
            _followerInteractionWheelLayoutController?.Dispose();
            _followerInteractionWheelLayoutController = null;
            _followerGlobalModalOwnershipController?.Dispose();
            _followerGlobalModalOwnershipController = null;
            _followerConversationSerializationController?.Dispose();
            _followerConversationSerializationController = null;
            _followerInteractionRadialIsolationController?.Dispose();
            _followerInteractionRadialIsolationController = null;
            _independentFollowerInteractionController?.Dispose();
            _independentFollowerInteractionController = null;
            _followerInteractionRuntimeController?.Dispose();
            _followerInteractionRuntimeController = null;
            _independentPlantingLayoutController?.Dispose();
            _independentPlantingLayoutController = null;
            _independentPlantingNavigationController?.Dispose();
            _independentPlantingNavigationController = null;
            _independentPlantingController?.Dispose();
            _independentPlantingController = null;
            _targetedMethodTracer?.Dispose();
            _targetedMethodTracer = null;
            _interactionRecorder?.Dispose();
            _interactionRecorder = null;
            _runtimeDiagnostics?.Dispose();
            _runtimeDiagnostics = null;
            NavigatorOwnershipCoordinator.Unbind();
            OperationalLog.Clear();
            _harmony?.UnpatchSelf();
            Log.LogInfo($"{PluginName} descarregado.");
        }
        catch (Exception exception)
        {
            Log.LogError($"Falha ao descarregar o plugin: {exception}");
        }
    }
}
