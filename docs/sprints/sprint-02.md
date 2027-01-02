# Sprint 2 — Gerir tarefas

**Estado:** em curso · **Início:** 14/12/2026

**Objetivo:** consultar, concluir, reabrir, alterar, listar e apagar tarefas.

> **Regra desta sprint:** cada caso de uso é detalhado, no formato do UC1, imediatamente antes de ser
> começado, e fecha-se com os testes automáticos escritos. Os restantes ficam como esboço até chegar a vez deles.

## Casos de uso

| Caso de uso | Endpoint | Estado | Testes automáticos |
|---|---|---|---|
| [UC1 — Obter tarefa por id](sprint-02/uc1-get-task-by-id.md) | `GET /tasks/{id}` | feito | por fazer |
| [UC2 — Concluir e reabrir](sprint-02/uc2-complete-reopen.md) | `POST /tasks/{id}/complete` e `/reopen` | feito | por fazer |
| [UC3 — Alterar tarefa](sprint-02/uc3-update-task.md) | `PUT /tasks/{id}` | por fazer | por fazer |
| [UC4 — Listar tarefas](sprint-02/uc4-list-tasks.md) | `GET /tasks` | por fazer | por fazer |
| [UC5 — Apagar tarefa](sprint-02/uc5-delete-task.md) | `DELETE /tasks/{id}` | por fazer | por fazer |

## Decisões da sprint

- Um ficheiro por caso de uso, com o índice da sprint neste ficheiro (ver convenção de documentação em `decisions.md`).
- Os testes de unidade passam a fazer parte da definição de "pronto" (D10). Os dos casos de uso das
  sprints 1 e 2 são recuperados numa branch própria antes do UC3 (ver backlog).

## Lições da sprint

- Escrever o `.http` a partir dos critérios **antes** do código obriga a perceber o problema primeiro.
- Um caso de uso que altera dados precisa de duas provas: o código de resposta e o estado lido depois (`GET` e base de dados).
- Dividir um caso de uso em duas branches (`complete` e `reopen`) deixa a segunda ser só a repetição do padrão.

> Completar no fim da sprint, com as lições de cada caso de uso que forem transversais.