# Bootstrap do plugin

## Caminhos deste ambiente

```text
Jogo:  C:\Games\Instalados\Cult of the Lamb
Saves: C:\Users\Kauay Felipe\AppData\LocalLow\Massive Monster
```

Os scripts deste projeto não acessam nem alteram a pasta de saves. Eles copiam referências do jogo para `references-local` e instalam somente `COTLMP.BaseFreedom.dll` em `BepInEx\plugins\COTLMP.BaseFreedom`.

## Pré-requisitos

- Cult of the Lamb fechado;
- BepInEx e COTLMP funcionando;
- backup recente de `C:\Users\Kauay Felipe\AppData\LocalLow\Massive Monster`;
- PowerShell 7 ou Windows PowerShell 5.1;
- SDK do .NET compatível com `netstandard2.1`;
- repositório clonado localmente.

## 1. Atualizar a branch

```powershell
Set-Location -LiteralPath "C:\Users\Kauay Felipe\Desktop\github-cult"

git fetch origin
git switch agent/bootstrap-plugin-infrastructure
git pull
```

## 2. Confirmar a instalação

```powershell
$GamePath = "C:\Games\Instalados\Cult of the Lamb"

Test-Path -LiteralPath "$GamePath\Cult Of The Lamb.exe"
Test-Path -LiteralPath "$GamePath\Cult Of The Lamb_Data\Managed"
Test-Path -LiteralPath "$GamePath\BepInEx\core"
Test-Path -LiteralPath "$GamePath\BepInEx\plugins"
```

Os quatro comandos devem retornar `True`.

## 3. Preparar referências locais

```powershell
.\tools\setup-references.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

O script copia apenas as DLLs necessárias para `references-local`, que permanece ignorada pelo Git.

## 4. Compilar

```powershell
.\tools\build-release.ps1
```

Saída esperada:

```text
artifacts\Release\COTLMP.BaseFreedom.dll
```

## 5. Instalar localmente

```powershell
.\tools\install-local.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

Como a compilação já foi executada no passo anterior, não é necessário usar `-Build` aqui.

Arquivo instalado:

```text
C:\Games\Instalados\Cult of the Lamb\BepInEx\plugins\COTLMP.BaseFreedom\COTLMP.BaseFreedom.dll
```

## 6. Validar no jogo

Abra o jogo, chegue ao menu principal e feche-o normalmente. Depois execute:

```powershell
Select-String `
  -LiteralPath "C:\Games\Instalados\Cult of the Lamb\BepInEx\LogOutput.log" `
  -Pattern "Base Freedom|COTLMP"
```

Mensagens esperadas:

```text
Carregando COTLMP Base Freedom v0.1.0.
Assemblies COTLMP detectadas: ...
COTLMP Base Freedom carregado com sucesso.
```

Nesta primeira etapa, a câmera dinâmica permanece desativada. O objetivo é validar carregamento, referências, configuração e convivência com o COTLMP antes de adicionar patches de gameplay.

## Reversão imediata

Com o jogo fechado:

```powershell
Remove-Item `
  -LiteralPath "C:\Games\Instalados\Cult of the Lamb\BepInEx\plugins\COTLMP.BaseFreedom" `
  -Recurse `
  -Force
```

Isso remove somente nosso plugin e não toca no COTLMP nem nos saves.

## Diagnóstico inicial

Em caso de falha, registre:

- saída completa de `setup-references.ps1`;
- saída completa de `build-release.ps1`;
- resultado do comando `Select-String` acima;
- versão do jogo;
- versão do BepInEx;
- nomes das DLLs COTLMP instaladas.
