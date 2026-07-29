using BepInEx.Configuration;

namespace COTLMP.BaseFreedom;

internal sealed class PluginConfig
{
    private PluginConfig(
        ConfigEntry<bool> diagnosticsEnabled,
        ConfigEntry<float> snapshotIntervalSeconds,
        ConfigEntry<int> maximumSnapshotsPerScene,
        ConfigEntry<bool> logTypeInventory,
        ConfigEntry<bool> logAllCamerasEverySnapshot,
        ConfigEntry<bool> logGenericPlayerCandidates,
        ConfigEntry<bool> logFocusedRuntimeState,
        ConfigEntry<bool> interactionRecorderEnabled,
        ConfigEntry<float> interactionRecorderIntervalSeconds,
        ConfigEntry<string> interactionRecorderKeywords,
        ConfigEntry<int> interactionRecorderMaximumObjects,
        ConfigEntry<bool> interactionRecorderLogMemberValues,
        ConfigEntry<bool> cameraEnabled,
        ConfigEntry<float> cameraMaximumDistance,
        ConfigEntry<float> cameraSeparationDeadZone,
        ConfigEntry<float> cameraZoomPerUnit,
        ConfigEntry<float> cameraZoomOutSpeed,
        ConfigEntry<float> cameraZoomInSpeed)
    {
        DiagnosticsEnabled = diagnosticsEnabled;
        SnapshotIntervalSeconds = snapshotIntervalSeconds;
        MaximumSnapshotsPerScene = maximumSnapshotsPerScene;
        LogTypeInventory = logTypeInventory;
        LogAllCamerasEverySnapshot = logAllCamerasEverySnapshot;
        LogGenericPlayerCandidates = logGenericPlayerCandidates;
        LogFocusedRuntimeState = logFocusedRuntimeState;
        InteractionRecorderEnabled = interactionRecorderEnabled;
        InteractionRecorderIntervalSeconds = interactionRecorderIntervalSeconds;
        InteractionRecorderKeywords = interactionRecorderKeywords;
        InteractionRecorderMaximumObjects = interactionRecorderMaximumObjects;
        InteractionRecorderLogMemberValues = interactionRecorderLogMemberValues;
        CameraEnabled = cameraEnabled;
        CameraMaximumDistance = cameraMaximumDistance;
        CameraSeparationDeadZone = cameraSeparationDeadZone;
        CameraZoomPerUnit = cameraZoomPerUnit;
        CameraZoomOutSpeed = cameraZoomOutSpeed;
        CameraZoomInSpeed = cameraZoomInSpeed;
    }

    internal ConfigEntry<bool> DiagnosticsEnabled { get; }
    internal ConfigEntry<float> SnapshotIntervalSeconds { get; }
    internal ConfigEntry<int> MaximumSnapshotsPerScene { get; }
    internal ConfigEntry<bool> LogTypeInventory { get; }
    internal ConfigEntry<bool> LogAllCamerasEverySnapshot { get; }
    internal ConfigEntry<bool> LogGenericPlayerCandidates { get; }
    internal ConfigEntry<bool> LogFocusedRuntimeState { get; }
    internal ConfigEntry<bool> InteractionRecorderEnabled { get; }
    internal ConfigEntry<float> InteractionRecorderIntervalSeconds { get; }
    internal ConfigEntry<string> InteractionRecorderKeywords { get; }
    internal ConfigEntry<int> InteractionRecorderMaximumObjects { get; }
    internal ConfigEntry<bool> InteractionRecorderLogMemberValues { get; }
    internal ConfigEntry<bool> CameraEnabled { get; }
    internal ConfigEntry<float> CameraMaximumDistance { get; }
    internal ConfigEntry<float> CameraSeparationDeadZone { get; }
    internal ConfigEntry<float> CameraZoomPerUnit { get; }
    internal ConfigEntry<float> CameraZoomOutSpeed { get; }
    internal ConfigEntry<float> CameraZoomInSpeed { get; }

    internal static PluginConfig Bind(ConfigFile config)
    {
        return new PluginConfig(
            config.Bind("Diagnostics", "Enabled", true, "Ativa logs de diagnóstico do plugin."),
            config.Bind("Diagnostics", "SnapshotIntervalSeconds", 5.0f, "Intervalo entre snapshots de cena, câmera, jogadores e entradas."),
            config.Bind("Diagnostics", "MaximumSnapshotsPerScene", 36, "Limite de snapshots automáticos por cena para evitar excesso de log."),
            config.Bind("Diagnostics", "LogTypeInventoryOnStartup", false, "Registra o inventário amplo de tipos. Desligado por padrão após o primeiro levantamento."),
            config.Bind("Diagnostics", "LogAllCamerasEverySnapshot", false, "Registra todas as câmeras em todos os snapshots. Por padrão, o inventário completo ocorre apenas uma vez por cena."),
            config.Bind("Diagnostics", "LogGenericPlayerCandidates", false, "Registra a busca heurística ampla por objetos relacionados a jogadores. Pode gerar milhares de linhas."),
            config.Bind("Diagnostics", "LogFocusedRuntimeState", true, "Registra jogadores reais, câmera principal, slots COTLMP e atribuições Rewired."),
            config.Bind("Interaction Recorder", "Enabled", false, "Ativa o gravador incremental de transições de plantio, seguidores, diálogo, câmera e UI na base."),
            config.Bind("Interaction Recorder", "IntervalSeconds", 0.50f, "Intervalo entre pequenos lotes de inspeção. A descoberta ampla ocorre separadamente e com baixa frequência."),
            config.Bind("Interaction Recorder", "Keywords", "seed,plant,farm,follower,interaction,dialog,conversation,menu,camera,zoom,bless,thought,mind", "Termos aplicados somente ao nome do tipo do componente; caminhos e textos de UI não participam da busca."),
            config.Bind("Interaction Recorder", "MaximumObjects", 120, "Quantidade máxima de componentes relevantes acompanhados de forma incremental."),
            config.Bind("Interaction Recorder", "LogMemberValues", true, "Registra somente campos relevantes em cache; propriedades não são executadas pelo gravador."),
            config.Bind("Base Camera", "Enabled", false, "Ativa o zoom dinâmico somente na base e com pelo menos dois jogadores ativos."),
            config.Bind("Base Camera", "MaximumDistance", 26.5f, "Teto absoluto do afastamento dinâmico. O valor original observado é 13."),
            config.Bind("Base Camera", "SeparationDeadZone", 6.0f, "Separação entre os jogadores que ainda preserva o enquadramento próximo original."),
            config.Bind("Base Camera", "ZoomPerUnit", 0.30f, "Quantidade acrescentada ao limite de zoom por unidade de separação acima da zona neutra."),
            config.Bind("Base Camera", "ZoomOutSpeed", 8.0f, "Velocidade de ampliação do enquadramento quando os jogadores se afastam."),
            config.Bind("Base Camera", "ZoomInSpeed", 10.0f, "Velocidade de retorno ao enquadramento próximo quando os jogadores se aproximam."));
    }
}
