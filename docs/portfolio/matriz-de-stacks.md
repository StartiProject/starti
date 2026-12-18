# Matriz de stacks

Onde cada stack aparece no código e qual decisão a justifica. Atualize a cada marco.

| Stack | Onde está | ADR | Status |
|---|---|---|---|
| .NET 10 + Clean Architecture | `api/src/` (Domain, Application, Infrastructure, Persistence, Api) | 0002 | ✅ Marco 0 |
| EF Core + migrations | `api/src/StartTI.Persistence` | 0002 | ✅ Marco 0 |
| PostgreSQL + pgvector | `docker-compose.yml`, migration `InitialCreate` | 0002 | ✅ extensão ativa; uso no Marco 3 |
| Health checks (live/ready) | `api/src/StartTI.Api/Program.cs` | — | ✅ Marco 0 |
| Testes de integração (WebApplicationFactory) | `api/tests/StartTI.Api.Tests` | 0002 | ✅ Marco 0 |
| Angular 22 + Signals (`httpResource`) | `web/src/app` | 0002 | ✅ Marco 0 |
| Docker Compose + nginx | `docker-compose.yml`, `*/Dockerfile`, `web/nginx.conf` | 0003 | ✅ Marco 0 |
| CI/CD (GitHub Actions) | `.github/workflows/` | 0004 | ✅ Marco 0 |
| CQRS com MediatR | — | — | ⏳ Marco 1 |
| Autenticação JWT + hash de senha | — | — | ⏳ Marco 1 |
| Serilog + trilha de auditoria | — | — | ⏳ Marco 1 |
| RAG | — | — | ⏳ Marco 3 |
| Microsoft.Extensions.AI + Polly | — | — | ⏳ Marco 4 |
| BackgroundService → RabbitMQ + MassTransit | — | — | ⏳ Marco 5 / v2 |
| Agentes, MCP, evals | — | — | ⏳ pós-MVP |
| Microfrontend (painel institucional) | — | — | ⏳ pós-beta |
