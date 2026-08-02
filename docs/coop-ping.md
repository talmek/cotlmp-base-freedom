# Ping cooperativo

`[Coop Ping]` · `Coop/CoopPingFeature.cs` · log `BF-PING` · **desligado por padrão**

## Objetivo

Permitir que cada jogador marque temporariamente uma posição para o outro.

## Implementado

- um marcador vivo por jogador; um novo ping substitui o anterior daquele jogador;
- pool fixo de dois objetos pela sessão inteira, criados sob demanda no primeiro ping;
- `GameObject` de runtime com `Canvas` world-space e `CanvasGroup`; nenhum asset externo;
- `blocksRaycasts = false` e `interactable = false` — um ping nunca intercepta interação;
- fade no último segundo de vida;
- cooldown por jogador (`PingCooldownSeconds`);
- duração configurável (`PingDurationSeconds`);
- limpeza em troca de cena e quando a geração muda;
- nada é escrito no save.

## Input

`F6` (Player 1) e `F7` (Player 2), resolvidos por `LegacyKeyInput` com cache. Se
`UnityEngine.Input` não estiver disponível, as teclas simplesmente não respondem e nada mais é
afetado.

Não foi mapeado nenhum botão de gamepad livre; teclado é o fallback documentado desta build.

## Não implementado nesta build

- **Alvo apontado.** O marcador é colocado na posição do próprio jogador, não em um seguidor,
  construção ou recurso apontado. Isso depende de um contrato de seleção de alvo que ainda não foi
  mapeado no decompilado.
- **Indicador de borda** quando o ping está fora da tela.
- **Nome curto do alvo.**

## Pendente de teste real

- escala do canvas world-space (`MarkerScale = 0.02`) na resolução real;
- altura do marcador (`MarkerWorldHeight = 2.2`) em relação ao sprite do jogador;
- se `F6`/`F7` colidem com algum input stock ou de outro mod.
