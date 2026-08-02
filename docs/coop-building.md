# Construção cooperativa

`[Coop Building]` · log `BF-BUILD` · **desligado por padrão**

Estado: **implementado, compilado, validado automaticamente, pendente de runtime.**

## O problema real

`PlacementRegion` é um **singleton**:

```csharp
public static PlacementRegion Instance;
public Mode CurrentMode;                 // None / Building / Upgrading / Demolishing / Moving / MultiBuild
private Structure CurrentStructureToMove;
```

Existe um cursor de posicionamento no jogo inteiro. Os dois jogadores **não** podem posicionar ao
mesmo tempo. O que pode ser paralelo é a navegação: cada jogador tem a sua própria instância de
`UIBuildMenuController`.

Por isso o módulo separa duas fases:

| Fase | Escopo | Concorrência |
| --- | --- | --- |
| Catálogo aberto, navegando | instância de menu por jogador | paralela |
| Posicionar / mover | `PlacementRegion.Instance` | serializada |

## Serialização do cursor

Tanto a construção nova quanto a movimentação adquirem `CoopGlobalSurface.BuildCatalog` **antes** de
o stock começar:

- `Interaction_PlacementRegion.PlaceBuilding` → adquire a superfície e registra a operação antes de
  `PlacementRegion.Play`;
- `PlacementRegion.PlayMove` → adquire a superfície antes de o stock desativar a estrutura.

Se o segundo jogador tentar posicionar enquanto o primeiro está com o cursor:

- o pedido é recusado;
- o catálogo dele **não** é fechado;
- um marcador de mundo mostra `Em uso por P1` / `Em uso por P2`;
- ele continua navegando e pode tentar de novo quando o cursor for liberado.

## Owner por menu e por callback

Os callbacks stock (`OnBuildingChosen` → `PlaceBuilding`, `OnCancel` → `Cancel`) não recebem nem o
menu nem o jogador. Deduzir o owner de "existe exatamente uma sessão" está errado exatamente no caso
normal do mod, em que os dois têm catálogo aberto.

O owner viaja por dois caminhos concretos:

1. **Instância de menu.** `UIBuildMenuController.Show` associa `menu instance id → builder session`.
2. **`BuilderCallbackScope`.** Escopo `[ThreadStatic]` por profundidade, aberto em volta da chamada
   stock. `PlaceBuilding` e `PlayMove` leem o owner de `BuilderCallbackScope.Current`.

O escopo é idempotente por profundidade, restaurado em finalizer, seguro sob exceção, e vazio fora
de uma chamada — nunca há um owner residual para adivinhar.

## Ciclo de vida da operação

`CoopPlacementOperation` representa **um** uso do cursor:

```text
Requested → WaitingForCursor → Positioning → Confirming → Completed
                                           ↘ Cancelled / Failed
```

Só uma operação pode estar em `Positioning` ou `Confirming` (`HoldsCursor`).

| Sinal stock | Significado |
| --- | --- |
| `PlacementRegion.OnBuildingPlaced` (evento estático) | confirmação — `Confirmed = true` |
| `PlacementRegion.ClearPrefabs` | fim do uso do cursor: `CurrentMode = None`, estrutura reativada |

`ClearPrefabs` é o **único** sinal de término, e cobre confirmação e cancelamento. A decisão de
restaurar não depende do caminho de saída, e sim de `Confirmed`:

| Situação | Pose |
| --- | --- |
| confirmado | mantém a nova posição |
| cancelado | restaura posição, rotação e `activeSelf` |
| troca de cena durante o movimento | restaura |
| recovery | restaura se não confirmado |
| exceção | restaura |
| `Dispose` do plugin | restaura |

A pose original (`OriginalPosition`, `OriginalRotation`, `OriginalActiveState`) é capturada no prefix
de `PlayMove`, antes de o stock desativar o objeto.

## Modo unificado

Com `UnifiedBuildEditMode = true` a sessão tem estados reais:

```text
Inactive → OpeningCatalog → Browse → WaitingForCursor → PositionNew / MoveExisting
                              ↑                                    ↓
                              └──────── ReturningToBrowse ─────────┘
                                                                   → Closing
```

Após uma confirmação, o retorno ao catálogo **não** é uma troca de enum: se o menu ainda está vivo a
sessão volta a `Browse`; se o placement fechou o menu, a coroutine stock `OpenBuildMenu` é
re-executada para a mesma região e o menu novo é vinculado por `MenuShownFinalizer`. Se esse ponto de
entrada não existir na build instalada, a sessão é **encerrada** e o log registra
`UNIFIED_EXIT reason=catalog-reopen-unavailable` — o modo nunca fica dizendo `Browse` sem UI.

Cancelamento em dois níveis:

1. durante preview/movimento → cancela o preview e volta ao catálogo;
2. no catálogo → fecha o catálogo e encerra a sessão.

O cancelamento stock continua sendo chamado nos dois casos.

## `Time.timeScale` por menu

O stock aplica `Time.timeScale = 0f` **depois** de `Show()` retornar. Um contador global não serve:
com dois catálogos, fechar um descongelaria o mundo para o outro.

Cada instância de menu recebe um token:

```text
menu instance id → { menu, session, owner, capturedScale, generation }
```

- entra quando o menu real existe, está associado à sessão e **os dois jogadores estão presentes**;
- sai apenas pelo token daquele menu;
- `Hide` de menu não registrado, `Hide` duplicado ou menu de outra sessão são no-op;
- o valor anterior é capturado no primeiro escopo cooperativo e restaurado só quando o último fecha;
- a restauração só acontece enquanto `Time.timeScale < 0.01f`, para não sobrescrever uma mudança
  legítima feita depois por outro sistema.

## Recovery

`ValidateRuntimeState` detecta: sessão com owner morto, sessão de geração antiga, menu morto ainda
registrado, token sem menu, menu sem sessão, operação stale, `BuildCatalog` ocupado sem operação,
cursor stock ocupado sem operação cooperativa e estrutura desativada sem move ativo.

`ReleaseInvalidState` libera exatamente isso. Um cursor stock ocupado sem operação cooperativa é
**reportado**, não limpo: limpar cancelaria um posicionamento que o jogador pode estar concluindo. O
que desbloqueia o outro jogador é a liberação da superfície.

`ForceReleaseForManualRecovery` é o caminho da recuperação manual: encerra sessões e operação
restaurando o que não foi confirmado e preservando o que foi.

## Limitações conhecidas

- Não há dois cursores simultâneos. Isso é uma propriedade do jogo, não uma pendência.
- Custos, validação de posicionamento e gravação continuam inteiramente no caminho stock.
