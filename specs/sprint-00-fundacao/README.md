# Sprint 0: fundação

**Navegação:** Visão da sprint (este) · [Requisitos](requirements.md) · [Desenho](design.md) · [Tarefas](tasks.md) · [Review e retrospectiva](../../docs/scrum/sprints/sprint-00.md) · [Marco no GitHub](https://github.com/StartiProject/starti/milestone/1)

**Período:** 2026-12-18 · **Situação:** ✅ concluída · **Incremento:** v0.1.0

## Apresentação

**Objetivo:** ter a base do projeto rodando de ponta a ponta, para que as próximas sprints só acrescentem
funcionalidade.

**O que foi feito:** uma sprint técnica, sem história de usuário final ([#1](https://github.com/StartiProject/starti/issues/1)):

- API .NET 10 em camadas, com banco PostgreSQL + pgvector.
- Página web em Angular que mostra se a API está no ar.
- Docker Compose, CI e release por sprint.
- Regras do projeto (`CLAUDE.md`) e as primeiras decisões de arquitetura (ADRs 0001 a 0004).

## Definition of Done da sprint

Ao terminar a sprint, dava para:

- [x] Subir web, API e banco com `docker compose up --build`, sem passos manuais.
- [x] Abrir a página inicial e ver se a API está online, com a versão e o ambiente.
- [x] Conferir a saúde da API (`/health/live` e `/health/ready`).
- [x] Ver o CI rodar build, testes, formatação e a checagem de migrations em todo PR.

Os itens vêm dos [critérios de aceite](requirements.md#critérios-de-aceite) e foram demonstrados na
[review](../../docs/scrum/sprints/sprint-00.md#sprint-review).

## Painel

| Item | Issue | Tarefas | Situação |
|---|---|---|---|
| [Fundação técnica](#fundação-técnica) | [#1](https://github.com/StartiProject/starti/issues/1) | 10 de 10 | ✅ |

---

## Fundação técnica

**Para o projeto:** a base sobre a qual as sprints seguintes constroem contas, diagnóstico e o resto.

| Funcionalidade | Desenho | Tarefa | Situação |
|---|---|---|---|
| API em camadas (Domain, Application, Infrastructure, Persistence, Api) | [Design](design.md) | [Tarefas](tasks.md) | ✅ |
| Banco com snake_case, pgvector e datas de auditoria | [Design](design.md) | [Tarefas](tasks.md) | ✅ |
| Health checks e `GET /api/system/info` | [Design](design.md) | [Tarefas](tasks.md) | ✅ |
| Página inicial em Angular com o status da API | [Design](design.md) | [Tarefas](tasks.md) | ✅ |
| Dockerfiles, nginx e docker-compose | [Design](design.md) | [Tarefas](tasks.md) | ✅ |
| CI e release por sprint (ADR 0004) | [Design](design.md) | [Tarefas](tasks.md) | ✅ |

## O que foi entregue

- **Incremento:** v0.1.0.
- **Decisões:** .NET 10 (LTS) em vez do .NET 11 (ADR 0002); front e API no mesmo domínio, via proxy (ADR 0003).
- **Captura:** ![Página inicial](../../docs/img/sprint-00-home.png)
- **Depois:** a partir da [Sprint 3](../sprint-03-app-e-cms/README.md), cada parte ganhou o seu repositório, e este
  passou a ser só a plataforma (ADR 0013).
