# ADR 0009: Scrum adaptado para um desenvolvedor

- **Status:** aceito
- **Data:** 2026-12-19

## Contexto

Até a Sprint 1 as entregas se chamavam "marcos". O fluxo já tinha a forma do Scrum (spec aprovada antes, entrega
incremental com release), mas sem o vocabulário e sem os artefatos explícitos. O projeto também é portfólio e precisa
mostrar processo ágil aplicado, não só código.

## Decisão

- **Sprints de 2 semanas** (~20 h). As seis sprints do roadmap cobrem as 12 semanas do MVP.
- **Spec-driven dentro do Scrum:** a Sprint Planning é a escrita e a aprovação de `specs/sprint-NN-tema/`
  (Sprint Goal, user stories com critérios de aceite, design e Sprint Backlog).
- **Artefatos:** Product Backlog por épicos, Sprint Backlog, incremento como release `vX.Y.Z` (ADR 0004)
  e uma Definition of Done única.
- **Review e retrospectiva** por escrito em `docs/scrum/sprints/`. Toda ação da retro vira regra no `CLAUDE.md`
  ou item da Definition of Done.

## O que foi adaptado

- **Papéis acumulados:** o autor é Product Owner e desenvolvedor; o assistente de IA trabalha em par. O papel de
  Scrum Master é coberto pelo acordo de trabalho (`CLAUDE.md`) e pela retrospectiva.
- **Sem daily:** com uma pessoa, não há sincronização a fazer. O progresso aparece no `tasks.md` e nos commits.
- **Sem story points:** o timebox e tarefas de até uma sessão bastam para planejar.
- **Encerramento antecipado:** se o Sprint Goal for atingido antes do timebox, a sprint fecha e a próxima começa.

## Alternativas consideradas

- **Kanban puro:** fluxo contínuo combina com uma pessoa, mas perde o ritmo de incrementos e as retrospectivas.
- **Manter "marcos":** funciona, mas não mostra o processo de forma reconhecível.

## Consequências

- Specs, imagens e diário foram renomeados (`specs/sprint-NN-tema`, `docs/scrum/`). Os commits antigos citam
  "Marco" e ficam como estão.
- Opcional: espelhar o Product Backlog num GitHub Project (quadro e iterations) quando o repositório estiver na organização.
