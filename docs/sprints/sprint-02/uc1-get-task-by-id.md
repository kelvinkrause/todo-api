# Sprint 2 · UC1 — Obter tarefa por id

**Estado:** feito · **Branch:** `feature/get-task-by-id`

**Objetivo:** dado o id de uma tarefa, devolver os seus dados, sem alterar nada.

**Endpoint:** `GET /tasks/{id}`, com o `id` na rota (Guid) e sem corpo.

## Respostas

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

## Regras

- Operação só de leitura: não pode haver nenhum `INSERT`, `UPDATE` ou `DELETE`.
- Id inexistente → `NotFoundException` na Application → `404` no handler.
- Datas em UTC.

## Fluxo

Controller → `IGetTaskByIdUseCase` → `ITaskReadOnlyRepository.GetByIdAsync` (`AsNoTracking`) → mapeia para `ResponseTaskJson`.
Se o repositório devolver `null`, o caso de uso lança `NotFoundException`.

## Critérios de aceitação

1. **Dado** uma tarefa criada pelo `POST`, **quando** faço `GET` com o seu id, **então** recebo `200` e os campos coincidem com os da resposta do `POST`.
2. **Dado** um Guid que não existe, **quando** faço `GET`, **então** recebo `404` com uma única mensagem em `errors`.
3. **Dado** o valor `abc` no lugar do id, **então** recebo `404` sem corpo.
4. **Dado** uma tarefa concluída (depois do UC2), **então** `isCompleted` é `true` e `completedAt` vem preenchido.
5. O pedido não grava nada na base de dados.

## Testes

### Manuais (`.http`)

Critérios 1, 2 e 3. O critério 4 ficou provado com o critério 1 do UC2.

### Automáticos

| Alvo | Cenários | Estado |
|---|---|---|
| `GetTaskByIdUseCase` | repositório devolve `null` → `NotFoundException` | por fazer |
| `GetTaskByIdUseCase` | repositório devolve uma tarefa → o DTO tem `Id`, `Title`, `Description`, `IsCompleted`, `CreatedAt` e `CompletedAt` iguais aos da entidade | por fazer |
| Integração | critérios 1 a 3 a atravessar a API inteira | mais tarde |

## Peças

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

## Fora de âmbito

Autenticação, cache e tarefas apagadas.

## Decisões

- Mensagem do `404` em texto solto, até haver `ResourceMessage`. Hoje diverge da usada no UC2 (`Task with ID '...' not found.`).
- DTO próprio (`ResponseTaskJson`), separado do `ResponseRegisteredTaskJson`.

## Lições

- O `CreatedAtAction` aponta para o **nome de um método da mesma classe**. Um nome errado compila, e só falha em execução com "No route matches the supplied values", **depois** de a tarefa já ter sido gravada.
- `{id:guid}` faz o roteamento rejeitar valores que não são Guid: o `404` sem corpo nem chega ao caso de uso.
- Um `404` **sem** `errors` no corpo quer dizer que o pedido não chegou ao caso de uso. Um `404` **com** `errors` quer dizer que chegou e a tarefa não existe.
- `?? throw new NotFoundException(...)` transforma "não encontrado" em `404`. Sem ele, o `null` rebentava com `NullReferenceException` e o cliente via um `500`.
- Um objeto carregado com `AsNoTracking()` não é vigiado pelo EF: alterá-lo e chamar `CommitAsync` não grava nada, e não dá erro.
- No `.http`, `# @name` dá um nome a um pedido, para ler a resposta dele noutro (`{{nome.response.body.$.id}}`).

## Para fechar

- [x] Controller `GET {id:guid}` com `ProducesResponseType` 200 e 404
- [x] `POST` passa a devolver `CreatedAtAction`
- [x] `.http`: id existente (200), id inexistente (404), `abc` (404), `POST` e ver o `Location`
- [x] Pull request e merge
- [ ] Testes automáticos (branch `test/use-cases-sprint-1-2`)