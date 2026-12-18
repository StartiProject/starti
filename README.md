# StartTI

Orientador de carreira em tecnologia com IA: descobre o perfil de quem quer entrar na área, indica de 1 a 3
trilhas possíveis e acompanha a pessoa num plano prático de 30 dias.

![Página inicial do Marco 0](docs/marco-0-home.png)

## Estado atual: Marco 0 (v0.1.0)

A aplicação abre e as três partes conversam entre si: o front em Angular mostra o status da API,
e a API verifica o banco (PostgreSQL com pgvector) no health check.

| Marco | Entrega | Status |
|---|---|---|
| 0 | App abre: estrutura, banco, CI | ✅ |
| 1 | Cadastro e login reais, consentimento LGPD | ⏳ |
| 2 | Diagnóstico (sem IA) e perfil | ⏳ |
| 3 | Recomendação de trilhas (regras → RAG) | ⏳ |
| 4 | Camada de IA: explicação personalizada e conversa | ⏳ |
| 5 | Plano de 30 dias, check-in e deploy da demo | ⏳ |

## Stack

- **API:** .NET 10 (LTS), Clean Architecture, EF Core, PostgreSQL + pgvector
- **Web:** Angular 22 com signals e `httpResource`
- **Infra:** Docker Compose, nginx, GitHub Actions (CI e releases por marco)

As decisões estão em [`docs/adr/`](docs/adr) e o mapa de stacks em [`docs/portfolio/matriz-de-stacks.md`](docs/portfolio/matriz-de-stacks.md).

## Rodando

```bash
docker compose up --build
```

Abra http://localhost:8080. Detalhes de desenvolvimento e testes estão no [`CLAUDE.md`](CLAUDE.md).
