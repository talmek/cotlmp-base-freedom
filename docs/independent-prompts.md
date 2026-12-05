# Prompts independentes de interação

`[Independent Prompts]` · `Coop/CoopPromptFeature.cs` · log `BF-PROMPT` · **desligado por padrão**

Estado: **implementado, compilado, validado automaticamente, pendente de runtime.**

## O que o jogo já faz, e o que faltava

`Interactor` **já é por jogador**: cada um tem o próprio `CurrentInteraction`, o próprio
`playerFarming` e o próprio `indicator`. O alvo e o prompt nunca foram compartilhados.

O que era compartilhado, em `Interactor.Interact(Interaction)`:

```csharp
private static float interactionFrame;                       // debounce de 15 frames, GLOBAL
MonoSingleton<UINavigatorNew>.Instance.AllowInputOnlyFromPlayer = playerFarming;
```

1. um bloqueio de ~0,25 s que valia para os dois jogadores;
2. o navegador singleton entregue a quem interagiu por último.

Por isso este módulo **não** reimplementa detecção de alvo nem desenho de prompt: nada disso é
global.

## Implementado

- **debounce por dono** — `_player1LastInteractFrame` / `_player2LastInteractFrame` substituem o
  campo estático, então P2 interagir não engole a interação de P1;
- **escrita do navegador pelo coordinator**, com escopo por chamada, em vez de atribuição direta ao
  singleton;
- **reserva por alvo** via `CoopInteractionReservationService`, para que os dois não consumam o mesmo
  objeto na mesma ação — ações de tipos diferentes coexistem pela matriz de conflitos;
- **alvo por jogador exposto de forma tipada** (`GetTarget(slot)`), lido pelos indicadores de
  ownership sem reflection;
- prefix + **finalizer**, nunca postfix: o finalizer do Harmony roda também no retorno normal, e um
  postfix duplicaria a conclusão.

## Contratos

| Membro | Uso |
| --- | --- |
| `Interactor.Interact(Interaction)` | ponto de entrada por jogador; prefix + finalizer |
| `Interactor.playerFarming` | dono da chamada |
| `Interactor.interactionFrame` (estático) | debounce global substituído pelo por dono |
| `UINavigatorNew.AllowInputOnlyFromPlayer` | roteado pelo `NavigatorOwnershipCoordinator` |

Sem o contrato do `Interactor` na build instalada, o módulo registra
`START_FAILED reason=interactor-contract-missing` e o caminho stock permanece intacto.

## Pendente de runtime

- se o debounce por dono de 15 frames evita duplo disparo do mesmo jogador sem atrasar o outro;
- se a entrega do navegador por escopo é imperceptível em uso normal.
