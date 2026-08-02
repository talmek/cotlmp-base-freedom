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
| `LegacyKeyInput` | `GetKeyDown` | hotkey manual opcional |

Nenhum tipo do jogo é refletido diretamente por este módulo. Ele observa apenas estado do próprio
mod, que é a razão de o risco ser baixo.

## Condições detectadas

1. `StaleFollowerSession` — sessão cuja geração de cena já expirou.
2. `DestroyedSessionParticipant` — sessão com owner, follower ou interação destruídos.
3. `NavigatorOwnerInvalid` — navegador apontando para selectable destruído ou oculto.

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

`F10`, desligada por padrão (`EmergencyRecoveryHotkeyEnabled`). Libera sessões inválidas, todas as
reservas e um selectable inutilizável. Não cancela quests, não altera save e não teleporta.

## Custo

Uma verificação por `RecoveryCheckIntervalSeconds` (padrão 1 s). Sem alocação: buffers
preexistentes e tabela chaveada por enum.

## Pendente de teste real

- se o timeout de 3 s é suficiente para não disparar durante uma interação legítima lenta;
- se `F10` não colide com nenhum input do jogo ou de outro mod.
