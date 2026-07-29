# Diagnóstico de câmera e jogadores

Esta etapa registra somente informações em `BepInEx\LogOutput.log`. Nenhum valor de câmera, interação, cena ou save é modificado.

## Escopo

A versão `0.2.0` registra:

- mudanças da cena ativa;
- todas as câmeras runtime carregadas;
- posição, rotação, zoom, projeção, profundidade e componentes anexados a cada câmera;
- componentes e objetos candidatos a representar jogadores;
- inventário de tipos relacionados a câmera e multiplayer nas assemblies do jogo e dos mods;
- snapshots a cada 5 segundos, limitados a 36 por cena.

A opção `Base Camera.Enabled` continua `false`.

## Atualizar a branch

Com o jogo fechado:

```powershell
Set-Location -LiteralPath "C:\Users\Kauay Felipe\Desktop\github-cult"

git fetch origin
git switch agent/runtime-camera-diagnostics
git pull
```

## Compilar e instalar

```powershell
.\tools\build-release.ps1

.\tools\install-local.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

A DLL instalada deve ser a versão `0.2.0`.

## Roteiro de teste

1. Abra o jogo e aguarde alguns segundos no menu principal.
2. Carregue o save normalmente.
3. Entre na base com o multiplayer ativo.
4. Mantenha os jogadores próximos por aproximadamente 10 segundos.
5. Afaste os jogadores em direções opostas e permaneça assim por aproximadamente 20 segundos.
6. Caminhe com cada jogador separadamente por mais 20 segundos.
7. Caso seja possível, repita com três e quatro jogadores conectados.
8. Feche o jogo normalmente.

O plugin apenas observa a cena. Mesmo assim, mantenha o backup já realizado da pasta:

```text
C:\Users\Kauay Felipe\AppData\LocalLow\Massive Monster
```

## Exportar o diagnóstico

Após fechar o jogo:

```powershell
.\tools\export-runtime-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

Arquivo gerado:

```text
diagnostics-local\runtime-camera-diagnostics-latest.txt
```

`diagnostics-local` é ignorada pelo Git. O arquivo pode ser enviado para análise sem versionar logs pessoais no repositório.

## Reversão

Com o jogo fechado:

```powershell
Remove-Item `
  -LiteralPath "C:\Games\Instalados\Cult of the Lamb\BepInEx\plugins\COTLMP.BaseFreedom" `
  -Recurse `
  -Force
```

Isso remove somente o Base Freedom.
