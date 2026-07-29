# Planting confirmation prewarm — 0.5.4

## Evidência medida

Na validação `0.5.2`, a primeira confirmação simultânea apresentou:

- callback de confirmação: `1083.083 ms`;
- frame completo: `1085.401 ms`.

A diferença de aproximadamente dois milissegundos exclui o layout e o navegador como origem principal da pausa.

## Pipeline confirmado pelas fontes focais

O callback de `FarmPlot` executa:

1. cria um `InventoryItem` e chama `Init`;
2. adiciona o item a `ToDeposit`;
3. reproduz `event:/material/footstep_sand`;
4. chama `ResourceCustomTarget.Create`;
5. remove exatamente uma semente por `Inventory.ChangeItemQuantity`;
6. atualiza `UpdateCropImage` e `UpdateWatered`;
7. o seletor inicia a ocultação.

`InventoryItem.Init` somente atribui tipo e quantidade.

`Structures_FarmerPlot.PlantSeed` somente deposita o item, zera o estágio de crescimento e calcula a quantidade futura de colheitas.

`Inventory.ChangeItemQuantity` altera a quantidade, verifica itens zerados e dispara os eventos globais de inventário.

## Candidato de primeira utilização

`ResourceCustomTarget.Create` contém uma inicialização síncrona sob demanda:

```text
if (resourceCustomTargetPrefab == null)
    Resources.Load("Prefabs/Resources/ResourceCustomTarget")

ObjectPool.Spawn(resourceCustomTargetPrefab, parent)
```

Depois disso, a mesma chamada ainda:

- inicializa o componente visual do recurso;
- configura o tween;
- cria o efeito visual bloqueado;
- entrega o callback `FarmPlot.PlantSeed` para execução quando o recurso chega ao terreno.

O `Resources.Load` ocorre somente enquanto o campo estático está nulo. Isso é compatível com uma pausa concentrada na primeira utilização do recurso durante a sessão.

## Mitigação 0.5.4

`PlantingResourcePrewarmController` é executado durante a inicialização do Base Freedom quando `Independent Planting` está habilitado.

Ele:

1. resolve `ResourceCustomTarget` por reflexão;
2. verifica `resourceCustomTargetPrefab`;
3. carrega antecipadamente `Prefabs/Resources/ResourceCustomTarget`;
4. grava o prefab no mesmo campo estático usado pelo jogo;
5. chama `ResourceCustomTarget.CreatePool(2)` para preparar duas utilizações simultâneas;
6. registra separadamente o tempo do carregamento e da criação do pool.

A rotina original de confirmação não é substituída. Escolha, consumo, destino, animação e callback continuam sendo executados pelo jogo.

## Fallback

- falha ao localizar o tipo ou campo: carregamento original sob demanda;
- falha em `Resources.Load`: carregamento original sob demanda;
- falha ao criar o pool: o prefab já carregado permanece disponível e somente o pool continua sob demanda;
- feature desabilitada: nenhum prewarm é executado.

## Logs esperados

```text
[BF-PLANT-PREWARM] PREFAB_READY ... durationMs=...
[BF-PLANT-PREWARM] POOL_READY size=2 durationMs=...
```

Fallback parcial:

```text
[BF-PLANT-PREWARM] POOL_PREPARE_FAILED ... fallback=prefab-only
```

O profiler `0.5.3` foi mantido na `0.5.4` para medir `ResourceCustomTarget.Create`, inventário, áudio, atualização visual, plantio e ocultação durante a confirmação.
