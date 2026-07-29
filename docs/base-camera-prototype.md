# Câmera dinâmica da base — versão 0.3.1

## Diagnóstico confirmado

Os testes confirmaram:

- câmera principal: `Camera/CameraManager/Camera`;
- controlador: `CameraFollowTarget`;
- valores originais: `MinZoom = 11` e `MaxZoom = 13`;
- a centralização entre os jogadores funciona corretamente;
- o teto original de `13` não enquadra jogadores muito afastados.

O primeiro protótipo `0.3.0` apenas elevava `MaxZoom` para `34.2`. O teste visual e o log mostraram dois problemas:

- a câmera afastava demais nos extremos;
- depois de atingir `34.2`, permanecia muito distante mesmo quando os jogadores voltavam a ficar próximos.

A versão `0.3.1` substituiu o teto fixo por uma curva dinâmica. O segundo teste confirmou que a abertura e o retorno ficaram corretos, mas a separação máxima observada de `49.53` unidades ainda atingia o teto de `25` e deixava um pequeno corte nas extremidades.

Pela curva atual:

```text
13 + ((49.53 - 6) × 0.3) = 26.059
```

O teto padrão foi ajustado de `25` para `26.5`, preservando toda a curva e adicionando apenas uma pequena folga no extremo.

## Comportamento da versão 0.3.1

A câmera calcula continuamente a separação real dos jogadores.

- até a zona neutra, preserva o limite original `MaxZoom = 13`;
- acima da zona neutra, aumenta o limite proporcionalmente à separação;
- reduz o limite progressivamente quando os jogadores se aproximam;
- mantém um teto absoluto controlado;
- continua deixando o jogo calcular o ponto médio e movimentar a câmera;
- aplica o ajuste em `LateUpdate`, depois da atualização normal da câmera;
- restaura os valores originais em câmeras especiais, conversas, saída da base, desativação ou descarregamento.

Configuração padrão validada:

```text
Enabled = true
MaximumDistance = 26.5
SeparationDeadZone = 6
ZoomPerUnit = 0.3
ZoomOutSpeed = 8
ZoomInSpeed = 10
```

Exemplos aproximados:

```text
Separação efetiva 3     -> MaxZoom alvo 13
Separação efetiva 10    -> MaxZoom alvo 14.2
Separação efetiva 26    -> MaxZoom alvo 19
Separação efetiva 47    -> MaxZoom alvo 25.3
Separação efetiva 49.53 -> MaxZoom alvo 26.059
```

## Proteções

- atua somente em cenas `Base Biome*`;
- exige pelo menos dois jogadores ativos;
- não altera entrada, menus, interações ou saves;
- não escreve diretamente na posição, rotação ou FOV da câmera;
- ignora câmeras especiais e estados com `TargetCamera`, `target` ou `DisablePlayerLook` ativos;
- restaura `MinZoom` e `MaxZoom` originais quando deixa de atuar.

## Aplicar apenas o ajuste fino

A DLL `0.3.1` já aceita o novo valor. Com o jogo fechado, não é necessário recompilar para testar o teto `26.5`:

```powershell
Set-Location -LiteralPath "C:\Users\Kauay Felipe\Desktop\github-cult"

git pull

.\tools\configure-camera-prototype.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

O script substitui a seção `[Base Camera]` e cria um backup `.bak`.

## Compilar e instalar do zero

```powershell
.\tools\build-release.ps1

.\tools\install-local.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

A DLL deve carregar como:

```text
COTLMP Base Freedom 0.3.1
```

## Roteiro de validação final

1. Entre na base com um jogador.
2. Adicione o segundo jogador.
3. Mantenha os dois próximos por alguns segundos.
4. Afaste-os lentamente até os extremos opostos.
5. Confirme que os dois permanecem integralmente visíveis com pequena margem.
6. Volte lentamente ao centro.
7. Confirme que o zoom retorna progressivamente ao enquadramento original.
8. Abra e feche o menu cooperativo.
9. Feche o jogo normalmente.

## Evidências no log

```text
[BF-CAMERA] DYNAMIC_BOUND ... originalMinZoom=11 originalMaxZoom=13
[BF-CAMERA] DYNAMIC_ZOOM players=2 spreadX=... spreadY=... targetMaxZoom=... appliedMaxZoom=... cap=26.5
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