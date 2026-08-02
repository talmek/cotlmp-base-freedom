# Worklog — implementação da expansão cooperativa

## Etapa atual

0.18.0 concluída. As nove divergências da 0.17.0 foram tratadas.

## Contratos encontrados nesta sessão

### `PlacementRegion` — **singleton**
```
public static PlacementRegion Instance;
public Mode CurrentMode;              // None, Building, Upgrading, Demolishing, Moving, MultiBuild
private Structure CurrentStructureToMove;
public Structure CurrentStructure { get; }
public static event BuildingEvent OnBuildingBeganMoving;
public void Play(Vector3 pos)
public void Play(int structureID)
public void PlayMove(Structure structure)   // CurrentMode = Moving; CurrentStructureToMove = ...
```
Corrige a premissa da 0.17.0: o cursor de posicionamento **não** é por jogador. O menu
(`UIBuildMenuController`) é instanciado por interação, mas o cursor é singleton.

### `UIMenuBase.ActiveMenus`
Registro estático de menus abertos, usado por `CoopMenuContracts.FindActiveMenuFor` para vincular a
instância real de menu a uma execução `UntilMenuClose`.

## Arquivos alterados

- `Coop/CoopGlobalSurfaceCoordinator.cs` (novo) — superfícies globais, um dono por superfície
- `Coop/CoopRoutineExecution.cs` (novo) — execução durável com evidência por policy
- `Coop/CoopMenuContracts.cs` (novo) — resolução da instância de menu por superfície
- `Coop/CoopInteractionReservationService.cs` — `ReleaseAllForTransition`, `ReleaseGeneration`
- `Coop/CoopRoutineAdapters.cs` — `GlobalSurface`, `OnStarted`, `IsCompleted`, `CoopRoutineContext`
- `Coop/CoopBaseWorkFeature.cs` — registry de execuções, observação de state/menu, superfícies
- `Coop/CoopBuildingFeature.cs` — `PlayMove`, `MoveSession`, pose original, escopo de timescale
- `Coop/CoopPlayerContracts.cs` — cache P1/P2, `ReadCurrentStateName`, layer masks, `ResetCaches`
- `Coop/BaseFreedomRecoveryController.cs` — 4 novas condições consultando os módulos
- `Coop/BaseFreedomRuntimeContext.cs` — `GlobalSurfaces`, `TryGetFeature<T>`
- `Coop/CoopOwnershipIndicatorFeature.cs` — `MarkOwnership` chamado por build e work
- `tools/InteractionRecorderSyntaxCheck/` — 6 novos smoke tests, stubs de layer/physics

## Comandos que passaram

- `dotnet build src/COTLMP.BaseFreedom/COTLMP.BaseFreedom.csproj -c Release --no-incremental` → 0/0
- `dotnet build tools/InteractionRecorderSyntaxCheck/...` → 0 erros
- `dotnet run --project tools/InteractionRecorderSyntaxCheck` → 31/31

## Próximo passo exato

Sessão real com dois jogadores. Nenhum item de implementação pendente das nove divergências.
