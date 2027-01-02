# Sprint 2 · UC3 — Alterar tarefa

**Estado:** por fazer · **Branch:** `feature/update-task`

> **Esboço.** Detalhar completamente (respostas, regras, critérios, peças) antes de começar.

**Endpoint:** `PUT /tasks/{id}`, com corpo `{ "title": "...", "description": "..." }`.

**Respostas previstas:** `204` · `400` (validação) · `404` (id inexistente ou que não é Guid).

## Checklist

- [ ] Escrever a especificação completa e os pedidos do `.http` antes do código
- [ ] `RequestUpdateTaskJson` (valores iniciais `string.Empty`)
- [ ] `UpdateTaskValidator`
- [ ] `IUpdateTaskUseCase`: validar (`400`) → carregar com tracking (`404`) → alterar → `CommitAsync`
- [ ] Controller `PUT` com `204`, `400` e `404`
- [ ] `.http`: título novo (204), título vazio (400), id inexistente (404)
- [ ] Na base: `Title` e `Description` mudaram e `CreatedAt` **não**

## Testes automáticos (a escrever com o caso de uso)

| Alvo | Cenários |
|---|---|
| `UpdateTaskValidator` | título vazio, só espaços, válido |
| `UpdateTaskUseCase` | validação falha → nada é alterado nem gravado |
| `UpdateTaskUseCase` | `null` → `NotFoundException` |
| `UpdateTaskUseCase` | válido → `Title` e `Description` mudam, `CreatedAt` não, e o `CommitAsync` é chamado uma vez |

## Decisões em aberto

- **Partilhar ou duplicar as regras do validador** de registo e de alteração? Com as constantes de limite na entidade (D04), a duplicação fica pequena.
- **Como alterar a entidade:** pelas propriedades (`Title` e `Description` têm `set` com validação) ou por um método de domínio (`Update(title, description)`). Um método deixa a entidade controlar a alteração como um todo.