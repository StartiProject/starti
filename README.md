# StartTI

Orientador de carreira em tecnologia com IA: descobre o perfil de quem quer entrar na área, indica de 1 a 3
trilhas possíveis e acompanha a pessoa num plano prático de 30 dias.

![Área logada do Marco 1](docs/marco-1-inicio.png)

## Estado atual: Marco 1 (v0.2.0)

Dá para criar conta, entrar e continuar logado. O cadastro registra o aceite dos termos (LGPD), a senha fica em hash,
a sessão usa JWT curto com token de renovação em cookie `HttpOnly` (com rotação e detecção de reuso), o login tem
rate limiting e cada evento de conta vai para uma trilha de auditoria. Os logs não mostram senha, token nem e-mail aberto.

| Cadastro | Área logada |
|---|---|
| ![Cadastro](docs/marco-1-cadastro.png) | ![Área logada](docs/marco-1-inicio.png) |

| Marco | Entrega | Status |
|---|---|---|
| 0 | App abre: estrutura, banco, CI | ✅ |
| 1 | Cadastro e login reais, consentimento LGPD | ✅ |
| 2 | Diagnóstico (sem IA) e perfil | ⏳ |
| 3 | Recomendação de trilhas (regras → RAG) | ⏳ |
| 4 | Camada de IA: explicação personalizada e conversa | ⏳ |
| 5 | Plano de 30 dias, check-in e deploy da demo | ⏳ |

## Stack

- **API:** .NET 10 (LTS), Clean Architecture, CQRS (mediador próprio + FluentValidation), EF Core, PostgreSQL + pgvector,
  JWT + refresh token em cookie, Serilog, rate limiting
- **Testes:** xUnit, Testcontainers (Postgres real), Vitest
- **Web:** Angular 22 com signals, `httpResource`, Angular Material, interceptors e guards funcionais
- **Infra:** Docker Compose, nginx, GitHub Actions (CI e releases por marco)

As decisões estão em [`docs/adr/`](docs/adr) e o mapa de stacks em [`docs/portfolio/matriz-de-stacks.md`](docs/portfolio/matriz-de-stacks.md).

## Rodando

```bash
docker compose up --build
```

Abra http://localhost:8080. Detalhes de desenvolvimento e testes estão no [`CLAUDE.md`](CLAUDE.md).
