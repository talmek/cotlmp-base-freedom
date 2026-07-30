using System;
using BepInEx;
using BepInEx.Logging;
using COTLMP.BaseFreedom.Camera;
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
    public const string PluginVersion = "0.10.0";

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
    private FollowerInteractionConcurrencyController? _followerInteractionConcurrencyController;
    private FollowerInteractionDirectNavigationController? _followerInteractionDirectNavigationController;
    private FollowerInteractionOwnerIsolationController? _followerInteractionOwnerIsolationController;
    private FollowerInteractionWheelLayoutController? _followerInteractionWheelLayoutController;
    private BaseCameraZoomController? _baseCameraZoomController;

    private void Awake()
    {
        Log = Logger;
        Settings = PluginConfig.Bind(Config);

        Log.LogInfo($"Carregando {PluginName} v{PluginVersion}.");

        RuntimeEnvironmentValidator.Validate(Log);

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll(typeof(Plugin).Assembly);

        _baseCameraZoomController = new BaseCameraZoomController(Log, Settings);

        if (Settings.IndependentPlantingEnabled.Value)
        {
            _independentPlantingController = new IndependentPlantingController(_harmony, Log, Settings);
            _independentPlantingController.Start();

            _independentPlantingNavigationController = new IndependentPlantingNavigationControllerV2(
                _harmony,
                Log,
                Settings);
            _independentPlantingNavigationController.Start();

            _independentPlantingLayoutController = new IndependentPlantingLayoutController(Log, Settings);
            _independentPlantingLayoutController.Start();
        }

        if (Settings.IndependentFollowerInteractionsEnabled.Value)
        {
            FollowerRoutineScopeConfigurator.Configure(_harmony, Log);

            _followerInteractionRuntimeController = new FollowerInteractionRuntimeController(
                _harmony,
                Log);
            _followerInteractionRuntimeController.Start();

            _independentFollowerInteractionController = new IndependentFollowerInteractionController(
                _harmony,
                Log,
                Settings);
            _independentFollowerInteractionController.Start();

            FollowerInteractionSelectableBridge.Install(_harmony, Log);

            _followerInteractionConcurrencyController = new FollowerInteractionConcurrencyController(
                _harmony,
                Log,
                Settings);
            _followerInteractionConcurrencyController.Start();

            _followerInteractionDirectNavigationController =
                new FollowerInteractionDirectNavigationController(
                    _harmony,
                    Log,
                    Settings);
            _followerInteractionDirectNavigationController.Start();

            _followerInteractionOwnerIsolationController =
                new FollowerInteractionOwnerIsolationController(
                    _harmony,
                    Log,
                    Settings);
            _followerInteractionOwnerIsolationController.Start();

            FollowerInteractionModalSerializationPatch.Install(
                _harmony,
                Log);

            _followerInteractionWheelLayoutController = new FollowerInteractionWheelLayoutController(
                Log,
                Settings);
            _followerInteractionWheelLayoutController.Start();
        }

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

    private void Update()
    {
        _runtimeDiagnostics?.Tick();
        _interactionRecorder?.Tick();
        _independentPlantingController?.Tick();
        _followerInteractionRuntimeController?.Tick();
        _independentFollowerInteractionController?.Tick();
    }

    private void LateUpdate()
    {
        _baseCameraZoomController?.Tick();
        _independentPlantingLayoutController?.Tick();
        _followerInteractionWheelLayoutController?.Tick();
    }

    private void OnDestroy()
    {
        try
        {
            _baseCameraZoomController?.Dispose();
            _baseCameraZoomController = null;

            _followerInteractionWheelLayoutController?.Dispose();
            _followerInteractionWheelLayoutController = null;

            _followerInteractionOwnerIsolationController?.Dispose();
            _followerInteractionOwnerIsolationController = null;

            _followerInteractionDirectNavigationController?.Dispose();
            _followerInteractionDirectNavigationController = null;

            _followerInteractionConcurrencyController?.Dispose();
            _followerInteractionConcurrencyController = null;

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

            _harmony?.UnpatchSelf();
            Log.LogInfo($"{PluginName} descarregado.");
        }
        catch (Exception exception)
        {
            Log.LogError($"Falha ao descarregar o plugin: {exception}");
        }
    }
}
