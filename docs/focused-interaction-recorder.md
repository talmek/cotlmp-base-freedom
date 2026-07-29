# Focused interaction recorder

## Objetivo

Capturar somente os estados necessários para diagnosticar plantio simultâneo, interações com seguidores, diálogos e alterações de câmera, sem manter varreduras amplas durante o uso normal do jogo.

## Coletores separados

O Base Freedom possui dois coletores independentes:

1. `Runtime Diagnostics`: snapshots gerais de cena, câmeras, jogadores, COTLMP e Rewired.
2. `Interaction Recorder`: estados focais de plantio, seguidores, conversas, menus e câmera na base.

Ambos ficam desativados por padrão. O diagnóstico geral pode causar pequenas pausas periódicas porque inspeciona objetos Unity na thread principal. Ele deve permanecer desligado fora de sessões técnicas controladas.

## Configuração segura padrão

```powershell
.\tools\configure-runtime-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false

.\tools\configure-interaction-recorder.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false
```

## Habilitar somente o gravador focal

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

Na mesma execução:

1. Confirmar que o FPS e o frame pacing estão normais.
2. Entrar na base com dois jogadores.
3. Abrir o seletor de sementes com o jogador 1.
4. Enquanto ele estiver aberto, tentar abrir o plantio com o jogador 2.
5. Confirmar e cancelar seleções com ambos.
6. Falar com um seguidor.
7. Executar bênção.
8. Executar leitura de pensamentos.
9. Durante o diálogo, tentar movimentar e interagir com o segundo jogador.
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

## Encerramento obrigatório

Após exportar:

```powershell
.\tools\configure-interaction-recorder.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false
```

## Sinais esperados no log 0.4.3

- `TARGET_SET`: quantidade selecionada por categoria;
- `TARGET_TYPE`: tipos efetivamente monitorados;
- `TARGET_ADDED` e `TARGET_EVICTED`: renovação dinâmica do conjunto focal;
- `OBJECT_CHANGED`: mudança observada em um componente focal;
- `CAPTURE`: resumo do lote de inspeção.

O conjunto focal reserva capacidade para plantio, seguidores, conversas/menus e câmera. Interações genéricas não devem ocupar as vagas prioritárias.
