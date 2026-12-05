# Trabalhos independentes da base

`[Independent Base Work]` · log `BF-WORK` · **desligado por padrão**

Estado: **implementado, compilado, validado automaticamente, pendente de runtime.**

O inventário completo de famílias, tipos, políticas e contratos está em
[`independent-base-work-contracts.md`](independent-base-work-contracts.md).

## Ponto de entrada

`Interactor.Interact(Interaction)` — o mesmo por jogador que `CoopPromptFeature` usa. O prefix decide
se a interação pode começar; o finalizer é a única aresta de conclusão da chamada de entrada (o
finalizer do Harmony roda também no retorno normal, então um postfix duplicaria a conclusão).

## Classificação

| Classificação | Significado |
| --- | --- |
| `ConcurrentLocal` | os dois podem, inclusive no mesmo objeto |
| `ExclusiveReservation` | os dois podem, nunca no mesmo objeto ao mesmo tempo |
| `SerializedGlobal` | abre uma UI singleton; a **entrada** é serializada |
| `ProgressionStock` | quest, ritual, tutorial: sempre o caminho stock |

Um tipo sem adapter cai no `CanMultiplePlayersInteract` do próprio jogo — que é `false` por padrão,
portanto o fallback é exclusivo, não concorrente.

## Políticas e a evidência de cada uma

| Policy | Evidência de término |
| --- | --- |
| `EntryOnly` | o retorno da chamada de entrada |
| `UntilStateExit` | o jogador sai do estado em que a interação o colocou |
| `UntilCallback` | `UIItemSelectorOverlayController.OnHideCompleted` (publisher real) |
| `UntilMenuClose` | o menu vinculado deixa de ser um componente ativo |
| `LeaseWithRefresh` | rede de recuperação; nunca o caminho pretendido |

### Estado anterior capturado antes do stock

O estado do jogador é lido no **prefix**, antes de `OnInteract` rodar. Lê-lo depois compararia o
estado da ação consigo mesmo e nunca detectaria mudança alguma. `WorkCallState` carrega
`PreInteractionPlayerState` e `EntryStartedAt`; a janela de observação é medida a partir da entrada,
não do registro.

Cada adapter declara `ExpectedStateNames`, `ObservationWindowSeconds` e `MayCompleteSynchronously`,
porque uma regra única erraria: colheita não muda estado nenhum, limpeza vai para `CustomAnimation`,
enterro vai para `CustomAction`. Quando a janela expira sem estado observado, a execução é encerrada
como `EntryReturned` — e, se a família **não** declarou que pode concluir de forma síncrona, o log
registra `STATE_NOT_OBSERVED` (throttled por família).

### Menu por delta, não por recência

O prefix guarda os ids dos menus daquela superfície já abertos, em um buffer vindo de um pool. Só um
menu ausente desse snapshot pode ser vinculado, e um menu já reivindicado pela execução do outro
jogador nunca é tomado. Menus que expõem o próprio `playerFarming` só se vinculam ao dono.

### Callback real

`UntilCallback` só é usado porque existe um publisher: o postfix em
`UIItemSelectorOverlayController.OnHideCompleted`, aresta terminal do próprio overlay. Sem esse patch
a policy degrada para `UntilMenuClose` e o motivo é registrado no start.

### Uma execução durável por (alvo, jogador)

Antes de registrar, o slot é inspecionado:

- **execução viva** → a nova entrada é **recusada** (`DUPLICATE_EXECUTION_REFUSED`). Só o que a
  chamada recusada pegou é devolvido: o snapshot volta ao pool, e a superfície só é liberada se foi
  a chamada recusada que colocou outro holder nela. Reserva, superfície, menu owner e callbacks da
  execução existente ficam intactos;
- **execução inválida** → fechada por `CloseExecution` (`STALE_EXECUTION_REPLACED`), liberando os
  tokens dela uma única vez, e só então a nova é registrada.

O slot nunca é sobrescrito por atribuição direta sobre uma execução viva. Cada execução mantém o
próprio `ExecutionId` para diagnóstico.

## Superfícies globais

`CoopGlobalSurfaceCoordinator` bloqueia por **superfície**, não por objeto: com a cozinha aberta,
abrir a refinaria também é recusado, porque o jogo tem uma UI só. A recusa não fecha nada do outro
jogador — ele continua andando, com o próprio prompt, e vê `Em uso por P1`/`P2`.

O tick do coordenador pertence ao `BaseFreedomRuntimeContext`, não a este módulo, para que a
construção continue liberando `BuildCatalog` com `IndependentBaseWorkEnabled=false`.

## Transição de cena

`ReleaseForSceneTransition` fecha **todas** as execuções pela API normal dentro da fronteira, limpa
`_menuOwners` e o cache de canvas por cena. A nova geração começa com `ActiveExecutionCount == 0`;
nada espera o tick seguinte.

## Recovery

`ValidateRuntimeState` detecta execução stale, `UntilStateExit` sem estado observado além da janela,
`UntilMenuClose`/`UntilCallback` sem menu além da janela, menu já fechado ainda associado, menu de
outro owner, superfície de outro owner e execução sem reserva.

`ForceReleaseForManualRecovery` fecha todas as execuções pelo caminho normal de saída. Fechar uma
execução não cancela nada do jogo — a execução é apenas o registro do Base Freedom.
