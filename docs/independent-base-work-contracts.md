# Trabalhos independentes — inventário de contratos

Fonte: `analysis-local/decompiled/Assembly-CSharp`. A versão instalada expõe **280** subclasses
concretas de `Interaction`, todas com `OnInteract(StateMachine state)`.

## Contrato base

```csharp
public abstract class Interaction : BaseMonoBehaviour
{
    public virtual bool CanMultiplePlayersInteract => false;   // resposta do próprio jogo
    public bool SwitchMainPlayerOnInteract = true;
    public bool InputOnlyFromInteractingPlayer = true;
    public string Label { get; }
    public StateMachine state;
    public virtual void OnInteract(StateMachine state)
}
```

Ponto de entrada por jogador: `Interactor.Interact(Interaction)` — já mapeado, é onde tanto
`CoopPromptFeature` quanto `CoopBaseWorkFeature` se conectam.

## Classificação

`CanMultiplePlayersInteract` é virtual e retorna `false` por padrão. É por isso que o fallback do
registry trata um tipo desconhecido como **exclusivo**, não concorrente: seguir o padrão do jogo é
a escolha fail-closed.

Colunas novas na 0.19.0: **estado esperado** (`ExpectedStateNames`), **janela** de observação e
**síncrono** (`MayCompleteSynchronously`). Uma regra genérica não serve para todas as famílias:
`Interaction_TreeChop` e `Interaction_MineRock` nunca escrevem `CURRENT_STATE`, `Interaction_Berries`
escreve `Idle`, `Interaction_Poop` estaciona em `CustomAnimation` e `Interaction_DigGrave` em
`CustomAction`.

| Família | Adapter | Tipos reais | Classificação | Kind | Policy | Estado esperado | Janela | Síncrono |
|---|---|---|---|---|---|---|---|---|
| Colheita e nós de recurso | `harvest` | `Berries`, `HarvestMeat`, `FarmCropGrower`, `CollectResourceChest`, `CollectedResources`, `DigUpStump`, `MineRock`, `TreeChop`, `Fishing`, `FishingHole`, `CatchRat`, `CatchSpider`, `CatchFireFly` | ExclusiveReservation | Harvest | UntilStateExit | qualquer | 1,0 s | sim |
| Itens soltos | `pickup` | `PickUp`, `HeartPickupBase`, `DropOffItem`, `DepositInventoryItem`, `DepositFlowers`, `KeyPiece`, `KeyPieceDungeon` | ExclusiveReservation | Harvest | EntryOnly | — | — | — |
| Limpeza | `cleaning` | `Poop`, `Vomit`, `DaycareClean`, `ClearToxicWaste`, `Extinguish`, `ExtinguishFollower`, `CompostBin`, `CompostBinDeadBody` | ExclusiveReservation | Maintenance | UntilStateExit | `CustomAnimation`, `CustomAction`, `TimedAction` | 1,5 s | não |
| Devoção e oferendas | `devotion` | `CollectDevotion`, `DonationBox`, `DepositWitnessEyes` | ExclusiveReservation | Harvest | EntryOnly | — | — | — |
| Cuidado com seguidores | `follower-care` | `HealingBay`, `HealingStatue`, `BreakUpFight`, `FollowerInSpiderWeb`, `Bed` | ExclusiveReservation | Maintenance | UntilStateExit | qualquer | 1,5 s | não |
| Enterro e corpos | `burial` | `DigGrave`, `DropBody`, `DepositFollower`, `DepositFollowerPlant`, `ConsumeFollower` | ExclusiveReservation | Maintenance | UntilStateExit | `CustomAction`, `CustomAnimation` | 2,0 s | não |
| Estações com menu | `station` | `Refinery`, `Kitchen`, `FollowerKitchen`, `Cauldron`, `DLCFurnace`, `DLCProximityFurnace` | SerializedGlobal | Station | UntilMenuClose | — | 2,0 s | não |
| Estações sem menu | `station-direct` | `Cook`, `Apothecary`, `CookedFoodSilo`, `ChangeTool` | ExclusiveReservation | Station | EntryOnly | — | — | sim |
| Armazenamento | `container` | `Chest`, `FoodStorage`, `ChestBossRoom`, `JalalasBag` | ExclusiveReservation | Container | EntryOnly | — | — | sim |
| Seletor de itens | `item-selector` | `SiloSeeder`, `SiloFertilizer`, `Toolshed`, `RanchTrough`, `AddFuel`, `FarmPlotSign` | ExclusiveReservation | Container | **UntilCallback** | — | 2,0 s | não |
| Ajuda em construção | `construction-assist` | `Builder`, `FixBridge`, `FlockadePiece`, `FlockadeMultiplePieces`, `FlockadePieceCollection` | ExclusiveReservation | Interact | EntryOnly | — | — | — |
| Atribuição de trabalho | `job-assignment` | `JobAssign`, `JobBoard`, `DwellingAssign`, `Daycare` | SerializedGlobal | Station | UntilMenuClose | — | 2,0 s | não |
| Voltar ao trabalho | `recall-to-work` | `BackToWork` | ExclusiveReservation | Interact | EntryOnly | — | — | sim |
| Travessia | `traversal` | `BaseDoor`, `BiomeDoor`, `BaseTeleporter`, `Elevator`, `GoToScene`, `EntrySignPost` | ConcurrentLocal | Inspect | EntryOnly | — | — | — |
| Progressão | `progression-stock` | `AltarEvents`, `IntroKneelAltar`, `FinalBossAltar`, `BloodSacrafice`, `DeathCatRitual`, `ConfessionBooth`, `DoctrineStone`, `CrownShrine`, `CrownShrineSherpa`, `CrownStatue`, `DemonSummoner`, `BossPortal`, `DungeonPortal`, `HubBossDoor`, `FollowerSinNPC`, `BaalRescue`, `AwaitRecruit`, `FirstFreeFollower`, `LegendaryWeaponSelect`, `LegendaryWeaponPlinth` | ProgressionStock | — | caminho stock |
| **Qualquer outro tipo** | fallback | os ~180 restantes | `CanMultiplePlayersInteract == true` → ConcurrentLocal; caso contrário ExclusiveReservation | Interact | EntryOnly |

## Correções da 0.19.0 apuradas no decompilado

Estas famílias estavam classificadas por analogia de nome na 0.18.0 e foram corrigidas contra o
código real:

| Tipo | O que o código faz | Consequência |
| --- | --- | --- |
| `Interaction_Cook`, `Interaction_Apothecary` | `StartCoroutine(CookFood())`, nenhum menu | saiu de `station`; não segura mais a superfície |
| `Interaction_CookedFoodSilo` | entrega um item de `structure.Inventory` | idem |
| `Interaction_ChangeTool` | só escreve `Inventory.CURRENT_WEAPON` | idem; nem chama `base.OnInteract` |
| `Interaction_Chest`, `Interaction_ChestBossRoom` | coroutine de recompensa, nenhum `UIMenuBase` | `container` deixou de ser `SerializedGlobal` |
| `Interaction_FoodStorage` | display próprio no mundo, nenhum menu | idem |
| `Interaction_SiloSeeder`, `_SiloFertilizer`, `_Toolshed`, `_RanchTrough`, `_AddFuel`, `_FarmPlotSign` | `UIManager.ShowItemSelector(playerFarming, …)` | família nova `item-selector`, **por jogador** |
| `Interaction_BackToWork` | manda o seguidor de volta ao trabalho, nenhum menu | família nova `recall-to-work` |
| `Interaction_JobAssign`, `_DwellingAssign` | ativam `CanvasMenuList.JobAssignMenu` / `.DwellingAssignMenu`, que derivam de `BaseMonoBehaviour` | resolvidos fora de `UIMenuBase.ActiveMenus` |

## Publisher real de `UntilCallback`

```csharp
public class UIItemSelectorOverlayController : UIMenuBase
{
    public static List<UIItemSelectorOverlayController> SelectorOverlays;  // vários, por jogador
    public PlayerFarming playerFarming;                                     // dono da instância
    public Action<InventoryItem.ITEM_TYPE> OnItemChosen;
    private bool _didCancel;
    protected override void OnHideCompleted()                               // aresta terminal
    {
        if (_didCancel) OnCancel?.Invoke();
        Destroy(gameObject);
    }
}
```

O patch de postfix em `OnHideCompleted` é o publisher: localiza a execução pela instância de menu
(sem varrer a tabela por frame) e a fecha, marcando `CallbackWasCancellation` a partir de
`_didCancel`. Se esse contrato não existir na build instalada, a policy **degrada** para
`UntilMenuClose` e o log registra `CALLBACK_PUBLISHER_MISSING` — nunca fica esperando o timeout.

Como o overlay carrega o próprio `playerFarming`, ele é vinculado **ao jogador que o abriu**: a
execução de P2 nunca captura o overlay de P1.

## Resolução de menu por delta

O prefix de `Interactor.Interact` tira um snapshot dos ids dos menus daquela superfície já abertos.
Só um menu **ausente** do snapshot pode ser vinculado. Isso substitui "o menu ativo mais recente cujo
nome combina", que erra justamente quando os dois jogadores têm a mesma família aberta.

Conjuntos concretos por superfície:

| Superfície | Controllers |
| --- | --- |
| `StationMenu` | `UIRefineryMenuController`, `UIKitchenMenuController`, `UICookingFireMenuController`, `UIFollowerKitchenMenuController`, `UIRecipeConfirmationOverlayController`, `UICookingMinigameOverlayController` |
| `ContainerMenu` | `UIItemSelectorOverlayController` |
| `JobAssignmentMenu` | `UIJobBoardMenuController`, `UIDaycareMenu`, `UIFollowerSelectMenuController`, mais os legados `JobAssignMenu` e `DwellingAssignMenu` via `CanvasMenuList` |
| `BuildCatalog` | `UIBuildMenuController` |

O fallback por fragmento só age quando nenhum tipo exato bate, ainda exige delta de snapshot, e é
registrado uma única vez (`MENU_CONTRACT_FALLBACK`).

## Por que o fallback e não 280 entradas

Enumerar todos os 280 tipos produziria uma lista que envelhece a cada patch do jogo e que mente
sobre o que foi realmente verificado. O fallback usa a propriedade que o próprio jogo mantém para
exatamente esta pergunta, e falha fechado. Uma família só ganha entrada explícita quando sua
política difere do que o fallback daria — que é o caso de todas as doze acima.

Nenhum tipo permanece com estado "não analisado": ou está numa família, ou está coberto pelo
fallback com a resposta do jogo.

## Pendente de sessão real

Se alguma família classificada como `SerializedGlobal` na verdade tolera dois menus; se algum tipo
no fallback exclusivo deveria ser concorrente; se as janelas de observação declaradas cobrem a
duração real das animações de limpeza e enterro em hardware lento; e se o overlay do seletor de
itens realmente aceita duas instâncias visíveis ao mesmo tempo.
