# Ambiente de testes

## Caminhos locais

- Instalação do jogo: `C:\Games\Instalados\Cult of the Lamb`
- Saves: `C:\Users\Kauay Felipe\AppData\LocalLow\Massive Monster`
- Repositório local: `C:\Users\Kauay Felipe\Desktop\github-cult`
- Backup dos saves: confirmado pelo usuário antes do primeiro teste

## Jogo

- Jogo: Cult of the Lamb
- Plataforma: Steam
- Unity: 2022.3.62.7762112 (lido do `Cult Of The Lamb.exe` e do cabeçalho do BepInEx)
- Sistema operacional: Windows 11 Pro
- Arquitetura: x64

## Modding

- Mod principal: COTLMP QOL FIXES
- Versão do mod: 3.1
- Data do pacote: 2026-07-10
- BepInEx: 5.4.23.4 (confirmado no cabeçalho do `LogOutput.log`)
- Instalação gerenciada pelo Vortex (confirmado: `__folder_managed_by_vortex` em `BepInEx/config` e
  `vortex.deployment.bepinex-plugin.json` em `BepInEx/plugins`)

Plugins COTLMP implantados junto com o Base Freedom:

- `COTLMP - Multiplayer Expansion.dll`
- `COTLMP - Enemy Spawn Scaling.dll`
- `COTLMP - Room Size Scaling.dll`
- `COTLMP - Tarot Addon.dll`

O `Assembly-CSharp.dll` do jogo é pré-modificado pelo pacote, e não há assembly COTLMP separada
carregada em runtime. Por isso o aviso `No external COTLMP assembly was detected` do
`RuntimeEnvironmentValidator` é esperado neste layout e não indica falha de instalação.

O Vortex pode desimplantar esses plugins entre sessões. Se apenas o `COTLMP.BaseFreedom` estiver em
`BepInEx/plugins`, o ambiente **não** é comparável a sessões anteriores e o teste deve ser refeito
após reimplantar.

## Multiplayer

- Limite suportado pelo Base Freedom: **2 owners simultâneos** em interações com seguidores e
  seletores de plantio (`MaximumConcurrentLocalSessions = 2`)
- Controles utilizados: PREENCHER
- Steam Remote Play: PREENCHER
- Parsec: PREENCHER

## Primeira entrega

- câmera dinâmica na base;
- configuração de zoom;
- detecção dos quatro jogadores;
- logging de câmera e interações.

## Proteção dos saves

O plugin e os scripts do projeto não devem ler, escrever, copiar ou excluir conteúdo da pasta de saves. A primeira entrega instala somente uma DLL complementar em `BepInEx\plugins\COTLMP.BaseFreedom`.
