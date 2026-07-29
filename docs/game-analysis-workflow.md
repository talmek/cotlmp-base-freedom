# Fluxo de análise do jogo em segundo plano

## Objetivo

Reduzir a necessidade de abrir e fechar o jogo durante o desenvolvimento de interações independentes.

A infraestrutura possui três camadas:

1. **Índice de metadados**: lê assemblies sem carregar o jogo e exporta nomes de tipos, métodos, campos, herança, hashes e categorias.
2. **Decompilação local opcional**: cria uma cópia consultável apenas em `analysis-local/decompiled`, ignorada pelo Git.
3. **Gravador de interações**: observa transições de objetos, menus, câmera e estados durante uma única sessão de testes, sem modificar gameplay.

## Segurança de arquivos

Permanecem apenas no computador:

- `references-local`;
- `analysis-local`;
- `diagnostics-local`;
- DLLs, decompilação, logs brutos e saves.

Podem ser versionados após revisão:

- `game-knowledge/generated/targeted-index.json`;
- `game-knowledge/generated/targeted-index.md`.

Esses relatórios contêm somente metadados; não contêm corpos de métodos ou código decompilado.

## Preparação completa

Com o jogo fechado:

```powershell
Set-Location -LiteralPath "C:\Users\Kauay Felipe\Desktop\github-cult"

git fetch origin
git switch agent/game-knowledge-infrastructure
git pull

.\tools\prepare-game-analysis.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

A preparação:

- atualiza referências locais;
- gera o Game Knowledge Pack;
- instala `ilspycmd` localmente e tenta decompilar as assemblies em pasta ignorada;
- compila e instala `COTLMP Base Freedom 0.4.0`;
- ativa o Interaction Recorder.

A decompilação é opcional e não bloqueia o restante do processo. Para ignorá-la:

```powershell
.\tools\prepare-game-analysis.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -IncludeLocalDecompilation $false
```

## Sessão única de runtime

Na mesma execução do jogo:

1. entrar na base com dois jogadores;
2. abrir o plantio com o jogador 1;
3. abrir o plantio com o jogador 2 enquanto o primeiro menu está ativo;
4. confirmar e cancelar sementes com ambos;
5. conversar com um seguidor;
6. executar bênção;
7. executar leitura de pensamentos;
8. tentar movimentar e interagir com o outro jogador durante cada ação;
9. fechar o jogo normalmente.

## Exportação

```powershell
.\tools\export-interaction-diagnostics.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb"
```

Arquivo gerado:

```text
diagnostics-local\interaction-session-latest.txt
```

O log registra somente objetos correspondentes aos termos configurados, incluindo transições `OBJECT_ADDED`, `OBJECT_CHANGED` e `OBJECT_REMOVED`.

## Publicar o conhecimento sanitizado

Revise os dois arquivos em `game-knowledge/generated`. Depois:

```powershell
git add game-knowledge/generated
git commit -m "docs: add generated game knowledge index"
git push
```

Nunca execute `git add -f` sobre `references-local`, `analysis-local` ou `diagnostics-local`.

## Desativar o gravador

```powershell
.\tools\configure-interaction-recorder.ps1 `
  -GamePath "C:\Games\Instalados\Cult of the Lamb" `
  -Enabled $false
```
