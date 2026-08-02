# Prompts independentes de interação

`[Independent Prompts]` · log `BF-PROMPT` · **desligado por padrão** · **NÃO IMPLEMENTADO**

## Estado

Apenas a flag de configuração existe. Nenhum patch foi instalado.

## Por que não foi implementado

O contrato necessário não foi mapeado. Implementar prompts por jogador exige conhecer, no
decompilado:

- o sistema de detecção de interactables e como ele escolhe o alvo;
- se o prompt principal é singleton e onde guarda o alvo atual;
- as classes de `Interactor` e como se relacionam com `PlayerFarming`;
- a regra de distância e prioridade;
- textos, ícones e callbacks.

Escrever este módulo sem esse contrato produziria exatamente o patch especulativo que este projeto
evita. A investigação não foi concluída nesta sprint.

## Peça que já existe

O `CoopInteractionReservationService` é a metade difícil do problema de conflito e **está pronto e
testado**: `TryAcquire` / `IsReservedByOther` já implementam a regra de que dois jogadores não podem
consumir o mesmo objeto para a mesma ação, enquanto ações de tipos diferentes coexistem.
