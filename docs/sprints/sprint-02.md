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

## UC2 — Concluir e reabrir tarefa

**Objetivo:** marcar uma tarefa como concluída (`complete`) ou voltar a pendente (`reopen`), mantendo a
invariante de que `IsCompleted` é verdadeira se e só se `CompletedAt` tem valor.

**Endpoints:** `POST /tasks/{id}/complete` e `POST /tasks/{id}/reopen`, com o `id` na rota (Guid) e sem corpo.

**Branches:** `feature/complete-task` (cria as peças partilhadas) e depois `feature/reopen-task`
(reutiliza-as; é a que se faz sem ajuda).

### Respostas

| Código | Quando | Corpo |
|---|---|---|
| `204` | operação feita | sem corpo |
| `404` | Guid válido que não existe na base | `{ "errors": ["Task with id '...' was not found."] }` |
| `404` | valor da rota que não é Guid (`/tasks/abc/complete`) | sem corpo (o roteamento rejeita) |
| `409` | `complete` numa tarefa já concluída | `{ "errors": ["Task is already completed."] }` |
| `409` | `reopen` numa tarefa que não está concluída | `{ "errors": ["Task is not completed."] }` |
| `500` | erro inesperado | `{ "errors": ["An unexpected error occurred."] }` |

### Regras

- `complete` só é possível numa tarefa pendente; `reopen` só numa concluída. Repetir a operação **não** é
  idempotente: devolve `409`.
- O instante de conclusão vem do `TimeProvider` da entidade, em UTC. O caso de uso nunca decide a hora.
- `Title`, `Description` e `CreatedAt` não mudam.
- Quando a operação falha por conflito, **nada é alterado**: o `CompletedAt` original mantém-se.
- As regras do estado vivem na entidade (`Complete()` e `Reopen()` já existem e têm testes). O caso de uso
  limita-se a carregar, chamar a entidade e gravar.
- A `InvalidOperationException` da entidade é traduzida para `ConflictException` **no caso de uso**, à
  volta da chamada à entidade. Nunca se mapeia globalmente no handler (ver D05).

### Fluxo (`complete`)

Controller → `ICompleteTaskUseCase` → `ITaskUpdateOnlyRepository.GetByIdAsync` (**com tracking**)
→ se `null`, `NotFoundException` (`404`) → `task.Complete()` → se lançar `InvalidOperationException`,
`ConflictException` (`409`) → `IUnitOfWork.CommitAsync` → `204`.

O fluxo do `reopen` é o mesmo, com `task.Reopen()`.

### Critérios de aceitação

1. **Dado** uma tarefa pendente, **quando** faço `complete`, **então** recebo `204`, e um `GET` seguinte
   devolve `isCompleted: true` e `completedAt` preenchido. (Fecha o critério 4 do UC1.)
2. **Dado** uma tarefa já concluída, **quando** faço `complete`, **então** recebo `409`, e o `completedAt`
   continua igual ao da primeira conclusão.
3. **Dado** uma tarefa concluída, **quando** faço `reopen`, **então** recebo `204`, e um `GET` seguinte
   devolve `isCompleted: false` e `completedAt: null`.
4. **Dado** uma tarefa pendente, **quando** faço `reopen`, **então** recebo `409`.
5. **Dado** um Guid que não existe, **quando** faço `complete` ou `reopen`, **então** recebo `404` com uma
   mensagem em `errors`.
6. **Dado** `abc` no lugar do id, **então** recebo `404` sem corpo.
7. **Na tabela `Tasks`**, o `CompletedAt` fica realmente preenchido depois do `complete` e `NULL` depois do
   `reopen`. (Se ficar sempre `NULL` com um `204` na resposta, a tarefa foi carregada sem tracking.)

### Testes

- `.http` (escrever **antes** do código): critérios 1 a 6, e a confirmação do 7 na base de dados.
- Unidade (`CompleteTaskUseCase` com um repositório falso): repositório devolve `null` → `NotFoundException`;
  devolve uma tarefa já concluída → `ConflictException`; devolve uma pendente → fica concluída e o
  `CommitAsync` é chamado.
- Integração (mais tarde): critérios 1 a 6 a atravessar a API inteira.

### Peças

| Camada | Peça | Estado |
|---|---|---|
| Domain | `ITaskUpdateOnlyRepository` com `GetByIdAsync` (com tracking) | por fazer |
| Exceptions | `ConflictException` | por fazer |
| Infrastructure | `TaskRepository` passa a implementar `ITaskUpdateOnlyRepository` e o registo | por fazer |
| Api | caso `409` no `ApiExceptionHandler` | por fazer |
| Application | `ICompleteTaskUseCase`, `CompleteTaskUseCase` e registo | por fazer |
| Api | `POST {id:guid}/complete` no controller | por fazer |
| Application | `IReopenTaskUseCase`, `ReopenTaskUseCase` e registo (branch `reopen-task`) | por fazer |
| Api | `POST {id:guid}/reopen` no controller (branch `reopen-task`) | por fazer |

### Fora de âmbito

Concorrência (duas chamadas em simultâneo à mesma tarefa), auditoria de quem concluiu, notificações.

### Decisões

- **`204` sem corpo**, e não `200` com a tarefa atualizada. O cliente que precisar dos dados faz um `GET`.
  Alternativa rejeitada: devolver a tarefa, que duplicaria o contrato do UC1. A reavaliar se os clientes
  se queixarem do pedido extra.
- **Uma ação por `POST`** (`/complete`, `/reopen`), e não um `PUT` ou `PATCH` com `isCompleted`: o domínio
  expõe operações com regras, e o `IsCompleted` é calculado, por isso não se escreve.
- **Não idempotente:** repetir devolve `409`, coerente com a entidade, que lança exceção. Alternativa
  rejeitada: responder `204` à repetição.
- **Duas branches**, para a segunda ser só a repetição do padrão, feita sem ajuda.

### Ordem de trabalho (`complete`)

1. Escrever os pedidos do `.http` a partir dos critérios (ainda vão falhar, e é esse o ponto).
2. Contrato `ITaskUpdateOnlyRepository` e a sua implementação.
3. `ConflictException` e o caso `409` no handler.
4. `CompleteTaskUseCase`, com a tradução da exceção.
5. Controller e registos.
6. Correr os pedidos e confirmar a base de dados.

### Para fechar (`complete`)

- [ ] Critérios 1, 2, 5, 6 e 7 verificados
- [ ] Critério 4 do UC1 marcado como verificado
- [ ] Pull request e merge

### Para fechar (`reopen`)

- [ ] Critérios 3, 4, 5, 6 e 7 verificados
- [ ] Pull request e merge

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