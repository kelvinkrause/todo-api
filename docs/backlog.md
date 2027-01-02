# Backlog

O que ainda não está numa sprint. No início de cada sprint, os itens escolhidos passam para o ficheiro dela.

## Entregas transversais (uma branch cada)

- [ ] **ResourceMessage:** `.resx` com as mensagens (validadores, NotFound, Conflict) em vez de texto solto. Hoje as mensagens de `404` e `409` divergem entre casos de uso.
- [ ] **Mapper:** AutoMapper (licença Community, gratuita abaixo de 5 milhões de dólares de faturação anual) ou Mapperly, quando o mapeamento repetido justificar
- [ ] **ProblemDetails (RFC 9457):** migrar o corpo dos erros de `{ "errors": [...] }` para `application/problem+json` (D05)

## Qualidade

- [ ] **Recuperar os testes automáticos das sprints 1 e 2** (branch `test/use-cases-sprint-1-2`, antes do UC3):
  - `RegisterTaskValidator`: título vazio, só espaços, válido
  - `RegisterTaskUseCase`, `GetTaskByIdUseCase`, `CompleteTaskUseCase`, `ReopenTaskUseCase`: cenários descritos em cada ficheiro de caso de uso
  - o projeto de testes precisa de referenciar a Application e a Exceptions
- [ ] Testes de integração da API (`WebApplicationFactory`), incluindo `400`, `404` e `409`

## Dívida técnica

- [ ] `Description`: o validador usa `int.MaxValue` e a coluna é `nvarchar(max)`. Escolher um limite (mudar a coluna exige `Version0000002`)
- [ ] `CompletedAt` e `CreatedAt` como `datetime` → `datetime2` (`Version0000002`)
- [ ] Limites de tamanho como constantes na entidade (`TaskItem.TitleMaxLength`, `DescriptionMaxLength`), lidas pelo validador e iguais às colunas da migração (D04)
- [ ] `Todo.Application.csproj`: remover `FluentAssertions` (é de testes) e alinhar `Microsoft.Extensions.DependencyInjection.Abstractions` com `net10.0`
- [ ] Remover `runner.ListMigrations()` (só escreve no log)
- [ ] Avisos de pacotes no `Todo.Api` (OpenApi e `Mvc.Abstractions`)
- [ ] `Assembly.Load("Todo.Infrastructure")` no `ScanIn` do FluentMigrator depende de texto: trocar por `typeof(DependencyInjectionExtension).Assembly`

## Mais tarde

- [ ] Reavaliar o Result pattern se os erros esperados forem muito frequentes (D05)
- [ ] Paginação e ordenação em `GET /tasks`
- [ ] Autenticação (JWT) e tarefas por utilizador
- [ ] Dockerfile da API e `docker-compose` com o SQL Server
- [ ] Pipeline no GitHub Actions: build e testes em cada push