# Sprint 2 · UC4 — Listar tarefas

**Estado:** por fazer · **Branch:** `feature/list-tasks`

> **Esboço.** Detalhar completamente antes de começar.

**Endpoint:** `GET /tasks?completed=true|false`

**Resposta prevista:** `200` com a lista (lista vazia também é `200`, não `404`).

**Risco assumido:** sem paginação, devolve todas as linhas. Aceitável com poucas tarefas; a paginação está no backlog.

## Checklist

- [ ] Escrever a especificação completa e os pedidos do `.http` antes do código
- [ ] `ITaskReadOnlyRepository.GetAllAsync(bool? completed, CancellationToken)`
- [ ] Filtro: `true` → `CompletedAt != null`; `false` → `CompletedAt == null`; sem parâmetro → todas (**nunca** filtrar por `IsCompleted`, o EF não o traduz)
- [ ] Ordenar por `CreatedAt` decrescente
- [ ] `ResponseTasksJson` com DTO resumido (`id`, `title`, `isCompleted`)
- [ ] `IGetAllTasksUseCase`, controller e registo
- [ ] `.http`: sem filtro, `completed=true`, `completed=false`, base sem tarefas

## Testes automáticos (a escrever com o caso de uso)

| Alvo | Cenários |
|---|---|
| `GetAllTasksUseCase` | sem filtro devolve todas |
| `GetAllTasksUseCase` | `completed=true` só devolve concluídas; `completed=false` só pendentes |
| `GetAllTasksUseCase` | repositório vazio → lista vazia, e não exceção |

## Decisões em aberto

- Um parâmetro `completed` que não seja `true` nem `false` (por exemplo, `?completed=abc`): o ASP.NET devolve `400` sozinho, ou trata-se no caso de uso?