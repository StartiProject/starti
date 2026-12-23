# Matriz de stacks

Onde cada stack aparece no código e qual decisão a justifica. Atualizada na Sprint Review de cada sprint.

| Stack | Onde está | ADR | Status |
|---|---|---|---|
| .NET 10 + Clean Architecture | `starti-api`: `src/` (Domain, Application, Infrastructure, Persistence, Api) | 0002 | ✅ Sprint 0 |
| EF Core + migrations | `starti-api`: `src/StartTI.Persistence` | 0002 | ✅ Sprint 0 |
| PostgreSQL + pgvector | `starti`: `docker-compose.yml` · `starti-cms-api`: migration `0001` (extensão no banco `startti_cms`) | 0002, 0014 | ✅ extensão ativa; uso com o RAG |
| Health checks (live/ready) | `starti-api`: `src/StartTI.Api/Program.cs` | — | ✅ Sprint 0 |
| Testes de integração (WebApplicationFactory + Testcontainers) | `starti-api`: `tests/StartTI.Api.Tests` | 0002 | ✅ Sprint 1 (Postgres real) |
| Testes unitários (domínio e pipeline) | `starti-api`: `tests/StartTI.UnitTests` | 0006 | ✅ Sprint 1 |
| Angular 22 + Signals (`httpResource`) | `starti-web` (CMS): `src/app` | 0002, 0014 | ✅ Sprint 0; CMS na Sprint 3 |
| Docker Compose + nginx | `starti`: `docker-compose.yml` · `Dockerfile` e `nginx.conf` de cada repositório | 0003 | ✅ Sprint 0 |
| CI/CD (GitHub Actions) | `.github/workflows/` de cada repositório (CI e release no GHCR) | 0004 | ✅ Sprint 0 |
| Scrum adaptado (sprints, user stories, DoD, review e retro) + spec-driven | `docs/scrum/`, `specs/` | 0009 | ✅ Sprint 1 |
| CQRS + pipeline behaviors (mediador próprio, interface do MediatR) + FluentValidation + padrão Result | `starti-api`: `src/StartTI.Application/Messaging`, `Behaviors`, `Auth` | 0006 | ✅ Sprint 1 |
| Autenticação JWT + refresh token rotativo em cookie `HttpOnly` + hash de senha | `starti-api`: `src/StartTI.Infrastructure/Auth`, `StartTI.Api/Auth` | 0005, 0007 | ✅ Sprint 1 |
| Rate limiting (ASP.NET Core) | `starti-api`: `src/StartTI.Api/Auth/AuthConfiguration.cs` | 0005 | ✅ Sprint 1 |
| DDD tático (agregado, value object) | `starti-api`: `src/StartTI.Domain/Users` | 0006 | ✅ Sprint 1 |
| Angular Material, interceptor e guards funcionais | `starti-web`: `src/app/core/auth`, `src/app/pages` | 0005 | ✅ Sprint 1 |
| Serilog com mascaramento + trilha de auditoria (LGPD) | `starti-api`: `src/StartTI.Api/Logging`, `StartTI.Domain/Auditing` | 0008 | ✅ Sprint 1 |
| Conteúdo curado como código (YAML versionado + validação no CI) | `starti-api`: `content/`, `src/StartTI.Infrastructure/Content` | 0010 | ✅ Sprint 2 |
| Postgres `jsonb` + concorrência otimista (`xmin`) | `starti-api`: `src/StartTI.Persistence/Configurations` | 0011 | ✅ Sprint 2 |
| NgRx SignalStore | — (saiu com as telas da pessoa usuária) | 0012 | ✅ Sprint 2 · retirado na Sprint 3; volta quando o CMS tiver estado compartilhado |
| Repositórios separados por parte do sistema | organização StartiProject: `starti`, `starti-api`, `starti-app`, `starti-web`, `starti-cms-api` | 0013 | ✅ Sprint 3 |
| Expo (React Native + React Native Web) + React Navigation | `starti-app`: `src/starter`, `src/pages` | 0014, 0017 | ✅ Sprint 3 |
| Redux Toolkit + RTK Query + react-hook-form + zod | `starti-app`: `src/redux`, `src/pages/Register` | 0017 | ✅ Sprint 3 |
| styled-components com tema claro e escuro | `starti-app`: `src/components`, `src/common/theme` | 0017 | ✅ Sprint 3 |
| Sessão no app nativo (token no corpo + `expo-secure-store`) | `starti-api`: `src/StartTI.Api/Auth/NativeClient.cs` · `starti-app`: `src/core/auth` | 0015 | ✅ Sprint 3 |
| jest-expo + Testing Library (React Native) | `starti-app`: `src/__tests__` | 0014 | ✅ Sprint 3 |
| Perfis de acesso (claim `role`) e JWT validado por dois serviços | `starti-api`: `src/StartTI.Domain/Users/UserRole.cs` · `starti-cms-api`: `api/auth.py` · `starti-web`: `curatorGuard` | 0016 | ✅ Sprint 3 |
| Python 3.13 + FastAPI + Pydantic + uv + Ruff + mypy strict | `starti-cms-api` | 0014 | ✅ Sprint 3 |
| SQLAlchemy 2 + Alembic + pytest com Testcontainers | `starti-cms-api`: `infrastructure/`, `migrations/`, `tests/` | 0014 | ✅ Sprint 3 |
| RAG | `starti-cms-api` (planejado) | 0014 | ⏳ a replanejar |
| LLM com provedor trocável + evals | `starti-cms-api` (planejado) | 0014 | ⏳ a replanejar |
| RabbitMQ (`RabbitMQ.Client`) com exchange de eventos, filas quorum, retry por TTL e DLQ | `starti-api`: `src/StartTI.Messaging.RabbitMq` | 0018 | ✅ Sprint 4 |
| Outbox e inbox transacionais (EF Core) | `starti-api`: `src/StartTI.Persistence/Outbox`, `src/StartTI.Application/Events` | 0018 | ✅ Sprint 4 |
| Worker .NET (`BackgroundService`): relay da outbox e consumidores | `starti-api`: `src/StartTI.Worker` · `starti`: `docker-compose.yml` | 0018 | ✅ Sprint 4 |
| E-mail transacional (MailKit) com servidor de teste (Mailpit) | `starti-api`: `src/StartTI.Infrastructure/Email` · `starti`: `docker-compose.yml` | 0018 | ✅ Sprint 4 |
| Testcontainers com RabbitMQ e Mailpit | `starti-api`: `tests/StartTI.Worker.Tests` | 0018 | ✅ Sprint 4 |
| Agentes, MCP, evals | — | — | ⏳ pós-MVP |
| Microfrontend (painel institucional) | — | — | ⏳ pós-beta |
