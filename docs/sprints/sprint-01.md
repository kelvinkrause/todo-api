# Sprint 1 — Fundações e POST /tasks

**Estado:** fechada · **Período:** novembro a dezembro de 2026

**Objetivo:** criar tarefas através de `POST /tasks`, a gravar na base de dados e a responder `400` a pedidos inválidos.

## Casos de uso

| Caso de uso | Endpoint | Estado | Testes automáticos |
|---|---|---|---|
| [UC1 — Registar tarefa](sprint-01/uc1-register-task.md) | `POST /tasks` | feito | domínio feito; validador e caso de uso por fazer |

## Fundações entregues

- [x] `TaskItem`: `Id`, `CreatedAt`, `Title`, `Complete()`, `Reopen()` (testes verdes)
- [x] Projetos e referências (Domain, Application, Infrastructure, Api, Communication, Tests)
- [x] `TodoDbContext`, `TaskItemConfiguration`, `TaskRepository`, `UnitOfWork`
- [x] FluentMigrator: `Version0000001` e criação da base no arranque
- [x] `Todo.Exceptions` e `ApiExceptionHandler` (`400` e `500`)
- [x] Merge na `develop`

## Lições da sprint

- Nunca chamar `Task` ou `Exception` a uma classe, pasta ou namespace: colidem com `System.Threading.Tasks.Task` e `System.Exception`.
- O EF ignora propriedades sem setter: o `Id` e o `CreatedAt` precisam de configuração explícita.
- `AddAsync` só regista; é o `CommitAsync` que grava.
- Uma migração já aplicada não se edita, mesmo que a classe mude.
- `COUNT(*)` devolve sempre uma linha: comparar o valor com zero, e não usar `Any()`.
- Credenciais nunca vão para o repositório (user secrets).
- O `return true` do `IExceptionHandler` diz que a exceção foi tratada e o pipeline para.