# Todo API

API REST de tarefas em .NET 10, construída por etapas como projeto de estudo
(Clean Architecture, EF Core, FluentMigrator e testes automáticos).

## Tecnologias

- .NET 10 e ASP.NET Core (Controllers)
- EF Core com SQL Server (em Docker)
- FluentMigrator (estrutura da base de dados)
- FluentValidation
- xUnit

## Estrutura da solução

| Projeto | Responsabilidade |
|---|---|
| `Todo.Domain` | Entidade `TaskItem`, regras de negócio e contratos dos repositórios (não depende de nada) |
| `Todo.Application` | Casos de uso e validadores |
| `Todo.Infrastructure` | EF Core, repositórios, UnitOfWork e migrações |
| `Todo.Api` | Controllers, exception handler e arranque |
| `Todo.Communication` | DTOs de pedido e de resposta |
| `Todo.Exceptions` | Exceções do projeto |
| `Todo.Tests` | Testes automáticos |

## Como correr

### 1. Base de dados (SQL Server em Docker)

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<a-tua-password>" \
  -p 1212:1433 --name todo-sql -d mcr.microsoft.com/mssql/server:2022-latest
```

### 2. Connection string (user secrets)

A connection string **nunca** vai para o repositório. Guarda-se nos user secrets:

```bash
dotnet user-secrets set "ConnectionStrings:DbConnection" "Server=127.0.0.1,1212;Database=dbtodo;User Id=sa;Password=<a-tua-password>;TrustServerCertificate=True" --project src/Backend/Todo.Api
```

### 3. Arrancar a API

```bash
dotnet run --project src/Backend/Todo.Api
```

A base de dados e a tabela são criadas no arranque (FluentMigrator).
Os pedidos de teste estão em `src/Backend/Todo.Api/Todo.Api.http`.

### 4. Testes

```bash
dotnet test
```

## Endpoints

| Método | Rota | Descrição | Estado |
|---|---|---|---|
| POST | `/tasks` | Criar tarefa | feito |
| GET | `/tasks/{id}` | Obter tarefa | feito |
| POST | `/tasks/{id}/complete` | Concluir tarefa | feito |
| POST | `/tasks/{id}/reopen` | Reabrir tarefa | feito |
| PUT | `/tasks/{id}` | Alterar título e descrição | por fazer |
| GET | `/tasks` | Listar tarefas (filtro `completed`) | por fazer |
| DELETE | `/tasks/{id}` | Apagar tarefa | por fazer |

## Documentação

- [Decisões de arquitetura](docs/decisions.md)
- [Backlog](docs/backlog.md)
- [Sprint 1](docs/sprints/sprint-01.md) (fechada)
- [Sprint 2](docs/sprints/sprint-02.md) (em curso)

Cada sprint tem um índice (`docs/sprints/sprint-NN.md`) e uma pasta com a especificação de cada caso de uso.