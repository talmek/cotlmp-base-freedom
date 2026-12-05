# Worklog — implementação da expansão cooperativa

## Etapa atual

0.19.1. Sprint corretiva final antes do teste real. Seis divergências da 0.19.0, todas sobre
atribuir um sinal stock por busca em vez de pela chamada que o produziu.

### Contratos encontrados na 0.19.1

**Callers reais de `PlacementRegion.PlayMove`** — apenas dois, ambos dentro das coroutines de
posicionamento do próprio `PlacementRegion` (`PlaceObject` e `PlaceObject_o`), no ramo de demolição:

```csharp
ClearPrefabs();          // o nosso sinal de término roda PRIMEIRO
StopAllCoroutines();
PlayMove(hoveredStructure);
```

Era essa ordem que fazia o move chegar sem operação cooperativa. As duas coroutines agora abrem
`BuilderCallbackScope` por `MoveNext`.

**Correlação da coroutine do catálogo** — `OnInteract` cria o contexto, o postfix de `OpenBuildMenu`
o liga ao enumerator recém-criado (`ConditionalWeakTable`), cada `MoveNext` abre
`BuilderMenuCreationScope`, e `UIBuildMenuController.Show` lê dali a abertura exata.

### Alterado na 0.19.1

- `Coop/CoopPlacementOperation.cs` — `CoopPlacementEndReason`, `BuilderMenuOpenContext`,
  `BuilderMenuCreationScope`
- `Coop/CoopBuildingFeature.cs` — `PatchCatalogCoroutine`, `PatchPlacementLoop`, binding por
  contexto (heurística da primeira sessão sem menu removida), `MOVE_OWNER_UNRESOLVED`,
  `EndOperation` com motivo explícito, deduplicação de sinais por frame, reabertura com contexto novo
- `Coop/CoopOwnershipIndicatorFeature.cs` — `_busyHints` separado de `_publications`,
  `ClearBusyHint`, `ExpireBusyHints`, `HideVisualsFor`, marcador único por alvo, `AnchorToCorner` /
  `AnchorToCentre`, `ClampToCanvas`, conversão por `ScreenPointToLocalPointInRectangle`
- `Coop/CoopBaseWorkFeature.cs` — guarda de duplicidade antes de escrever no slot,
  `ReleaseDuplicateEntry`, `DUPLICATE_EXECUTION_REFUSED`, `STALE_EXECUTION_REPLACED`
- `README.md` — cabeçalho reparado (uma edição da sessão anterior o havia corrompido)
- `tools/InteractionRecorderSyntaxCheck/` — 19 testes novos; stub de `RectTransform` com
  `anchorMin`/`anchorMax`/`pivot`

---

## Etapa anterior

0.19.0. As doze divergências da 0.18.0 foram tratadas. Sessão estritamente corretiva: nenhuma
funcionalidade nova.

## Contratos encontrados nesta sessão

### `Interaction_PlacementRegion` — fluxo real do catálogo
```
OnInteract     -> state.CURRENT_STATE = InActive; StartCoroutine(OpenBuildMenu());
OpenBuildMenu  -> BuildMenuTemplate.Instantiate<UIBuildMenuController>(); menu.Show();
                  OnBuildingChosen += PlaceBuilding; OnCancel += Cancel;
                  HUD_Manager.Instance.Hide(false, 0);
                  Time.timeScale = 0f;          // DEPOIS de Show() retornar
PlaceBuilding  -> placementRegion.StructureType = t; placementRegion.Play(pos);
```
Os callbacks não carregam menu nem jogador — daí o `BuilderCallbackScope`.

### `PlacementRegion` — arestas de confirmação e término
```
public static event BuildingEvent OnBuildingPlaced;   // CONFIRMAÇÃO
private void ClearPrefabs();                          // TÉRMINO: CurrentMode = None,
                                                      // reativa CurrentStructureToMove
```
`ClearPrefabs` é o único sinal de término e cobre confirmar e cancelar.

### `UIItemSelectorOverlayController` — publisher real de `UntilCallback`
```
public static List<UIItemSelectorOverlayController> SelectorOverlays;  // vários, por jogador
public PlayerFarming playerFarming;                                    // dono da instância
public Action<InventoryItem.ITEM_TYPE> OnItemChosen;
private bool _didCancel;
protected override void OnHideCompleted()  { if (_didCancel) OnCancel?.Invoke(); Destroy(...); }
```

### Menus fora de `UIMenuBase.ActiveMenus`
`JobAssignMenu` e `DwellingAssignMenu` derivam de `BaseMonoBehaviour` e são objetos do
`CanvasMenuList` da cena. Resolvidos por tag, com cache por geração.

### Estados reais por família
`Interaction_Poop` → `CustomAnimation`; `Interaction_DigGrave` → `CustomAction`;
`Interaction_Berries` → `Idle`; `Interaction_TreeChop` e `Interaction_MineRock` → nenhum.

## Arquivos alterados

- `Coop/CoopPlacementOperation.cs` (novo) — operação do cursor singleton + `BuilderCallbackScope`
- `Coop/CoopBuildingFeature.cs` — aquisição de `BuildCatalog` na construção nova, owner por
  menu/callback, `ClearPrefabs` como término único, modo unificado reabrindo o catálogo stock,
  token de timescale por menu, leitura do cursor stock para recovery,
  `ForceReleaseForManualRecovery`
- `Coop/CoopMenuContracts.cs` — `CaptureSnapshot`/`FindNewMenuFor`, conjuntos concretos por
  superfície, menus legados via `CanvasMenuList`, fallback por fragmento registrado uma vez
- `Coop/CoopRoutineAdapters.cs` — `ExpectedStateNames`, `ObservationWindowSeconds`,
  `MayCompleteSynchronously`, `AcceptsActionState`; famílias `station-direct`, `item-selector` e
  `recall-to-work`; correção de `station`, `container` e `job-assignment`
- `Coop/CoopRoutineExecution.cs` — `MenuSnapshot`, `EntryStartedAt`, semântica de
  `InitialPlayerState` como estado pré-stock
- `Coop/CoopBaseWorkFeature.cs` — captura pré-stock no prefix, pool de snapshots, `TryBindMenu`,
  `_menuOwners`, publisher `ItemSelectorHideCompleted`, transição fechando execuções,
  `ValidateRuntimeState` ampliado, `ForceReleaseForManualRecovery`
- `Coop/CoopInteractionContracts.cs` — `ItemSelectorHideCompletedMethod`, `ReadSelectorDidCancel`
- `Coop/CoopOwnershipIndicatorFeature.cs` — `PublishUiOwnership`/`PublishWorldOwnership`,
  `OwnershipPublication`, `ApplyPublications`, canvas e marcadores de mundo, `ShowBusyHint`,
  validação ampliada
- `Coop/CoopGlobalSurfaceCoordinator.cs` — `ReleaseExpired` separado do `Tick` por frame
- `Coop/CoopPlayerContracts.cs` — arrays estáticos de layer, aviso de máscaras uma vez por cena,
  recusa sem máscara resolvida
- `Coop/SmartCameraAssistFeature.cs` — log único das layers resolvidas
- `Coop/BaseFreedomRecoveryController.cs` — recuperação manual delegando antes da liberação geral
- `tools/InteractionRecorderSyntaxCheck/` — 20 smoke tests novos e stubs de coroutine/tag

## Comandos que passaram

- `dotnet build src/COTLMP.BaseFreedom/COTLMP.BaseFreedom.csproj -c Release --no-incremental` → 0/0
- `dotnet build tools/InteractionRecorderSyntaxCheck/...` → 0 erros
- `dotnet run --project tools/InteractionRecorderSyntaxCheck` → todos passaram

## Próximo passo exato

Sessão real com dois jogadores. Nenhum item de implementação pendente das doze divergências.
