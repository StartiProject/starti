# Matriz de stacks

Onde cada stack aparece no código e qual decisão a justifica. Atualizada na Sprint Review de cada sprint.

| Stack | Onde está | ADR | Status |
|---|---|---|---|
| .NET 10 + Clean Architecture | `api/src/` (Domain, Application, Infrastructure, Persistence, Api) | 0002 | ✅ Sprint 0 |
| EF Core + migrations | `api/src/StartTI.Persistence` | 0002 | ✅ Sprint 0 |
| PostgreSQL + pgvector | `docker-compose.yml`, migration `InitialCreate` | 0002 | ✅ extensão ativa; uso no Sprint 3 |
| Health checks (live/ready) | `api/src/StartTI.Api/Program.cs` | — | ✅ Sprint 0 |
| Testes de integração (WebApplicationFactory + Testcontainers) | `api/tests/StartTI.Api.Tests` | 0002 | ✅ Sprint 1 (Postgres real) |
| Testes unitários (domínio e pipeline) | `api/tests/StartTI.UnitTests` | 0006 | ✅ Sprint 1 |
| Angular 22 + Signals (`httpResource`) | `web/src/app` | 0002 | ✅ Sprint 0 |
| Docker Compose + nginx | `docker-compose.yml`, `*/Dockerfile`, `web/nginx.conf` | 0003 | ✅ Sprint 0 |
| CI/CD (GitHub Actions) | `.github/workflows/` | 0004 | ✅ Sprint 0 |
| Scrum adaptado (sprints, user stories, DoD, review e retro) + spec-driven | `docs/scrum/`, `specs/` | 0009 | ✅ Sprint 1 |
| CQRS + pipeline behaviors (mediador próprio, interface do MediatR) + FluentValidation + padrão Result | `api/src/StartTI.Application/Messaging`, `Behaviors`, `Auth` | 0006 | ✅ Sprint 1 |
| Autenticação JWT + refresh token rotativo em cookie `HttpOnly` + hash de senha | `api/src/StartTI.Infrastructure/Auth`, `StartTI.Api/Auth` | 0005, 0007 | ✅ Sprint 1 |
| Rate limiting (ASP.NET Core) | `api/src/StartTI.Api/Auth/AuthConfiguration.cs` | 0005 | ✅ Sprint 1 |
| DDD tático (agregado, value object) | `api/src/StartTI.Domain/Users` | 0006 | ✅ Sprint 1 |
| Angular Material, interceptor e guards funcionais | `web/src/app/core/auth`, `web/src/app/pages` | 0005 | ✅ Sprint 1 |
| Serilog com mascaramento + trilha de auditoria (LGPD) | `api/src/StartTI.Api/Logging`, `StartTI.Domain/Auditing` | 0008 | ✅ Sprint 1 |
| Conteúdo curado como código (YAML versionado + validação no CI) | `content/`, `api/src/StartTI.Infrastructure/Content` | 0010 | ✅ Sprint 2 |
| Postgres `jsonb` + concorrência otimista (`xmin`) | `api/src/StartTI.Persistence/Configurations` | 0011 | ✅ Sprint 2 |
| NgRx SignalStore | `web/src/app/core/diagnostic` | 0012 | ✅ Sprint 2 |
| RAG | — | — | ⏳ Sprint 3 |
| Microsoft.Extensions.AI + Polly | — | — | ⏳ Sprint 4 |
| BackgroundService → RabbitMQ + MassTransit | — | — | ⏳ Sprint 5 / v2 |
| Agentes, MCP, evals | — | — | ⏳ pós-MVP |
| Microfrontend (painel institucional) | — | — | ⏳ pós-beta |
