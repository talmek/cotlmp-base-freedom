# Resultado do checkpoint 0.9.2

## Ambiente confirmado

O teste foi executado com:

- `COTLMP Base Freedom v0.9.2`;
- `Independent Follower Interactions = true`;
- duas rodas locais abertas para owners e seguidores distintos;
- layout local e câmera compartilhada ativos.

## Resultado observado

A 0.9.2 manteve os avanços anteriores:

- duas sessões independentes foram criadas;
- as duas rodas foram posicionadas separadamente;
- cada `MMButton` foi encontrado e recebeu o `PlayerFarming` da própria sessão;
- não houve `BLOCK_SECOND_FOLLOWER`, `MULTIPLEX_FAILED` ou exceção do Base Freedom.

Os marcadores confirmaram:

```text
[BF-FOLLOWER-CONCURRENCY] MULTIPLEX_ENTER owners=2
[BF-FOLLOWER-OWNER] OWNER_BOUND ... PlayerPrefab(Clone)
[BF-FOLLOWER-OWNER] OWNER_BOUND ... COOP PLAYER1
```

Apesar disso, o controle do Player 2 continuou movimentando as duas rodas.

## Causa consolidada

`OWNER_BOUND` confirmava apenas a escrita dos campos de owner. A arquitetura ainda executava o único `UINavigatorNew.Update` duas vezes por frame, restaurando snapshots diferentes do mesmo navegador global.

O `UINavigatorNew`, sua seleção atual e seus eventos de confirmação são singletons. Reexecutar esse método não cria dois canais de input realmente independentes e permite que o mesmo estado de controle seja observado pelas duas rodas.

## Decisão técnica

A partir da 0.10.0, o replay do navegador global fica desativado quando duas rodas estão abertas.

O novo controlador segue o modelo já validado no plantio:

- lê `InputManager.UI` diretamente para cada `PlayerFarming`;
- mantém seleção, repetição de eixo e cooldown por roda;
- navega apenas entre os `MMButton` pertencentes à roda da sessão;
- confirma e cancela com a sessão originadora exposta durante o callback;
- mantém o navegador global sem selectable durante a concorrência;
- devolve a roda restante ao navegador original quando uma das duas fecha;
- suspende o input em caso de contrato ausente, sem regressar ao replay compartilhado.

Menus globais de resumo e conversa continuam serializados, liberando a outra roda antes da transição.

## Estado

O checkpoint 0.9.2 foi reprovado especificamente no isolamento do input. Câmera, criação de duas sessões e layout continuam aproveitados. A validação seguinte deve usar a 0.10.0.
