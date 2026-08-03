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

**Comando principal: segurar o botão de balido (`Bleat`) no próprio controle.**

O jogo já roteia toda ação de gameplay por jogador através do Rewired:

```csharp
public static RewiredGameplayInputSource Gameplay { get; }   // InputManager
public bool GetBleatButtonDown(PlayerFarming playerFarming = null);
public bool GetBleatButtonHeld(PlayerFarming playerFarming = null);
```

Passar o `PlayerFarming` faz a leitura ir por `playerFarming.rewiredPlayer`, então **P1 e P2 são
distinguidos pelo binding do próprio jogo** — sem teclado, sem adivinhar slot, e um remapeamento
feito nas opções do jogo é respeitado automaticamente.

Por que o balido:

- já existe e já é por jogador em qualquer controle;
- **pressão curta continua balindo normalmente** — só a pressão longa (`PingHoldSeconds`, padrão
  0,45 s) coloca o ping, então nenhuma ação stock é perdida;
- o efeito stock é um emote inofensivo, e o balido junto com o marcador lê bem como "ei, olha ali";
- não colide com ataque, esquiva, interagir, cura, relíquia nem menu.

Contexto: a contagem da pressão só começa com o jogador em movimento livre
(`CoopPlayerContracts.IsInFreeMovementState`). Dentro de menu, diálogo, esquiva, ritual ou cutscene
o ping não dispara. Uma pressão coloca no máximo um ping.

Configuração (`[Coop Ping]`):

| Chave | Padrão | O que faz |
| --- | --- | --- |
| `PingControllerAction` | `Bleat` | miolo do par `Get<X>ButtonDown`/`Get<X>ButtonHeld`. Alternativas seguras: `TrackQuest`, `Relic` |
| `PingHoldSeconds` | `0.45` | tempo de pressão longa |
| `PingKeyboardFallbackEnabled` | `true` | mantém `F6`/`F7` como atalho de diagnóstico |
| `PingKeyPlayer1` / `PingKeyPlayer2` | `F6` / `F7` | teclas do fallback |

Se a ação configurada não existir na build instalada, o log registra `CONTROLLER_UNAVAILABLE` com o
motivo e o módulo passa a depender só do fallback de teclado.

`F6`/`F7` continuam existindo, mas como diagnóstico — não como comando principal.

## Pendente de runtime

- escala e altura do marcador na resolução real;
- se a seta de borda aponta para onde o jogador espera em zooms extremos;
- se o rótulo do alvo é legível e útil, ou apenas ruído;
- se a pressão longa do balido não atrapalha quem balida com frequência;
- se `PingHoldSeconds` = 0,45 s é confortável nos dois controles;
- se `F6`/`F7` colidem com algum input stock ou de outro mod.
