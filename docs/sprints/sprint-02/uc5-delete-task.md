# Sprint 2 · UC5 — Apagar tarefa

**Estado:** por fazer · **Branch:** `feature/delete-task`

> **Esboço.** Detalhar completamente antes de começar.

**Endpoint:** `DELETE /tasks/{id}`

**Respostas previstas:** `204` · `404`.

## Decisões em aberto

- Apagar duas vezes o mesmo id devolve `404` ou `204`? (`204` torna a operação idempotente: o resultado final é o mesmo.)
- Hard delete (decidido por agora) ou soft delete? O soft delete exigiria uma coluna nova e a `Version0000002`.

## Checklist

- [ ] Escrever a especificação completa e os pedidos do `.http` antes do código
- [ ] `ITaskWriteOnlyRepository.Delete(TaskItem task)`
- [ ] `IDeleteTaskUseCase`: carregar com tracking (`404`) → apagar → `CommitAsync`
- [ ] Controller `DELETE` com `204` e `404`
- [ ] `.http`: apagar (204), apagar de novo, `GET` depois de apagar (404)

## Testes automáticos (a escrever com o caso de uso)

| Alvo | Cenários |
|---|---|
| `DeleteTaskUseCase` | `null` → `NotFoundException`, e nada é apagado |
| `DeleteTaskUseCase` | tarefa existe → é removida e o `CommitAsync` é chamado uma vez |