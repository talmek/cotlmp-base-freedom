# Contratos stock usados pela construção cooperativa

Fonte: `analysis-local/decompiled/Assembly-CSharp`. Todos resolvidos por nome uma única vez no
`Start` do módulo. Nenhum é descoberto por frame.

## `Interaction_PlacementRegion`

| Membro | Uso no mod | Patch |
| --- | --- | --- |
| `OnInteract(StateMachine)` | início da sessão + reserva da região | prefix + finalizer |
| `OpenBuildMenu()` (coroutine) | correlaciona cada janela com a abertura que a produziu; também é o caminho de reabertura no modo unificado | postfix + `MoveNext` |
| `PlaceBuilding(StructureBrain.TYPES)` | adquire `BuildCatalog` e registra a operação antes de `Play` | prefix + finalizer |
| `Cancel()` | cancelamento em dois níveis | prefix + finalizer |

Fluxo stock observado:

```csharp
OnInteract  -> state.CURRENT_STATE = InActive; StartCoroutine(OpenBuildMenu());
OpenBuildMenu -> UIManager.Instance.BuildMenuTemplate.Instantiate<UIBuildMenuController>();
                 menu.Show();
                 menu.OnBuildingChosen += PlaceBuilding;
                 menu.OnCancel += Cancel;
                 HUD_Manager.Instance.Hide(false, 0);
                 Time.timeScale = 0f;     // DEPOIS de Show() retornar
PlaceBuilding -> placementRegion.StructureType = t; placementRegion.Play(pos);
```

## `PlacementRegion` (singleton)

| Membro | Uso no mod |
| --- | --- |
| `static PlacementRegion Instance` | leitura do cursor pelo recovery |
| `Mode CurrentMode` | recovery: cursor ocupado sem operação cooperativa |
| `Structure CurrentStructureToMove` | recovery: estrutura desativada sem move ativo |
| `void Play(Vector3)` | colocação nova — precedida pela aquisição de `BuildCatalog` |
| `void PlayMove(Structure)` | movimentação — prefix captura a pose original e adquire o cursor |
| `IEnumerator PlaceObject()` / `PlaceObject_o()` | loop de posicionamento; os **únicos** callers de `PlayMove`. O `MoveNext` abre o escopo do dono, então o move iniciado de dentro do cursor tem owner |
| `static event BuildingEvent OnBuildingPlaced` | **confirmação** |
| `void ClearPrefabs()` | **único sinal de término**; `CurrentMode = None` e reativação |

## `UIBuildMenuController`

| Membro | Uso no mod | Patch |
| --- | --- | --- |
| `Show()` | vincula a instância à sessão, abre o token de timescale, publica ownership de UI | finalizer |
| `Hide(bool)` | fecha **apenas** o token daquele menu | prefix |

`UIMenuBase.Hide` é público e não virtual na base; aplicar patch nela instrumentaria **todos** os
menus do jogo. Por isso o patch é feito no tipo concreto.

Callers reais de `PlayMove`, ambos dentro dessas coroutines, no ramo de demolição:

```csharp
Structure hoveredStructure = GetHoveredStructure();
if ((bool)hoveredStructure && hoveredStructure.Structure_Info.CanBeMoved)
{
    ClearPrefabs();          // nosso sinal de término roda PRIMEIRO
    StopAllCoroutines();
    PlayMove(hoveredStructure);
    yield break;
}
```

Era exatamente essa ordem que fazia o move chegar sem operação cooperativa.

## Superfície global

`CoopGlobalSurface.BuildCatalog` é adquirida pela construção nova **e** pela movimentação, porque as
duas dirigem o mesmo `PlacementRegion.Instance`.

## Contratos ausentes

Se qualquer um dos membros acima não existir na build instalada:

- o módulo registra `CURSOR_UNSCOPED` / `START_FAILED` com o motivo;
- a parte correspondente mantém o caminho stock;
- nada é simulado.
