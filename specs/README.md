# Specs

Uma pasta por sprint (`sprint-NN-tema`), escrita antes do código e aprovada na Sprint Planning:

- `README.md`: **a visão da sprint, por onde começar a ler.** Traz:
  - a apresentação: o objetivo e o que será feito;
  - a Definition of Done da sprint: o que dá para fazer na aplicação quando ela termina;
  - um painel das histórias;
  - para cada história, as funcionalidades que ela entrega, com o desenho, a tarefa e a situação;
  - o que foi entregue, preenchido na review.

  O GitHub mostra esse arquivo ao abrir a pasta.
- `requirements.md`: Sprint Goal, user stories (US-NN) e critérios de aceite
- `design.md`: como (decisões viram ADR)
- `tasks.md`: Sprint Backlog, tarefas pequenas ligadas às user stories

O planejamento das sprints está no [roadmap](../docs/scrum/roadmap.md) e o processo em [`docs/scrum/`](../docs/scrum).

| Sprint | Pasta | Incremento |
|---|---|---|
| 0. Fundação | [`sprint-00-fundacao`](sprint-00-fundacao) | 0.1.0 |
| 1. Contas | [`sprint-01-contas`](sprint-01-contas) | 0.2.0 |
| 2. Diagnóstico | [`sprint-02-diagnostico`](sprint-02-diagnostico) | 0.3.0 |
| 3. App e CMS | [`sprint-03-app-e-cms`](sprint-03-app-e-cms) | 0.4.0 |
| 4. Trilhas por evento | [`sprint-04-trilhas-por-evento`](sprint-04-trilhas-por-evento) (comece pela [visão da sprint](sprint-04-trilhas-por-evento/README.md)) | em andamento |
