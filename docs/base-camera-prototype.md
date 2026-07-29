# Câmera dinâmica da base — versão 0.3.1

## Diagnóstico confirmado

Os testes anteriores confirmaram:

- câmera principal: `Camera/CameraManager/Camera`;
- controlador: `CameraFollowTarget`;
- valores originais: `MinZoom = 11` e `MaxZoom = 13`;
- a centralização entre os jogadores funciona corretamente;
- o teto original de `13` não enquadra jogadores muito afastados.

O primeiro protótipo `0.3.0` apenas elevava `MaxZoom` para `34.2`. O teste visual e o log mostraram dois problemas:

- a câmera afastava demais nos extremos;
- depois de atingir `34.2`, permanecia muito distante mesmo quando os jogadores voltavam a ficar próximos.

## Comportamento da versão 0.3.1

A câmera agora calcula continuamente a separação real dos jogadores.

- até a zona neutra, preserva o limite original `MaxZoom = 13`;
- acima da zona neutra, aumenta o limite proporcionalmente à separação;
- reduz o limite progressivamente quando os jogadores se aproximam;
- usa um teto absoluto menor;
- continua deixando o jogo calcular o ponto médio e movimentar a câmera;
- aplica o ajuste em `LateUpdate`, depois da atualização normal da câmera;
- restaura os valores originais em câmeras especiais, conversas, saída da base, desativação ou descarregamento.

Configuração padrão:

```text
Enabled = true
MaximumDistance = 25
SeparationDeadZone = 6
ZoomPerUnit = 0.3
ZoomOutSpeed = 8
ZoomInSpeed = 10
```

Exemplos aproximados com os dados do teste:

```text
Separação efetiva 3  -> MaxZoom alvo 13
Separação efetiva 10 -> MaxZoom alvo 14.2
Separação efetiva 26 -> MaxZoom alvo 19
Separação efetiva 47 -> MaxZoom alvo 25 (teto)
```

Isso substitui o teto fixo de `34.2` do primeiro protótipo.

## Proteções

- atua somente em cenas `Base Biome*`;
- exige pelo menos dois jogadores ativos;
- não altera entrada, menus, interações ou saves;
- não escreve diretamente na posição, rotação ou FOV da câmera;
- ignora câmeras especiais e estados com `TargetCamera`, `target` ou `DisablePlayerLook` ativos;
- restaura `MinZoom` e `MaxZoom` originais quando deixa de atuar.

## Atualizar, compilar e instalar

Com o jogo fechado:

```powershell
Set-Location -LiteralPath "C:\Users\Kauay Felipe\Desktop\github-cult"

git switch agent/base-camera-prototype
git pull

.\tools\build-release.ps1

.\tools\install-local.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

A DLL deve carregar como:

```text
COTLMP Base Freedom 0.3.1
```

## Configurar

```powershell
.\tools\configure-camera-prototype.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

O script substitui a seção antiga `[Base Camera]`, remove as chaves do protótipo `0.3.0` e cria um backup `.bak`.

Para desativar:

```powershell
.\tools\configure-camera-prototype.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false
```

## Roteiro de teste

1. Entre na base com um jogador.
2. Adicione o segundo jogador.
3. Mantenha os dois próximos por alguns segundos.
4. Afaste-os lentamente.
5. Pare em uma separação intermediária.
6. Continue até os extremos.
7. Volte lentamente ao centro.
8. Abra e feche o menu cooperativo.
9. Feche o jogo normalmente.

O comportamento esperado é um zoom contínuo, sem salto para `34.2`, com retorno gradual ao enquadramento original.

## Evidências no log

```text
[BF-CAMERA] DYNAMIC_BOUND ... originalMinZoom=11 originalMaxZoom=13
[BF-CAMERA] DYNAMIC_ZOOM players=2 spreadX=... spreadY=... targetMaxZoom=... appliedMaxZoom=...
[BF-CAMERA] DYNAMIC_RESTORED reason=... minZoom=11 maxZoom=13
```

## Exportar o resultado

```powershell
.\tools\export-runtime-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

Arquivo:

```text
diagnostics-local\runtime-camera-diagnostics-latest.txt
```
