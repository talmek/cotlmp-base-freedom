# Base Freedom — expansão cooperativa 0.15.0

Base: `4bee0ed` (0.14.0). Escopo oficial deste projeto: **dois jogadores locais**, Player 1 e
Player 2. Nada aqui implementa, testa ou anuncia suporte para três ou quatro jogadores.

> **Estado desta build.** A infraestrutura e três dos oito módulos estão implementados e compilados.
> Cinco módulos ainda não foram implementados; a seção "Módulos ainda não implementados" registra o
> motivo de cada um. Nenhum módulo foi validado em sessão real de dois jogadores.

---

## Arquitetura comum

Antes de qualquer funcionalidade, a expansão consolidou serviços reutilizáveis para que os oito
módulos não repitam ownership, geração de cena, validação Unity e reservas.

### `Coop/BaseFreedomRuntimeContext.cs`

Contexto compartilhado entregue a todo módulo: `Harmony`, log, config, registry de jogadores e
serviço de reservas. Também é o host do ciclo de vida:

- `Register(ICoopFeature)` — inicia um módulo isoladamente. Módulo desligado por config é ignorado;
  módulo cujo `Start` lança é reportado e descartado sem afetar os demais.
- `Tick()` — chama cada módulo dentro de um `try`, com log throttled, para que um módulo quebrado
  não derrube o frame dos outros.
- `ReleaseForSceneTransition(reason)` — propaga a fronteira de cena para todos.
- `LogStartupSummary()` — uma única linha `[BF-COOP] EXPANSION_STARTED` nomeando os módulos ativos.

`ICoopFeature` obriga `FeatureId`, `IsEnabledByConfig`, `IsStarted`, `Start`, `Tick`,
`ReleaseForSceneTransition` e `Dispose`.

### `Coop/CoopPlayerRegistry.cs`

Resolve e acompanha exatamente dois jogadores.

Um instance ID **não** é identidade lógica permanente: o jogo substitui os objetos de jogador na
troca de cena. O registry chaveia por `CoopPlayerSlot` e reassocia o objeto quando o atual deixa de
ser utilizável, registrando a geração de cena do binding.

A classificação usa o mesmo contrato de nomes que o controller de câmera já usa e que o log do jogo
confirma: `PlayerPrefab(Clone)` é o Player 1 e o prefixo `COOP PLAYER` é o Player 2.

```csharp
internal enum CoopPlayerSlot { None = 0, Player1 = 1, Player2 = 2 }
```

`Resources.FindObjectsOfTypeAll` só é chamado quando um slot está faltando, e no máximo a cada
0,5 s. O estado estável são duas verificações de liveness por tick.

### Geração de cena

Continua sendo `FollowerSceneGeneration` (introduzido na 0.14.0). Todo estado durável da expansão
registra a geração em que nasceu; callbacks de uma geração anterior se tornam inertes.

### `Coop/CoopInteractionReservationService.cs`

Autoridade central para objetos que os dois jogadores não podem consumir ao mesmo tempo.

API: `TryAcquire`, `Refresh`, `Release`, `ReleaseAllForOwner`, `ReleaseAllForScene`, `ReleaseAll`,
`IsReservedByOther`, `TryGetHolder`.

Regras implementadas:

- reservas de **tipos diferentes** não se bloqueiam;
- o mesmo objeto não pode ser consumido por ambos para a mesma ação;
- reservas expiram por lease (padrão 8 s);
- objeto ou owner destruído libera a reserva;
- geração antiga libera a reserva;
- `Release` é idempotente, então pode ser chamado de postfix **e** de finalizer;
- nenhuma lista nova ou LINQ por frame — a varredura usa um buffer preexistente e roda 1×/s.

### `Coop/LegacyKeyInput.cs`

`UnityEngine.Input` vive em `UnityEngine.InputLegacyModule`, que este projeto deliberadamente não
referencia: `tools/setup-references.ps1` copia um conjunto fixo, e exigir uma nova referência
quebraria todo checkout local até que fosse reexecutado. O delegate é resolvido **uma vez** e
cacheado; se o tipo faltar, as hotkeys opcionais simplesmente não funcionam.

---

## Módulos implementados

### 1. Recuperação automática — `Coop/BaseFreedomRecoveryController.cs`

`[Recovery]` · desligado por padrão · log `BF-RECOVERY`

Detecta apenas estados **comprovadamente** inválidos do próprio Base Freedom:

- sessão de seguidor com geração expirada;
- sessão com owner, follower ou interação destruídos;
- navegador apontando para um selectable destruído ou oculto.

Cada condição precisa se manter por `RecoveryInvalidStateTimeoutSeconds` (padrão 3 s) antes de
qualquer ação — é isso que impede confundir animação longa ou interação lenta com travamento. A
verificação roda a cada `RecoveryCheckIntervalSeconds` (padrão 1 s), não por frame, e não aloca.

Recuperação em camadas: referências → ownership → sessão → reservas. **UI nunca é fechada**, porque
este controller não consegue provar que um menu pertence ao estado inválido. Nunca encerra quest,
tutorial, ritual, level-up, conversa de história, evento especial ou transição em andamento, e nunca
escreve no save.

Hotkey manual opcional (`F10`, desligada por padrão) libera apenas estado do Base Freedom:
sessões inválidas, reservas e selectable inutilizável.

**Fallback:** desligado por config, nada roda. **Risco:** baixo — só marca sessões já inválidas.

### 7. Ping cooperativo — `Coop/CoopPingFeature.cs`

`[Coop Ping]` · desligado por padrão · log `BF-PING`

Marcadores temporários no mundo. Exatamente **um ping vivo por jogador**, então um novo substitui o
anterior daquele jogador — o pool fica em dois objetos pela sessão inteira. Os marcadores são
criados sob demanda no primeiro ping e reutilizados; nada é instanciado por ping, por frame ou por
cena.

O marcador é um `GameObject` de runtime com canvas world-space e `CanvasGroup`; nenhum asset externo
é necessário e nada vai para o save. `blocksRaycasts=false`, então um ping nunca intercepta uma
interação. O fade acontece só no último segundo.

Input: `F6` (P1) e `F7` (P2), via `LegacyKeyInput`. Limpo em troca de cena e quando a geração muda.

**Fallback:** sem registry de jogadores, `START_FAILED` e nenhum ping. **Risco:** baixo — nenhum
patch Harmony é instalado.

**Limitação conhecida:** esta build coloca o marcador na posição do próprio jogador, não em um alvo
apontado. Marcar seguidor, construção ou recurso específico depende de um contrato de seleção que
ainda não foi mapeado. Indicador de borda para ping fora da tela também não está implementado.

### 8. Câmera cooperativa — `Coop/SmartCameraAssistFeature.cs`

`[Smart Camera]` · desligado por padrão · log `BF-CAMERA`

Camada de observação sobre a câmera compartilhada. **A matemática do zoom dinâmico em
`BaseCameraZoomController` não foi tocada** — uma regressão aqui não pode alterar enquadramento.

Implementado: detecção de jogador fora da área visível via `WorldToViewportPoint`, com margem
normalizada e log apenas em transição de estado, com cooldown de 3 s.

Bloqueio de estado especial (implementado e testado por smoke test): a feature não age quando há
transição em andamento, quando há owner de modal global fixado, ou quando os dois jogadores não
estão na mesma cena.

**Limitação conhecida:** o soft leash e o teleporte de recuperação têm a **detecção e o gate**
prontos, mas a ação corretiva não está implementada. Com essas flags ligadas o log emite
`CORRECTION_SKIPPED reason=not-implemented`. Preferi isso a entregar um teleporte pela metade que
pudesse mover um jogador para dentro de parede ou água. Os indicadores de seta na borda também não
estão implementados — apenas a detecção que os alimentaria.

---

## Módulos ainda não implementados

Registrados aqui com o motivo real, não como promessa.

### 2. Indicadores visuais de ownership — `[Ownership Indicators]`

Config e flags existem; nenhum código de UI foi escrito. Precisa de um ponto de anexação por
instância de roda/seletor que sobreviva ao pooling e restaure o visual original, o que exige mapear
a hierarquia real de `UIFollowerInteractionWheelOverlayController` e
`UIItemSelectorOverlayController` no jogo em execução.

### 3. Prompts independentes — `[Independent Prompts]`

Não implementado. Exige mapear o sistema de detecção de interactables, o prompt singleton, o alvo
atual e a resolução de prioridade — investigação de decompilação que não foi concluída. Implementar
sem esse contrato produziria exatamente o tipo de patch especulativo que este projeto evita.

### 4. Construção cooperativa — `[Coop Building]`

Não implementado. É o módulo de maior risco: envolve custos, validação de posicionamento e save
stock. Requer descobrir se o preview de construção do jogo pode ter uma segunda instância segura;
se não puder, a fase global precisa ser serializada em vez de fingir concorrência.

### 5. Trabalhos independentes da base — `[Independent Base Work]`

Não implementado. O `ICoopRoutineAdapter` e o registry de adaptadores foram projetados mas não
escritos. O serviço de reservas, que é a peça central de que dependem, **está** pronto e testado.

### 6. Transições aprimoradas — `[Area Transitions]`

Parcial. `FollowerSceneTransitionController` (0.14.0) já cobre sessões de seguidor, navegador e
modais, e `BaseFreedomRuntimeContext.ReleaseForSceneTransition` propaga para os módulos da expansão.
Ainda faltam: notificação de qual jogador iniciou, `TransitionGraceSeconds`, e o rebind explícito de
prompts e cursores (que dependem dos módulos 3 e 4).

---

## Performance

- Nenhum `Resources.FindObjectsOfTypeAll` por frame — o registry só varre quando um slot falta, no
  máximo a cada 0,5 s.
- Nenhum LINQ, `ToArray` ou lista nova em caminho por frame.
- Nenhum `new StackTrace`.
- Nenhuma reflection descoberta por frame — `LegacyKeyInput` resolve uma vez.
- Nenhum log por frame — `OperationalLog.Detail` só escreve com verbose ligado, e
  `OperationalLog.Throttled` limita repetição a uma linha por chave por janela.
- Nenhum `GameObject` criado por frame — os dois marcadores de ping são criados sob demanda e
  reutilizados.
- Recuperação a 1 Hz, reservas a 1 Hz, câmera a 10 Hz, registry a 2 Hz.

## Compatibilidade

Cada módulo desativa **apenas a si próprio** quando seu contrato falta, com uma linha
`START_FAILED reason=... behavior=...`. Uma falha em ping ou câmera não desliga as interações com
seguidores nem o plantio.

Nenhuma dependência nominal dos addons COTLMP (`Multiplayer Expansion`, `Enemy Spawn Scaling`,
`Room Size Scaling`, `Tarot Addon`). Nenhum assembly do jogo ou de outro mod é modificado.

## Validação automatizada desta build

| Verificação | Resultado |
|---|---|
| Build do plugin | 0 erros, 0 avisos |
| Compilação de CI (inclui todo `Coop/`) | 0 erros |
| Smoke tests | 15/15 |
| Parse de todos os `.ps1` | OK |
| Defaults seguros | todos os módulos novos `false` |

## O que ainda depende de sessão real

Tudo. Nenhum módulo desta expansão foi executado no jogo. Em especial: se os nomes
`PlayerPrefab(Clone)` / `COOP PLAYER` classificam corretamente os dois jogadores em todas as cenas;
se `F6`/`F7`/`F10` não colidem com input stock; se o canvas world-space do ping aparece na escala
esperada; e se a detecção de recuperação não dispara em interações lentas legítimas.
