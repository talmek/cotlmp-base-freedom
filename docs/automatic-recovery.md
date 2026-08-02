# Recuperação automática

`[Recovery]` · `Coop/BaseFreedomRecoveryController.cs` · log `BF-RECOVERY` · **desligado por padrão**

## Objetivo

Liberar estado interno do Base Freedom que ficou comprovadamente inválido, sem nunca interferir em
progressão do jogo.

## Contratos usados

| Origem | Membro | Uso |
|---|---|---|
| `IndependentFollowerInteractionController` | `Active`, `Sessions`, `FollowerLocalSession.Generation/Ended` | detectar sessão órfã |
| `NavigatorOwnershipCoordinator` | `IsBound`, `HasInvalidSelectable`, `DropInvalidSelectable` | detectar e limpar selectable inutilizável |
| `CoopInteractionReservationService` | `ReleaseAllForScene`, `ReleaseAll` | liberar reservas presas |
| `CoopBuildingFeature` | `ValidateRuntimeState`, `ReleaseInvalidState`, `ForceReleaseForManualRecovery` | invariantes de construção |
| `CoopBaseWorkFeature` | `ValidateRuntimeState`, `ReleaseInvalidState`, `ForceReleaseForManualRecovery` | invariantes de trabalhos |
| `CoopOwnershipIndicatorFeature` | `ValidateRuntimeState`, `ReleaseInvalidState` | invariantes de indicadores |
| `LegacyKeyInput` | `GetKeyDown` | hotkey manual opcional |

O controller **delega**: cada módulo valida e libera o próprio estado. Nenhum campo privado de outro
módulo é manipulado daqui, e nenhum é acessado por reflection.

Nenhum tipo do jogo é refletido diretamente por este módulo. Ele observa apenas estado do próprio
mod, que é a razão de o risco ser baixo.

## Condições detectadas

1. `StaleFollowerSession` — sessão cuja geração de cena já expirou.
2. `DestroyedSessionParticipant` — sessão com owner, follower ou interação destruídos.
3. `NavigatorOwnerInvalid` — navegador apontando para selectable destruído ou oculto.
4. `CoopBuildingInvalid` — sessão de construção com owner morto ou de geração antiga, menu morto
   ainda registrado, token de timescale sem menu, menu sem sessão, operação de placement stale,
   `BuildCatalog` ocupado sem operação, cursor stock ocupado sem operação cooperativa, ou estrutura
   desativada sem move ativo.
5. `CoopWorkInvalid` — execução stale, `UntilStateExit` sem estado observado além da janela do
   adapter, `UntilMenuClose`/`UntilCallback` sem menu além da janela, menu já fechado ainda
   associado, menu pertencente ao outro jogador, superfície de outro owner, execução sem reserva, ou
   registro de menu órfão.
6. `CoopOwnershipInvalid` — as duas camadas são validadas **separadamente**: publicação **durável**
   com alvo destruído ou de geração antiga (uma publicação durável não tem prazo, então tempo não
   entra nesse teste), *busy hint* expirado, morto ou de geração antiga, badge sem UI viva, e
   marcador de mundo sem nenhuma das duas camadas por trás.

Cada condição precisa se manter por `RecoveryInvalidStateTimeoutSeconds` (padrão 3 s). Uma condição
que se resolve sozinha é esquecida — é isso que impede tratar animação longa ou interação lenta
como travamento.

## Ordem de recuperação

referências → ownership → sessão → reservas.

**UI nunca é fechada.** Este controller não consegue provar que um menu aberto pertence ao estado
inválido, e fechar o menu errado seria pior que o sintoma.

## O que nunca é encerrado

Quest, tutorial, ritual, level-up, conversa de história, evento especial e transição em andamento.
Nenhuma escrita em save.

## Hotkey manual

`F10`, desligada por padrão (`EmergencyRecoveryHotkeyEnabled`).

Ordem: os módulos liberam o próprio estado **primeiro**, e só depois vêm a liberação geral de
superfícies e reservas — assim nada é arrancado de baixo de um registro que ainda se considera ativo.

Libera: operação de placement inválida, move não confirmado (restaurando pose, rotação e
`activeSelf`), execuções, superfícies, reservas, publicações duráveis inválidas, busy hints
expirados, tokens de timescale órfãos e selectable inutilizável.

Não faz: cancelar construção **confirmada**, restaurar prédio já confirmado, fechar menu saudável,
apagar o indicador de uma ação ainda em andamento, cancelar quest, alterar save, teleportar.

Um cursor stock ocupado sem operação cooperativa é **reportado**, não limpo: limpá-lo cancelaria um
posicionamento que o jogador pode estar concluindo. O que desbloqueia o outro jogador é a liberação
da superfície.

## Custo

Uma verificação por `RecoveryCheckIntervalSeconds` (padrão 1 s). Sem alocação: buffers
preexistentes e tabela chaveada por enum.

## Pendente de teste real

- se o timeout de 3 s é suficiente para não disparar durante uma interação legítima lenta;
- se `F10` não colide com nenhum input do jogo ou de outro mod.
