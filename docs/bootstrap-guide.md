# Bootstrap do plugin

## Pré-requisitos

- Cult of the Lamb com BepInEx e COTLMP funcionando;
- PowerShell 7 ou Windows PowerShell 5.1;
- SDK do .NET compatível com `netstandard2.1`;
- repositório clonado localmente.

## 1. Atualizar a branch

```powershell
git fetch origin
git switch agent/bootstrap-plugin-infrastructure
git pull
```

## 2. Preparar referências locais

```powershell
.\tools\setup-references.ps1 `
  -GamePath "C:\Program Files (x86)\Steam\steamapps\common\Cult of the Lamb"
```

O script copia apenas as DLLs necessárias para `references-local`, que permanece ignorada pelo Git.

## 3. Compilar

```powershell
.\tools\build-release.ps1
```

Saída esperada:

```text
artifacts\Release\COTLMP.BaseFreedom.dll
```

## 4. Instalar localmente

```powershell
.\tools\install-local.ps1 `
  -GamePath "C:\Program Files (x86)\Steam\steamapps\common\Cult of the Lamb" `
  -Build
```

## 5. Validar no jogo

Abra o jogo e confirme em `BepInEx\LogOutput.log`:

```text
Carregando COTLMP Base Freedom v0.1.0.
Assemblies COTLMP detectadas: ...
COTLMP Base Freedom carregado com sucesso.
```

Nesta primeira etapa, a câmera dinâmica permanece desativada. O objetivo é validar carregamento, referências, configuração e convivência com o COTLMP antes de adicionar patches de gameplay.

## Diagnóstico inicial

Em caso de falha, registre:

- saída completa do `build-release.ps1`;
- trecho do `LogOutput.log` desde o início do carregamento do BepInEx;
- versão do jogo;
- versão do BepInEx;
- nomes das DLLs COTLMP instaladas.
