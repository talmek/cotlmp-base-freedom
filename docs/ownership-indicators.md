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

## Duas camadas separadas

```text
_publications  targetId → OwnershipPublication   (durável, sem prazo)
_busyHints     targetId → OwnershipPublication   (temporária, 2 s)
```

Até a 0.19.0 as duas dividiam o mesmo slot. O resultado era: P1 dono → P2 tenta → o hint substituía a
publicação → o hint expirava → o dono real desaparecia junto.

Uma publicação é um registro, não uma chamada:

```text
OwnershipPublication { target, slot, kind, module, mode (Ui/World), generation, expiresAt }
```

Os módulos **registram no início**, mantêm enquanto a ação existe e **removem no fim**
(`RemovePublication`). A cada passe (0,15 s) `ApplyPublications` reaplica todas as publicações vivas.
É isso que torna a publicação durável: o sweep não pode esconder um indicador válido só porque o
módulo não chamou de novo naquele intervalo.

Uma publicação durável é descartada quando o alvo morre ou quando a geração de cena muda. Ela não
tem prazo.

## Busy hint

`ShowBusyHint(target, holder, kind)` é a camada temporária: 2 segundos. Serve para quando P2 tenta um
objeto que P1 está usando.

- durante o prazo, o hint tem **precedência visual** sobre a publicação durável;
- ao expirar, o dono durável volta a ser desenhado no mesmo passe, reaproveitando o visual;
- se não havia nada por baixo, o visual é escondido;
- `RemovePublication` remove só a durável; `ClearBusyHint` remove só o hint; destruir o alvo ou
  trocar de cena remove os dois.

O ownership real da execução continua enquanto a reserva existir; o hint é só o aviso.

## Pooling e limpeza

- um badge por instância de UI, reaproveitado: o jogo faz pooling das suas overlays, então um id que
  volta com outro dono é re-tingido, não recriado;
- **um marcador de mundo por alvo**, compartilhado pelas duas camadas: ele só é destruído quando nem
  a publicação durável nem um hint vivo nomeiam aquele alvo. Trocar de camada reconfigura o marcador
  existente;
- os marcadores vivem num canvas próprio (`BF_OwnerWorldCanvas`, `sortingOrder` 480,
  `blocksRaycasts = false`);
- um marcador atrás da câmera (`screen.z <= 0`) é escondido, não desenhado espelhado na borda;
- na transição de cena, publicações, hints, marcadores e canvas são destruídos: ids de instância são
  reciclados, então nada pode atravessar a fronteira.

## Anchors

Nada depende dos defaults do `RectTransform`:

| Elemento | `anchorMin` / `anchorMax` | `pivot` | Posição |
| --- | --- | --- | --- |
| raiz do badge | `(1,1)` | `(1,1)` | deslocamento **para dentro** do overlay |
| filhos do badge | `(0.5,0.5)` | `(0.5,0.5)` | `anchoredPosition = Vector2.zero` |
| raiz do marcador | `(0,0)` | `(0.5,0.5)` | `anchoredPosition` derivada do canvas |

O marcador converte a posição do mundo com `WorldToScreenPoint` e depois
`RectTransformUtility.ScreenPointToLocalPointInRectangle`, em vez de escrever `Rect.position`
diretamente — que ignorava qualquer canvas scaler. `ClampToCanvas` mantém o marcador inteiro dentro
da área visível, para que um alvo perto da borda não pareça ter sumido.

## Fontes de ownership

| Fonte | Como o dono é lido |
| --- | --- |
| roda de seguidor | `IndependentFollowerInteractionController.Sessions` |
| seletor de plantio | `IndependentPlantingController.EnumerateActiveSelectors` (view somente leitura) |
| construção | publicação do próprio `CoopBuildingFeature` |
| trabalhos | publicação do próprio `CoopBaseWorkFeature` ao vincular o menu |

Nenhuma delas usa reflection sobre campos privados de outro tipo do Base Freedom.

## Recovery

`ValidateRuntimeState` valida as duas camadas separadamente: badge sem UI viva, publicação durável
com alvo destruído ou de geração antiga, hint expirado ou de geração antiga, e marcador sem nenhuma
das camadas. `ReleaseInvalidState` remove exatamente isso e **preserva** publicações vivas — a
recuperação nunca apaga o indicador de uma ação que ainda está rodando.

## Paleta

P1 azul `#4DB8FF`, P2 laranja `#FF9E42` — as mesmas cores dos marcadores de ping. Sprites gerados em
runtime por `CoopMarkerVisual`; nenhum asset externo.
