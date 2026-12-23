# Como o StartTI usa Scrum

O StartTI é desenvolvido em sprints de 2 semanas, com o Scrum adaptado para um desenvolvedor trabalhando em par com
um assistente de IA. A decisão e o que foi adaptado estão no [ADR 0009](../adr/0009-scrum-adaptado.md).

## Papéis

| Papel | Quem | Na prática |
|---|---|---|
| Product Owner | Autor do projeto | Ordena o Product Backlog, escolhe o que entra na sprint, aprova a spec e aceita o incremento na Review. |
| Time de desenvolvimento | Autor + assistente de IA (par) | Escreve a spec, implementa, testa e documenta. |
| Scrum Master | O próprio processo | O [`CLAUDE.md`](../../CLAUDE.md) é o acordo de trabalho; a retrospectiva corrige o processo. |

## Eventos

| Evento | Como acontece | Saída |
|---|---|---|
| Sprint Planning | Em duas partes: (1) o PO escolhe os itens do Product Backlog, e o marco da sprint é criado com as issues; (2) a spec desses itens é escrita e aprovada pelo PO | Marco da sprint no GitHub e `specs/sprint-NN-tema/` aprovada: a visão da sprint (`README.md`) e os links entre histórias, desenho, tarefas e issues |
| Daily | Não se aplica a uma pessoa. O progresso fica visível no painel da visão da sprint, nas caixas do `tasks.md` e nos commits | — |
| Sprint Review | Demonstração no `docker compose up`, com capturas de tela | Incremento aceito, release `vX.Y.Z`, matriz de stacks atualizada |
| Retrospectiva | Logo após a review | Ações viram regra no `CLAUDE.md` ou item na Definition of Done |
| Refinamento | No fim de cada sprint, para o épico da próxima | Product Backlog ordenado e com critérios claros |

## Artefatos

- **[Roadmap](roadmap.md):** Sprint Goals das próximas sprints.
- **[Product Backlog](product-backlog.md):** épicos e itens ordenados, inclusive o que ficou fora do MVP.
- **Visão da sprint:** `specs/sprint-NN-tema/README.md`: objetivo, Definition of Done da sprint e as histórias com as suas
  funcionalidades. É a porta de entrada da sprint.
- **Sprint Backlog:** `specs/sprint-NN-tema/tasks.md`.
- **Incremento:** a release `vX.Y.Z` criada quando a sprint entra na `main` (ADR 0004).
- **[Definition of Done](definition-of-done.md):** vale para toda user story e todo incremento.
- **[Sprints](sprints/):** review e retrospectiva de cada sprint.

## Convenções

- User stories numeradas no projeto inteiro: `US-01`, `US-02`… Tarefas por sprint: `T1`, `T2`…
- Branches `sprint-NN/spec` (Planning) e `sprint-NN/feat` (desenvolvimento). Commits citam a tarefa ou a story
  (`T10: login e rate limiting`, `US-07: ...`).
- Capacidade: ~20 h por sprint; cada tarefa cabe numa sessão de trabalho (até ~2 h). Sem story points: com um só
  desenvolvedor, o timebox e o tamanho das tarefas bastam para planejar.
- Ideia que surge no meio da sprint vai para o Product Backlog, não para o código.
