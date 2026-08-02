# Worklog — implementação da expansão cooperativa

## Etapa atual

0.16.0 corrections concluídas. Próximo: módulo 2 (ownership indicators).

## Contratos encontrados

### `Interactor` (por jogador)
`CurrentInteraction` (campo público), `playerFarming` (privado), `indicator` (propriedade),
`interactionFrame` (**static float**, lockout de 15 frames compartilhado), `Interact(Interaction)`,
`IsInStateToInteract()`, `GetClosestInteraction<T>()`.

### `Interaction` (abstrata)
`SwitchMainPlayerOnInteract`, `InputOnlyFromInteractingPlayer`, `Label`, `Interactable`,
`PriorityWeight`, `ActivateDistance`, `LambOnly`, `GoatOnly`, `state`, `_playerFarming`,
`static List<Interaction> interactions`.

### `StateMachine`
`CURRENT_STATE`. Lista de estados ocupados extraída de `Interactor.IsInStateToInteract`.

### Construção (entrada, ainda não mapeado o fluxo completo)
`Interaction_Builder`, `BuildPlotPlacer`, `BuildSitePlot`, `BuildSitePlotProject`,
`FollowerTask_Build`, `FollowerTask_BuildProject`, `BuildSiteIndicatorItem`,
`BuildSitePlotProgressUI`, `BuildMenuTutorial`.

## Arquivos alterados nesta etapa

- `Coop/CoopReservationConflictPolicy.cs` (novo) — kinds, policies, matriz simétrica e total
- `Coop/CoopInteractionReservationService.cs` — chave composta `(targetId, kind)`,
  `ReleaseGeneration`, `ReleaseAllForTransition`
- `Coop/BaseFreedomRuntimeContext.cs` — `ReleaseAllForTransition` na fronteira,
  `DisposeFailedFeature`, `CoopMarkerVisual.Dispose()` no dispose
- `Coop/CoopPromptFeature.cs` — prefix+finalizer (sem postfix), `NavigatorScope` envolvendo o corpo,
  policy `EntryOnly`, contador de conclusões
- `Coop/CoopPlayerContracts.cs` — `IsStandableSpot` com probe positivo de chão, `GetFacingDirection`,
  `ResolveBody` cacheado, sem fallback para a posição do parceiro
- `Coop/CoopPingFeature.cs` — fallback à frente com `PingForwardDistance`
- `PluginConfig.cs` — `PingForwardDistance`
- `tools/InteractionRecorderSyntaxCheck/` — stubs de física, 7 novos smoke tests

## Decisões

1. Matriz de conflitos central e fail-closed: par não listado = conflito.
2. Fronteira de transição usa `ReleaseAllForTransition` (nenhuma reserva atravessa cena), em vez de
   depender da comparação de geração antes do avanço.
3. Prompt usa apenas prefix+finalizer — Harmony executa finalizer também no retorno normal.
4. Teleporte recusa quando nenhum candidato tem chão comprovado; a posição do parceiro deixou de ser
   fallback aceito.

## Comandos que passaram

- `dotnet build src/COTLMP.BaseFreedom/COTLMP.BaseFreedom.csproj -c Release --no-incremental` → 0/0
- `dotnet build tools/InteractionRecorderSyntaxCheck/...` → 0 erros
- `dotnet run --project tools/InteractionRecorderSyntaxCheck` → 25/25

## Próximo passo exato

Implementar `Coop/CoopOwnershipIndicatorFeature.cs` com anchor resolver adaptativo e pool por
instance id; adicionar API interna somente leitura em `IndependentPlantingController` para expor
selector/owner/context sem reflection.
