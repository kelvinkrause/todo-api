# Sprint 2 · UC2 — Concluir e reabrir tarefa

**Estado:** feito · **Branches:** `feature/complete-task` (cria as peças partilhadas) e `feature/reopen-task` (reutiliza-as, feita sem ajuda)

**Objetivo:** marcar uma tarefa como concluída (`complete`) ou voltar a pendente (`reopen`), mantendo a
invariante de que `IsCompleted` é verdadeira se e só se `CompletedAt` tem valor.

**Endpoints:** `POST /tasks/{id}/complete` e `POST /tasks/{id}/reopen`, com o `id` na rota (Guid) e sem corpo.

## Respostas

| Código | Quando | Corpo |
|---|---|---|
| `204` | operação feita | sem corpo |
| `404` | Guid válido que não existe na base | `{ "errors": ["Task with ID '...' not found."] }` |
| `404` | valor da rota que não é Guid (`/tasks/abc/complete`) | sem corpo (o roteamento rejeita) |
| `409` | `complete` numa tarefa já concluída | `{ "errors": ["Task with ID '...' is already completed."] }` |
| `409` | `reopen` numa tarefa que não está concluída | `{ "errors": ["Task with ID '...' is not completed and cannot be reopened."] }` |
| `500` | erro inesperado | `{ "errors": ["An unexpected error occurred."] }` |

## Regras

- `complete` só é possível numa tarefa pendente; `reopen` só numa concluída. Repetir a operação **não** é
  idempotente: devolve `409`.
- O instante de conclusão vem do `TimeProvider` da entidade, em UTC. O caso de uso nunca decide a hora.
- `Title`, `Description` e `CreatedAt` não mudam.
- Quando a operação falha por conflito, **nada é alterado**: o `CompletedAt` original mantém-se.
- O caso de uso verifica o estado (`IsCompleted`) **antes** de chamar a entidade, e lança `ConflictException`.
  A entidade continua a proteger a mesma regra (`Complete()` e `Reopen()` têm testes), ver Decisões.

## Fluxo (`complete`)

Controller → `ICompleteTaskUseCase` → `ITaskUpdateOnlyRepository.GetByIdWithTrackingAsync` (**com tracking**)
→ se `null`, `NotFoundException` (`404`) → se `IsCompleted`, `ConflictException` (`409`) → `task.Complete()`
→ `IUnitOfWork.CommitAsync` → `204`.

O fluxo do `reopen` é o mesmo, com a condição `!IsCompleted` e `task.Reopen()`.

A gravação não precisa de nenhum método `Update`: a tarefa foi carregada **com tracking**, por isso o
`TodoDbContext` (um por pedido) vê a alteração do `CompletedAt` e gera o `UPDATE` no `CommitAsync`.

## Critérios de aceitação

1. **Dado** uma tarefa pendente, **quando** faço `complete`, **então** recebo `204`, e um `GET` seguinte
   devolve `isCompleted: true` e `completedAt` preenchido. (Fecha o critério 4 do UC1.)
2. **Dado** uma tarefa já concluída, **quando** faço `complete`, **então** recebo `409`, e o `completedAt`
   continua **igual** ao da primeira conclusão.
3. **Dado** uma tarefa concluída, **quando** faço `reopen`, **então** recebo `204`, e um `GET` seguinte
   devolve `isCompleted: false` e `completedAt: null`.
4. **Dado** uma tarefa pendente, **quando** faço `reopen`, **então** recebo `409`.
5. **Dado** um Guid que não existe, **quando** faço `complete` ou `reopen`, **então** recebo `404` com uma
   mensagem em `errors`.
6. **Dado** `abc` no lugar do id, **então** recebo `404` sem corpo.
7. **Na tabela `Tasks`**, o `CompletedAt` fica realmente preenchido depois do `complete` e `NULL` depois do
   `reopen`. (Se ficar sempre `NULL` com um `204` na resposta, a tarefa foi carregada sem tracking.)

## Testes

### Manuais (`.http`)

Critérios 1 a 6, com um `GET` de prova a seguir a cada operação que muda o estado, e a confirmação do 7 na tabela.

### Automáticos

| Alvo | Cenários | Estado |
|---|---|---|
| `CompleteTaskUseCase` | repositório devolve `null` → `NotFoundException`, e o `CommitAsync` não é chamado | por fazer |
| `CompleteTaskUseCase` | tarefa já concluída → `ConflictException`, o `CompletedAt` não muda e o `CommitAsync` não é chamado | por fazer |
| `CompleteTaskUseCase` | tarefa pendente → fica concluída e o `CommitAsync` é chamado uma vez | por fazer |
| `ReopenTaskUseCase` | `null` → `NotFoundException` | por fazer |
| `ReopenTaskUseCase` | tarefa pendente → `ConflictException` e sem commit | por fazer |
| `ReopenTaskUseCase` | tarefa concluída → `CompletedAt` a `null` e o `CommitAsync` chamado uma vez | por fazer |
| Integração | critérios 1 a 6 a atravessar a API inteira | mais tarde |

## Peças

| Camada | Peça | Estado |
|---|---|---|
| Domain | `ITaskUpdateOnlyRepository` com `GetByIdWithTrackingAsync` | feito |
| Exceptions | `ConflictException` | feito |
| Infrastructure | `TaskRepository` implementa `ITaskUpdateOnlyRepository`, com o registo no `AddInfrastructure` | feito |
| Api | caso `409` no `ApiExceptionHandler` | feito |
| Application | `ICompleteTaskUseCase`, `CompleteTaskUseCase` e registo | feito |
| Application | `IReopenTaskUseCase`, `ReopenTaskUseCase` e registo | feito |
| Api | `POST {id:guid}/complete` e `POST {id:guid}/reopen` no controller | feito |

## Fora de âmbito

Concorrência (duas chamadas em simultâneo à mesma tarefa), auditoria de quem concluiu, notificações.

## Decisões

- **`204` sem corpo**, e não `200` com a tarefa atualizada. O cliente que precisar dos dados faz um `GET`.
  Alternativa rejeitada: devolver a tarefa, que duplicaria o contrato do UC1. A reavaliar se os clientes
  se queixarem do pedido extra.
- **Uma ação por `POST`** (`/complete`, `/reopen`), e não um `PUT` ou `PATCH` com `isCompleted`: o domínio
  expõe operações com regras, e o `IsCompleted` é calculado, por isso não se escreve.
- **Não idempotente:** repetir devolve `409`, coerente com a entidade, que lança exceção. Alternativa
  rejeitada: responder `204` à repetição.
- **O caso de uso verifica `IsCompleted` antes de chamar a entidade**, em vez de traduzir a
  `InvalidOperationException` da entidade. Mais legível, mas a regra fica em dois sítios: se a entidade
  mudar (por exemplo, tarefas canceladas também não se concluem), o `if` não acompanha e o cliente vê `500`
  em vez de `409` (D04). Alternativa: chamar `task.Complete()` e traduzir a exceção, à volta dessa única linha.
- **Um método de carregamento com nome próprio** (`GetByIdWithTrackingAsync`), para um só método não servir
  os dois contratos de leitura e de atualização sem ninguém reparar.
- **Duas branches**, para a segunda ser só a repetição do padrão, feita sem ajuda.

## Lições

- O contrato que carrega para alterar tem nome próprio. Com o mesmo nome do de leitura, um só método serviria os dois e o `complete` devolveria `204` sem gravar nada.
- Quem grava é o `UnitOfWork`, mas quem vigia a tarefa é o `TodoDbContext` (`Scoped`, um por pedido), partilhado pelo repositório e pelo `UnitOfWork`. Por isso não há `Update`.
- `204` só prova que o servidor aceitou: o estado prova-se com um `GET` e com a coluna na base de dados.
- Esquecer o `AddScoped` de um contrato compila, e só falha em execução ("Unable to resolve service for type").
- `= default` no `CancellationToken` tem de estar na interface **e** na classe, para os testes poderem chamar `Execute(id)`.
- `git commit --fixup` e `git rebase -i --autosquash` só se usam antes do `push`: os hashes mudam. O `reword` abre uma segunda janela para a mensagem.

## Para fechar

- [x] Critérios 1 a 7 verificados (`complete` e `reopen`)
- [x] Critério 4 do UC1 verificado
- [x] Pull requests e merge das duas branches
- [ ] Testes automáticos (branch `test/use-cases-sprint-1-2`)