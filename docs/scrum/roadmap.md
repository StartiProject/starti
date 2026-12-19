# Roadmap (v2)

Ritmo de ~10 h por semana: sprints de 2 semanas com ~20 h. Cada sprint entrega um incremento usável e uma release, e traz
as stacks que o produto passa a precisar naquele momento. Os critérios de aceite de cada stack estão nos
[épicos técnicos](../../specs/epicos/README.md).

A v2 muda a ordem da v1: o deploy público vem antes da IA, e mensageria, cache e observabilidade entram assim que o
produto cria a necessidade.

| Sprint | Período (aprox.) | Sprint Goal | Épicos técnicos | Incremento | Status |
|---|---|---|---|---|---|
| 0 | — | A aplicação abre: web, API e banco de ponta a ponta, com CI | — | v0.1.0 | ✅ |
| 1 | — | Uma pessoa cria a conta, aceita os termos e entra com segurança | — | v0.2.0 | ✅ |
| 2 | — | A pessoa responde ao diagnóstico e vê o próprio perfil | — | v0.3.0 | ✅ |
| 3 | 21/12 – 03/01 | A pessoa recebe de 1 a 3 trilhas, com o porquê, calculadas por um evento | E01 mensageria, E04 RabbitMQ no compose | v0.4.0 | ⏳ |
| 4 | 04/01 – 17/01 | O StartTI está no ar para pessoas reais, com deploy automático e exclusão de conta | E03 GCP, E08 CI/CD | v0.5.0 | ⏳ |
| 5 | 18/01 – 31/01 | Erros entre a API e a fila aparecem num trace; login protegido em várias instâncias | E07 OpenTelemetry, E05 Redis | v0.6.0 | ⏳ |
| 6 | 01/02 – 14/02 | Plano de 30 dias com check-in semanal e painel de progresso | E02 eventos + CQRS (leitura) | v0.7.0 | ⏳ |
| 7 | 15/02 – 28/02 | A IA explica cada trilha citando o conteúdo curado | E09 RAG + LLM | v0.8.0 | ⏳ |
| 8 | 01/03 – 14/03 | Medir e comparar: acessibilidade, performance e alternativas | E10 WCAG, E11 Kafka/gRPC, E06 decisão de bancos | v0.9.0 | ⏳ |

**Folga:** a Sprint 3 é a mais cheia (recomendação por regras + mensageria, ~22 h). Se apertar, a dead-letter queue
(R-01.5) passa para a Sprint 4 e a sprint não estica.

## Arquitetura alvo (Sprint 7)

```mermaid
flowchart LR
  web[Web Angular<br/>Cloud Run] --> api[API .NET 10<br/>Cloud Run]
  api --> db[(PostgreSQL<br/>+ pgvector)]
  api -- outbox --> mq[[RabbitMQ]]
  mq --> worker[Consumidores<br/>recomendação · projeções · IA]
  worker --> db
  worker --> llm[Provedor de IA<br/>Microsoft.Extensions.AI]
  api --> redis[(Redis<br/>cache · rate limit)]
  api -.-> otel[OpenTelemetry]
  worker -.-> otel
```

## Entregáveis de portfólio por sprint

- **ADR curto** para cada stack que entra (por que ela, e qual alternativa ficou de fora).
- **README** atualizado com o diagrama da arquitetura daquele momento e as capturas da review.
- **Demo pública** a partir da Sprint 4.
- **Rascunho de post** para o LinkedIn no fechamento de cada sprint: o problema do produto, a stack que o resolveu e
  um aprendizado. Fica fora do repositório; o autor revisa e publica.

Depois do MVP, o [Product Backlog](product-backlog.md) guarda os épicos seguintes (agentes, MCP, match com vagas,
painel B2B com microfrontend, app mobile).
