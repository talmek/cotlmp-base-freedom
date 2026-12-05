# COTLMP Base Freedom

[English](README.md)

Plugin complementar para o mod COTLMP do Cult of the Lamb.

## Objetivo

Tornar interações cotidianas da base locais ao jogador que as iniciou, sem reescrever o jogo. O
princípio é isolar apenas ownership, input, posição visual e efeitos globais problemáticos,
preservando callbacks, animações, comandos, saves e lifecycles originais.

## Funcionalidades

**Câmera compartilhada dinâmica** (`[Base Camera]`) — ajusta o teto de zoom conforme a distância
entre os jogadores, apenas na base e com pelo menos dois jogadores ativos. O piso de zoom original
nunca é alterado, e estados especiais de câmera desativam o ajuste.

**Plantio independente** (`[Independent Planting]`) — cada jogador controla o próprio seletor de
sementes e fertilizante, com input, inventário e lifecycle stock. Os seletores ficam em faixas
laterais separadas e fechar um não fecha o outro.

**Interações independentes com seguidores** (`[Independent Follower Interactions]`) — até **dois**
jogadores podem interagir simultaneamente com seguidores diferentes. Cada roda stock recebe o input
apenas do seu dono e é posicionada perto dele.

Interfaces realmente globais (conversa, resumo do seguidor, seletor de item) têm um único dono por
vez, preservado desde quem iniciou. Quests, tutoriais, level-up, seguidores únicos, estados
amaldiçoados especiais e sequências cinematográficas continuam integralmente no fluxo original.

## Suporte oficial

**Dois jogadores locais: Player 1 e Player 2.** Não implementa multiplayer online. O projeto não implementa nem anuncia suporte para
três ou quatro jogadores.

Requer uma base multiplayer compatível já instalada (o pacote COTLMP modifica o `Assembly-CSharp`
do jogo). O Base Freedom é um plugin BepInEx **independente** dos addons opcionais — não depende
nominalmente de `Multiplayer Expansion`, `Enemy Spawn Scaling`, `Room Size Scaling` ou
`Tarot Addon`, e não os modifica.

## Expansão cooperativa (experimental)

Módulos adicionais, todos **desligados por padrão**:

| Módulo | Seção | Estado |
|---|---|---|
| Recuperação automática | `[Recovery]` | implementado, pendente de runtime |
| Ping cooperativo | `[Coop Ping]` | implementado, pendente de runtime |
| Câmera cooperativa | `[Smart Camera]` | implementado, pendente de runtime |
| Transições aprimoradas | `[Area Transitions]` | parcial |
| Indicadores de ownership | `[Ownership Indicators]` | implementado, pendente de runtime |
| Prompts independentes | `[Independent Prompts]` | implementado, pendente de runtime |
| Construção cooperativa | `[Coop Building]` | implementado, pendente de runtime |
| Trabalhos independentes | `[Independent Base Work]` | implementado, pendente de runtime |

"Pendente de runtime" significa: código concreto, compilado e coberto por testes automáticos, sem
sessão real de dois jogadores. A construção serializa o cursor singleton do jogo — não existem dois
cursores simultâneos, e isso é uma propriedade do próprio jogo.

Habilitar:

```powershell
.\tools\configure-coop-expansion.ps1 -GamePath "CAMINHO_DO_JOGO" -EnableAll
```

O script altera apenas as chaves dos módulos pedidos e faz backup antes.

**Risco experimental:** nenhum módulo da expansão foi validado em sessão real de dois jogadores. Os testes históricos de câmera, plantio e seguidores não comprovam compatibilidade desta versão.
Consulte [`docs/coop-expansion-0.19.3.md`](docs/coop-expansion-0.19.3.md) e
[`docs/coop-expansion-test-matrix.md`](docs/coop-expansion-test-matrix.md).

## Estado atual

Versão de desenvolvimento **0.19.10** (RC, sem release binária publicada). Todas as funcionalidades vêm **desligadas por padrão** e são habilitadas em
`BepInEx/config/com.kauay.cotlmp.basefreedom.cfg`.

Consulte [`docs/base-freedom-hardening-0.14.0.md`](docs/base-freedom-hardening-0.14.0.md) para o
endurecimento de lifecycle mais recente.

## Diagnóstico

`[Diagnostics]`, `[Interaction Recorder]` e `[Logging] VerboseOperationalLogging` permanecem `false`
durante o uso normal. Com eles desligados, os rastreadores pesados nem são instanciados; startup,
avisos, erros, transições de cena e resumos de sessão continuam registrados.

## Desenvolvimento local

Consulte [`docs/bootstrap-guide.md`](docs/bootstrap-guide.md).

Fluxo principal:

```powershell
.\tools\setup-references.ps1 -GamePath "CAMINHO_DO_JOGO"
.\tools\build-release.ps1
.\tools\install-local.ps1 -GamePath "CAMINHO_DO_JOGO" -Build
```

## Arquivos proprietários

Este repositório não versiona:

- DLLs do Cult of the Lamb;
- arquivos do BepInEx;
- DLLs originais do COTLMP;
- assets do jogo;
- arquivos de save;
- logs pessoais.

Referências de terceiros, fontes decompiladas, metadados gerados, saves e diagnósticos brutos devem permanecer locais e ignorados pelo Git. O plugin é independente e não oficial; os direitos do jogo e dos mods pertencem aos respectivos titulares.

## Licença

O código e a documentação originais do projeto sobre os quais os colaboradores detêm os direitos necessários estão disponíveis sob a [licença MIT](LICENSE). Cult of the Lamb, Unity, BepInEx, Harmony, COTLMP e outros componentes de terceiros mantêm suas respectivas licenças e direitos. A licença não autoriza a redistribuição de arquivos do jogo, mods ou materiais de terceiros. Obtenha as dependências separadamente de suas fontes autorizadas.

## Estrutura

- `src`: código-fonte do plugin;
- `tools`: scripts de build, instalação e diagnóstico;
- `docs`: arquitetura, testes e engenharia reversa;
- `references-local`: dependências locais não versionadas;
- `diagnostics-local`: logs e diagnósticos não versionados.
