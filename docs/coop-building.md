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

E `UINavigatorNew` **também é singleton**, com um único `_currentSelectable` e um único
`AllowInputOnlyFromPlayer`. Duas instâncias de `UIBuildMenuController` podem existir e empilhar
`sortingOrder`, mas **não podem ser navegadas em paralelo**: só há um selectable em foco.

Por isso o desenho real é:

| Fase | Escopo | Concorrência |
| --- | --- | --- |
| Catálogo aberto, navegando | `UINavigatorNew` | **um por vez** |
| Posicionar / mover | `PlacementRegion.Instance` | **um por vez** |
| Todo o resto do jogo | por jogador | **livre** |

Um segundo jogador que tente abrir o catálogo enquanto o outro o usa é **recusado de forma visível e
não destrutiva** (`CATALOG_BUSY reason=single-ui-navigator` + marcador "em uso por"). Ele continua
andando, interagindo e com o próprio HUD.

Não existem dois catálogos navegáveis simultaneamente nesta build. Isso é uma limitação da
arquitetura stock, não uma escolha de política, e não é simulada.

## O que mantém o outro jogador jogando

`OpenBuildMenu` termina com:

```csharp
HUD_Manager.Instance.Hide(Snap: false, 0);
Time.timeScale = 0f;
```

Os dois são **globais**. O `timeScale = 0f` é o que congelava o segundo jogador por completo.

- **Timescale**: um token por instância de menu. `EnforceTimeScaleTokens` devolve o valor capturado
  enquanto houver token aberto, então o mundo continua andando para quem não está no catálogo. Com
  um jogador só, o congelamento stock é preservado.
- **HUD**: `HUD_Manager.Hide` é suprimido enquanto existe sessão cooperativa e os dois jogadores
  estão presentes. O `Show` stock do handler de cancelamento não é tocado.

## Quem recebe o input

`UINavigatorNew` é **singleton** e tem um único `AllowInputOnlyFromPlayer`. É dele que saem:

- a navegação do catálogo (`UIBuildMenuController.Update` lê
  `InputManager.UI.GetEditBuildingsButtonDown(UINavigatorNew.Instance.AllowInputOnlyFromPlayer)`);
- o loop de posicionamento do `PlacementRegion`
  (`InputManager.Gameplay.GetPlaceMoveUpgradeButtonDown(UINavigatorNew.Instance.AllowInputOnlyFromPlayer)`).

O stock atribui esse dono no início de `Interactor.Interact` e **deixa atribuído**:

```csharp
MonoSingleton<UINavigatorNew>.Instance.AllowInputOnlyFromPlayer = playerFarming;
if (PlayerFarming.playersCount <= 1) { interaction.OnInteract(state); return; }
GameManager.GetInstance().WaitForSeconds(0.05f, delegate { ... interaction.OnInteract(state); });
```

Com dois jogadores o corpo retorna imediatamente e `OnInteract` roda **0,05 s depois**. Restaurar o
dono no finalizer de `Interact` devolvia o input ao outro jogador antes de a interação começar — e
todo menu ou cursor aberto depois obedecia ao controle errado. Por isso o escopo do navegador é
**commitado**, não restaurado, nesse ponto (`NavigatorOwnershipCoordinator.CommitScope`).

Além disso, o módulo **reafirma** o dono nos dois momentos em que o input é consumido:

| Momento | Log |
| --- | --- |
| catálogo vinculado à sessão | `MENU_BOUND … inputOwner= asserted=` |
| cursor singleton reivindicado | `CURSOR_CLAIMED … inputOwner= asserted=` |
| sessão encerrada | `SESSION_END … sessionsLeft= menusLeft= tokensLeft= inputOwner=` |

Se o indicador visual e o `inputOwner` divergirem, o log mostra exatamente onde.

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

1. **Contexto de abertura por coroutine.** `OpenBuildMenu` é uma coroutine, então a janela aparece
   frames depois. `OnInteract` cria um `BuilderMenuOpenContext`; o postfix de `OpenBuildMenu` liga
   esse contexto ao enumerator que o stock acabou de construir (`ConditionalWeakTable`); cada
   `MoveNext` desse enumerator abre `BuilderMenuCreationScope` **só durante a chamada**; e
   `UIBuildMenuController.Show` lê dali a abertura exata. Duas aberturas intercaladas mantêm seus
   donos mesmo quando a janela do segundo jogador surge primeiro.
2. **`BuilderCallbackScope`.** Escopo `[ThreadStatic]` por profundidade. `PlaceBuilding` o abre em
   volta da chamada stock; as coroutines de posicionamento do `PlacementRegion` (`PlaceObject` e
   `PlaceObject_o`) o abrem por `MoveNext`, que é o que dá owner ao `PlayMove` disparado de dentro
   do cursor.

Os dois escopos são idempotentes por profundidade, restaurados em finalizer, seguros sob exceção, e
vazios fora de uma chamada — nunca há um owner residual para adivinhar, e nenhum atravessa frames.

Um `PlayMove` cooperativo que ainda assim não puder ser atribuído é **recusado**
(`MOVE_OWNER_UNRESOLVED`), preservando a estrutura e os dois catálogos. O caminho stock só permanece
quando não há dois jogadores ou não há sessão cooperativa aberta.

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

`ClearPrefabs` é o **único** sinal de término, e cobre confirmação e cancelamento. A pose restaurada
depende de `Confirmed`; o que acontece **depois** depende do motivo de saída
(`CoopPlacementEndReason`), porque confirmar e cancelar um preview levam ao mesmo lugar, e fechar o
catálogo não:

| Motivo | Pose | Modo unificado |
| --- | --- | --- |
| `Confirmed` | mantém a nova posição | volta ao catálogo |
| `PreviewCancelled` | restaura posição, rotação e `activeSelf` | volta ao catálogo |
| `CatalogClosed` | restaura se for move | encerra a sessão |
| `SceneTransition` | restaura | encerra |
| `Recovery` | restaura se não confirmado | encerra |
| `Failed` (exceção) | restaura | encerra |
| `Dispose` | restaura | encerra |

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

O cancelamento stock continua sendo chamado nos dois casos. O stock emite `ClearPrefabs` **e**
`Interaction_PlacementRegion.Cancel` na mesma cadeia, então um conjunto por frame faz o segundo
sinal virar no-op: uma única cancelação nunca abre duas janelas nem encerra a sessão ao mesmo tempo
em que reabre o catálogo.

Uma reabertura recebe um contexto de abertura novo, ligado à mesma sessão, então a janela reaberta é
atribuída exatamente como a primeira.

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
