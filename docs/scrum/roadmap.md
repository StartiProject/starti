# Roadmap

Seis sprints de 2 semanas (~20 h cada) levam ao MVP. Cada sprint entrega um incremento usável e uma release.

| Sprint | Épico | Sprint Goal | Stacks em destaque | Incremento | Status |
|---|---|---|---|---|---|
| 0 | Fundação técnica | A aplicação abre: web, API e banco rodando de ponta a ponta, com CI | .NET 10, Angular 22, Postgres + pgvector, Docker, GitHub Actions | v0.1.0 | ✅ |
| 1 | Contas e privacidade | Uma pessoa cria a conta, aceita os termos e entra com segurança | JWT + refresh rotativo, CQRS, FluentValidation, Serilog, Testcontainers, Angular Material | v0.2.0 | ✅ |
| 2 | Diagnóstico | A pessoa responde ao diagnóstico e vê o próprio perfil (sem IA) | Formulários dinâmicos, modelagem do perfil, curadoria versionada em Git | v0.3.0 | 📝 em planejamento |
| 3 | Recomendação | A pessoa recebe de 1 a 3 trilhas, com o porquê de cada uma | Regras → RAG com pgvector e embeddings | v0.4.0 | ⏳ |
| 4 | IA | Explicação personalizada e conversa curta sobre as trilhas | Microsoft.Extensions.AI, provedor trocável, Polly, evals | v0.5.0 | ⏳ |
| 5 | Plano e demo | Plano de 30 dias com check-in semanal e demo online | BackgroundService → RabbitMQ + MassTransit, deploy em free tier | v0.6.0 | ⏳ |

Depois do MVP, o [Product Backlog](product-backlog.md) guarda os épicos seguintes (agentes, MCP, painel B2B).
