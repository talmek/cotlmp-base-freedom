# Transições de área aprimoradas

`[Area Transitions]` · log `BF-FOLLOWER-TRANSITION` · **parcial**

## Fronteira de transição

`Followers/FollowerSceneTransitionController.cs` prefixa `MMTransition.Show`/`Play` — o último ponto
em que os objetos stock da cena que sai ainda são válidos — e usa
`SceneManager.activeSceneChanged` / `sceneUnloaded` / `sceneLoaded` como rede de segurança.

Na transição:

1. bloqueia novas interações locais (`InteractionsBlocked`);
2. libera modal → radial → finalização → layout;
3. executa o `Close` stock e zera `Activated`;
4. encerra todas as sessões locais;
5. reseta o navegador (`NavigatorOwnershipCoordinator.ResetForSceneTransition`);
6. avança a geração de cena, tornando inerte qualquer callback atrasado.

## Propagação para os módulos da expansão

`BaseFreedomRuntimeContext.ReleaseForSceneTransition` leva a fronteira a todos os módulos, nesta
ordem — os módulos primeiro, para que a limpeza geral não arranque nada de baixo de um registro que
ainda se considera ativo:

```text
features encerram o próprio estado
→ GlobalSurfaces.ReleaseAll
→ Reservations.ReleaseAllForTransition
→ Players.Reset
→ generation advance
```

O que cada módulo faz na fronteira:

| Módulo | Na transição |
| --- | --- |
| Construção | encerra a operação com `SceneTransition` (restaura move não confirmado), libera tokens de timescale, zera escopos de callback e de abertura de catálogo, limpa o árbitro de cancelamento |
| Trabalhos | fecha **todas** as execuções pela API normal (`EXECUTIONS_CLEARED`), limpa menu owners e o cache de canvas por cena; a nova geração começa com zero execuções |
| Ownership | destrói badges, publicações duráveis, busy hints, markers e o canvas de mundo — ids de instância são reciclados |
| Ping | esconde os marcadores |
| Câmera | zera observações e o cache de física por jogador |
| Recovery | descarta as condições pendentes |

Nenhuma referência Unity da cena anterior permanece até o próximo `Tick`.

## Ainda não implementado

- **Notificação de qual jogador iniciou** (`TransitionNotificationEnabled`). O prefixo de
  `MMTransition` não recebe o `PlayerFarming` originador; identificá-lo exige mapear o chamador, o
  que não foi feito.
- **`TransitionGraceSeconds`.** A configuração existe e o padrão `0` mantém o comportamento stock
  imediato. A janela de espera não está implementada.

## Pendente de runtime

O cenário que originou tudo isto — abrir a roda na base, o outro jogador entrar na igreja, sair, e
o seguidor continuar livre — nunca foi executado com dois jogadores.
