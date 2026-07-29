# Protótipo de câmera dinâmica da base — versão 0.3.0

## Diagnóstico confirmado

O teste da versão `0.2.1` confirmou o comportamento real da câmera:

- a câmera principal da base é `Camera/CameraManager/Camera`;
- o componente responsável é `CameraFollowTarget`;
- os limites originais observados são `MinZoom = 11` e `MaxZoom = 13`;
- com os dois jogadores próximos, a distância da câmera fica aproximadamente entre `11.2` e `11.6`;
- com separações próximas de `48–51` unidades, a distância fica travada em `13`;
- a câmera continua centralizando corretamente o ponto médio dos jogadores;
- portanto, o primeiro gargalo é o teto `MaxZoom = 13`, não a centralização.

O mesmo teste confirmou a atribuição de entradas:

- `Player0`: teclado, mouse e um controle;
- `Player1`: segundo controle;
- `Player2` e `Player3`: sem dispositivos;
- a opção de teclado/mouse permanece com `inputLock = true`;
- a terceira opção de gamepad permanece inativa e com `inputLock = true` sem um terceiro controle.

A tentativa de usar teclado/mouse como terceiro jogador não criou um terceiro personagem e não gerou erro do Base Freedom.

## Escopo do protótipo

A versão `0.3.0` não substitui a câmera nem escreve diretamente na posição dela.

Quando todas as condições abaixo são verdadeiras:

1. `Base Camera.Enabled = true`;
2. a cena ativa começa com `Base Biome`;
3. existem pelo menos dois jogadores ativos;
4. o componente `CameraFollowTarget` foi localizado;

ela altera somente os campos:

```text
MinZoom
MaxZoom
```

Com os valores padrão:

```text
MinimumZoom = 1.0
MaximumZoom = 2.4
ZoomMargin = 3.0
```

O resultado esperado sobre os valores observados é:

```text
MinZoom: 11 × 1.0 = 11
MaxZoom: 13 × 2.4 + 3 = 34.2
```

O jogo continua responsável por:

- calcular o centro entre os jogadores;
- decidir quanto afastar a câmera;
- suavizar o movimento;
- aplicar limites de cena e transições.

O plugin apenas aumenta o teto permitido.

## Proteções

- o protótipo fica desligado por padrão;
- atua somente na base;
- exige pelo menos dois jogadores ativos;
- restaura os valores originais ao desativar a configuração;
- restaura os valores originais ao sair da base;
- restaura os valores originais ao descarregar o plugin;
- não altera entradas, menus, interações ou saves;
- registra aplicação e restauração no canal `[BF-CAMERA]`.

## Atualizar a branch

Com o jogo fechado:

```powershell
Set-Location -LiteralPath "C:\Users\Kauay Felipe\Desktop\github-cult"

git fetch origin
git switch agent/base-camera-prototype
git pull
```

## Compilar e instalar

```powershell
.\tools\build-release.ps1

.\tools\install-local.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

A DLL deve carregar como:

```text
COTLMP Base Freedom 0.3.0
```

## Ativar o protótipo

O jogo já foi executado anteriormente e o arquivo de configuração existe. Ative usando:

```powershell
.\tools\configure-camera-prototype.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

Os valores aplicados serão:

```text
Enabled = true
MinimumZoom = 1
MaximumZoom = 2.4
ZoomMargin = 3
```

Para desativar sem remover a DLL:

```powershell
.\tools\configure-camera-prototype.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false
```

## Roteiro de teste

1. Abra o jogo e carregue o mesmo save.
2. Entre na base com apenas o jogador principal e aguarde 10 segundos.
3. Adicione o segundo jogador.
4. Confirme visualmente se a câmera permanece normal enquanto os dois estão próximos.
5. Afaste os jogadores lentamente em direções opostas.
6. Repita até aproximadamente os mesmos extremos do teste anterior.
7. Observe se a câmera ultrapassa o limite anterior e mantém os dois visíveis.
8. Volte os dois ao centro e verifique se o zoom retorna suavemente.
9. Abra e feche o menu cooperativo para verificar se não há alteração de comportamento.
10. Encerre o jogo normalmente.

## Evidências esperadas no log

Ao adicionar o segundo jogador:

```text
[BF-CAMERA] PROTOTYPE_BOUND ... originalMinZoom=11 originalMaxZoom=13
[BF-CAMERA] PROTOTYPE_APPLIED players=2 minZoom=11 maxZoom=34.2 ...
```

Durante os snapshots, `CameraFollowTarget` deverá mostrar:

```text
MaxZoom=34.2
```

Quando o segundo jogador for removido, o recurso for desativado ou o plugin for descarregado:

```text
[BF-CAMERA] PROTOTYPE_RESTORED ... minZoom=11 maxZoom=13
```

## Exportar o resultado

```powershell
.\tools\export-runtime-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

Envie o arquivo:

```text
diagnostics-local\runtime-camera-diagnostics-latest.txt
```

O próximo ajuste será feito com base na distância máxima realmente alcançada e no enquadramento visual observado.
