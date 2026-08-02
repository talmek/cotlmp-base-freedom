# Transições de área aprimoradas

`[Area Transitions]` · log `BF-FOLLOWER-TRANSITION` · **PARCIAL**

## Já implementado (0.14.0 + 0.15.0)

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

Na 0.15.0, `BaseFreedomRuntimeContext.ReleaseForSceneTransition` propaga a fronteira para todos os
módulos da expansão: reservas da geração anterior são liberadas, o registry de jogadores é
reiniciado e cada módulo limpa seu próprio estado (o ping esconde os marcadores, a câmera zera as
observações, a recuperação descarta as condições pendentes).

## Ainda não implementado

- **Notificação de qual jogador iniciou** (`TransitionNotificationEnabled`). O prefixo de
  `MMTransition` não recebe o `PlayerFarming` originador; identificá-lo exige mapear o chamador, o
  que não foi feito.
- **`TransitionGraceSeconds`.** A configuração existe e o padrão `0` mantém o comportamento stock
  imediato. A janela de espera não está implementada.
- **Rebind explícito de prompts e cursores.** Depende dos módulos 3 e 4, que não existem.

## Pendente de teste real

O cenário que originou tudo isto — abrir a roda na base, o outro jogador entrar na igreja, sair, e
o seguidor continuar livre — nunca foi executado.
