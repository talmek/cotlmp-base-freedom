# Índice da documentação

Versão do código: **0.19.10**. A documentação histórica da expansão cobre até 0.19.3; não implica validação em jogo da versão atual. Esta pasta descreve o código do HEAD.

Os documentos abaixo estão em três grupos. Os do primeiro grupo são **vivos** — descrevem o código
como ele está agora e são atualizados junto com ele. Os demais são **históricos** e não são
reescritos: registram o que foi decidido, medido ou validado na época.

Vocabulário usado nos documentos vivos: *implementado*, *compilado*, *validado automaticamente*,
*pendente de runtime*. Nenhum módulo da expansão cooperativa foi validado em sessão real com dois
jogadores.

## Estado atual / canônico

### Módulos principais

| Documento | Módulo | Estado |
| --- | --- | --- |
| [independent-follower-interactions-design.md](independent-follower-interactions-design.md) | Interações com seguidores | implementado |
| [independent-planting-final.md](independent-planting-final.md) | Plantio independente | implementado |
| [base-camera-prototype.md](base-camera-prototype.md) | Câmera compartilhada dinâmica | implementado |

### Expansão cooperativa

| Documento | Módulo | Estado |
| --- | --- | --- |
| [independent-prompts.md](independent-prompts.md) | Prompts independentes | implementado, pendente de runtime |
| [ownership-indicators.md](ownership-indicators.md) | Indicadores de ownership | implementado, pendente de runtime |
| [independent-base-work.md](independent-base-work.md) | Trabalhos independentes | implementado, pendente de runtime |
| [independent-base-work-contracts.md](independent-base-work-contracts.md) | Inventário de famílias e contratos | referência |
| [coop-building.md](coop-building.md) | Construção cooperativa | implementado, pendente de runtime |
| [coop-building-contracts.md](coop-building-contracts.md) | Contratos stock da construção | referência |
| [coop-ping.md](coop-ping.md) | Ping cooperativo | implementado, pendente de runtime |
| [smart-camera.md](smart-camera.md) | Câmera cooperativa | implementado, pendente de runtime |
| [automatic-recovery.md](automatic-recovery.md) | Recuperação automática | implementado, pendente de runtime |
| [enhanced-transitions.md](enhanced-transitions.md) | Transições de área | parcial |

### Engenharia e ambiente

| Documento | Assunto |
| --- | --- |
| [bootstrap-guide.md](bootstrap-guide.md) | Build, instalação e primeiros passos |
| [local-references.md](local-references.md) | Dependências locais não versionadas |
| [test-environment.md](test-environment.md) | Ambiente de teste |
| [game-analysis-workflow.md](game-analysis-workflow.md) | Fluxo de engenharia reversa |
| [game-knowledge-target-map.md](game-knowledge-target-map.md) | Mapa de alvos no decompilado |
| [focused-interaction-recorder.md](focused-interaction-recorder.md) | Gravador focado de interações |
| [runtime-camera-diagnostics.md](runtime-camera-diagnostics.md) | Diagnóstico de câmera em runtime |

## Roteiros de teste atuais

| Documento | Uso |
| --- | --- |
| [coop-expansion-test-matrix.md](coop-expansion-test-matrix.md) | Matriz de teste com dois jogadores para toda a expansão |
| [independent-follower-interactions-validation.md](independent-follower-interactions-validation.md) | Roteiro das interações com seguidores |
| [independent-planting-validation.md](independent-planting-validation.md) | Roteiro do plantio |
| [coop-expansion-implementation-worklog.md](coop-expansion-implementation-worklog.md) | Worklog corrente da expansão |

## Histórico por versão

Relatórios de sprint. Preservados como estão.

| Documento | Versão |
| --- | --- |
| [coop-expansion-0.19.2.md](coop-expansion-0.19.2.md) | 0.19.2 — cancelamento unificado e sincronização dos docs |
| [coop-expansion-0.19.1.md](coop-expansion-0.19.1.md) | 0.19.1 — seis correções de atribuição de sinal |
| [coop-expansion-0.19.0.md](coop-expansion-0.19.0.md) | 0.19.0 — doze divergências da 0.18.0 |
| [coop-expansion-0.17.0.md](coop-expansion-0.17.0.md) | 0.17.0 |
| [coop-expansion-0.16.0.md](coop-expansion-0.16.0.md) | 0.16.0 |
| [coop-expansion-0.15.0.md](coop-expansion-0.15.0.md) | 0.15.0 |
| [base-freedom-hardening-0.14.0.md](base-freedom-hardening-0.14.0.md) | 0.14.0 — endurecimento de lifecycle |
| [planting-independence-analysis.md](planting-independence-analysis.md) | análise do plantio |
| [planting-confirmation-prewarm.md](planting-confirmation-prewarm.md) | prewarm de confirmação |
| [interaction-diagnostic-findings-0.4.3.md](interaction-diagnostic-findings-0.4.3.md) | 0.4.3 |
| [follower-interaction-scope-matrix-0.8.0.md](follower-interaction-scope-matrix-0.8.0.md) | 0.8.0 |

## Resultados históricos de runtime

Sessões reais executadas na época, com os números medidos. Não são reescritos.

**Interações com seguidores:**
[0.8.0](follower-interaction-validation-result-0.8.0.md) ·
[0.8.1](follower-interaction-validation-result-0.8.1.md) ·
[0.8.2](follower-interaction-validation-result-0.8.2.md) ·
[0.9.0](follower-interaction-validation-result-0.9.0.md) ·
[0.9.1](follower-interaction-validation-result-0.9.1.md) ·
[0.9.2](follower-interaction-validation-result-0.9.2.md) ·
[0.10.0](follower-interaction-validation-result-0.10.0.md) ·
[0.10.1](follower-interaction-validation-result-0.10.1.md) ·
[0.11.0](follower-interaction-validation-result-0.11.0.md) ·
[0.11.1](follower-interaction-validation-result-0.11.1.md) ·
[0.12.0](follower-interaction-validation-result-0.12.0.md) ·
[0.12.1](follower-interaction-validation-result-0.12.1.md)

**Plantio:**
[0.5.1](independent-planting-validation-result-0.5.1.md) ·
[0.5.2](independent-planting-validation-result-0.5.2.md) ·
[0.5.4](independent-planting-validation-result-0.5.4.md)
