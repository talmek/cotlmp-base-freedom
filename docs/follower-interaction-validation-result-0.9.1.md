# Resultado do checkpoint 0.9.1 — ownership das rodas de seguidores

## Resultado confirmado

A 0.9.1 resolveu o posicionamento visual:

- duas rodas foram criadas para owners diferentes;
- cada roda ficou próxima ao respectivo jogador;
- a separação adaptativa evitou sobreposição dos nomes;
- não houve `BLOCK_SECOND_FOLLOWER` nem `MULTIPLEX_FAILED`.

O teste também confirmou que o ownership de input ainda não estava isolado. Após a abertura da segunda roda, o controle do segundo jogador passou a movimentar e confirmar as duas rodas.

O log registrou, na mesma janela de input:

```text
COMMAND owner=COOP PLAYER1 follower=Snoopy command=WakeUp
COMMAND owner=PlayerPrefab(Clone) follower=Mya command=Surveillance
```

Isso demonstra cross-confirm, não apenas um defeito visual.

## Causa

`UINavigatorNew` mantém um único estado global. Durante o time-slicing, a 0.9.1 trocava `AllowInputOnlyFromPlayer` pela propriedade pública. Essa propriedade dispara callbacks globais de mudança de owner.

Além disso, o navegador prioriza o `playerFarming` armazenado no `IMMSelectable` atual. Os `MMButton` das duas rodas não eram reatribuídos explicitamente ao owner de sua própria sessão. Assim, a segunda atribuição podia contaminar as duas rodas e o mesmo botão pressionado era observado nos dois replays do navegador.

A segunda roda também podia entrar no multiplexador antes de seus itens estarem completamente configurados, produzindo:

```text
RESOLVE_FAILED ... configured-wheel-item-has-no-immselectable
```

Nesse intervalo, o selectable da outra roda permanecia elegível para processamento.

## Correção 0.9.2

`FollowerInteractionOwnerIsolationController` aplica quatro garantias:

1. grava o owner diretamente no campo privado do navegador, sem disparar callbacks globais por frame;
2. atribui `playerFarming` a cada `MMButton` da roda correspondente e verifica a atribuição;
3. valida que o selectable restaurado pertence à roda e ao owner atuais;
4. usa fail-closed: enquanto a roda ainda não estiver configurada, zera o selectable daquela sessão em vez de reutilizar o selectable da outra roda.

Marcadores:

```text
[BF-FOLLOWER-OWNER] STARTED
[BF-FOLLOWER-OWNER] SELECTABLE_CONTRACT
[BF-FOLLOWER-OWNER] OWNER_BOUND
```

Caso os itens ainda estejam sendo configurados:

```text
[BF-FOLLOWER-OWNER] WAIT_SELECTABLE ... behavior=input-suspended-until-wheel-configured
```

## Menus globais e diálogos

O jogo possui apenas um navegador global e uma instância global de conversa. Para evitar nova colisão quando uma interação abre `Ler a Mente`, `Ver Características` ou uma conversa global, a 0.9.2 serializa essa transição:

- a sessão que escolheu o comando continua normalmente;
- qualquer outra roda radial aberta é cancelada antes da criação do menu global;
- o outro jogador é liberado, em vez de ficar preso em uma roda sem ownership;
- callbacks, objetivo e save continuam no código original do jogo.

Marcador:

```text
[BF-FOLLOWER-OWNER] MODAL_SERIALIZED ... releasedOtherWheels=1
```

## Critérios do próximo checkpoint

- P1 movimenta somente a roda de P1;
- P2 movimenta somente a roda de P2;
- confirmar em uma roda executa somente um comando;
- cancelar uma roda não fecha a outra;
- abrir `Ler a Mente` fecha com segurança a outra roda e libera seu jogador;
- não aparecem `OWNER_BIND_FAILED`, `DIRECT_OWNER_FAILED`, `MULTIPLEX_FAILED` ou dois `COMMAND` originados do mesmo botão pressionado.
