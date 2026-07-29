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
