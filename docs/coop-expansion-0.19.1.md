# Expansão cooperativa — 0.19.1

Sprint corretiva final antes do teste real com dois jogadores. Nenhuma funcionalidade nova: seis
divergências objetivas da 0.19.0, todas sobre **atribuir um sinal stock por busca em vez de pela
chamada que o produziu**.

Escopo: **Player 1 e Player 2**. Todos os módulos continuam **desligados por padrão**.

## As seis correções

| # | 0.19.0 | 0.19.1 |
| --- | --- | --- |
| 1 | Catálogo associado à "primeira sessão sem menu" | Contexto por coroutine: `BuilderMenuOpenContext` + `BuilderMenuCreationScope` |
| 2 | `PlayMove` podia chegar sem owner (`MOVE_UNATTRIBUTED`) | Loop de posicionamento do `PlacementRegion` abre o escopo por `MoveNext`; sem owner, a tentativa é **recusada** |
| 3 | Cancelar o preview podia encerrar sem voltar ao catálogo | `CoopPlacementEndReason` decide o próximo passo; confirmar e cancelar preview voltam ao catálogo |
| 4 | Busy hint sobrescrevia a publicação durável | Duas tabelas: `_publications` e `_busyHints`, com precedência visual e reaparecimento |
| 5 | `_executions[key] = execution` sobre uma execução viva | Duplicata recusada; execução inválida fechada pelo caminho normal antes da substituição |
| 6 | Badges dependiam dos defaults do `RectTransform` | `anchorMin`, `anchorMax` e `pivot` explícitos; markers convertidos pelo canvas e clampados |

## 1. Catálogo determinístico

`Interaction_PlacementRegion.OpenBuildMenu` é uma coroutine: a janela aparece frames depois de
`OnInteract` retornar. Com dois jogadores as coroutines se intercalam, e a janela de P2 pode surgir
antes da de P1.

```text
OnInteract                      → cria BuilderMenuOpenContext (id, região, owner, slot, geração)
OpenBuildMenu (postfix)         → liga o enumerator recém-criado ao contexto (ConditionalWeakTable)
MoveNext (prefix/finalizer)     → BuilderMenuCreationScope.Enter/Exit, apenas durante a chamada
UIBuildMenuController.Show      → lê o contexto exato → sessão, owner, slot e região corretos
```

O escopo nunca atravessa frames. Uma reabertura no modo unificado cria um contexto novo, ligado à
mesma sessão, então a janela reaberta é atribuída igual à primeira.

Se `OpenBuildMenu` ou o `MoveNext` gerado não existirem na build instalada, o log registra
`CATALOG_CORRELATION_UNAVAILABLE` / `CATALOG_CORRELATION_PARTIAL` e o `STARTED` reporta
`menu=region-only`. Nada é simulado.

## 2. Owner real na movimentação

Callers reais de `PlacementRegion.PlayMove`, encontrados no decompilado — ambos dentro das
coroutines de posicionamento do próprio `PlacementRegion` (`PlaceObject` e `PlaceObject_o`), no ramo
de demolição:

```csharp
Structure hoveredStructure = GetHoveredStructure();
if ((bool)hoveredStructure && hoveredStructure.Structure_Info.CanBeMoved)
{
    ClearPrefabs();
    StopAllCoroutines();
    PlayMove(hoveredStructure);
    yield break;
}
```

`ClearPrefabs()` vem **antes**, e é o nosso sinal de término — por isso a operação já havia fechado
quando `PlayMove` chegava. As duas coroutines agora abrem `BuilderCallbackScope` por `MoveNext`, com
a sessão da operação que está segurando o cursor. Só um jogador pode estar nesse loop, porque o
cursor é singleton: isso é atribuição, não palpite.

Quando o modo cooperativo está ativo, há dois jogadores e existe sessão aberta, um `PlayMove` sem
owner é **recusado**:

```text
MOVE_OWNER_UNRESOLVED behavior=move-refused structure=preserved catalog=preserved
```

O caminho stock permanece apenas quando não há dois jogadores ou não há sessão cooperativa aberta
(`MOVE_UNSCOPED reason=no-coop-session`).

## 3. Cancelamento com motivo explícito

```csharp
internal enum CoopPlacementEndReason
{
    Confirmed, PreviewCancelled, CatalogClosed, Failed, SceneTransition, Recovery, Dispose
}
```

| Motivo | Pose | Modo unificado |
| --- | --- | --- |
| `Confirmed` | mantém | volta ao catálogo |
| `PreviewCancelled` | restaura se for move | volta ao catálogo |
| `CatalogClosed` | restaura se for move | encerra a sessão |
| `Failed` / `SceneTransition` / `Recovery` / `Dispose` | restaura se não confirmado | encerra a sessão |

`ClearPrefabs` é o sinal que o stock sempre emite, então é ele que devolve o jogador ao catálogo — no
cancelamento exatamente como na confirmação. O cancelamento stock emite `ClearPrefabs` **e**
`Interaction_PlacementRegion.Cancel` na mesma cadeia, então um conjunto por frame (`_returnedThisChain`)
faz o segundo sinal virar no-op: uma cancelação nunca abre duas janelas.

Se a reabertura falhar, a sessão encerra com segurança, o timescale é restaurado, as reservas são
liberadas e o log registra `UNIFIED_EXIT`.

## 4. Ownership em duas camadas

```text
_publications  targetId → OwnershipPublication   (durável, sem prazo)
_busyHints     targetId → OwnershipPublication   (temporária, 2 s)
```

Antes as duas dividiam o mesmo slot: o hint substituía o dono real e, ao expirar, apagava o badge de
uma ação ainda em andamento.

- a camada durável desenha, exceto quando existe um hint vivo no mesmo alvo;
- o hint tem precedência visual durante o prazo;
- ao expirar, o dono durável volta a ser desenhado no mesmo passe, reaproveitando o visual;
- `RemovePublication` remove só a durável; `ClearBusyHint` remove só o hint;
- destruir o alvo ou trocar de cena remove ambos;
- **um único marker por alvo**, reconfigurado em vez de destruído e recriado.

Recovery valida as duas camadas separadamente, mais markers sem nenhuma camada e badges sem
publicação.

## 5. Execução durável não é sobrescrita

Antes de registrar, o slot `(targetId, slot)` é inspecionado:

- **execução viva** → a nova entrada é recusada (`DUPLICATE_EXECUTION_REFUSED`), e só o que a chamada
  recusada pegou é devolvido: o snapshot volta ao pool, e a superfície só é liberada se a chamada
  recusada é que colocou outro holder nela. Reserva, superfície, menu owner e callbacks da execução
  existente ficam intactos;
- **execução inválida** → fechada por `CloseExecution` (`STALE_EXECUTION_REPLACED`), liberando seus
  tokens uma única vez, e só então a nova é registrada.

Cada execução mantém seu próprio `ExecutionId` para diagnóstico. Nenhum log por frame: as duas
mensagens são throttled/detail.

## 6. Anchors determinísticos

- badge raiz: `anchorMin = anchorMax = pivot = (1,1)`, com deslocamento **para dentro** do overlay,
  para o rótulo nunca sair da área visível;
- filhos do badge (outline, fundo, rótulo): `anchorMin = anchorMax = pivot = (0.5,0.5)` e
  `anchoredPosition = Vector2.zero`;
- world marker: `anchorMin = anchorMax = (0,0)`, `pivot = (0.5,0.5)`, posição obtida por
  `WorldToScreenPoint` → `RectTransformUtility.ScreenPointToLocalPointInRectangle` e escrita em
  `anchoredPosition`. Escrever `Rect.position` ignorava qualquer canvas scaler;
- `ClampToCanvas` mantém o marker inteiro dentro do canvas.

## Pendente exclusivamente de runtime

- se, com as duas coroutines intercaladas de verdade, cada janela abre com o foco de input do dono;
- se a recusa de um `PlayMove` não atribuído é perceptível sem parecer travamento;
- se cancelar o preview devolve o jogador ao catálogo sem piscar duas janelas;
- se o busy hint de 2 s e o retorno do dono durável são legíveis nessa ordem;
- se os anchors escolhidos ficam bem posicionados nas resoluções e escalas de UI reais.
