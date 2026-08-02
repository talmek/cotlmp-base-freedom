# Trabalhos independentes da base

`[Independent Base Work]` · log `BF-WORK` · **desligado por padrão** · **NÃO IMPLEMENTADO**

## Estado

Apenas a flag existe. O registry de adaptadores (`ICoopRoutineAdapter`) foi projetado mas não
escrito.

## Por que não foi implementado

O briefing lista ~15 interações candidatas (colher, coletar recursos, devoção, limpar fezes e
vômito, cuidar de doentes, enterrar corpos, refinaria, cozinha, recipientes, estações...). Cada uma
tem contrato próprio no jogo, e o requisito explícito é **não** criar um patch genérico baseado em
nomes de tipo. Sem mapear cada contrato individualmente, a única implementação honesta seria o
caminho stock — que é o que acontece hoje.

## Design pretendido

`ICoopRoutineAdapter` por tipo suportado, informando: se é somente leitura, se exige reserva, como
resolver o owner, como validar, iniciar, finalizar e cancelar, quais efeitos globais isolar, e
quando cair no caminho stock.

Regra de segurança: uma interação que não puder ser provada segura mantém o caminho stock, serializa
quando necessário, registra uma mensagem verbose e é documentada como limitação.

## Peça que já existe

O `CoopInteractionReservationService` implementa exatamente a garantia central deste módulo — que
ambos não consumam o mesmo resultado — com expiração, limpeza por cena e liberação idempotente.
