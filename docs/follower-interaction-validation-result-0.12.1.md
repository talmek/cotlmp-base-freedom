# Validação 0.12.1 e fechamento da sprint 0.13.0

## Resultado funcional preservado

A sessão 0.12.1 manteve os avanços validados anteriormente:

- duas rodas simultâneas;
- input independente por jogador;
- comandos aplicados ao owner e ao seguidor corretos;
- duas execuções de `Bless` chegaram aos respectivos callbacks;
- ausência de falhas `START_FAILED`, `OWNER_SCOPE_FAILED`, `SERIALIZE_FAILED` e `PIN_FAILED` do Base Freedom;
- sessões e controladores foram descarregados normalmente no encerramento.

## Regressões e lacunas encontradas

### 1. Snapshot de fechamento capturado no centro

Todas as ocorrências da camada 0.12.1 registraram:

```text
[BF-FOLLOWER-LAYOUT-CLOSE] PINNED ... position=960,540,0
```

Em resolução 1920x1080, `960,540` é exatamente o centro da tela. O `OnHideStarted` já era alcançado depois que o caminho stock havia redefinido o `RectTransform`; portanto, capturar a posição nesse método nunca poderia recuperar a posição local exibida sobre o jogador.

### 2. Cancelamento duplicado

Algumas rodas registraram duas chamadas `BF-FOLLOWER-RADIAL CANCEL` para o mesmo instance id, com `WHEEL_END` entre elas. A janela de deduplicação anterior não cobriu toda a borda de fechamento. Reentrar em `OnCancelButtonInput` durante o mesmo lifecycle pode repetir tweens e callbacks visuais.

### 3. Sessão em close-grace bloqueando nova interação

O log apresentou:

```text
[BF-FOLLOWER] BLOCK_SECOND_FOLLOWER ...
```

quando uma das sessões já estava sem roda e apenas aguardava o grace period de cleanup. Essa sessão não representa uma interação utilizável e não deve consumir uma das duas vagas locais.

### 4. Travamento perceptível durante Bless simultâneo

Não houve exceção ou falha de callback associada às duas bênçãos. A regressão coincide com a camada visual 0.12.1, que mantinha duas rodas em tween e reescrevia posição em múltiplas fases. Como a 0.12.0 já havia validado Bless simultâneo, a correção deve retirar o tween visual concorrente do caminho crítico, sem serializar o comando.

## Sprint final 0.13.0

`FollowerWheelCloseLayoutRetentionController` foi reconstruído como uma fronteira de finalização.

### Último frame válido

- o controlador captura a posição e escala das rodas em `LateUpdate`, depois do layout local;
- `OnHideStarted` usa esse snapshot anterior, não o `RectTransform` já centralizado;
- o log identifica `source=last-render` ou o fallback direto.

### Fechamento visual instantâneo

- o lifecycle stock continua executando;
- no último postfix de `OnHideStarted`, a roda volta ao último ponto renderizado e recebe escala visual zero;
- enquanto o objeto stock termina de fechar, a roda permanece invisível;
- não há tween visível até o centro;
- posição e escala são restauradas apenas quando o objeto já está inativo, evitando contaminar uma futura reutilização.

### Cancelamento idempotente

- `OnCancelButtonInput` recebe uma trava por instance id;
- chamadas repetidas durante 650 ms ou durante o fechamento são bloqueadas;
- cancelamentos de rodas diferentes continuam independentes;
- submenus que não iniciam hide liberam a trava após a janela curta.

### Sessões em encerramento

- sessões com roda ativa, conversa local ou abertura em andamento continuam bloqueantes;
- sessões sem roda, sem conversa e com `ClosingSince > 0` deixam de consumir slot;
- isso remove bloqueios transitórios sem reduzir o limite de duas sessões reais.

## Segurança

- comandos continuam sendo executados pelo callback stock;
- `Bless` permanece concorrente e não foi serializado;
- nenhum estado de save é escrito pelo mod;
- nenhum objeto Unity é manipulado fora da thread principal;
- timeout de dois segundos só força inatividade visual quando o fechamento stock não conclui;
- quests, tutoriais, level-up e sequências especiais permanecem no fallback original.

## Checkpoint 0.13.0

1. cancelar uma roda individual com cada player;
2. cancelar uma de duas rodas e confirmar a outra intacta;
3. confirmar `HIDDEN ... source=last-render` com posição diferente do centro quando o jogador estiver deslocado;
4. pressionar B repetidamente e confirmar `CANCEL_DUPLICATE_SUPPRESSED` sem callbacks duplicados;
5. repetir Bless simultâneo e observar fluidez;
6. tentar nova interação imediatamente após cancelar outra roda;
7. repetir Read Thoughts pelos dois owners;
8. confirmar ausência de `START_FAILED`, `HIDE_FAILED`, `CANCEL_FAILED`, `OWNER_SCOPE_FAILED` e timeout recorrente.
