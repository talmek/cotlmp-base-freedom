# Game Knowledge Pack

Esta pasta recebe somente relatórios sanitizados gerados a partir dos metadados das assemblies locais.

Permitido versionar:

- nomes de assemblies, tipos, métodos e campos;
- relações de herança;
- hashes e versões para rastreabilidade;
- classificações por domínio, como plantio, seguidores, diálogo, câmera, UI e multiplayer;
- conclusões técnicas produzidas pelo projeto.

Não versionar:

- DLLs do jogo ou de terceiros;
- assets;
- código-fonte decompilado integral;
- dumps de memória;
- saves;
- logs brutos que contenham dados pessoais.

Os arquivos completos permanecem em `references-local`, `analysis-local` e `diagnostics-local`, todos ignorados pelo Git.

O gerador oficial é `tools/generate-game-knowledge.ps1`. A saída segura fica em `game-knowledge/generated` e pode ser commitada após revisão.
