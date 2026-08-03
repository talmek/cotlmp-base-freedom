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
        ConfigEntry<bool> independentPlantingEnabled,
        ConfigEntry<bool> independentFollowerInteractionsEnabled,
        ConfigEntry<bool> verboseOperationalLogging,
        ConfigEntry<bool> automaticRecoveryEnabled,
        ConfigEntry<float> recoveryCheckIntervalSeconds,
        ConfigEntry<float> recoveryInvalidStateTimeoutSeconds,
        ConfigEntry<bool> emergencyRecoveryHotkeyEnabled,
        ConfigEntry<int> emergencyRecoveryKey,
        ConfigEntry<bool> ownershipIndicatorsEnabled,
        ConfigEntry<bool> ownershipShowPlayerLabel,
        ConfigEntry<bool> ownershipShowOwnerOutline,
        ConfigEntry<bool> independentPromptsEnabled,
        ConfigEntry<bool> coopBuildingEnabled,
        ConfigEntry<bool> unifiedBuildEditMode,
        ConfigEntry<bool> independentBaseWorkEnabled,
        ConfigEntry<bool> enhancedTransitionsEnabled,
        ConfigEntry<bool> transitionNotificationEnabled,
        ConfigEntry<float> transitionGraceSeconds,
        ConfigEntry<bool> coopPingEnabled,
        ConfigEntry<float> pingDurationSeconds,
        ConfigEntry<float> pingCooldownSeconds,
        ConfigEntry<int> pingKeyPlayer1,
        ConfigEntry<int> pingKeyPlayer2,
        ConfigEntry<float> pingForwardDistance,
        ConfigEntry<string> pingControllerAction,
        ConfigEntry<float> pingHoldSeconds,
        ConfigEntry<bool> pingKeyboardFallbackEnabled,
        ConfigEntry<bool> enhancedCameraEnabled,
        ConfigEntry<bool> offscreenIndicatorsEnabled,
        ConfigEntry<bool> softLeashEnabled,
        ConfigEntry<float> recoveryTeleportTimeoutSeconds,
        ConfigEntry<bool> recoveryTeleportEnabled,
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
        IndependentPlantingEnabled = independentPlantingEnabled;
        IndependentFollowerInteractionsEnabled = independentFollowerInteractionsEnabled;
        VerboseOperationalLogging = verboseOperationalLogging;
        AutomaticRecoveryEnabled = automaticRecoveryEnabled;
        RecoveryCheckIntervalSeconds = recoveryCheckIntervalSeconds;
        RecoveryInvalidStateTimeoutSeconds = recoveryInvalidStateTimeoutSeconds;
        EmergencyRecoveryHotkeyEnabled = emergencyRecoveryHotkeyEnabled;
        EmergencyRecoveryKey = emergencyRecoveryKey;
        OwnershipIndicatorsEnabled = ownershipIndicatorsEnabled;
        OwnershipShowPlayerLabel = ownershipShowPlayerLabel;
        OwnershipShowOwnerOutline = ownershipShowOwnerOutline;
        IndependentPromptsEnabled = independentPromptsEnabled;
        CoopBuildingEnabled = coopBuildingEnabled;
        UnifiedBuildEditMode = unifiedBuildEditMode;
        IndependentBaseWorkEnabled = independentBaseWorkEnabled;
        EnhancedTransitionsEnabled = enhancedTransitionsEnabled;
        TransitionNotificationEnabled = transitionNotificationEnabled;
        TransitionGraceSeconds = transitionGraceSeconds;
        CoopPingEnabled = coopPingEnabled;
        PingDurationSeconds = pingDurationSeconds;
        PingCooldownSeconds = pingCooldownSeconds;
        PingKeyPlayer1 = pingKeyPlayer1;
        PingKeyPlayer2 = pingKeyPlayer2;
        PingForwardDistance = pingForwardDistance;
        PingControllerAction = pingControllerAction;
        PingHoldSeconds = pingHoldSeconds;
        PingKeyboardFallbackEnabled = pingKeyboardFallbackEnabled;
        EnhancedCameraEnabled = enhancedCameraEnabled;
        OffscreenIndicatorsEnabled = offscreenIndicatorsEnabled;
        SoftLeashEnabled = softLeashEnabled;
        RecoveryTeleportTimeoutSeconds = recoveryTeleportTimeoutSeconds;
        RecoveryTeleportEnabled = recoveryTeleportEnabled;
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
    internal ConfigEntry<bool> IndependentPlantingEnabled { get; }
    internal ConfigEntry<bool> IndependentFollowerInteractionsEnabled { get; }
    internal ConfigEntry<bool> VerboseOperationalLogging { get; }
    internal ConfigEntry<bool> AutomaticRecoveryEnabled { get; }
    internal ConfigEntry<float> RecoveryCheckIntervalSeconds { get; }
    internal ConfigEntry<float> RecoveryInvalidStateTimeoutSeconds { get; }
    internal ConfigEntry<bool> EmergencyRecoveryHotkeyEnabled { get; }
    internal ConfigEntry<int> EmergencyRecoveryKey { get; }
    internal ConfigEntry<bool> OwnershipIndicatorsEnabled { get; }
    internal ConfigEntry<bool> OwnershipShowPlayerLabel { get; }
    internal ConfigEntry<bool> OwnershipShowOwnerOutline { get; }
    internal ConfigEntry<bool> IndependentPromptsEnabled { get; }
    internal ConfigEntry<bool> CoopBuildingEnabled { get; }
    internal ConfigEntry<bool> UnifiedBuildEditMode { get; }
    internal ConfigEntry<bool> IndependentBaseWorkEnabled { get; }
    internal ConfigEntry<bool> EnhancedTransitionsEnabled { get; }
    internal ConfigEntry<bool> TransitionNotificationEnabled { get; }
    internal ConfigEntry<float> TransitionGraceSeconds { get; }
    internal ConfigEntry<bool> CoopPingEnabled { get; }
    internal ConfigEntry<float> PingDurationSeconds { get; }
    internal ConfigEntry<float> PingCooldownSeconds { get; }
    internal ConfigEntry<int> PingKeyPlayer1 { get; }
    internal ConfigEntry<int> PingKeyPlayer2 { get; }
    internal ConfigEntry<float> PingForwardDistance { get; }
    internal ConfigEntry<string> PingControllerAction { get; }
    internal ConfigEntry<float> PingHoldSeconds { get; }
    internal ConfigEntry<bool> PingKeyboardFallbackEnabled { get; }
    internal ConfigEntry<bool> EnhancedCameraEnabled { get; }
    internal ConfigEntry<bool> OffscreenIndicatorsEnabled { get; }
    internal ConfigEntry<bool> SoftLeashEnabled { get; }
    internal ConfigEntry<float> RecoveryTeleportTimeoutSeconds { get; }
    internal ConfigEntry<bool> RecoveryTeleportEnabled { get; }
    internal ConfigEntry<bool> CameraEnabled { get; }
    internal ConfigEntry<float> CameraMaximumDistance { get; }
    internal ConfigEntry<float> CameraSeparationDeadZone { get; }
    internal ConfigEntry<float> CameraZoomPerUnit { get; }
    internal ConfigEntry<float> CameraZoomOutSpeed { get; }
    internal ConfigEntry<float> CameraZoomInSpeed { get; }

    internal static PluginConfig Bind(ConfigFile config)
    {
        return new PluginConfig(
            config.Bind("Diagnostics", "Enabled", false, "Ativa snapshots técnicos de cena, câmera, jogadores e inputs. Mantenha desligado durante o uso normal."),
            config.Bind("Diagnostics", "SnapshotIntervalSeconds", 5.0f, "Intervalo entre snapshots técnicos. Pode causar pequenas pausas por executar inspeções na thread principal."),
            config.Bind("Diagnostics", "MaximumSnapshotsPerScene", 36, "Limite de snapshots automáticos por cena para evitar excesso de log."),
            config.Bind("Diagnostics", "LogTypeInventoryOnStartup", false, "Registra o inventário amplo de tipos. Use somente em diagnóstico controlado."),
            config.Bind("Diagnostics", "LogAllCamerasEverySnapshot", false, "Registra todas as câmeras em todos os snapshots. Pode aumentar o custo da coleta."),
            config.Bind("Diagnostics", "LogGenericPlayerCandidates", false, "Registra a busca heurística ampla por objetos relacionados a jogadores. Pode gerar milhares de linhas."),
            config.Bind("Diagnostics", "LogFocusedRuntimeState", true, "Registra jogadores reais, câmera principal, slots COTLMP e atribuições Rewired quando o diagnóstico estiver habilitado."),
            config.Bind("Interaction Recorder", "Enabled", false, "Ativa o gravador focal de plantio, seguidores, diálogos e câmera na base."),
            config.Bind("Interaction Recorder", "IntervalSeconds", 0.50f, "Intervalo entre pequenos lotes de inspeção. Os alvos focais são renovados a cada três segundos."),
            config.Bind("Interaction Recorder", "Keywords", "seed,plant,farm,crop,follower,dialog,conversation,bless,thought,mind", "Termos adicionais aplicados ao nome do tipo. Interações genéricas são deliberadamente ignoradas."),
            config.Bind("Interaction Recorder", "MaximumObjects", 120, "Quantidade máxima de componentes focais acompanhados; alvos menos relevantes podem ser substituídos dinamicamente."),
            config.Bind("Interaction Recorder", "LogMemberValues", true, "Registra somente campos relevantes em cache; propriedades não são executadas pelo gravador."),
            config.Bind("Independent Planting", "Enabled", false, "Mantém os seletores de sementes e fertilizante independentes por jogador. Limitação conhecida: pode ocorrer uma breve pausa ao confirmar a escolha."),
            config.Bind("Independent Follower Interactions", "Enabled", false, "Mantém interações cotidianas com seguidores locais ao iniciador, com câmera compartilhada. Quests, tutoriais, level-up e sequências cinematográficas continuam no fluxo original."),
            config.Bind("Logging", "VerboseOperationalLogging", false, "Registra cada evento operacional das interações locais, incluindo supressões repetitivas. Mantenha desligado durante o uso normal; startup, avisos, erros, transições de cena e resumos de sessão continuam sendo registrados."),

            // Expansão cooperativa 0.15.0. Todos os módulos experimentais nascem desligados; use
            // tools/configure-coop-expansion.ps1 para habilitar por módulo ou em conjunto.
            config.Bind("Recovery", "AutomaticRecoveryEnabled", false, "Detecta e libera estados internos do Base Freedom comprovadamente inválidos (sessão órfã, owner destruído, reserva expirada). Nunca encerra quest, tutorial, ritual, level-up ou transição em andamento."),
            config.Bind("Recovery", "RecoveryCheckIntervalSeconds", 1.0f, "Intervalo entre verificações de recuperação. Valores baixos aumentam o custo por segundo sem detectar nada mais cedo."),
            config.Bind("Recovery", "RecoveryInvalidStateTimeoutSeconds", 3.0f, "Tempo que um estado precisa permanecer inválido antes de ser recuperado. Existe para não confundir animação longa ou interação lenta com travamento."),
            config.Bind("Recovery", "EmergencyRecoveryHotkeyEnabled", false, "Habilita a liberação manual de emergência do estado do Base Freedom. Não altera save, não cancela quests e não teleporta."),
            config.Bind("Recovery", "EmergencyRecoveryKey", 293, "Tecla da recuperação manual (código UnityEngine.KeyCode; 293 = F10)."),

            config.Bind("Ownership Indicators", "Enabled", false, "Marca discretamente qual jogador controla cada interface cooperativa."),
            config.Bind("Ownership Indicators", "ShowPlayerLabel", true, "Exibe o rótulo curto P1/P2 na interface pertencente a cada jogador."),
            config.Bind("Ownership Indicators", "ShowOwnerOutline", true, "Aplica um contorno discreto na cor do jogador dono da interface."),

            config.Bind("Independent Prompts", "Enabled", false, "Mantém um alvo e um prompt de interação por jogador, em vez de um prompt global que um jogador substitui do outro. EXPERIMENTAL."),

            config.Bind("Coop Building", "Enabled", false, "Dois catálogos independentes, um por jogador, mesmo no mesmo Build sign. O cursor de posicionamento é singleton no jogo e continua serializado: apenas um jogador posiciona ou move por vez. Custos, validações de posicionamento, confirmação e save permanecem stock. EXPERIMENTAL."),
            config.Bind("Coop Building", "UnifiedBuildEditMode", true, "Permite alternar entre catálogo e seleção de construções existentes sem sair e reentrar no modo."),

            config.Bind("Independent Base Work", "Enabled", false, "Torna trabalhos rotineiros da base (colheita, limpeza, coleta, estações) locais ao jogador que os iniciou, com reserva por objeto. EXPERIMENTAL."),

            config.Bind("Area Transitions", "EnhancedTransitionsEnabled", false, "Coordena transições de área entre os dois jogadores, garantindo que nenhum menu, cursor, prompt, ping ou reserva atravesse a cena."),
            config.Bind("Area Transitions", "TransitionNotificationEnabled", true, "Registra de forma discreta qual jogador iniciou a transição."),
            config.Bind("Area Transitions", "TransitionGraceSeconds", 0.0f, "Janela opcional antes da transição para que interfaces locais fechem. Zero mantém a transição imediata, que é o comportamento stock."),

            config.Bind("Coop Ping", "Enabled", false, "Permite que cada jogador marque temporariamente uma posição, seguidor, construção ou recurso para o outro. EXPERIMENTAL."),
            config.Bind("Coop Ping", "PingDurationSeconds", 5.0f, "Tempo que um ping permanece visível antes de desaparecer."),
            config.Bind("Coop Ping", "PingCooldownSeconds", 1.0f, "Intervalo mínimo entre dois pings do mesmo jogador."),
            config.Bind("Coop Ping", "PingKeyPlayer1", 289, "Tecla do Player 1 (código UnityEngine.KeyCode; 289 = F6)."),
            config.Bind("Coop Ping", "PingKeyPlayer2", 290, "Tecla do Player 2 (código UnityEngine.KeyCode; 290 = F7)."),
            config.Bind("Coop Ping", "PingForwardDistance", 3.0f, "Distância à frente do jogador usada quando nenhum alvo está sob o cursor de interação."),
            config.Bind("Coop Ping", "PingControllerAction", "Bleat", "Ação de gameplay stock usada para o ping, lida do controle DAQUELE jogador. O nome é o miolo do par GetXButtonDown/GetXButtonHeld. Padrão Bleat (o balido): pressionar rápido continua balindo normalmente, segurar marca o ping. Alternativas seguras: TrackQuest, Relic."),
            config.Bind("Coop Ping", "PingHoldSeconds", 0.45f, "Tempo de pressão longa para disparar o ping. Uma pressão curta mantém a ação stock intacta."),
            config.Bind("Coop Ping", "PingKeyboardFallbackEnabled", true, "Mantém F6/F7 como atalho de diagnóstico. O comando principal é o controle."),

            config.Bind("Smart Camera", "EnhancedCameraEnabled", false, "Habilita os auxílios cooperativos de navegação sobre a câmera compartilhada. Não altera a matemática do zoom dinâmico."),
            config.Bind("Smart Camera", "OffscreenIndicatorsEnabled", true, "Mostra uma seta na borda apontando para o jogador que saiu da área visível."),
            config.Bind("Smart Camera", "SoftLeashEnabled", false, "Reduz gradualmente o afastamento extremo entre os jogadores. Nunca atua em cutscene, ritual, transição ou estado especial. EXPERIMENTAL."),
            config.Bind("Smart Camera", "RecoveryTeleportTimeoutSeconds", 6.0f, "Tempo que a distância precisa permanecer inválida antes do reposicionamento de emergência."),
            config.Bind("Smart Camera", "RecoveryTeleportEnabled", false, "Último recurso: reposiciona um jogador preso perto do outro após a distância permanecer inválida. Desligado por padrão. EXPERIMENTAL."),

            config.Bind("Base Camera", "Enabled", false, "Ativa o zoom dinâmico somente na base e com pelo menos dois jogadores ativos."),
            config.Bind("Base Camera", "MaximumDistance", 26.5f, "Teto absoluto do afastamento dinâmico. O valor original observado é 13."),
            config.Bind("Base Camera", "SeparationDeadZone", 6.0f, "Separação entre os jogadores que ainda preserva o enquadramento próximo original."),
            config.Bind("Base Camera", "ZoomPerUnit", 0.30f, "Quantidade acrescentada ao limite de zoom por unidade de separação acima da zona neutra."),
            config.Bind("Base Camera", "ZoomOutSpeed", 8.0f, "Velocidade de ampliação do enquadramento quando os jogadores se afastam."),
            config.Bind("Base Camera", "ZoomInSpeed", 10.0f, "Velocidade de retorno ao enquadramento próximo quando os jogadores se aproximam."));
    }
}
