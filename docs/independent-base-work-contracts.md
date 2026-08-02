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

| Família | Adapter | Tipos reais | Classificação | Kind | Policy |
|---|---|---|---|---|---|
| Colheita e nós de recurso | `harvest` | `Berries`, `HarvestMeat`, `FarmCropGrower`, `CollectResourceChest`, `CollectedResources`, `DigUpStump`, `MineRock`, `TreeChop`, `Fishing`, `FishingHole`, `CatchRat`, `CatchSpider`, `CatchFireFly` | ExclusiveReservation | Harvest | UntilStateExit |
| Itens soltos | `pickup` | `PickUp`, `HeartPickupBase`, `DropOffItem`, `DepositInventoryItem`, `DepositFlowers`, `KeyPiece`, `KeyPieceDungeon` | ExclusiveReservation | Harvest | EntryOnly |
| Limpeza | `cleaning` | `Poop`, `Vomit`, `DaycareClean`, `ClearToxicWaste`, `Extinguish`, `ExtinguishFollower`, `CompostBin`, `CompostBinDeadBody` | ExclusiveReservation | Maintenance | UntilStateExit |
| Devoção e oferendas | `devotion` | `CollectDevotion`, `DonationBox`, `DepositWitnessEyes` | ExclusiveReservation | Harvest | EntryOnly |
| Cuidado com seguidores | `follower-care` | `HealingBay`, `HealingStatue`, `BreakUpFight`, `FollowerInSpiderWeb`, `Bed` | ExclusiveReservation | Maintenance | UntilStateExit |
| Enterro e corpos | `burial` | `DigGrave`, `DropBody`, `DepositFollower`, `DepositFollowerPlant`, `ConsumeFollower` | ExclusiveReservation | Maintenance | UntilStateExit |
| Estações de produção | `station` | `Refinery`, `Kitchen`, `FollowerKitchen`, `Cook`, `Cauldron`, `CookedFoodSilo`, `AddFuel`, `Apothecary`, `DLCFurnace`, `DLCProximityFurnace`, `ChangeTool` | SerializedGlobal | Station | UntilMenuClose |
| Armazenamento | `container` | `Chest`, `FoodStorage`, `ChestBossRoom`, `JalalasBag` | SerializedGlobal | Container | UntilMenuClose |
| Ajuda em construção | `construction-assist` | `Builder`, `FixBridge`, `FlockadePiece`, `FlockadeMultiplePieces`, `FlockadePieceCollection` | ExclusiveReservation | Interact | EntryOnly |
| Atribuição de trabalho | `job-assignment` | `JobAssign`, `JobBoard`, `DwellingAssign`, `BackToWork`, `Daycare` | SerializedGlobal | Station | UntilMenuClose |
| Travessia | `traversal` | `BaseDoor`, `BiomeDoor`, `BaseTeleporter`, `Elevator`, `GoToScene`, `EntrySignPost` | ConcurrentLocal | Inspect | EntryOnly |
| Progressão | `progression-stock` | `AltarEvents`, `IntroKneelAltar`, `FinalBossAltar`, `BloodSacrafice`, `DeathCatRitual`, `ConfessionBooth`, `DoctrineStone`, `CrownShrine`, `CrownShrineSherpa`, `CrownStatue`, `DemonSummoner`, `BossPortal`, `DungeonPortal`, `HubBossDoor`, `FollowerSinNPC`, `BaalRescue`, `AwaitRecruit`, `FirstFreeFollower`, `LegendaryWeaponSelect`, `LegendaryWeaponPlinth` | ProgressionStock | — | caminho stock |
| **Qualquer outro tipo** | fallback | os ~180 restantes | `CanMultiplePlayersInteract == true` → ConcurrentLocal; caso contrário ExclusiveReservation | Interact | EntryOnly |

## Por que o fallback e não 280 entradas

Enumerar todos os 280 tipos produziria uma lista que envelhece a cada patch do jogo e que mente
sobre o que foi realmente verificado. O fallback usa a propriedade que o próprio jogo mantém para
exatamente esta pergunta, e falha fechado. Uma família só ganha entrada explícita quando sua
política difere do que o fallback daria — que é o caso de todas as doze acima.

Nenhum tipo permanece com estado "não analisado": ou está numa família, ou está coberto pelo
fallback com a resposta do jogo.

## Pendente de sessão real

Se alguma família classificada como `SerializedGlobal` na verdade tolera dois menus; se algum tipo
no fallback exclusivo deveria ser concorrente; e se `UntilStateExit` cobre a duração real das
animações de limpeza e enterro.
