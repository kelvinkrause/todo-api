# Sprint 1 · UC1 — Registar tarefa

> Especificação escrita **depois** da implementação, para alinhar a Sprint 1 com o formato das seguintes.

**Estado:** feito · **Branch:** `feature/register-task`

**Objetivo:** criar uma tarefa nova, com título obrigatório e descrição opcional, e gravá-la na base de dados.

**Endpoint:** `POST /tasks`, com corpo JSON.

## Respostas

| Código | Quando | Corpo |
|---|---|---|
| `201` | tarefa criada | `ResponseRegisteredTaskJson`, com o cabeçalho `Location` a apontar para `GET /tasks/{id}` |
| `400` | título vazio, só com espaços ou ausente | `{ "errors": ["Title is required."] }` |
| `500` | erro inesperado | `{ "errors": ["An unexpected error occurred."] }` |

Pedido:

```json
{
  "title": "Estudar .NET",
  "description": "Rever injeção de dependência"
}
```

Resposta `201`:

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

- O título é obrigatório: `null`, vazio ou só espaços dão `400`.
- A descrição é opcional: `null` passa a texto vazio (normalizado na entidade).
- O `Id` (Guid) e o `CreatedAt` (UTC) são gerados pela entidade, e nunca vêm do cliente.
- Um pedido inválido **não grava nada**.
- A validação existe em duas camadas (D04): o `RegisterTaskValidator` dá as mensagens ao cliente, e a
  entidade protege o estado.

## Fluxo

Controller → `IRegisterTaskUseCase` → `RegisterTaskValidator` (se inválido, `ErrorOnValidationException`)
→ `new TaskItem(...)` → `ITaskWriteOnlyRepository.AddAsync` → `IUnitOfWork.CommitAsync` → `ResponseRegisteredTaskJson`.

## Critérios de aceitação

1. **Dado** um título e uma descrição válidos, **quando** faço `POST`, **então** recebo `201`, o `Location` termina no `id` do corpo, e a tarefa existe na tabela `Tasks`.
2. **Dado** `"title": ""`, **então** recebo `400` com `Title is required.` e nada é gravado.
3. **Dado** um título só com espaços, **então** recebo `400`, e nada é gravado.
4. **Dado** um corpo sem a propriedade `title`, **então** recebo `400`, e nada é gravado.
5. **Dado** uma descrição em falta ou `null`, **então** a tarefa é criada com descrição vazia.

## Testes

### Manuais (`.http`)

Critérios 1 a 4, em `src/Backend/Todo.Api/Todo.Api.http`.

### Automáticos

| Alvo | Cenários | Estado |
|---|---|---|
| `TaskItem` | `Id` e `CreatedAt` gerados, título inválido, descrição nula, `Complete()` e `Reopen()` | feito (`TaskItemTests`) |
| `RegisterTaskValidator` | título vazio, só espaços, válido | por fazer |
| `RegisterTaskUseCase` | validação falha → `ErrorOnValidationException` e nada gravado; válido → `AddAsync` e `CommitAsync` chamados, e resposta com os campos certos | por fazer |

## Peças

| Camada | Peça | Estado |
|---|---|---|
| Domain | `TaskItem`, `ITaskWriteOnlyRepository`, `IUnitOfWork` | feito |
| Communication | `RequestRegisterTaskJson`, `ResponseRegisteredTaskJson`, `ResponseErrorJson` | feito |
| Application | `RegisterTaskValidator`, `IRegisterTaskUseCase`, `RegisterTaskUseCase` | feito |
| Exceptions | `TodoException`, `ErrorOnValidationException` | feito |
| Infrastructure | `TodoDbContext`, `TaskItemConfiguration`, `TaskRepository`, `UnitOfWork`, migração `Version0000001` | feito |
| Api | `TasksController.Register`, `ApiExceptionHandler` | feito |

## Fora de âmbito

Limite de tamanho do título e da descrição (ver backlog), autenticação.

## Decisões

- Validação em duas camadas (D04) e erros como exceções do projeto (D05).
- A descrição nula normaliza-se em vez de dar erro, porque é opcional.

## Lições

- Um `400` devolve **todas** as mensagens do validador; a entidade só devolve a primeira, por exceção.
- Se a exceção da entidade chegar ao handler, é um bug: dá `500`, e não `400`.
- O `COUNT(*)` do arranque devolve sempre uma linha (ver lições da sprint).