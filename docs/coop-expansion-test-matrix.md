# Matriz de teste — expansão cooperativa 0.15.0

Dois jogadores locais, Player 1 e Player 2. Nada nesta matriz foi executado.

Antes de começar, habilite os módulos:

```powershell
.\tools\configure-coop-expansion.ps1 -GamePath "C:\Games\Instalados\Cult of the Lamb" -EnableAll
```

Módulos implementados nesta build: **Recovery**, **Coop Ping**, **Smart Camera**. Os demais estão
desligados e sem código; ligar suas flags não produz efeito.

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
| I1 | Startup com `-EnableAll` | `[BF-COOP] EXPANSION_STARTED active=BF-PING,BF-CAMERA,BF-RECOVERY players=2` |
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
| P7 | Verificar escala do marcador | Legível; ajustar `MarkerScale` se não estiver |
| P8 | Verificar colisão de `F6`/`F7` com input stock | Nenhuma ação inesperada do jogo |

## Prioridade 5 — câmera

| # | Cenário | Esperado |
|---|---|---|
| M1 | Jogadores próximos | Sem log `OFFSCREEN` |
| M2 | Um jogador sai da tela | `OFFSCREEN p1=… p2=…` uma vez, não por frame |
| M3 | Voltar para a tela | Novo log de borda, respeitando o cooldown |
| M4 | Durante transição de cena | Nenhum log de câmera (gate ativo) |
| M5 | Durante `Read Thoughts` (modal global) | Nenhum log de câmera (gate ativo) |
| M6 | Com `SoftLeashEnabled=true` | `CORRECTION_SKIPPED reason=not-implemented` — comportamento esperado nesta build |
| M7 | Zoom dinâmico | `DYNAMIC_ZOOM` inalterado em relação à 0.14.0 |

## Prioridade 6 — longa duração

| # | Cenário | Esperado |
|---|---|---|
| L1 | 30–60 min com todos os módulos ligados | Sem degradação de FPS, sem travamento irrecuperável |
| L2 | Repetir seguidor, plantio, igreja, prisão, refinaria | Sem erro acumulado |
| L3 | Os quatro plugins COTLMP presentes | Nenhum conflito observado |

---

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
`COMPLETE generation=`.

Negativos: `START_FAILED`, `TICK_FAILED`, `SCENE_RELEASE_FAILED`, `MARKER_FAILED`,
`RESERVATION_FAILED`, `RECOVERY_FAILED`, `OWNER_SCOPE_FAILED`, `NullReferenceException`.
