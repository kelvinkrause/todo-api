# Sprint 2 — Gerir tarefas

**Estado:** em curso · **Início:** 14/12/2026

**Objetivo:** consultar, concluir, reabrir, alterar, listar e apagar tarefas.

> **Regra desta sprint:** cada caso de uso é detalhado, no formato do UC1, imediatamente antes de ser
> começado. Os restantes ficam como checklist até chegar a vez deles.

| Caso de uso | Endpoint | Branch | Estado |
|---|---|---|---|
| UC1 | `GET /tasks/{id}` | `feature/get-task-by-id` | em curso |
| UC2 | `POST /tasks/{id}/complete` e `/reopen` | `feature/complete-task`, `feature/reopen-task` | por fazer |
| UC3 | `PUT /tasks/{id}` | `feature/update-task` | por fazer |
| UC4 | `GET /tasks` | `feature/list-tasks` | por fazer |
| UC5 | `DELETE /tasks/{id}` | `feature/delete-task` | por fazer |

---

## UC1 — Obter tarefa por id

**Objetivo:** dado o id de uma tarefa, devolver os seus dados, sem alterar nada.

**Endpoint:** `GET /tasks/{id}`, com o `id` na rota (Guid) e sem corpo.

### Respostas

| Código | Quando | Corpo |
|---|---|---|
| `200` | a tarefa existe | `ResponseTaskJson` |
| `404` | Guid válido que não existe na base | `{ "errors": ["Task with id '...' was not found."] }` |
| `404` | valor da rota que não é Guid (`/tasks/abc`) | sem corpo (o roteamento rejeita, o caso de uso nem corre) |
| `500` | erro inesperado | `{ "errors": ["An unexpected error occurred."] }` |

Exemplo de `200`:

```json
{
  "id": "3f2c1a40-8d5e-4c1b-9a7e-1b2c3d4e5f60",
  "title": "Estudar .NET",
  "description": "Rever injeção de dependência",
  "isCompleted": false,
  "createdAt": "2026-12-10T10:00:00Z",
  "completedAt": null
}
```

### Regras

- Operação só de leitura: não pode haver nenhum `INSERT`, `UPDATE` ou `DELETE`.
- Id inexistente → `NotFoundException` na Application → `404` no handler.
- Datas em UTC.

### Fluxo

Controller → `IGetTaskByIdUseCase` → `ITaskReadOnlyRepository.GetByIdAsync` (`AsNoTracking`) → mapeia para `ResponseTaskJson`.
Se o repositório devolver `null`, o caso de uso lança `NotFoundException`.

### Critérios de aceitação

1. **Dado** uma tarefa criada pelo `POST`, **quando** faço `GET` com o seu id, **então** recebo `200` e os campos coincidem com os da resposta do `POST`.
2. **Dado** um Guid que não existe, **quando** faço `GET`, **então** recebo `404` com uma única mensagem em `errors`.
3. **Dado** o valor `abc` no lugar do id, **então** recebo `404` sem corpo.
4. **Dado** uma tarefa concluída (depois do UC2), **então** `isCompleted` é `true` e `completedAt` vem preenchido.
5. O pedido não grava nada na base de dados.

### Testes

- `.http`: critérios 1, 2 e 3.
- Unidade (`GetTaskByIdUseCase` com repositório falso): repositório devolve `null` → lança `NotFoundException`; devolve tarefa → todos os campos do DTO coincidem.
- Integração (mais tarde): critérios 1 a 3 a atravessar a API inteira.

### Peças

| Camada | Peça | Estado |
|---|---|---|
| Communication | `ResponseTaskJson` | feito |
| Domain | `ITaskReadOnlyRepository` | feito |
| Application | `IGetTaskByIdUseCase`, `GetTaskByIdUseCase` | feito |
| Exceptions | `NotFoundException` | feito |
| Infrastructure | `TaskRepository.GetByIdAsync` (`AsNoTracking`) | feito |
| Api | caso `404` no handler | feito |
| Api | `GET {id:guid}` no controller | feito |
| Api | `CreatedAtAction` no `POST` (corrige o `Location` vazio) | feito |

### Fora de âmbito

Autenticação, cache e tarefas apagadas.

### Decisões

- Mensagem do `404` em texto solto, até haver `ResourceMessage`.
- DTO próprio (`ResponseTaskJson`), separado do `ResponseRegisteredTaskJson`.

### Para fechar

- [X] Controller `GET {id:guid}` com `ProducesResponseType` 200 e 404
- [X] `POST` passa a devolver `CreatedAtAction`
- [X] `.http`: id existente (200), id inexistente (404), `abc` (404), `POST` e ver o `Location`
- [X] Pull request e merge

## Lições

- O `CreatedAtAction` aponta para o **nome de um método da mesma classe**. Um nome errado compila, e só falha em execução com "No route matches the supplied values", **depois** de a tarefa já ter sido gravada.
- `{id:guid}` faz o roteamento rejeitar valores que não são Guid: o `404` sem corpo nem chega ao caso de uso.
- Um `404` **sem** `errors` no corpo quer dizer que o pedido não chegou ao caso de uso. Um `404` **com** `errors` quer dizer que chegou e a tarefa não existe.
- `?? throw new NotFoundException(...)` transforma "não encontrado" em `404`. Sem ele, o `null` rebentava com `NullReferenceException` e o cliente via um `500`.
- Um objeto carregado com `AsNoTracking()` não é vigiado pelo EF: alterá-lo e chamar `CommitAsync` não grava nada, e não dá erro.
- No `.http`, `# @name` dá um nome a um pedido, para ler a resposta dele noutro (`{{nome.response.body.$.id}}`).

---

## UC2 — Concluir e reabrir

**Resposta:** `204` · `404` · `409` (já concluída / não está concluída)

> Antes de começar: escrever a especificação completa, no formato do UC1.

- [ ] `ITaskUpdateOnlyRepository.GetByIdAsync` no Domain: carrega **com tracking** (sem `AsNoTracking`)
- [ ] Implementar no `TaskRepository` e registar
- [ ] `ConflictException` e caso `409` no handler
- [ ] `ICompleteTaskUseCase`: carregar (`404`) → `task.Complete()` → `CommitAsync` (traduzir a `InvalidOperationException` do domínio para `ConflictException`)
- [ ] `IReopenTaskUseCase`: o mesmo fluxo com `task.Reopen()`
- [ ] Controller com `ProducesResponseType` 204, 404 e 409
- [ ] `.http`: complete (204), complete de novo (409), reopen (204), reopen de novo (409), id inexistente (404)
- [ ] Na base: `CompletedAt` preenchido e depois `NULL` (se ficar sempre `NULL`, o repositório carregou sem tracking)

---

## UC3 — `PUT /tasks/{id}`

**Corpo:** `{ "title": "...", "description": "..." }` · **Resposta:** `204` · `400` · `404`

- [ ] `RequestUpdateTaskJson` (valores iniciais `string.Empty`)
- [ ] `UpdateTaskValidator`: mesmas regras do registo (decidir: partilhar ou duplicar por agora)
- [ ] `IUpdateTaskUseCase`: validar (`400`) → carregar com tracking (`404`) → alterar → `CommitAsync`
- [ ] Controller `PUT` com 204, 400 e 404
- [ ] `.http`: título novo (204), título vazio (400), id inexistente (404)
- [ ] Na base: `Title` e `Description` mudaram e `CreatedAt` **não**

---

## UC4 — `GET /tasks?completed=true|false`

**Resposta:** `200` com a lista (lista vazia também é `200`, não `404`)

**Risco assumido:** sem paginação, devolve todas as linhas. Aceitável com poucas tarefas; paginação está no backlog.

- [ ] `ITaskReadOnlyRepository.GetAllAsync(bool? completed, CancellationToken)`
- [ ] Filtro: `true` → `CompletedAt != null`; `false` → `CompletedAt == null`; sem parâmetro → todas
- [ ] Ordenar por `CreatedAt` decrescente
- [ ] `ResponseTasksJson` com DTO resumido (`id`, `title`, `isCompleted`)
- [ ] `IGetAllTasksUseCase`, controller e registo
- [ ] `.http`: sem filtro, `completed=true`, `completed=false`, base sem tarefas

---

## UC5 — `DELETE /tasks/{id}`

**Resposta:** `204` · `404`

**Decisões em aberto:**

- Apagar duas vezes o mesmo id devolve `404` ou `204`? (`204` torna a operação idempotente: o resultado final é o mesmo.)
- Hard delete (decidido) ou soft delete? O soft delete exigiria uma coluna nova e a `Version0000002`.

- [ ] `ITaskWriteOnlyRepository.Delete(TaskItem task)`
- [ ] `IDeleteTaskUseCase`: carregar com tracking (`404`) → apagar → `CommitAsync`
- [ ] Controller `DELETE` com 204 e 404
- [ ] `.http`: apagar (204), apagar de novo, `GET` depois de apagar (404)

---

## Lições da sprint

> Preencher no fim de cada caso de uso.