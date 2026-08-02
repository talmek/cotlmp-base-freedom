# Indicadores de ownership

`[Ownership Indicators]` · log `BF-OWNER` · **desligado por padrão**

Estado: **implementado, compilado, validado automaticamente, pendente de runtime.**

## Duas APIs, porque são dois tipos de alvo

| API | Alvo | Visual |
| --- | --- | --- |
| `PublishUiOwnership(target, slot, kind, module)` | roda de seguidor, seletor de plantio, catálogo de construção, menus de estação/contêiner/atribuição, overlays | badge com `RectTransform`, anexado ao canvas do próprio menu |
| `PublishWorldOwnership(target, slot, kind, module)` | estrutura sendo movida, região de posicionamento, alvo ocupado, estação ocupada | marcador em canvas overlay próprio, posicionado por `WorldToScreenPoint` |

Antes da 0.19.0 havia um único `MarkOwnership`, que tentava criar badge de UI sobre `Interaction`,
`Structure` e `PlacementRegion` — objetos que não têm `RectTransform` nem canvas. O badge
simplesmente não aparecia.

## Publicação durável

Uma publicação é um registro, não uma chamada:

```text
OwnershipPublication { target, slot, kind, module, mode (Ui/World), generation, expiresAt }
```

Os módulos **registram no início**, mantêm enquanto a ação existe e **removem no fim**
(`RemovePublication`). A cada passe (0,15 s) `ApplyPublications` reaplica todas as publicações vivas.
É isso que torna a publicação durável: o sweep não pode esconder um indicador válido só porque o
módulo não chamou de novo naquele intervalo.

Uma publicação é descartada quando o alvo morre, quando a geração de cena muda, ou — no caso do
*busy hint* — quando expira.

## Busy hint

`ShowBusyHint(target, holder, kind)` é a única publicação com prazo: 2 segundos. Serve para quando P2
tenta um objeto que P1 está usando. O ownership real da execução continua enquanto a reserva existir;
o hint é só o aviso.

## Pooling e limpeza

- um badge por instância de UI, reaproveitado: o jogo faz pooling das suas overlays, então um id que
  volta com outro dono é re-tingido, não recriado;
- os marcadores de mundo vivem num canvas próprio (`BF_OwnerWorldCanvas`, `sortingOrder` 480,
  `blocksRaycasts = false`) e são destruídos quando a publicação some — não são pooled pelo jogo;
- um marcador atrás da câmera (`screen.z <= 0`) é escondido, não desenhado espelhado na borda;
- na transição de cena, publicações, marcadores e canvas são destruídos: ids de instância são
  reciclados, então nada pode atravessar a fronteira.

## Fontes de ownership

| Fonte | Como o dono é lido |
| --- | --- |
| roda de seguidor | `IndependentFollowerInteractionController.Sessions` |
| seletor de plantio | `IndependentPlantingController.EnumerateActiveSelectors` (view somente leitura) |
| construção | publicação do próprio `CoopBuildingFeature` |
| trabalhos | publicação do próprio `CoopBaseWorkFeature` ao vincular o menu |

Nenhuma delas usa reflection sobre campos privados de outro tipo do Base Freedom.

## Recovery

`ValidateRuntimeState` conta badge sem UI viva, publicação com alvo destruído, publicação de geração
antiga, publicação expirada e marcador de mundo sem publicação. `ReleaseInvalidState` remove
exatamente isso e **preserva** publicações vivas — a recuperação nunca apaga o indicador de uma ação
que ainda está rodando.

## Paleta

P1 azul `#4DB8FF`, P2 laranja `#FF9E42` — as mesmas cores dos marcadores de ping. Sprites gerados em
runtime por `CoopMarkerVisual`; nenhum asset externo.
