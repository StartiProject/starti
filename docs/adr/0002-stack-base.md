# ADR 0002: Stack base do MVP

- **Status:** aceito; a linha "Web" foi substituída pelo [ADR 0014](0014-stacks-por-repositorio.md)
- **Data:** 2026-12-18

## Decisão

| Parte | Escolha | Motivo |
|---|---|---|
| API | .NET 10 com Clean Architecture | Versão LTS (suporte até nov/2028). O .NET 8 saiu de suporte em nov/2026 e o .NET 11 é STS. |
| Banco | PostgreSQL 17 + pgvector | Um só banco para dados relacionais e embeddings do RAG (Sprint 3), sem um serviço de vetores à parte. Tem free tier com pgvector. |
| ORM | EF Core 10 com snake_case | Migrations versionadas e checadas no CI. |
| Web | Angular 22, standalone, signals, `httpResource` | Continuidade com o protótipo anterior e com a experiência do autor. Zoneless por padrão. |
| Testes | xUnit + WebApplicationFactory; Vitest | Testes de integração da API em memória; Vitest é o padrão do Angular atual. |
| Execução local | Docker Compose | Um comando sobe web, API e banco. |

## Alternativas consideradas

- **SQL Server:** é a experiência mais forte do autor, mas o pgvector e os free tiers de Postgres pesaram mais.
  A camada de persistência fica isolada, então a troca continua possível.
- **React no front:** o doc de estratégia deixa em aberto. Angular aproveita o código e a experiência existentes.

## Consequências

- `TreatWarningsAsErrors` e analisadores ligados desde o início: o custo de manter limpo é menor agora.
- Os pacotes ficam fixados na linha 10.x enquanto a API estiver no .NET 10.
