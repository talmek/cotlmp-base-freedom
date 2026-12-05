# COTLMP Base Freedom

Plugin complementar independente em C# para o ecossistema de mods multiplayer local de Cult of the Lamb. O objetivo é melhorar a câmera na base e a autonomia dos jogadores em atividades cooperativas.

[English](README.md)

## Estado atual

A branch principal contém a versão **0.6.0**, com validações locais registradas. Não existe release binária publicada. As expansões 0.14.0 e 0.19.3 RC permanecem em PRs abertos; não fazem parte desta versão e a expansão não foi validada em sessão real de dois jogadores. Suporte a três e quatro jogadores é um objetivo, não uma capacidade comprovada. O plugin não implementa multiplayer online.

## Funcionalidades da 0.6.0

- Zoom progressivo na base conforme a distância entre jogadores, com restauração dos limites originais.
- Seletores independentes de sementes e fertilizante para dois jogadores, navegação e layout separados, preservando os callbacks e consumo de inventário originais.
- Diagnóstico de runtime e gravador focal opcionais.
- Ferramentas locais de compilação, instalação e análise de metadados.

Câmera, plantio e diagnósticos ficam desligados por padrão. Pode ocorrer uma pausa compartilhada na confirmação do plantio; consulte [a validação e limitação conhecida](docs/independent-planting-final.md). Os resultados históricos não garantem compatibilidade com versões recentes do jogo e mods.

## Compilar e instalar

No Windows, use uma instalação legítima do jogo, BepInEx e COTLMP compatíveis, PowerShell e SDK .NET (8 ou compatível). Faça backup dos saves e feche o jogo. Na raiz do repositório:

```powershell
$GamePath = "C:\Games\Cult of the Lamb"
.\tools\setup-references.ps1 -GamePath $GamePath
.\tools\build-release.ps1
.\tools\install-local.ps1 -GamePath $GamePath
```

Ajuste o caminho à sua instalação. Verifique o log do BepInEx e habilite os recursos desejados individualmente na configuração do plugin. Para remover, feche o jogo e exclua apenas a pasta `BepInEx/plugins/COTLMP.BaseFreedom` da instalação.

## Desenvolvimento

Consulte [bootstrap](docs/bootstrap-guide.md), [câmera](docs/base-camera-prototype.md) e [plantio](docs/independent-planting-final.md). Relate problemas com as versões do jogo, BepInEx e COTLMP, quantidade de jogadores e passos de reprodução, sem compartilhar informações pessoais.

DLLs de terceiros, assets, saves, fontes decompiladas, metadados gerados e diagnósticos brutos permanecem locais. Este é um projeto independente e não oficial; o jogo e os mods de terceiros pertencem aos respectivos titulares.

**Publicação:** licença do código e revisão do histórico ainda pendentes. Este README não concede licença open source.
