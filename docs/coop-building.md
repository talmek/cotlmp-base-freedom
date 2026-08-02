# Construção cooperativa

`[Coop Building]` · log `BF-BUILD` · **desligado por padrão** · **NÃO IMPLEMENTADO**

## Estado

Configuração (`Enabled`, `UnifiedBuildEditMode`) e a reserva `CoopReservationKind.MoveBuilding` /
`PlaceBuilding` existem. Nenhum código de construção foi escrito.

## Por que não foi implementado

É o módulo de maior risco da expansão: envolve custos de recursos, validação de posicionamento e
gravação em save — três coisas que este projeto trata como intocáveis.

A pergunta bloqueante é se o preview de construção do jogo pode ter uma segunda instância segura.
Se não puder, a fase global precisa ser **serializada**, e os dois jogadores mantidos livres para
navegar e selecionar, em vez de fingir concorrência que o sistema stock não suporta. Responder isso
exige decompilar o fluxo de construção completo, o que não foi feito.

## Riscos que a implementação precisa evitar

- duplicação de custo;
- construção sem recursos;
- dois saves para uma única confirmação;
- preview persistente após troca de cena;
- jogador preso no estado de construção;
- cursor assumindo o input do outro jogador.

## Peça que já existe

O serviço de reservas cobre a disputa pelo mesmo prédio: `TryAcquire(building, owner, MoveBuilding)`
com liberação em confirmação, cancelamento, troca de alvo, saída do modo, destruição, troca de cena,
exceção e timeout. Isso está implementado e testado.
