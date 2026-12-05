# Câmera cooperativa

`[Smart Camera]` · `Coop/SmartCameraAssistFeature.cs` · log `BF-CAMERA` · **desligado por padrão**

Estado: **implementado, compilado, validado automaticamente, pendente de runtime.**

## Princípio

Camada sobre a câmera compartilhada. A matemática do zoom dinâmico em
`Camera/BaseCameraZoomController.cs` não foi tocada, então uma regressão aqui não pode alterar o
enquadramento.

## Implementado

- **detecção** de jogador fora da área visível via `Camera.main.WorldToViewportPoint`, com margem
  normalizada e tratamento de `z <= 0` (atrás da câmera);
- **setas indicadoras na borda** (`OffscreenIndicatorsEnabled`), uma por jogador, apontando para o
  parceiro fora da tela. Se o canvas não puder ser criado, o módulo continua com leash e recuperação
  e registra o motivo — o indicador é opcional, não um pré-requisito;
- **soft leash** (`SoftLeashEnabled`): amortece apenas a componente da velocidade que aponta para
  **longe** do parceiro, via `CoopPlayerContracts.TryDampOutwardVelocity`. Movimento para dentro e
  lateral fica intacto, então o efeito é resistência a se afastar, e não uma parede nem um puxão. A
  força cresce a partir de uma fração do teto configurado e tem um máximo;
- **teleporte de recuperação** (`RecoveryTeleportEnabled`): só depois de o par ficar irrecuperável
  por `RecoveryTeleportTimeoutSeconds`, e só para um destino **validado**. As máscaras de layer são
  resolvidas por nome e registradas uma vez por cena (`TELEPORT_LAYERS`); sem máscara de bloqueio
  resolvida, `IsSpotClear` recusa em vez de rodar uma query sem máscara, e nenhum teleporte acontece.
  A posição exata do parceiro nunca é aceita como destino;
- log apenas em transição de estado, com cooldown — um jogador parado fora da tela não gera linha por
  avaliação;
- avaliação a 10 Hz, não por frame;
- **gate de estado especial**: nada acontece durante transição
  (`FollowerSceneTransitionController.InteractionsBlocked`), com owner de modal global fixado
  (`NavigatorOwnershipCoordinator.HasPinnedOwner`), ou com os jogadores em cenas diferentes;
- cache de `Rigidbody2D` **por jogador** (um slot para P1, outro para P2), zerado na transição e no
  teardown.

## Pendente de runtime

- se a margem usada corresponde ao que o jogador percebe como "fora da tela";
- se a curva do leash é sentida como resistência e não como travamento;
- se as layers de chão e bloqueio existem com esses nomes na build instalada — sem elas o teleporte
  simplesmente não ocorre;
- se o gate de estado especial cobre cutscene e ritual (hoje cobre transição, modal global e cenas
  diferentes).
