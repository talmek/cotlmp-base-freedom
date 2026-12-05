# Base Freedom — expansão cooperativa 0.17.0

Base: `99f0c80` (0.16.0). Escopo oficial: **dois jogadores locais**, Player 1 e Player 2.

Estado: **implementado, compilado e validado automaticamente. Pendente de validação real com dois
jogadores.**

## Os sete módulos + coordenador de transição

| Módulo | Arquivo | Registrado |
|---|---|---|
| Prompts independentes | `Coop/CoopPromptFeature.cs` | sim |
| Construção cooperativa | `Coop/CoopBuildingFeature.cs` | sim |
| Trabalhos independentes | `Coop/CoopBaseWorkFeature.cs` | sim |
| Indicadores de ownership | `Coop/CoopOwnershipIndicatorFeature.cs` | sim |
| Ping cooperativo | `Coop/CoopPingFeature.cs` | sim |
| Câmera cooperativa | `Coop/SmartCameraAssistFeature.cs` | sim |
| Recuperação automática | `Coop/BaseFreedomRecoveryController.cs` | sim |
| Transições | `Followers/FollowerSceneTransitionController.cs` | controller central |

Um gate de CI verifica registro em `Plugin.RegisterCoopFeatures` **e** existência de arquivo para os
sete, e recusa marcadores de placeholder em `src/`.

## Correções da 0.16.0

**Reservas na transição.** `ReleaseAllForScene` comparava contra a geração *atual* e era chamado
*antes* do avanço, então nada casava e as reservas da cena que saía sobreviviam até o sweep de 1 s.
A fronteira agora usa `ReleaseAllForTransition` — nenhuma reserva atravessa cena. Smoke test fixa a
ordem.

**Estrutura das reservas.** A chave era só `targetId`, o que recusava qualquer segundo kind mesmo
sem conflito real. Agora é `(targetId, kind)` com `CoopReservationConflictPolicy`: matriz central,
simétrica, total e fail-closed — par não listado é tratado como conflito.

**Conclusão dupla dos prompts.** Harmony executa o finalizer também no retorno normal, então
prefix + postfix + finalizer fechava o escopo duas vezes. Agora é prefix + finalizer apenas.

**Navegador no `Interactor`.** O prefix apenas *precedia* a escrita stock. Agora o prefix abre um
`NavigatorScope` que envolve o corpo e é restaurado no finalizer, então o pin de modal continua
prioritário e nenhum owner antigo sobrevive à chamada.

**Duração das reservas.** `CoopReservationPolicy` com `EntryOnly`, `UntilInteractionClose`,
`UntilStateExit`, `UntilCallback`, `UntilMenuClose` e `LeaseWithRefresh`. O prompt usa `EntryOnly`;
adapters e construção usam a duração apropriada.

**Fallback do ping.** Multiplicava o facing por zero, marcando os próprios pés. Agora usa o flip de
sprite que o jogo mantém, uma `PingForwardDistance` configurável, e recusa um spot com collider.

**Teleporte.** "Nenhum collider" não é mais tratado como chão. Um candidato precisa acertar
positivamente um collider sólido não-trigger num probe para baixo e não pode sobrepor o parceiro. A
posição exata do parceiro **deixou de ser fallback aceito**: sem candidato validado, não teleporta.

**Reflection da câmera.** `Rigidbody2D` cacheado por objeto de jogador, reresolvido apenas quando o
jogador é substituído.

**Cleanup visual.** `CoopMarkerVisual.Dispose()` ligado ao teardown do runtime.

**Falha parcial de feature.** Uma feature que lança no `Start` ou não reporta `IsStarted` agora é
descartada via `Dispose`, então um start parcial não deixa canvas, textura, patch ou static ativo.

## Contratos descobertos nesta sessão

### Construção — `Interaction_PlacementRegion`

```csharp
public override void OnInteract(StateMachine state)
{
    state.CURRENT_STATE = StateMachine.State.InActive;
    StartCoroutine(OpenBuildMenu());
}

private IEnumerator OpenBuildMenu()
{
    UIBuildMenuController buildMenuInstance =
        UIManager.Instance.BuildMenuTemplate.Instantiate<UIBuildMenuController>();   // (1)
    buildMenuInstance.Show();
    ...OnBuildingChosen += PlaceBuilding;
    ...OnCancel += Cancel;
    HUD_Manager.Instance.Hide(false, 0);
    Time.timeScale = 0f;                                                             // (2)
}

private void PlaceBuilding(StructureBrain.TYPES structureType)
{
    placementRegion.PlacementGameObject = TypeAndPlacementObjects.GetByType(structureType).PlacementObject;
    placementRegion.StructureType = structureType;
    placementRegion.Play(pos);                                                       // (3)
}
```

Duas conclusões decisivas:

1. **O menu é instanciado, não singleton** (1), e o preview vive na instância de `PlacementRegion`
   (3). Os dois jogadores genuinamente podem ter menu e cursor próprios, desde que em regiões
   diferentes.
2. **O bloqueio global real é `Time.timeScale = 0f`** (2). Sem tratar isso, um jogador abrindo o
   menu congela o outro no meio do passo.

Por isso o módulo **não** reimplementa menu, cursor, custo nem commit. Ele suprime o freeze de
timescale enquanto os dois jogadores estão presentes; reserva a `PlacementRegion` por owner
(`PlaceBuilding`, policy `UntilMenuClose`); e, com `UnifiedBuildEditMode=true`, mantém a reserva
depois de uma colocação para o jogador continuar no modo em vez de voltar a andar.

Custo, validação de posição e save permanecem inteiramente no caminho stock. Nada é duplicado.

### Trabalhos — `Interaction.CanMultiplePlayersInteract`

280 subclasses concretas de `Interaction`. A base expõe
`public virtual bool CanMultiplePlayersInteract => false`. Doze adapters cobrem as famílias cujo
comportamento difere do padrão; os cerca de 180 tipos restantes usam essa propriedade como fallback,
o que falha fechado. Inventário completo em `docs/independent-base-work-contracts.md`.

### Prompts — `Interactor`

Já era por jogador (`CurrentInteraction`, `indicator` próprios). A contenção era o
`private static float interactionFrame`, um lockout de 15 frames compartilhado, mais a escrita
incondicional de `AllowInputOnlyFromPlayer`.

## Validação automatizada

| Verificação | Resultado |
|---|---|
| Build do plugin | 0 erros, 0 avisos |
| Compilação de CI (todo `Coop/`) | 0 erros |
| Smoke tests | 25/25 |
| Parse PowerShell | OK |
| Gate dos 7 módulos | 7/7 registrados e com arquivo |
| Gate de placeholders | nenhum em `src/` |
| Defaults seguros | todos os módulos `false` |

## Pendente exclusivamente de runtime

Nada nesta lista é falta de código; tudo depende de uma sessão real com dois jogadores:

- se suprimir o freeze de timescale não quebra a animação do menu de construção;
- se duas `PlacementRegion` diferentes realmente permitem dois cursores simultâneos;
- se as famílias classificadas como `SerializedGlobal` toleram ou não dois menus;
- se algum tipo coberto pelo fallback exclusivo deveria ser concorrente;
- se o anchor resolver dos badges acerta o canto em todos os overlays;
- se o teleporte encontra destino válido nas cenas reais;
- se o soft leash parece natural.
