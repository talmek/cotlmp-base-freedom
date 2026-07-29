# Planting confirmation prewarm — 0.5.4 and fast hide — 0.5.5

## Evidência anterior

Na validação `0.5.2`, a primeira confirmação simultânea apresentou:

- callback de confirmação: `1083.083 ms`;
- frame completo: `1085.401 ms`.

A diferença de aproximadamente dois milissegundos excluiu o layout e o navegador como origem principal da pausa.

## Pipeline confirmado pelas fontes focais

O callback de `FarmPlot` executa:

1. cria um `InventoryItem` e chama `Init`;
2. adiciona o item a `ToDeposit`;
3. reproduz o áudio de material;
4. chama `ResourceCustomTarget.Create`;
5. remove exatamente uma semente por `Inventory.ChangeItemQuantity`;
6. atualiza `UpdateCropImage` e `UpdateWatered`;
7. inicia a ocultação do seletor.

`ResourceCustomTarget.Create` contém uma inicialização síncrona sob demanda:

```text
if (resourceCustomTargetPrefab == null)
    Resources.Load("Prefabs/Resources/ResourceCustomTarget")

ObjectPool.Spawn(resourceCustomTargetPrefab, parent)
```

## Prewarm 0.5.4

`PlantingResourcePrewarmController`:

1. resolve `ResourceCustomTarget` por reflexão;
2. verifica `resourceCustomTargetPrefab`;
3. carrega antecipadamente o prefab original;
4. grava o prefab no mesmo campo estático usado pelo jogo;
5. chama `ResourceCustomTarget.CreatePool(2)`;
6. preserva integralmente o callback original.

O prewarm foi bem-sucedido:

```text
PREFAB_READY durationMs=5.146
POOL_READY size=2 durationMs=7.307
```

Durante a confirmação:

```text
ResourceCustomTarget.Create seed=1.101 ms
ResourceCustomTarget.Create fertiliser=0.100 ms
```

Portanto, o carregamento e o pool foram antecipados corretamente, mas não eram a origem da travada restante.

## Gargalo confirmado

O profiler isolou o fechamento animado:

```text
UIMenuBase.Hide seed=1066.913 ms
UIMenuBase.Hide fertiliser=558.120 ms
```

Inventário, áudio, recurso e atualização visual somaram poucos milissegundos. O vídeo também posiciona a pausa no momento em que o seletor desaparece.

## Fast hide 0.5.5

`IndependentPlantingFastHideController` altera somente o argumento existente de `UIMenuBase.Hide(bool)`:

- quando dois owners possuem seletores de plantio/fertilizante, os dois seletores são marcados como parte da sessão concorrente;
- quando qualquer um deles chama `Hide(false)`, o argumento passa para `true`;
- o método original continua executando callbacks, restauração de estado e destruição;
- somente a animação DOTween de saída é ignorada;
- a elegibilidade é removida no fechamento ou destruição;
- menus não relacionados e sessões que nunca tiveram dois owners mantêm o comportamento original.

Logs esperados:

```text
[BF-PLANT-HIDE] STARTED mode=immediate-for-two-owner-session
[BF-PLANT-HIDE] FORCE_IMMEDIATE ... reason=selector-belonged-to-two-owner-session
```

O profiler permanece ativo para comparar diretamente a nova duração de `UIMenuBase.Hide` com os valores anteriores.
