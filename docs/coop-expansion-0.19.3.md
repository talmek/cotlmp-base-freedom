# Expansão cooperativa — 0.19.3

Primeira sprint com **evidência de runtime real** (dois controles). Três defeitos confirmados por
comparação com e sem a DLL, mais uma correção de ferramenta.

Fontes: `diagnostics-local/runtime-0.19.2-falhou.txt`,
`diagnostics-local/LogOutput-0.19.2-falhou.log`.

## 1. Travadas periódicas

Causa raiz, na ordem em que pesam:

| Local | O que fazia | Frequência |
| --- | --- | --- |
| `CoopPlayerRegistry.Rebind` | `Resources.FindObjectsOfTypeAll(PlayerFarming)` — varredura do grafo inteiro de objetos carregados, assets inclusos | **a cada 0,5 s enquanto qualquer slot estivesse desvinculado** |
| `FollowerInteractionRuntimeState.TryKeepSessionAlive` | `GetProperty("ClosingSince")` + `GetField("<ClosingSince>k__BackingField")` | por frame, por interação em execução |
| `FollowerInteractionRuntimeState.HasLocalSession` | `GetProperty("Count")` + `Convert.ToInt32` (boxing) | por frame — é lido do patch em `CameraFollowTarget.LateUpdate` |
| `FollowerInteractionRuntimeState.StackContainsTypeFragment` | `new StackTrace(...).GetFrames()` + `GetMethod()` por frame | a cada `PlayerFarming.ResetMainPlayer` |
| `FollowerInteractionRuntimeController.Tick` | `_executingInteractions.ToArray()` | por frame durante um comando |
| `FollowerGlobalModalOwnershipController.FindActiveSummaryMenu` | `Resources.FindObjectsOfTypeAll<Component>()` | a cada 30 ticks, enquanto o resumo estivesse aberto |

O log confirma a janela do primeiro item: `EXPANSION_STARTED ... players=0` aparece muito antes de
`PLAYERS_BOUND ... generation=6`. Todo esse intervalo — menu principal e carregamento — rodou uma
varredura completa duas vezes por segundo.

Correções:

- o registry lê `PlayerFarming.players`, a lista que o próprio jogo mantém (é o que
  `GameManager.OnConversationNew` itera). A varredura sobrou apenas como fallback para uma build sem
  esse contrato, e com orçamento de 20 tentativas;
- toda a reflexão sobre `IndependentFollowerInteractionController` — um tipo **do próprio Base
  Freedom** — virou acesso tipado. Isso também remove uma violação da regra do projeto contra
  reflection entre classes próprias;
- o `StackTrace` virou `FollowerCommandScope`, um marcador `[ThreadStatic]` por profundidade aberto
  no prefix do comando e fechado no finalizer;
- o `Tick` usa buffer reaproveitado;
- a varredura do menu de resumo tem teto (`MaximumSummaryCaptureAttempts`).

## 2. Diálogo stock fixando a câmera e bloqueando P2

A 0.19.2 só neutralizava `MMConversation.isPlaying` em volta de `CameraFollowTarget.LateUpdate`.
Isso esconde um sintoma; não impede nada do que realmente acontece:

```csharp
public void OnConversationNew(bool SetPlayerInactive, bool SnapLetterBox, bool showLetterBox, PlayerFarming playerFarming)
{
    ResetCachedCameraTargets();
    CameraSetConversationMode(toggle: true);
    CacheCameraTargets();
    RemoveAllFromCamera();                       // os DOIS jogadores saem da câmera
    if (SetPlayerInactive && playerFarming != null)
    {
        foreach (PlayerFarming player in PlayerFarming.players)
        {
            player.SetInactive();                // TODOS congelados, não só o iniciador
        }
        FreezeAllies();
    }
    ...HUD_Manager.Hide / LetterBox.Show / dither...
}
```

E `OnConversationNext` faz `RemoveAllFromCamera(); AddToCamera(Speaker)` — é o que prende a câmera
ao seguidor.

`FollowerConversationBoundaryPatch` é a fronteira real. Enquanto existe uma conversa **local**:

- só o dono recebe `SetInactive()`;
- `OnConversationNext`, `RemoveAllFromCamera` e `CameraSetConversationMode(true)` são pulados, então
  a câmera compartilhada continua enquadrando os dois;
- letterbox, HUD hide e dither não são aplicados;
- `OnConversationEnd` restaura o estado sem desfazer um modo de câmera que nunca foi ligado.

Sem sessão local — quest, tutorial, level-up, ritual, sequência roteirizada — todos esses prefixes
retornam `true` e o corpo stock roda intacto.

## 3. Dois catálogos no mesmo Build sign

O log mostra um único `SESSION_BEGIN owner=P2 region=Interaction_PlacementRegion:Build sign#1222570`.
`_sessions` era indexado por `regionId` e a região era reservada com
`CoopReservationKind.PlaceBuilding` até o menu fechar, então o segundo jogador batia em `REGION_BUSY`.

Redesenho:

- `BuilderSessionKey(regionId, slot)` — uma sessão por jogador **por** região;
- a reserva exclusiva do Build sign foi **removida**. O sign é só um ponto de entrada; a janela é
  instanciada por interação;
- `_menuToSession` mapeia instância de menu → chave de sessão, então fechar um catálogo não toca o
  outro;
- `BuilderMenuScope`, aberto nos patches de `UIBuildMenuController.ChosenBuilding` e
  `OnCancelButtonInput`, diz **qual** janela chamou de volta. Sem isso os dois catálogos chamariam o
  mesmo `Interaction_PlacementRegion` sem owner distinguível;
- com duas sessões na mesma região e nenhum escopo de menu, a chamada cai no stock e registra
  `CALLBACK_OWNER_AMBIGUOUS` — nunca adivinha;
- o árbitro de cancelamento passou a ser chaveado por sessão, então a cancelação de um jogador não
  suprime a do outro no mesmo frame;
- o cursor singleton continua sendo a **única** coisa serializada, em `Play`/`PlayMove`, via
  `CoopGlobalSurface.BuildCatalog`. Custo, validação, commit e save seguem stock.

## 4. `-DisableAll`

`tools/configure-coop-expansion.ps1` só conhecia os módulos da expansão, então `-DisableAll` deixava
plantio e interações com seguidores ligados. Os dois módulos core agora têm switch próprio
(`-IndependentPlanting`, `-IndependentFollowerInteractions`) e entram em `-DisableAll`. `-EnableAll`
continua sem tocá-los: eles não fazem parte da expansão experimental.

## Pendente exclusivamente de runtime

- se as travadas realmente desaparecem em sessão longa;
- se P2 continua andando e interagindo durante um diálogo local de P1, e se a câmera segue os dois;
- se dois catálogos no mesmo Build sign abrem, navegam, confirmam e cancelam de forma independente;
- se o retorno ao catálogo após cancelar o preview devolve o input ao dono certo.
