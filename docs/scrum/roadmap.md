# Roadmap

Seis sprints de 2 semanas (~20 h cada) levam ao MVP. Cada sprint entrega um incremento usável e uma release.

| Sprint | Épico | Sprint Goal | Stacks em destaque | Incremento | Status |
|---|---|---|---|---|---|
| 0 | Fundação técnica | A aplicação abre: web, API e banco rodando de ponta a ponta, com CI | .NET 10, Angular 22, Postgres + pgvector, Docker, GitHub Actions | v0.1.0 | ✅ |
| 1 | Contas e privacidade | Uma pessoa cria a conta, aceita os termos e entra com segurança | JWT + refresh rotativo, CQRS, FluentValidation, Serilog, Testcontainers, Angular Material | v0.2.0 | ✅ |
| 2 | Diagnóstico | A pessoa responde ao diagnóstico e vê o próprio perfil (sem IA) | Formulários dinâmicos, modelagem do perfil, curadoria versionada em Git | v0.3.0 | ✅ |
| 3 | App do usuário e base do CMS | A pessoa usa o StartTI pelo app (web e celular), e a curadoria entra no CMS | Expo (React Native + web), React Navigation, Redux Toolkit + RTK Query, Python + FastAPI, SQLAlchemy + Alembic, JWT compartilhado | v0.4.0 | ✅ |
| 4 | Recomendação | A pessoa recebe de 1 a 3 trilhas, com o porquê, calculadas por um evento, escolhe a sua e recupera a senha por e-mail (3 semanas) | RabbitMQ (`RabbitMQ.Client`), outbox e inbox, Worker .NET, retry e dead-letter queue, e-mail pela fila | v0.5.0 | 🔍 em review ([visão da sprint](../../specs/sprint-04-trilhas-por-evento/README.md)) |
| — | IA | Explicação personalizada das trilhas e conversa curta sobre elas | RAG com pgvector e embeddings, LLM com provedor trocável, evals (serviço Python) | — | ⏳ a replanejar |
| — | Plano e demo | Plano de 30 dias com check-in semanal e demo online | Mensageria, deploy em free tier | — | ⏳ a replanejar |

A Sprint 3 entrou antes da Recomendação para separar o sistema em repositórios e stacks próprios (ADRs 0013 a 0017).
As sprints seguintes estão sendo replanejadas a partir dos épicos de produto (P01 a P07) nas issues.

Depois do MVP, o [Product Backlog](product-backlog.md) guarda os épicos seguintes (agentes, MCP, painel B2B).
