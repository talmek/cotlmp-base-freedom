# Diagnóstico de câmera, jogadores e entradas

Esta etapa registra somente informações em `BepInEx\LogOutput.log`. Nenhum valor de câmera, interação, entrada, cena ou save é modificado.

## Resultado do primeiro levantamento

A versão `0.2.0` confirmou:

- câmera principal da base em `Camera/CameraManager/Camera`;
- câmera perspectiva com `CameraFollowTarget` e FOV fixo em 60;
- jogador principal em `Room/CustomTransform/PlayerPrefab(Clone)`;
- segundo jogador em `Room/CustomTransform/COOP PLAYER1`;
- centralização da câmera entre os dois jogadores, mas sem afastamento dinâmico quando eles se separam;
- nenhuma criação de terceiro jogador durante a tentativa com teclado e mouse;
- `Coop Assign Input Option (3)` permaneceu inativo durante essa tentativa.

## Escopo da versão 0.2.1

A versão `0.2.1` reduz o ruído e registra:

- inventário completo de câmeras apenas uma vez por cena;
- câmera principal e seus controladores nos snapshots seguintes;
- raízes reais dos jogadores e suas posições;
- estado das opções do menu de atribuição cooperativa;
- jogadores e controladores conhecidos pelo Rewired;
- estado refletido de `CoopManager` e dos slots do COTLMP;
- campos relacionados a alvo, distância, zoom e câmera em `CameraFollowTarget`, `CameraManager` e `CameraControls`.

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

A DLL instalada deve ser a versão `0.2.1`.

## Roteiro de teste focado

1. Abra o jogo e carregue o save normalmente.
2. Entre na base sem abrir menus e aguarde 10 segundos.
3. Adicione o segundo jogador com o controle.
4. Afaste os dois jogadores em direções opostas por aproximadamente 20 segundos.
5. Volte os dois ao centro.
6. Abra novamente o menu cooperativo.
7. Tente atribuir teclado e mouse ao terceiro slot exatamente como no teste anterior.
8. Permaneça no menu por aproximadamente 15 segundos após clicar em `Invocar bode`.
9. Feche o menu, aguarde mais 10 segundos e encerre o jogo normalmente.

Não é necessário possuir um terceiro controle nesta etapa. O objetivo é registrar por que teclado e mouse não são aceitos como terceiro dispositivo.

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

A exportação inclui os canais:

```text
[BF-DIAG]
[BF-FOCUS]
[BF-INPUT]
[BF-CAMERA]
```

`diagnostics-local` é ignorada pelo Git.

## Reversão

Com o jogo fechado:

```powershell
Remove-Item `
  -LiteralPath "C:\Games\Instalados\Cult of the Lamb\BepInEx\plugins\COTLMP.BaseFreedom" `
  -Recurse `
  -Force
```

Isso remove somente o Base Freedom.
