# Indicadores de ownership

`[Ownership Indicators]` · log `BF-OWNER` · **desligado por padrão** · **NÃO IMPLEMENTADO**

## Estado

A configuração existe (`Enabled`, `ShowPlayerLabel`, `ShowOwnerOutline`) e o rótulo curto por slot
(`CoopPlayerRegistry.DescribeSlot` → `P1`/`P2`) está pronto e coberto por smoke test. Nenhum código
de UI foi escrito.

## Por que não foi implementado

Exige um ponto de anexação por instância de roda e de seletor que:

1. sobreviva ao pooling do jogo (a roda é reutilizada, então um badge anexado uma vez precisa ser
   restaurado, não recriado);
2. restaure integralmente o visual original quando a instância volta ao pool;
3. não bloqueie raycast nem interfira na animação stock.

Isso depende de mapear a hierarquia real de `Lamb.UI.FollowerInteractionWheel.UIFollowerInteractionWheelOverlayController`
e `Lamb.UI.UIItemSelectorOverlayController` — quais filhos têm `Graphic`, `CanvasRenderer`, `Image`
e texto, e qual nó é seguro para anexar sem alterar layout. Essa investigação não foi concluída.

## Design pretendido

- badge textual curto (`P1`/`P2`) e/ou contorno discreto na cor do jogador;
- paleta interna documentada: P1 azul `#4DB8FF`, P2 laranja `#FF9E42` (mesmas cores já usadas pelos
  marcadores de ping em `CoopPingFeature`);
- componente anexado uma vez por instância, com pool, nunca criado a cada abertura de menu;
- `blocksRaycasts = false`;
- desligável por completo.
