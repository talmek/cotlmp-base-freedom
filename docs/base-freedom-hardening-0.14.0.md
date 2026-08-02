# Base Freedom 0.14.0 — endurecimento de lifecycle, ownership e performance

Base: `4cb759c` (0.13.1). Esta versão não adiciona funcionalidade. Ela corrige fronteiras de
lifecycle, consolida a autoridade sobre o navegador global, remove trabalho redundante por frame e
fecha lacunas da CI.

---

## 1. Causas

### Seguidor preso ao trocar de cena — **confirmada**

`interaction_FollowerInteraction.Activated` permanecia `true` para uma sessão cuja cena já havia
sido descarregada. A roda vive em um canvas próprio que sobrevive à transição (foi observada dentro
da igreja), então cancelá-la lá executava o `Hide` stock, mas nada executava o `Close` stock da
interação original nem limpava a sessão. O `_sessions` do
`IndependentFollowerInteractionController` continuava com a entrada da cena anterior, e
`TryGetDifferentActiveSession` continuava contando-a como bloqueante.

Não havia nenhum hook de transição de cena no mod antes desta versão.

### Bloqueio de interações futuras — **confirmada**, mesma causa

Consequência direta da anterior: a sessão órfã ocupava permanentemente um dos dois slots locais.

### Menu central no fechamento — **provável**

A roda é a raiz do próprio `Canvas` em `ScreenSpaceOverlay` (o log mostra
`canvas=Follower Interaction Wheel(Clone) reference=Follower Interaction Wheel(Clone) immediateParent=<empty>`).
Unity re-deriva o `RectTransform` de um Canvas raiz a partir da tela durante o canvas update — é
exatamente por isso que a captura da 0.12.1 sempre lia `960,540,0` em 1920×1080. Escrever
`position`/`localScale` nesse RectTransform é disputar com o próprio Unity, e o
`_animator.YieldForAnimation("Hide")` do `UIMenuBase.DoHideAnimation` roda por cima.

A 0.14.0 troca o canal de ocultação por `CanvasGroup.alpha = 0` e `Canvas.enabled = false`, que não
são re-derivados nem animados pelo clipe `Hide`. O `GameObject` continua ativo, então callbacks,
coroutine de hide, pooling e cleanup stock seguem normais.

**Não comprovado em jogo.** O log de fechamento agora traz `visualTarget=`, que identifica qual
canal foi realmente aplicado — é a evidência a conferir no próximo teste.

### Oscilação de FPS — **provável, parcialmente confirmada por código**

Trabalho redundante removido, todos verificáveis no diff:

- `IndependentFollowerInteractionController.PositionWheel` calculava projeção de câmera e escrevia
  `position` + `localScale` (escala 0.72) todo `Update`, e era sobrescrito no mesmo frame pelo
  `FollowerInteractionWheelLayoutController` (escala 0.56) em `willRenderCanvases`;
- `new StackTrace(...)` era construído em cada supressão de efeito global — havia 15 métodos
  patchados chamando isso;
- `_sessions.Values.ToArray()` e `_registrations.Where().Select().ToArray()` alocavam por frame;
- `UIMenuBase.Hide` estava patchado — método público não-virtual **da classe base**, ou seja, o
  prefixo e o postfixo rodavam em **todo menu do jogo**;
- quatro `MethodInfo.Invoke` por owner por frame no input de plantio;
- `Resources.FindObjectsOfTypeAll<MonoBehaviour>()` a cada 0,05 s quando a câmera não estava ligada;
- uma linha de log por supressão de efeito global.

Nenhum deles foi *medido* como causa do stutter observado. São trabalho comprovadamente redundante
ou recorrente, removido sem alterar comportamento.

### NRE de `PrisonInfoCard.Configure` — **contribuição provável do mod**

Ambos os stacks passam por `UINavigatorNew.NavigateToNew`. No código decompilado:

```csharp
if (_currentSelectable != newSelectable && newSelectable.Interactable)
{
    _recentMoveVector = newSelectable.Selectable.transform.position
                      - _currentSelectable.Selectable.transform.position;
    OnSelectionChanged?.Invoke(newSelectable.Selectable, _currentSelectable.Selectable);
```

`_currentSelectable.Selectable` é desreferenciado sem guarda, e `OnSelectionChanged` alimenta
`UIInfoCardController.OnSelection` → `ShowCardWithParam` → `InfoCard.Configure`.

O mod escrevia `_currentSelectable = null` incondicionalmente em `UpdateDualWheelMode` e
`EndDualWheelMode`, e escrevia o owner do navegador em cinco controllers diferentes, sem validar em
nenhum deles se o valor restaurado ainda estava vivo, ativo ou pertencia à cena atual.

**Não é prova de causalidade.** É uma superfície real do mod sobre o caminho exato do stack.

### NRE de `RefineryInfoCard.Configure` — **erro stock sem relação comprovada**

O NRE ocorre em `UIBehaviour.IsActive()` a partir de `Image.set_sprite`, ou seja, o próprio
componente `Image` do card. No log de 02/08 ele aparece durante `UIRefineryMenuController.OnShowStarted`
sem nenhuma sessão de seguidor ativa e sem linha `BF-` próxima. As mesmas correções de validação de
selectable se aplicam, mas não há evidência de que o Base Freedom o cause.

### Atraso de vários segundos no plantio — **não comprovada**

A cadeia foi mapeada: `accept` → `ProcessOwnerInput` → `ConfirmSelection` →
`IMMSelectable.TryPerformConfirmAction` (callback stock) → fechamento do overlay. A instrumentação
agora separa `modMs` (tudo que o mod faz) de `stockMs` (o callback do jogo) e emite
`[BF-PLANT-PERF] SLOW_CONFIRM` acima do limiar.

Removido do caminho crítico: `LogInfo` síncrono por confirmação (agora verbose-only), alocação de
lista em `CaptureOtherOwnerStates`, e resolução repetida de contrato. Adicionada trava
`ConfirmDispatched` para garantir um único dispatch por seletor.

**O log de `stockMs` do próximo teste é o que decide** se o atraso é do jogo ou do mod.

---

## 2. Arquivos alterados

| Arquivo | O que mudou | Por quê | Risco | Fallback |
|---|---|---|---|---|
| `Followers/FollowerSessionRuntime.cs` **(novo)** | `FollowerSceneGeneration`, `FollowerLocalSession`, `UnityLiveness`, `NavigatorOwnershipCoordinator`, `OperationalLog` | contratos tipados entre controllers; autoridade única do navegador; geração de cena | baixo — código novo | coordenador não vinculado → escritas viram no-op, navegador stock intacto |
| `Followers/FollowerSceneTransitionController.cs` **(novo)** | prefixo em `MMTransition.Show`/`Play` + `SceneManager.activeSceneChanged`/`sceneUnloaded`/`sceneLoaded` | aborta sessões enquanto os objetos stock ainda são válidos | médio — novo ponto de patch | `MMTransition` ausente → apenas callbacks de cena; `ABORT_FAILED` ainda avança a geração |
| `Followers/IndependentFollowerInteractionController.cs` | sessão externalizada; `StackTrace` → contadores de escopo; `PositionWheel` removido; `EndSession` idempotente com `FollowerSessionEndReason`; guarda de concorrência consolidado; gate de transição; API interna tipada | lifecycle, performance, contratos | médio — arquivo central | fail-closed: sem escopo local ativo, nada é suprimido |
| `Followers/FollowerWheelCloseLayoutRetentionController.cs` | patch em `UIMenuBase.Hide` removido; ocultação via `CanvasGroup`/`Canvas`; guarda duplicado removido; reflection → acesso tipado | não patchar todos os menus; ocultar sem disputar transform | médio | sem `CanvasGroup` nem `Canvas` → volta ao caminho de escala |
| `Followers/FollowerInteractionRadialIsolationController.cs` | escopo via coordenador; `_currentSelectable` só é limpo se inválido; prefixo de guarda removido; reflection → acesso tipado | causa provável das NREs; contratos | médio | escopo inválido → mantém owner global stock |
| `Followers/FollowerGlobalModalOwnershipController.cs` | pin via coordenador; `ReleaseForSceneTransition` | autoridade única | baixo | `PIN_SKIPPED` quando o owner não é instalável |
| `Followers/FollowerInteractionWheelLayoutController.cs` | `Tick()` morto removido; `ReleaseForSceneTransition` | ids de instância são reciclados | baixo | — |
| `Followers/FollowerConversationSerializationController.cs` | correção de nullable | aviso real | nenhum | — |
| `Planting/IndependentPlantingNavigationControllerV2.cs` | delegates compilados para input; `ConfirmDispatched`; `SLOW_CONFIRM` com fases | reflection por frame; confirmação dupla | médio — `Expression.Compile` | falha na compilação → `MethodInfo` cacheado, comportamento idêntico |
| `Planting/IndependentPlantingController.cs` | buffers reutilizáveis no `Tick` e na captura de estado | alocação por frame e no caminho de confirmação | baixo | — |
| `Camera/BaseCameraZoomController.cs` | backoff 0,25 s → 4 s no rebind | varredura completa a 20 Hz | baixo | rebind imediato ao trocar de cena |
| `PluginConfig.cs` | `[Logging] VerboseOperationalLogging = false` | volume de log | baixo | — |
| `Plugin.cs` | versão 0.14.0; `PatchAll` removido; coordenador e log vinculados; transição registrada e descartada | wiring | baixo | — |
| `tools/InteractionRecorderSyntaxCheck/*` | `Plugin.cs`, `PluginConfig.cs`, câmera, validador e novos contratos compilados; smoke tests | lacuna de CI | baixo | — |
| `.github/workflows/analysis-tools.yml` | smoke tests, sincronia de versão, default de verbose | lacuna de CI | baixo | — |
| `tools/export-interaction-diagnostics.ps1` | novos marcadores no filtro | diagnóstico | baixo | — |

---

## 3. Decisões

1. **`OnHideStarted` em vez de `Hide`.** `UIMenuBase.Hide` chama `OnHideStarted()` como sua primeira
   instrução e a roda sobrescreve `OnHideStarted`. Patchar a sobrescrita dá o mesmo instante sem
   instrumentar todos os menus do jogo.
2. **`CanvasGroup`/`Canvas` em vez de transform.** Único canal que o Unity não re-deriva e o
   Animator não anima, e que não exige desativar o `GameObject`.
3. **Contadores de escopo em vez de `StackTrace`.** Os patches já eram prefix/postfix/finalizer;
   `ShowNextLine` e `Update` da conversa ganharam postfix e finalizer para manter o balanço.
4. **Um guarda, um debounce, um layout, um coordenador.** Nenhum comportamento depende mais de
   prioridade Harmony entre patches do próprio mod.
5. **Geração de cena.** Mais barata e mais confiável que checar validade de objeto: um objeto pode
   parecer vivo e ainda pertencer à cena anterior.
6. **`Expression.Compile` com fallback.** Se o runtime recusar, o caminho antigo permanece.

---

## 4. Riscos

- `MMTransition.Show` é patch novo; se o jogo trocar de cena por outro caminho, os callbacks do
  `SceneManager` cobrem, mas de forma defensiva (objetos já destruídos).
- `Canvas.enabled = false` na roda pressupõe que a roda tem Canvas próprio — verdadeiro no log
  atual, mas confirmado apenas para o overlay de interação com seguidor.
- `Expression.Compile` em Mono: contido por fallback, mas é a maior novidade de runtime.
- `TryInvokeStockClose` chama `Close()` da interação durante a transição. É o caminho stock, mas em
  um momento em que o jogo normalmente não o chamaria.

---

## 5. Evidência automatizada

- `dotnet build` do plugin: **0 erros, 0 avisos** (baseline 0.13.1: 0 erros, 12 avisos).
- `dotnet build` do projeto de CI, agora incluindo `Plugin.cs`, `PluginConfig.cs`,
  `BaseCameraZoomController.cs`, `RuntimeEnvironmentValidator.cs` e os novos contratos:
  **0 erros, 0 avisos**.
- Smoke tests de lifecycle: **8/8**.
- Parse de todos os `.ps1`: OK.
- Defaults seguros: `Diagnostics=false`, `InteractionRecorder=false`, `IndependentPlanting=false`,
  `IndependentFollowerInteractions=false`, `VerboseOperationalLogging=false`.

---

## 6. O que ainda depende de teste real

Nada nesta lista está comprovado no jogo:

- o seguidor sai livre após entrar e sair da igreja com a roda aberta;
- nenhum frame central no fechamento (verificar `visualTarget=` no log);
- ausência de NRE em prisão e refinaria após várias interações;
- estabilidade de FPS ao longo de 20–30 minutos;
- confirmação de plantio perceptualmente imediata (verificar `stockMs`);
- `Bless` simultâneo e `Read Thoughts` nos dois sentidos permanecem corretos;
- interação com os outros quatro plugins COTLMP.
