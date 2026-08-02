# Expansão cooperativa — 0.19.2

Correção pontual antes do teste real, mais a sincronização da documentação viva. Nenhuma
funcionalidade nova.

Escopo: **Player 1 e Player 2**. Todos os módulos continuam **desligados por padrão**.

## A divergência

Uma única cancelação do jogador chega ao plugin **duas vezes**:

```text
Interaction_PlacementRegion.Cancel
→ ClearPrefabs finalizer
   → EndOperation(PreviewCancelled)
      → ReturnToCatalog          (a sessão volta para OpeningCatalog)
      → registra o retorno da cadeia
→ CatalogCancelFinalizer          (roda depois do corpo stock)
```

O `CatalogCancelFinalizer` lia o estado **depois** do corpo stock. Nesse ponto `_operation` já era
nulo e a sessão já estava em `Browse`/`OpeningCatalog` — exatamente o que uma cancelação nova, feita
a partir do catálogo, produziria. Resultado: o segundo sinal era classificado como `CatalogClosed` e
chamava `EndSession`, fechando a sessão para a qual o jogador acabara de ser devolvido.

## A correção

**Estado pré-stock.** `CatalogCancelPrefix` roda antes do corpo e captura de onde a cancelação
partiu:

```csharp
bool cursorHeld = _operation != null && !_operation.IsStale
                  && GetObjectId(_operation.SourceRegion) == regionId;

CoopCancelOrigin origin = CoopBuilderCancelArbiter.Classify(session.Mode, cursorHeld);
```

O cursor segurado é autoritativo; o modo da sessão cobre a janela entre pedir o cursor e recebê-lo
(`WaitingForCursor`, `PositionNew`, `SelectExisting`, `MoveExisting` → `Preview`; o resto →
`Catalog`).

**Árbitro.** `CoopBuilderCancelArbiter` resolve cada sinal a partir da origem capturada **e** de o
que a cadeia daquele frame já fez:

```csharp
internal CoopCancelOutcome Resolve(CoopCancelOrigin origin, int regionId)
{
    if (HasReturned(regionId))
    {
        return CoopCancelOutcome.AlreadyReturned;
    }

    return origin == CoopCancelOrigin.Preview
        ? CoopCancelOutcome.ReturnToCatalog
        : CoopCancelOutcome.EndSession;
}
```

O teste de "já retornou" vem **primeiro** e não depende da classificação: qualquer que seja a
aparência do segundo sinal, se a mesma cadeia já devolveu aquela região ao catálogo, ele é a segunda
metade de uma única cancelação e precisa ser inerte (`CANCEL_DUPLICATE_SUPPRESSED`).

## Sequência corrigida

| Passo | Antes | Agora |
| --- | --- | --- |
| Prefix do `Cancel` | não existia | captura `origin = Preview` |
| `ClearPrefabs` | `EndOperation(PreviewCancelled)` → volta ao catálogo | idem, e registra o retorno |
| Finalizer do `Cancel` | lia o estado pós-corpo → `CatalogClosed` → **`EndSession`** | `AlreadyReturned` → **no-op**; a sessão continua |
| Cancelação seguinte, no catálogo | — | `origin = Catalog` → `CatalogClosed` → `EndSession` |

Resultado: `ClearPrefabs + Cancel` da mesma cadeia produzem **exatamente um** retorno ao catálogo,
a sessão permanece aberta e nenhum segundo catálogo é criado.

Restauração de move, tokens de timescale por menu, reservas, ownership e o caminho de confirmação
não foram tocados.

## Teste comportamental

O árbitro é lógica pura, sem dependência de Unity, então o smoke test executa a sequência real em vez
de inspecionar o código:

```text
frame N   → BeginChain
          → Classify(PositionNew, cursorHeld: true)  == Preview
          → TryRecordReturn(region)                  == true   (ClearPrefabs)
          → Resolve(Preview, region)                 == AlreadyReturned   (Cancel finalizer)
frame N+1 → BeginChain
          → Classify(Browse, cursorHeld: false)      == Catalog
          → Resolve(Catalog, region)                 == EndSession
```

Mais: cancelação de preview sem retorno prévio devolve `ReturnToCatalog`; a janela
`WaitingForCursor` não é lida como catálogo; um cursor segurado prevalece sobre o modo registrado;
cadeias não vazam entre frames e `Reset` limpa tudo. O gate textual permanece apenas como garantia
secundária.

## Documentação viva sincronizada

Vários documentos ainda descreviam o estado de 0.15.0, quando aqueles módulos de fato não existiam.
Os relatórios versionados e os resultados de runtime **não** foram reescritos.

| Documento | O que estava errado |
| --- | --- |
| `independent-prompts.md` | dizia "NÃO IMPLEMENTADO"; o módulo existe e substitui o debounce estático de 15 frames e a escrita direta no navegador |
| `coop-ping.md` | alvo apontado, seta de borda e rótulo do alvo listados como ausentes; os três existem, além do fallback à frente validado e do caminho `SKIPPED` |
| `smart-camera.md` | soft leash e teleporte listados como não implementados, com `CORRECTION_SKIPPED`; ambos agem, os indicadores desenham, e o teleporte recusa em vez de adivinhar |
| `enhanced-transitions.md` | apontava para "módulos 3 e 4, que não existem"; agora registra a ordem da fronteira e o que cada módulo libera |
| `automatic-recovery.md` | não separava publicação durável de busy hint |
| `coop-expansion-test-matrix.md` | esperava `CORRECTION_SKIPPED` e três módulos em `-EnableAll`; cabeçalho corrompido por uma edição em lote anterior, restaurado |

`docs/README.md` foi criado como índice, separando estado atual, roteiros de teste, histórico por
versão e resultados históricos de runtime.

## Pendente exclusivamente de runtime

- se cancelar um preview devolve o jogador ao catálogo sem piscar uma segunda janela;
- se uma segunda cancelação, a partir do catálogo, encerra a sessão como esperado;
- se o move cancelado volta exatamente à pose original nessa sequência.
