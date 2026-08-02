# Ping cooperativo

`[Coop Ping]` · `Coop/CoopPingFeature.cs` · log `BF-PING` · **desligado por padrão**

## Objetivo

Permitir que cada jogador marque temporariamente uma posição para o outro.

## Implementado

- **alvo apontado**: o ping usa a interação que o `Interactor` do próprio jogador já tem mirada
  (`CoopInteractionContracts.TryGetCurrentInteraction`), e o rótulo mostra o nome curto dela;
- **fallback à frente**: sem alvo mirado, o marcador vai para um ponto à frente do jogador
  (`PingForwardDistance`), validado por `CoopPlayerContracts.IsSpotClear`; se o ponto não estiver
  livre, recua para 1 unidade à frente;
- **rótulo do dono** (`P1`/`P2`) acima do losango e **rótulo do alvo** abaixo, este só visível
  quando há alvo;
- **seta de borda** quando a posição marcada está fora da tela;
- um marcador vivo por jogador; um novo ping substitui o anterior daquele jogador;
- pool fixo de dois objetos pela sessão inteira, criados sob demanda no primeiro ping;
- `GameObject` de runtime com `Canvas` e `CanvasGroup`; nenhum asset externo;
- `blocksRaycasts = false` e `interactable = false` — um ping nunca intercepta interação;
- fade no último segundo de vida;
- cooldown por jogador (`PingCooldownSeconds`);
- duração configurável (`PingDurationSeconds`);
- limpeza em troca de cena e quando a geração muda;
- nada é escrito no save.

Quando nenhuma posição pode ser resolvida, o ping é recusado e o log registra `SKIPPED`, em vez de
marcar um ponto arbitrário.

## Input

`F6` (Player 1) e `F7` (Player 2), resolvidos por `LegacyKeyInput` com cache. Se
`UnityEngine.Input` não estiver disponível, as teclas simplesmente não respondem e nada mais é
afetado.

Não foi mapeado nenhum botão de gamepad livre; teclado é o fallback documentado desta build.

## Limitação conhecida

Nenhum botão livre de gamepad foi mapeado; o teclado é o único caminho de entrada desta build.

## Pendente de runtime

- escala e altura do marcador na resolução real;
- se a seta de borda aponta para onde o jogador espera em zooms extremos;
- se o rótulo do alvo é legível e útil, ou apenas ruído;
- se `F6`/`F7` colidem com algum input stock ou de outro mod.
