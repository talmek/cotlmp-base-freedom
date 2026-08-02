# Expansão cooperativa — 0.19.0

Sessão estritamente corretiva. Nenhuma funcionalidade nova: as estruturas experimentais da 0.18.0
foram ligadas ao lifecycle stock real de construção, movimentação, trabalhos, menus, ownership,
transição e recovery.

Escopo oficial: **Player 1 e Player 2**. Todos os módulos da expansão continuam **desligados por
padrão**.

Vocabulário usado aqui: *implementado*, *compilado*, *validado automaticamente*, *pendente de
runtime*. Nada é descrito como funcional no jogo sem teste real com dois jogadores.

## As doze divergências corrigidas

| # | Divergência da 0.18.0 | O que passou a existir |
| --- | --- | --- |
| 1 | Construção nova disputava o cursor singleton | `PlaceBuilding` adquire `CoopGlobalSurface.BuildCatalog` **antes** de `PlacementRegion.Play`; o segundo jogador é recusado sem perder o catálogo |
| 2 | Owner da movimentação inferido pela contagem de sessões | `menu instance id → session` e `BuilderCallbackScope` em volta do callback stock |
| 3 | Confirmação/cancelamento do move sem lifecycle real | `OnBuildingPlaced` confirma; `ClearPrefabs` termina; `Confirmed` decide se a pose é restaurada |
| 4 | Modo unificado só trocava um enum | `ReturnToCatalog` reexecuta a coroutine stock `OpenBuildMenu`; sem ela, a sessão encerra e loga o motivo |
| 5 | `Time.timeScale` com contador global | um token por instância de menu, com `capturedScale` e geração |
| 6 | `UntilStateExit` lia o estado depois do stock | estado lido no prefix de `Interactor.Interact`; `ExpectedStateNames`, `ObservationWindowSeconds` e `MayCompleteSynchronously` por adapter |
| 7 | `UntilCallback` sem publisher | postfix em `UIItemSelectorOverlayController.OnHideCompleted`; sem ele a policy degrada para `UntilMenuClose` |
| 8 | Menu resolvido pelo mais recente com nome parecido | snapshot no prefix + delta depois do stock, conjuntos concretos de controllers, menus vinculados ao dono |
| 9 | Execuções sobreviviam até o tick após a transição | `ReleaseForSceneTransition` fecha tudo pela API normal dentro da fronteira |
| 10 | Superfícies globais tickadas por um módulo opcional | `BaseFreedomRuntimeContext.Tick` → `Players` → `Reservations` → `GlobalSurfaces` → features |
| 11 | Indicadores publicados por construção/trabalho sumiam | `PublishUiOwnership` / `PublishWorldOwnership` com `OwnershipPublication` durável reaplicada a cada passe |
| 12 | Recovery não validava as invariantes novas | invariantes de construção, trabalho e ownership; recuperação manual delegando aos módulos |

## Correções de família apuradas no decompilado

A revisão dos contratos reais mostrou classificações herdadas por analogia de nome:

- `Interaction_Cook`, `_Apothecary`, `_CookedFoodSilo` e `_ChangeTool` **não abrem menu**. Saíram da
  família `station` e deixaram de segurar a superfície de estação.
- `Interaction_Chest`, `_FoodStorage`, `_ChestBossRoom` e `_JalalasBag` também não abrem menu.
  `container` deixou de ser `SerializedGlobal`.
- Os silos, o toolshed, o cocho e o poste de plantio abrem `UIItemSelectorOverlayController`, que
  carrega o próprio `playerFarming` e é mantido numa **lista** pelo jogo — ou seja, é por jogador,
  não uma superfície global. Família nova `item-selector`, com `UntilCallback`.
- `Interaction_BackToWork` não abre nada. Família nova `recall-to-work`.
- `JobAssignMenu` e `DwellingAssignMenu` derivam de `BaseMonoBehaviour`, não de `UIMenuBase`, e por
  isso nunca aparecem em `ActiveMenus`. São resolvidos pelo `CanvasMenuList` da cena, com cache por
  geração.

## Teleporte e cache

- nomes de layer em arrays estáticos, sem realocação por resolução;
- as máscaras resolvidas são registradas uma vez por cena (`TELEPORT_LAYERS`);
- sem máscara de bloqueio resolvida, `IsSpotClear` **recusa** em vez de rodar uma query sem máscara;
- cache de física continua com um slot por jogador, zerado na transição e no teardown.

## Ordem da transição de cena

```text
features encerram o próprio estado
→ GlobalSurfaces.ReleaseAll
→ Reservations.ReleaseAllForTransition
→ Players.Reset
→ generation advance
```

Nenhuma referência Unity da cena anterior permanece até o próximo `Tick`.

## Validação automática

`dotnet run --project tools/InteractionRecorderSyntaxCheck` cobre, além dos testes anteriores:

- cursor singleton: `HoldsCursor` só em `Positioning`/`Confirming`, move vs. construção nova,
  staleness por geração, e que a restauração depende de `Confirmed`;
- `BuilderCallbackScope`: transporte do dono, aninhamento, vazio fora do callback, saída
  desbalanceada;
- adapters: contratos de estado por família, janelas, conclusão síncrona;
- registry: as famílias corrigidas resolvem para os adapters certos;
- políticas: `UntilStateExit` sem estado observado não conclui; `UntilCallback` conclui por callback
  ou por menu perdido; `UntilMenuClose` exige menu vinculado;
- execução: carrega o estado pré-stock e o snapshot de menus;
- gates: tick de superfícies no runtime context, resolução por delta, publicações duráveis,
  transição zerando execuções.

## Pendente exclusivamente de runtime

Comportamentos com código concreto que só um teste com dois jogadores pode confirmar:

- se a recusa do cursor pelo segundo jogador é percebida como clara (marcador + catálogo aberto);
- se o retorno ao catálogo no modo unificado devolve o foco de input ao dono correto;
- se o token de timescale de um menu descongela o mundo apenas quando o último fecha;
- se as janelas de observação declaradas cobrem as animações reais em máquinas lentas;
- se dois overlays de seletor de itens são de fato visíveis ao mesmo tempo;
- se os marcadores de mundo ficam legíveis nas distâncias e zooms usuais da base.
