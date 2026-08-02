# Câmera cooperativa

`[Smart Camera]` · `Coop/SmartCameraAssistFeature.cs` · log `BF-CAMERA` · **desligado por padrão**

## Princípio

Camada de **observação** sobre a câmera compartilhada. A matemática do zoom dinâmico em
`Camera/BaseCameraZoomController.cs` não foi tocada, então uma regressão aqui não pode alterar o
enquadramento.

## Implementado

- detecção de jogador fora da área visível via `Camera.main.WorldToViewportPoint`, com margem
  normalizada de 4% e tratamento de `z <= 0` (atrás da câmera);
- log apenas em transição de estado, com cooldown de 3 s — um jogador parado fora da tela não gera
  linha por avaliação;
- avaliação a 10 Hz, não por frame;
- **gate de estado especial**: a feature não age quando há transição em andamento
  (`FollowerSceneTransitionController.InteractionsBlocked`), quando há owner de modal global fixado
  (`NavigatorOwnershipCoordinator.HasPinnedOwner`), ou quando os dois jogadores não estão na mesma
  cena.

## Não implementado nesta build

- **Setas indicadoras na borda.** A detecção que as alimentaria está pronta; o desenho não.
- **Soft leash.** O gate e a medição de tempo em estado inválido estão prontos; a força corretiva
  não. Com a flag ligada, o log emite `CORRECTION_SKIPPED reason=not-implemented`.
- **Teleporte de recuperação.** Mesma situação. Preferi não entregar um teleporte pela metade que
  pudesse reposicionar um jogador dentro de parede, água ou área sem chão — a validação de destino
  seguro (raycast ou contrato stock) ainda não foi mapeada.

Essa escolha é deliberada: as flags existem e são honestas sobre o que fazem hoje.

## Pendente de teste real

- se a margem de 4% corresponde ao que o jogador percebe como "fora da tela";
- se o gate de estado especial cobre cutscene e ritual (hoje cobre transição, modal global e cenas
  diferentes).
