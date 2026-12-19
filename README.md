# StartTI

Orientador de carreira em tecnologia com IA: descobre o perfil de quem quer entrar na área, indica de 1 a 3
trilhas possíveis e acompanha a pessoa num plano prático de 30 dias.

![Perfil da Sprint 2](docs/img/sprint-02-perfil.png)

## Estado atual: Sprint 2 concluída (v0.3.0)

A pessoa responde a um diagnóstico de 15 perguntas em 3 etapas, pode parar e continuar depois (até em outro
aparelho) e vê o próprio perfil em cinco dimensões, com as duas mais fortes explicadas. O questionário é conteúdo
curado em YAML, versionado e validado no CI; as respostas ficam em `jsonb` com concorrência otimista, e o front usa
NgRx SignalStore. Os termos subiram para a versão 2027-01, e quem aceitou a anterior aceita de novo antes de continuar.

| Diagnóstico no celular | Perfil | Novo aceite dos termos |
|---|---|---|
| ![Etapa do diagnóstico](docs/img/sprint-02-diagnostico-etapa.png) | ![Perfil](docs/img/sprint-02-perfil.png) | ![Termos atualizados](docs/img/sprint-02-termos-atualizados.png) |

### Sprint 1 (v0.2.0)

Dá para criar conta, entrar e continuar logado. O cadastro registra o aceite dos termos (LGPD), a senha fica em hash,
a sessão usa JWT curto com token de renovação em cookie `HttpOnly` (com rotação e detecção de reuso), o login tem
rate limiting e cada evento de conta vai para uma trilha de auditoria. Os logs não mostram senha, token nem e-mail aberto.

| Cadastro | Área logada |
|---|---|
| ![Cadastro](docs/img/sprint-01-cadastro.png) | ![Área logada](docs/img/sprint-01-inicio.png) |

## Como o projeto é conduzido

Scrum adaptado para um desenvolvedor ([ADR 0009](docs/adr/0009-scrum-adaptado.md)), com specs escritas e aprovadas
antes do código. Sprints de 2 semanas, cada uma com Sprint Goal, user stories, Sprint Backlog, Definition of Done,
review e retrospectiva. Tudo em [`docs/scrum/`](docs/scrum) e [`specs/`](specs).

| Sprint | Sprint Goal | Incremento | Status |
|---|---|---|---|
| 0 | A aplicação abre: estrutura, banco, CI | v0.1.0 | ✅ |
| 1 | Cadastro e login reais, consentimento LGPD | v0.2.0 | ✅ |
| 2 | Diagnóstico (sem IA) e perfil | v0.3.0 | ✅ |
| 3 | Recomendação de trilhas calculada por evento (RabbitMQ, outbox) | v0.4.0 | ⏳ |
| 4 | No ar para pessoas reais: GCP (Cloud Run) e deploy automático | v0.5.0 | ⏳ |
| 5 | OpenTelemetry de ponta a ponta e Redis | v0.6.0 | ⏳ |
| 6 | Plano de 30 dias, check-in e painel (CQRS com modelo de leitura) | v0.7.0 | ⏳ |
| 7 | IA: RAG com pgvector e explicação das trilhas | v0.8.0 | ⏳ |
| 8 | Acessibilidade, performance e comparações (Kafka, gRPC) | v0.9.0 | ⏳ |

O roadmap completo está em [`docs/scrum/roadmap.md`](docs/scrum/roadmap.md), e os critérios de aceite de cada stack em
[`specs/epicos/`](specs/epicos/README.md).

## Stack

- **API:** .NET 10 (LTS), Clean Architecture, CQRS (mediador próprio + FluentValidation), EF Core, PostgreSQL + pgvector,
  JWT + refresh token em cookie, Serilog, rate limiting
- **Testes:** xUnit, Testcontainers (Postgres real), Vitest
- **Web:** Angular 22 com signals, NgRx SignalStore, `httpResource`, Angular Material, formulários dinâmicos, interceptors e guards funcionais
- **Conteúdo:** questionário curado em YAML (YamlDotNet), versionado no Git e validado no CI
- **Infra:** Docker Compose, nginx, GitHub Actions (CI e uma release por sprint)

As decisões estão em [`docs/adr/`](docs/adr) e o mapa de stacks em [`docs/portfolio/matriz-de-stacks.md`](docs/portfolio/matriz-de-stacks.md).

## Rodando

```bash
docker compose up --build
```

Abra http://localhost:8080. Detalhes de desenvolvimento e testes estão no [`CLAUDE.md`](CLAUDE.md).
