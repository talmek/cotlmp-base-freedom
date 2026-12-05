# Base Freedom — expansão cooperativa 0.16.0

Base: `4a0389a` (0.15.0). Escopo oficial: **dois jogadores locais**, Player 1 e Player 2.

> **Estado honesto desta build.** Os quatro defeitos objetivos da 0.15.0 foram corrigidos e cinco
> dos oito módulos têm implementação funcional. Três continuam sem código: indicadores de
> ownership, construção cooperativa e trabalhos independentes. Nada foi validado em sessão real.

## Defeitos da 0.15.0 corrigidos

### 1. Recovery deixava sessões registradas — **corrigido**

`BaseFreedomRecoveryController` fazia `session.Ended = true` diretamente. Mas `EndSession` começa
com `if (session.Ended) return;` e é o **único** caminho que remove a entrada de `_sessions`. O
recovery portanto tornava a sessão inerte e a deixava registrada para sempre.

`IndependentFollowerInteractionController.ReleaseInvalidSessions(reason, out detail)` é a nova API:
libera a interação stock, executa o caminho real de saída, remove do dicionário, zera as
profundidades de escopo quando não sobra nada local, e é idempotente. Recovery automático e hotkey
manual usam essa API.

### 2. RuntimeContext não recebia transições — **corrigido**

`BaseFreedomRuntimeContext.ReleaseForSceneTransition` existia e ninguém chamava.
`FollowerSceneTransitionController.BindExpansion(Action<string>)` recebe o hook tipado (sem
reflection entre classes do plugin), invocado dentro da mesma fronteira e **antes** da geração
avançar. Reservas, registry de jogadores e estado de cada módulo agora morrem com a cena.

### 3. Ping invisível — **corrigido**

A 0.15.0 criava `GameObject` + `Canvas` + `CanvasGroup`, guardava uma cor e **não renderizava
nada**. Agora existe corpo em losango, rótulo do dono, rótulo do alvo e seta de borda, tingidos com
a cor do jogador, sobre um canvas screen-space compartilhado.

`CoopMarkerVisual` gera os sprites (losango, seta, retângulo arredondado) **uma vez** em texturas
cacheadas. Nenhuma textura ou `GameObject` é criado por ping.

O alvo vem de `Interactor.CurrentInteraction` — o objeto que o prompt stock já está oferecendo
àquele jogador — em vez dos pés do próprio jogador.

### 4. Câmera sem ação — **corrigido**

O caminho `CORRECTION_SKIPPED reason=not-implemented` foi removido. Hoje existem:

- setas de borda reais com rótulo de distância;
- soft leash que amortece **apenas** a componente da velocidade que aponta para longe do parceiro,
  escalada por quanto passou de 80% do cap configurado — movimento para dentro e lateral intactos;
- teleporte de recuperação que sonda um anel de candidatos em volta do parceiro e valida cada um
  com `Physics2D.OverlapCircle` antes de reposicionar, zerando a velocidade depois; recusa quando
  nenhum candidato valida.

`CoopPlayerContracts` gateia ambos por `StateMachine.CURRENT_STATE`, usando a mesma lista de
estados ocupados que o próprio `Interactor.IsInStateToInteract` do jogo usa, e falha fechado quando
o estado não pode ser lido.

## Investigação do jogo

### `Interactor` (por jogador)

```csharp
public Interaction CurrentInteraction;       // alvo deste jogador
private PlayerFarming playerFarming;         // dono
public Indicator indicator { get; set; }     // prompt próprio deste jogador
private static float interactionFrame;       // COMPARTILHADO entre os dois
private void Interact(Interaction interaction)
private bool IsInStateToInteract()
private void GetClosestInteraction<T>()
```

**Descoberta central:** os prompts **já são independentes** — cada jogador tem seu `Interactor` e
seu `indicator`. A contenção real está em `Interact`:

```csharp
if (Mathf.Abs((float)Time.frameCount - interactionFrame) < 15f) return;  // (1)
interactionFrame = Time.frameCount;
MonoSingleton<UINavigatorNew>.Instance.AllowInputOnlyFromPlayer = playerFarming;  // (2)
```

(1) é um bloqueio global de 15 frames: quando um jogador interage, o outro é recusado por ~0,25 s.
(2) entrega o navegador singleton a quem interagiu por último.

### `Interaction` (base abstrata)

`SwitchMainPlayerOnInteract`, `InputOnlyFromInteractingPlayer`, `LambOnly`, `GoatOnly`,
`Interactable`, `PriorityWeight`, `ActivateDistance`, `Label`, `state`, `_playerFarming`.

## Módulos

| # | Módulo | Estado |
|---|---|---|
| 1 | Recuperação automática | **implementado** — usa a API real de cleanup |
| 3 | Prompts independentes | **implementado** — substitui o lockout compartilhado |
| 6 | Transições | **implementado** — expansão integrada à fronteira |
| 7 | Ping cooperativo | **implementado** — visual real, alvo real |
| 8 | Câmera cooperativa | **implementado** — indicadores, leash, teleporte validado |
| 2 | Indicadores de ownership | **não implementado** |
| 4 | Construção cooperativa | **não implementado** |
| 5 | Trabalhos independentes | **não implementado** |

### 3. Prompts independentes — `Coop/CoopPromptFeature.cs`

Não reimplementa targeting nem prompts, porque o jogo já os tem por jogador. Faz três coisas:

1. prefixo em `Interactor.Interact` que troca o debounce estático de 15 frames por um **por owner**;
2. escreve o navegador através do `NavigatorOwnershipCoordinator`, que valida o owner;
3. toma reserva `CoopReservationKind.Interact` para que os dois não consumam o mesmo objeto.

Depois do corpo stock, `Interactor.interactionFrame` é zerado para que o outro jogador possa
interagir no frame seguinte em vez de esperar um lockout que não disparou. Liberação da reserva em
`finalizer`, então uma exceção não a deixa presa. Fail-closed: owner não classificável mantém o
comportamento stock.

## Módulos ainda sem código

Não vou descrever design como se fosse implementação.

- **Indicadores de ownership** — a infraestrutura visual existe (`CoopMarkerVisual.Rounded`, cores
  P1/P2, canvas overlay), mas o resolver de anchor por instância de roda/seletor não foi escrito.
- **Construção cooperativa** — `Interaction_Builder`, `BuildPlotPlacer`, `BuildSitePlot`,
  `BuildSitePlotProject` foram localizados no decompilado, mas o fluxo de preview, custo e commit
  não foi mapeado. Sem isso, qualquer implementação arriscaria duplicar custo ou save.
- **Trabalhos independentes** — o `CoopInteractionReservationService` (a metade difícil) está
  pronto e testado, e `CoopPromptFeature` já reserva toda interação. O registry de adaptadores por
  família de contrato não foi escrito.

## Validação automatizada

| Verificação | Resultado |
|---|---|
| Build do plugin | 0 erros, 0 avisos |
| Compilação de CI (todo `Coop/`) | 0 erros, 0 avisos |
| Smoke tests | 18/18 |
| Parse PowerShell | OK |
| Defaults seguros | todos os módulos `false` |

## Pendente de sessão real

Tudo. Em especial: se o reset de `interactionFrame` não quebra o debounce stock em algum caso; se a
escala dos overlays está legível; se o leash parece natural; se o teleporte encontra destino válido
nas cenas reais; e se a classificação `PlayerPrefab(Clone)` / `COOP PLAYER` funciona em toda cena.
