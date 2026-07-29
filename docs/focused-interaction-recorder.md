# Focused interaction recorder

## Objetivo

Capturar somente os estados necessários para diagnosticar plantio simultâneo, interações com seguidores, diálogos e alterações de câmera, sem manter varreduras amplas durante o uso normal do jogo.

## Coletores separados

O Base Freedom possui três mecanismos diagnósticos relacionados:

1. `Runtime Diagnostics`: snapshots gerais de cena, câmeras, jogadores, COTLMP e Rewired.
2. `Interaction Recorder`: snapshots focais de plantio, seguidores, conversas, menus e câmera na base.
3. `Targeted Method Tracer`: entradas e saídas de métodos exatos identificados pelo Game Knowledge Pack.

Todos ficam desativados por padrão. O `Targeted Method Tracer` é ativado junto com o `Interaction Recorder` e não altera argumentos, retornos ou campos do jogo.

## Configuração segura padrão

```powershell
.\tools\configure-runtime-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false

.\tools\configure-interaction-recorder.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false
```

## Análise estática antes do jogo

Antes de uma nova sessão, gerar o pacote seletivo das fontes já decompiladas:

```powershell
.\tools\export-focused-decompiled-sources.ps1
```

Arquivo local:

```text
diagnostics-local\focused-decompiled-review.zip
```

O ZIP contém somente as classes-alvo e um manifesto SHA-256. Ele é material local ignorado pelo Git e não deve ser versionado.

## Habilitar somente a sessão focal

Com o jogo fechado:

```powershell
.\tools\configure-runtime-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false

.\tools\configure-interaction-recorder.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $true
```

## Sessão reproduzível

A sessão deve ser executada somente quando a implementação da PR atingir um checkpoint funcional:

1. Confirmar FPS e frame pacing normais.
2. Entrar na base com dois jogadores.
3. Abrir o seletor de sementes com o jogador 1.
4. Tentar abrir o plantio com o jogador 2 sem fechar o primeiro.
5. Confirmar e cancelar seleções com ambos.
6. Falar com um seguidor.
7. Executar bênção.
8. Executar leitura de pensamentos.
9. Durante o diálogo, movimentar e interagir com o segundo jogador.
10. Fechar o jogo normalmente.

## Exportação

```powershell
.\tools\export-interaction-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

Arquivo gerado:

```text
diagnostics-local\interaction-session-latest.txt
```

O exportador localiza automaticamente a versão mais recente do Base Freedom e inclui:

- `[BF-INTERACT]`;
- `[BF-METHOD]`;
- `[BF-CAMERA]`;
- erros e avisos da sessão;
- seções atuais de configuração dos dois coletores.

## Encerramento obrigatório

Após exportar:

```powershell
.\tools\configure-interaction-recorder.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false
```

## Sinais esperados no log 0.4.4

### Snapshots focais

- `TARGET_SET`: quantidade selecionada por categoria;
- `TARGET_TYPE`: tipos efetivamente monitorados;
- `TARGET_ADDED` e `TARGET_EVICTED`: renovação dinâmica;
- `OBJECT_CHANGED`: mudança observada;
- `CAPTURE`: resumo do lote.

### Métodos exatos

- `PATCHED`: método localizado e instrumentado;
- `STARTED`: total de métodos instrumentados;
- `ENTER`: entrada, instância, argumentos seguros e estado anterior;
- `EXIT`: estado posterior e duração;
- `TYPE_MISSING`, `METHOD_MISSING` ou `PATCH_FAILED`: incompatibilidade explícita com a versão do jogo.

Os métodos rastreados incluem `FarmPlot`, `Interaction_SiloSeeder`, `PlayerFarming`, `interaction_FollowerInteraction`, `CameraFollowTarget`, `MMUIDialogWindow` e componentes radiais. A seleção foi derivada do Game Knowledge Pack, não de heurísticas amplas.
