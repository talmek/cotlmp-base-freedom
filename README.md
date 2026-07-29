# COTLMP Base Freedom

Plugin complementar para o mod COTLMP do Cult of the Lamb.

## Objetivo inicial

Melhorar a experiência cooperativa de três e quatro jogadores, especialmente:

- câmera dinâmica na base;
- visão geral configurável;
- ações independentes por jogador;
- interações simultâneas;
- bloqueios por objeto;
- suporte a menus e atividades sem congelar todos os jogadores;
- diagnóstico detalhado de câmera, controles e interações.

## Estado atual

A primeira etapa entrega apenas a infraestrutura segura do plugin:

- entrada BepInEx;
- aplicação de patches Harmony;
- configuração inicial;
- validação das assemblies carregadas;
- scripts para preparar referências, compilar e instalar localmente.

A câmera dinâmica permanece desativada até que o carregamento seja validado no jogo.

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
