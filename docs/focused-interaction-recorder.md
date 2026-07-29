# Focused Interaction Recorder 0.4.2

## Objetivo

Capturar somente os estados necessários para diagnosticar os dois problemas prioritários da base:

1. seleção simultânea de sementes;
2. interação com seguidores sem bloquear os demais jogadores.

O gravador não modifica gameplay, input, câmera, menus ou saves.

## Seleção de alvos

Os componentes são classificados em cinco categorias:

- `Farming`: sementes, plantio, cultivos, terrenos e `PlayerFarming`;
- `Follower`: seguidores, bênção, pensamentos, lealdade e comandos;
- `Conversation`: diálogos, conversas, escolhas e menus;
- `Camera`: `CameraFollowTarget` e `SimpleSetCamera`;
- `Extra`: termos adicionais configurados manualmente.

Interações genéricas não entram automaticamente no conjunto focal.

O conjunto é renovado a cada três segundos. Com o limite padrão de 120 componentes, a reserva inicial é:

- 30% para plantio;
- 30% para seguidores;
- 25% para conversas e menus;
- 10% para câmera;
- 5% para termos extras.

Vagas não utilizadas por uma categoria são preenchidas pelos demais candidatos mais relevantes.

## Segurança de desempenho

- gravador desativado por padrão;
- atuação somente em cenas `Base Biome*`;
- no máximo 32 componentes inspecionados por ciclo;
- intervalo padrão de 0,5 segundo;
- no máximo 20 mudanças detalhadas por ciclo;
- somente campos em cache são lidos; propriedades não são executadas.

## Protocolo de validação

1. Compilar e instalar a versão `0.4.2` com o gravador desativado.
2. Abrir a base e confirmar FPS normal.
3. Fechar o jogo e ativar o gravador pelo script.
4. Em uma única sessão:
   - abrir o seletor de sementes com o jogador 1;
   - abrir o seletor com o jogador 2 enquanto o primeiro estiver aberto;
   - confirmar e cancelar seleções;
   - conversar com um seguidor;
   - executar bênção;
   - executar leitura de pensamentos;
   - tentar movimentar o outro jogador durante cada interação.
5. Fechar o jogo, exportar o diagnóstico e desativar o gravador.

## Evidências esperadas

O arquivo exportado deve conter:

- `TARGET_TYPE` com tipos de plantio, seguidores, menus e câmera;
- `TARGET_SET` com contagem equilibrada entre categorias;
- `OBJECT_CHANGED` durante abertura, troca, confirmação e fechamento dos menus;
- alterações de `CameraFollowTarget` durante conversas com seguidores;
- ausência de ciclos massivos de alterações ou perda perceptível de FPS.
