# Decisões de arquitetura

Registo das decisões que moldam o projeto: o que foi decidido, porquê, que alternativas foram
consideradas e o que isso custa. Uma decisão só muda por escrito: acrescenta-se uma nova entrada
que substitui a anterior, e a antiga fica marcada como *substituída*.

| Id | Decisão | Estado |
|---|---|---|
| D01 | Camadas com dependências apontadas para o domínio | aceite |
| D02 | FluentMigrator para o esquema, EF Core para ler e escrever | aceite |
| D03 | Repositórios separados por intenção e `IUnitOfWork` | aceite |
| D04 | Validação em duas camadas | aceite |
| D05 | Erros como exceções do projeto, traduzidas num único handler | aceite |
| D06 | Identidade e tempo gerados na entidade | aceite |
| D07 | Estado derivado em vez de estado duplicado | aceite |
| D08 | Mapeamento manual por agora | aceite, a reavaliar |
| D09 | Segredos fora do repositório | aceite |
| D10 | Testes de unidade por caso de uso, com falsos escritos à mão | aceite |

---

## D01 — Camadas com dependências apontadas para o domínio

**Decisão.** `Todo.Domain` não referencia nenhum projeto e contém as entidades, as regras e os
contratos de persistência (`ITaskWriteOnlyRepository`, `ITaskReadOnlyRepository`, `ITaskUpdateOnlyRepository`, `IUnitOfWork`).
`Todo.Application` depende do Domain. `Todo.Infrastructure` e `Todo.Api` dependem da Application.

**Porquê.** As regras de negócio ficam testáveis sem base de dados nem HTTP, e a tecnologia de
persistência pode mudar sem tocar no domínio. O contrato de um repositório fala a língua do domínio
("guardar uma tarefa") e só usa entidades e tipos do .NET, por isso não obriga o Domain a conhecer
nenhum pacote.

**Regra para decidir onde vive uma interface.** Se só usa entidades, é do Domain. Se usa DTOs ou
serviços técnicos (por exemplo, uma consulta que devolve um DTO resumido), é da Application.

**Alternativas consideradas.**

- Projeto único: menos cerimónia, mas as regras ficam acopladas ao EF Core e ao HTTP.
- Contratos na Application (Clean Architecture estrita): deixa o Domain mais pequeno, mas separa do
  domínio o que faz parte da sua linguagem. Foi a segunda versão do projeto e foi rejeitada.

**Histórico.** Os contratos começaram no Domain, passaram à Application para manter o Domain
mínimo, e voltaram ao Domain depois de comparar com o projeto do curso.

**Consequências.** Mais projetos, interfaces e registos de injeção de dependências do que uma API
deste tamanho exigiria. O custo compensa-se em testabilidade e na separação de responsabilidades.

## D02 — FluentMigrator para o esquema, EF Core para ler e escrever

**Decisão.** A estrutura da base de dados é definida por migrações escritas à mão (`Version000000N`).
O EF Core mapeia as entidades e executa as consultas, mas não cria nem altera tabelas.

**Porquê.** O esquema fica explícito, versionado e revisável em pull request, independente do modelo em memória.

**Alternativas consideradas.** EF Core Migrations: uma só fonte de verdade e menos código, mas o
esquema passa a ser um efeito colateral do modelo gerado.

**Consequências.** Existem duas descrições da mesma tabela (a migração e o `TaskItemConfiguration`) que
têm de se manter alinhadas; uma divergência só aparece em execução (`Invalid column name`). Uma
migração já aplicada nunca se edita: cria-se uma versão nova.

## D03 — Repositórios separados por intenção e `IUnitOfWork`

**Decisão.** Os contratos vivem em `Todo.Domain.Repositories`:

| Contrato | Para quê | Carregamento |
|---|---|---|
| `ITaskWriteOnlyRepository` | adicionar e remover | n/a |
| `ITaskReadOnlyRepository` | consultas | `AsNoTracking()` |
| `ITaskUpdateOnlyRepository` | carregar para alterar (`GetByIdWithTrackingAsync`) | com tracking |
| `IUnitOfWork` | `CommitAsync` | n/a |

**Porquê.** Leitura e escrita têm necessidades diferentes, e o nome do contrato diz como a entidade
é carregada. O `CommitAsync` explícito permite agrupar várias alterações numa só transação. Os métodos
de carregamento têm nomes diferentes (`GetByIdAsync` e `GetByIdWithTrackingAsync`) para que um só método
não sirva os dois contratos sem ninguém reparar.

**Alternativas consideradas.** Um `ITaskRepository` único: menos ficheiros, mas esconde se a entidade
foi carregada com tracking.

**Consequências.** Mais interfaces. Evita-se um bug silencioso: alterar uma entidade carregada sem
tracking e chamar `CommitAsync` não grava nada e não lança erro.

## D04 — Validação em duas camadas

**Decisão.** Duas camadas, com funções diferentes:

| | FluentValidation (Application) | Entidade `TaskItem` (Domain) |
|---|---|---|
| **Protege** | a entrada: o que o cliente enviou | o estado: o que pode existir no sistema |
| **Mensagens** | para o cliente, todas de uma vez | para o programador, só a primeira, por exceção |
| **Quando falha** | erro do cliente → `400` | bug no código → `500` |
| **Quem passa por ela** | só os casos de uso que chamam o validador | qualquer caminho: outro caso de uso, um teste, uma tarefa agendada |

**Porquê.** O cliente precisa de todas as mensagens num só pedido, e o domínio tem de se proteger
mesmo quando um caminho novo se esquece de chamar o validador.

**Alternativas consideradas.**

- Só a entidade, traduzindo a exceção para `400`: menos código, mas devolve um erro de cada vez e
  mistura bugs reais com erros do cliente.
- Só o validador: o domínio aceitaria estados inválidos por qualquer caminho que não o chamasse.
- *Result pattern* na entidade (devolver erros em vez de lançar exceção): ver D05.

**Consequências.** A regra do título existe em dois sítios. Se a exceção da entidade chegar ao
handler, é um bug (um caminho que não passou pelo validador), por isso o handler responde `500` e
não `400`. Para não duplicar números, os limites de tamanho vivem na entidade como constantes (por
exemplo, `TaskItem.TitleMaxLength`) e o validador lê-os de lá. **A implementar** (ver backlog): hoje
o limite da `Description` contradiz-se entre o validador e a coluna.

O mesmo custo aparece nos casos de uso que verificam o estado antes de chamar a entidade (por exemplo,
`if (task.IsCompleted)` antes de `task.Complete()`): a regra existe no caso de uso e na entidade. Se a
entidade mudar, o `if` não acompanha, e o cliente passa a ver `500` em vez de `409`.

## D05 — Erros como exceções do projeto, traduzidas num único handler

**Decisão.** As exceções herdam de `TodoException` e vivem em `Todo.Exceptions`. O
`ApiExceptionHandler` (`IExceptionHandler`) traduz para HTTP, e a Application não conhece o HTTP.

| Exceção | Resposta |
|---|---|
| `ErrorOnValidationException` | `400` |
| `NotFoundException` | `404` |
| `ConflictException` | `409` |
| qualquer outra | `500` com mensagem genérica; só este caso vai para o log como erro |

Corpo dos erros: `{ "errors": ["..."] }` (`ResponseErrorJson`).

**Porquê.** Um único sítio decide os códigos HTTP, e detalhes internos nunca chegam ao cliente.
Só o `500` é registado como erro: um `400` ou um `404` são falhas do pedido, e não do sistema.

**Alternativas consideradas.**

- **Filtro do MVC (`IExceptionFilter`).** Só apanha exceções dentro dos controllers; o
  `IExceptionHandler` apanha exceções de qualquer ponto do pipeline.
- **`try/catch` em cada controller.** Repete a mesma tradução em todos os endpoints.
- **Result pattern** (o método devolve sucesso ou erros em vez de lançar exceção). Torna o fluxo de
  erro visível na assinatura e é mais barato em execução, mas obriga cada camada a verificar e propagar
  o resultado, e um erro ignorado passa em silêncio (nada obriga o controller a ler o `IsSuccess`).
  Rejeitado por agora: menos código e um único handler compensam à escala atual. **Reavaliar** se os
  erros esperados forem muito frequentes ou se as camadas se multiplicarem. É possível uma abordagem
  híbrida (Result para falhas de negócio, exceções para bugs), mudando o tipo de retorno de um caso de
  uso de cada vez.
- **Formato `ProblemDetails` (RFC 9457) no corpo dos erros.** É o padrão de mercado
  (`application/problem+json`). Mantém-se `{ "errors": [...] }` por simplicidade, e a migração está
  prevista (ver backlog).

**Consequências.** Lançar exceções para fluxos previstos tem custo, irrelevante a esta escala. A
`InvalidOperationException` do .NET **não** é mapeada globalmente para `409`, porque esconderia bugs
reais: quem conhece o significado de uma exceção (o caso de uso) traduz-a para uma exceção do projeto.

## D06 — Identidade e tempo gerados na entidade

**Decisão.** O `Id` (Guid) é gerado no construtor do `TaskItem`. As datas são UTC e vêm de um
`TimeProvider` injetável (`TimeProvider.System` por omissão).

**Porquê.** A entidade nasce válida sem base de dados, os testes usam uma hora fixa, e guardar em UTC evita erros de fuso horário.

**Alternativas consideradas.** `Id` gerado pela base de dados (a entidade não tem identidade até ser
gravada) e `DateTime.UtcNow` direto (não testável).

**Consequências.** O construtor recebe um `TimeProvider` opcional e existe um construtor privado para o EF Core.

## D07 — Estado derivado em vez de estado duplicado

**Decisão.** `IsCompleted` é calculada a partir de `CompletedAt` e não é guardada.

**Porquê.** Uma só fonte de verdade: é impossível a base de dados dizer duas coisas diferentes.

**Consequências.** As consultas filtram por `CompletedAt` e nunca por `IsCompleted`, porque o EF não
traduz propriedades calculadas para SQL.

## D08 — Mapeamento manual por agora

**Decisão.** A conversão `TaskItem` → DTO é feita à mão nos casos de uso.

**Porquê.** Com poucos mapeamentos, uma dependência extra não compensa. O AutoMapper passou a licença
comercial a partir da versão 15 (com edição Community gratuita abaixo de um limite de faturação), e o
Mapperly é uma alternativa gratuita que gera o código em tempo de compilação.

**Reavaliar** quando o mesmo mapeamento se repetir em mais casos de uso.

## D09 — Segredos fora do repositório

**Decisão.** Em desenvolvimento, a connection string vive nos *user secrets*. O que já foi enviado
para o servidor não se reescreve; se uma credencial vazar, troca-se a credencial.

**Porquê.** Um histórico de Git guarda tudo para sempre: apagar uma palavra-passe num commit seguinte não a remove dos anteriores.

## D10 — Testes de unidade por caso de uso, com falsos escritos à mão

**Decisão.** Cada caso de uso tem testes de unidade, escritos logo a seguir à sua implementação, com
repositório e `IUnitOfWork` falsos. Os validadores têm testes próprios. Os pedidos do `.http` continuam
a provar a API inteira (rotas, handler, base de dados); os testes de integração ficam para mais tarde.

**Porquê.** Os testes de unidade provam a lógica do caso de uso em milissegundos e sem base de dados; o
`.http` prova o que os falsos não conseguem (o tracking do EF, as rotas, o handler). Cada um apanha
erros que o outro não apanha.

**Alternativas consideradas.**

- Biblioteca de mocks (por exemplo, NSubstitute): menos código repetido, mas esconde o que é um falso.
  A reavaliar quando a repetição pesar (e confirmar a licença antes de adotar).
- Só testes de integração: mais fiáveis, mas mais lentos e mais difíceis de isolar quando falham.

**Consequências.** Os falsos têm de ser mantidos quando um contrato muda. A entidade **não** se substitui
nos testes: usa-se um `TaskItem` verdadeiro, para que as suas regras também fiquem testadas.

---

## Convenções

- **Rotas:** `{id:guid}`. Um id que não é Guid dá `404` pelo roteamento, antes de chegar ao caso de uso.
- **Commits:** Conventional Commits (`feat`, `fix`, `refactor`, `docs`, `chore`, `test`). Um assunto por commit, e cada commit compila. Antes de cada um, `git diff --staged --stat`.
- **Branches:** uma por entrega, integrada por pull request com *Create a merge commit*.
- **Documentação:** cada sprint tem um índice (`docs/sprints/sprint-NN.md`) e uma pasta com um ficheiro por caso de uso (`sprint-NN/ucN-nome.md`). Os casos de uso numeram-se dentro de cada sprint.

## Definição de "pronto" para um caso de uso

- [ ] Interface do caso de uso e DTOs em `Todo.Communication`
- [ ] Implementação do caso de uso e registo no `AddApplication`
- [ ] Contrato do repositório (se faltar método) no Domain e implementação registada no `AddInfrastructure`
- [ ] Controller com `ProducesResponseType` certo e `CancellationToken`
- [ ] Pedidos no `Todo.Api.http` para o sucesso e para cada erro
- [ ] Resultado confirmado na tabela `Tasks`
- [ ] Testes de unidade do caso de uso (repositório e `IUnitOfWork` falsos)
- [ ] Testes do validador, se o caso de uso tiver um
- [ ] Testes do domínio, se a entidade mudou
- [ ] `dotnet build` e `dotnet test` verdes, `git status` limpo
- [ ] Ficheiro do caso de uso atualizado (critérios, decisões e lições) e índice da sprint atualizado
- [ ] Pull request para a `develop`

## Como acrescentar uma decisão

Copiar o modelo abaixo, dar-lhe o próximo número e acrescentá-lo à tabela do topo.

```markdown
## Dnn — Título curto

**Decisão.** O que foi decidido.
**Porquê.** O problema que resolve.
**Alternativas consideradas.** O que ficou de fora, e porquê.
**Consequências.** O que isto custa e o que obriga a fazer.
```