# Matriz de teste — expansão cooperativa 0.19.2

Dois jogadores locais, Player 1 e Player 2. Nada nesta matriz foi executado.

Antes de começar, habilite os módulos:

```powershell
.\tools\configure-coop-expansion.ps1 -GamePath "C:\Games\Instalados\Cult of the Lamb" -EnableAll
```

Módulos implementados nesta build: **Coop Prompts**, **Ownership Indicators**, **Independent Base
Work**, **Coop Building**, **Coop Ping**, **Smart Camera** e **Recovery**. Transições aprimoradas
seguem parciais. Todos continuam desligados por padrão; nenhum foi validado em sessão real.

---

## Prioridade 1 — regressão da 0.14.0

Estes precisam passar antes de qualquer coisa nova ser avaliada.

| # | Cenário | Esperado |
|---|---|---|
| R1 | P1 abre roda com seguidor, P2 entra na igreja, transição, sair | Nenhuma roda na igreja; seguidor livre ao sair; ambos interagem |
| R2 | Repetir R1 invertendo os jogadores | Idem |
| R3 | Abrir roda longe do centro e cancelar | Sem frame central; log `HIDDEN … visualTarget=` |
| R4 | Duas rodas, cancelar apenas uma | A outra permanece visível e controlável |
| R5 | Pressionar cancel repetidamente na mesma roda | `CANCEL_DUPLICATE_SUPPRESSED`, um único fechamento |
| R6 | `Bless` simultâneo | Comando no owner e no seguidor corretos |
| R7 | `Read Thoughts` nos dois sentidos | Só o originador controla o modal |
| R8 | Prisão: abrir e navegar entre prisioneiros | Sem `NullReferenceException` |
| R9 | Refinaria: abrir e navegar entre receitas | Sem `NullReferenceException` |
| R10 | Plantio: dois seletores, confirmar quase simultâneo | Ação imediata; conferir `stockMs` em `SLOW_CONFIRM` |

## Prioridade 2 — infraestrutura da expansão

| # | Cenário | Esperado |
|---|---|---|
| I1 | Startup com `-EnableAll` | `[BF-COOP] EXPANSION_STARTED` listando os sete módulos: `BF-PROMPT,BF-OWNER,BF-WORK,BF-BUILD,BF-PING,BF-CAMERA,BF-RECOVERY players=2` |
| I2 | Startup sem habilitar nada | `[BF-COOP] EXPANSION_IDLE features=0` |
| I3 | Startup com um módulo cujo contrato falta | Só aquele módulo loga `START_FAILED`; os outros iniciam |
| I4 | Entrar na igreja e voltar | `players=2` volta a ser reportado; registry reassociou os dois objetos |
| I5 | Verificar FPS com `-EnableAll` por 10 min | Sem degradação perceptível |

## Prioridade 3 — recuperação

| # | Cenário | Esperado |
|---|---|---|
| C1 | Interação lenta legítima (diálogo longo) | **Nenhum** `[BF-RECOVERY] APPLIED` |
| C2 | Troca de cena com roda aberta | `APPLIED condition=StaleFollowerSession` ou nada, se a transição já limpou |
| C3 | `F10` com estado limpo | `APPLIED condition=Manual sessions=0 reservations=0` |
| C4 | `F10` durante quest ou ritual | Quest/ritual continuam normalmente |
| C5 | Jogar 20 min com Recovery ligado | Nenhum `APPLIED` espúrio |

## Prioridade 4 — ping

| # | Cenário | Esperado |
|---|---|---|
| P1 | P1 pressiona `F6` | Marcador aparece; `[BF-PING] PLACED owner=P1` |
| P2 | P2 pressiona `F7` | Marcador independente; o de P1 permanece |
| P3 | P1 pressiona `F6` duas vezes rápido | Segundo bloqueado pelo cooldown |
| P4 | Esperar `PingDurationSeconds` | Fade no último segundo e desaparecimento |
| P5 | Pingar e trocar de cena | Marcador some; não aponta para a cena antiga |
| P6 | Pingar e tentar interagir sob o marcador | Interação normal — o ping não bloqueia raycast |
| P7 | Pingar mirando um seguidor ou construção | Marcador no alvo, com o nome curto dele no rótulo inferior |
| P8 | Pingar sem mirar nada | Marcador à frente do jogador, em ponto validado; rótulo do alvo oculto |
| P9 | Pingar e virar a câmera para longe | Seta de borda apontando para o ping |
| P10 | Pingar sem posição resolvível | `[BF-PING] SKIPPED`; nenhum marcador arbitrário |
| P11 | Verificar escala do marcador | Legível; ajustar `MarkerScale` se não estiver |
| P12 | Verificar colisão de `F6`/`F7` com input stock | Nenhuma ação inesperada do jogo |

## Prioridade 5 — câmera

| # | Cenário | Esperado |
|---|---|---|
| M1 | Jogadores próximos | Sem log `OFFSCREEN` |
| M2 | Um jogador sai da tela | `OFFSCREEN p1=… p2=…` uma vez, não por frame |
| M3 | Voltar para a tela | Novo log de borda, respeitando o cooldown |
| M4 | Durante transição de cena | Nenhum log de câmera (gate ativo) |
| M5 | Durante `Read Thoughts` (modal global) | Nenhum log de câmera (gate ativo) |
| M6 | `OffscreenIndicatorsEnabled=true`, parceiro fora da tela | Seta na borda apontando para ele |
| M7 | `SoftLeashEnabled=true`, afastar-se do parceiro | `SOFT_LEASH` com amortecimento crescente; andar de volta e lateral continuam livres |
| M8 | `RecoveryTeleportEnabled=true`, par irrecuperável além do timeout | Teleporte só para destino validado; a posição exata do parceiro nunca é aceita |
| M9 | Layers de chão/bloqueio ausentes na build | `TELEPORT_LAYERS` no log e **nenhum** teleporte |
| M10 | Zoom dinâmico | `DYNAMIC_ZOOM` inalterado em relação à 0.14.0 |

## Prioridade 6 — longa duração

| # | Cenário | Esperado |
|---|---|---|
| L1 | 30–60 min com todos os módulos ligados | Sem degradação de FPS, sem travamento irrecuperável |
| L2 | Repetir seguidor, plantio, igreja, prisão, refinaria | Sem erro acumulado |
| L3 | Os quatro plugins COTLMP presentes | Nenhum conflito observado |

---

## Prioridade 7 — construção cooperativa (0.19.0)

| # | Cenário | Esperado |
|---|---|---|
| B1 | P1 e P2 abrem o catálogo ao mesmo tempo | Os dois navegam; nenhum é fechado |
| B2 | P1 escolhe uma construção; P2 tenta escolher em seguida | P2 é recusado, catálogo de P2 continua aberto, marcador `Em uso por P1` |
| B3 | P1 confirma a colocação | `BuildCatalog` liberado; P2 consegue posicionar |
| B4 | P1 cancela o preview | Superfície liberada; nada foi construído |
| B5 | P2 move um prédio e confirma | Prédio fica na nova posição |
| B6 | P2 move um prédio e cancela | Posição, rotação e visibilidade originais restauradas |
| B7 | Trocar de cena no meio de um move não confirmado | Prédio restaurado; nenhuma estrutura invisível |
| B8 | `UnifiedBuildEditMode=true`: confirmar e continuar | Catálogo volta sozinho (`CATALOG_REOPENED`) |
| B9 | Unificado: primeiro cancel durante o preview | Volta ao catálogo, não encerra |
| B10 | Unificado: segundo cancel no catálogo | Catálogo fecha, sessão encerra |
| B11 | Dois catálogos abertos, fechar um | Mundo continua congelado (`TIMESCALE_SCOPE_EXIT remaining=1`) |
| B12 | Fechar o segundo catálogo | Mundo volta a andar; `Time.timeScale` restaurado |
| B13 | `F10` durante um move não confirmado | Prédio restaurado; nada mais é cancelado |
| B14 | `F10` depois de uma construção confirmada | A construção permanece |

## Prioridade 8 — trabalhos independentes (0.19.0)

| # | Cenário | Esperado |
|---|---|---|
| W1 | Os dois colhem nós diferentes | Ambos colhem, sem espera |
| W2 | Os dois miram o mesmo nó | Só um colhe; o outro vê `Em uso por` |
| W3 | P1 abre a refinaria; P2 tenta a cozinha | P2 é recusado (uma UI só), continua andando com o próprio prompt |
| W4 | P1 fecha a refinaria | P2 consegue abrir imediatamente |
| W5 | P1 abre o silo de sementes e escolhe um item | Reserva encerra no callback, não por timeout |
| W6 | P1 abre o silo e cancela | Idem, marcado como cancelamento |
| W7 | P1 e P2 abrem seletores de itens diferentes | Cada overlay pertence ao seu dono |
| W8 | P1 limpa fezes; observar o log | `EXECUTION_CLOSE reason=StateExited`, não `TimeoutFallback` |
| W9 | P1 corta uma árvore | Encerra como `EntryReturned` sem aviso `STATE_NOT_OBSERVED` |
| W10 | Trocar de cena com trabalho em andamento | `EXECUTIONS_CLEARED`; nova cena começa com zero execuções |
| W11 | `IndependentBaseWorkEnabled=false`, `CoopBuildingEnabled=true` | `BuildCatalog` continua sendo liberado |

## Prioridade 9 — indicadores (0.19.0)

| # | Cenário | Esperado |
|---|---|---|
| O1 | P1 com catálogo aberto | Badge `P1` no catálogo, persistente enquanto aberto |
| O2 | P2 move um prédio | Marcador de mundo `P2` acima do prédio |
| O3 | P2 tenta um alvo ocupado | `Em uso por P1` por ~2 s |
| O4 | Alvo destruído durante a publicação | Marcador some, sem erro |
| O5 | Trocar de cena com publicações ativas | Nenhum badge/marcador atravessa |

## Prioridade 10 — correções da 0.19.1

| # | Cenário | Esperado |
|---|---|---|
| X1 | P1 e P2 abrem o catálogo quase juntos; a janela de P2 aparece primeiro | Cada janela fica com o seu dono (`MENU_BOUND … resolution=coroutine-context`) |
| X2 | Repetir X1 invertendo a ordem de aparição | Idem |
| X3 | Entrar no modo demolir e mover um prédio a partir do cursor | `MOVE_BEGIN` com owner, não `MOVE_OWNER_UNRESOLVED` |
| X4 | Cancelar o preview no modo unificado | Volta ao catálogo, uma janela só |
| X5 | Confirmar no modo unificado | Volta ao catálogo, uma janela só |
| X6 | Cancelar já estando no catálogo | Catálogo fecha e a sessão encerra |
| X7 | P1 dono de um alvo; P2 tenta; esperar 3 s | Hint some e o badge de P1 reaparece |
| X8 | P1 solta o alvo enquanto o hint de P2 está visível | Hint continua até expirar; depois nada é desenhado |
| X9 | Mesmo jogador reentra num trabalho durável já em andamento | `DUPLICATE_EXECUTION_REFUSED`; a execução original continua |
| X10 | Badge com o jogo em resolução diferente da nativa | Badge no canto do overlay, inteiro na tela |
| X11 | Alvo de marcador perto da borda da tela | Marcador permanece inteiramente visível |

## Prioridade 11 — cancelamento unificado (0.19.2)

| # | Cenário | Esperado |
|---|---|---|
| Y1 | Preview ativo, cancelar uma vez | Volta ao catálogo; a sessão **continua aberta**; uma janela só |
| Y2 | Repetir Y1 e observar o log | `CANCEL_DUPLICATE_SUPPRESSED` no segundo sinal da mesma cadeia |
| Y3 | Já no catálogo, cancelar | `endReason=CatalogClosed`; catálogo fecha e a sessão encerra |
| Y4 | Y1 seguido de Y3 | Duas ações do jogador, dois resultados distintos |
| Y5 | Cancelar um move não confirmado | Pose, rotação e visibilidade restauradas, e volta ao catálogo |
| Y6 | Cancelar com `UnifiedBuildEditMode=false` | Preview cancelado e sessão encerrada, como antes |

## Exportar diagnóstico

Com o jogo fechado:

```powershell
.\tools\export-interaction-diagnostics.ps1 -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

O export agora abre com um resumo de sessão (módulos ativos, jogadores detectados, geração de cena,
transições, recuperações, pings, reservas, estado da câmera) derivado das linhas já coletadas, sem
varredura ao vivo.

## Marcadores a procurar

Positivos: `EXPANSION_STARTED`, `PLAYERS_BOUND`, `PING PLACED`, `OFFSCREEN`, `SESSION_ABORT`,
`MENU_BOUND`, `MOVE_BEGIN`, `CATALOG_REOPENED`, `CANCEL_DUPLICATE_SUPPRESSED`,
`EXECUTIONS_CLEARED`, `COMPLETE generation=`.

Negativos: `START_FAILED`, `TICK_FAILED`, `SCENE_RELEASE_FAILED`, `MARKER_FAILED`,
`RESERVATION_FAILED`, `RECOVERY_FAILED`, `OWNER_SCOPE_FAILED`, `MENU_UNATTRIBUTED`,
`MOVE_OWNER_UNRESOLVED`, `EXECUTION_TIMEOUT`, `CURSOR_UNTRACKED`, `NullReferenceException`.
