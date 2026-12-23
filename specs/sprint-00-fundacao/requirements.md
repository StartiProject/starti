# Sprint 0: fundação (v0.1.0)

**Navegação:** [Visão da sprint](README.md) · [Requisitos](requirements.md) · [Desenho](design.md) · [Tarefas](tasks.md)

- **Épico:** Fundação técnica (enablers, sem user story de usuário final)
- **Timebox:** 2 semanas

## Sprint Goal

Ter a base do projeto rodando de ponta a ponta para que os próximas sprints só acrescentem funcionalidade.

## Critérios de aceite

- [x] `docker compose up --build` sobe web, API e banco sem passos manuais.
- [x] A página inicial apresenta o StartTI e mostra se a API está online, com versão e ambiente.
- [x] A API aplica as migrations no início (quando configurada) e habilita a extensão `vector` no Postgres.
- [x] `/health/live` responde sem depender do banco; `/health/ready` verifica o banco.
- [x] Nenhum segredo versionado.
- [x] CI roda build, testes, formatação e a checagem de migrations em todo PR.
- [x] `CLAUDE.md`, ADRs iniciais e diário de bordo no repositório.
