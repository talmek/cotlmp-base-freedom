# COTLMP Base Freedom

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

## Estado atual

Versão 0.14.0. Todas as funcionalidades vêm **desligadas por padrão** e são habilitadas em
`BepInEx/config/com.kauay.cotlmp.basefreedom.cfg`.

Consulte [`docs/base-freedom-hardening-0.14.0.md`](docs/base-freedom-hardening-0.14.0.md) para o
estado de validação mais recente.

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

Esses arquivos devem permanecer em `references-local`, que está ignorada pelo Git.

## Estrutura

- `src`: código-fonte do plugin;
- `tools`: scripts de build, instalação e diagnóstico;
- `docs`: arquitetura, testes e engenharia reversa;
- `references-local`: dependências locais não versionadas;
- `diagnostics-local`: logs e diagnósticos não versionados.
