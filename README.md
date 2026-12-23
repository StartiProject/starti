# StartTI

Orientador de carreira em tecnologia com IA: descobre o perfil de quem quer entrar na área, indica de 1 a 3
trilhas possíveis e acompanha a pessoa num plano prático de 30 dias.

![Perfil da Sprint 2](docs/img/sprint-02-perfil.png)

## Repositórios

O sistema é dividido em repositórios na organização StartiProject ([ADR 0013](docs/adr/0013-repositorios-separados-na-organizacao.md)).
Este é o da **plataforma**: specs, decisões, processo e o compose que sobe tudo.

| Repositório | Stack | Papel |
|---|---|---|
| [`starti-api`](https://github.com/StartiProject/starti-api) | .NET 10 | API principal: contas, diagnóstico, planos |
| [`starti-app`](https://github.com/StartiProject/starti-app) | Expo (React Native + web) | App da pessoa usuária, no navegador e no celular |
| [`starti-web`](https://github.com/StartiProject/starti-web) | Angular 22 | CMS da curadoria (a renomear para `starti-cms`) |
| [`starti-cms-api`](https://github.com/StartiProject/starti-cms-api) | Python + FastAPI | Conteúdo e camada de IA, com revisão humana |

## Estado atual: Sprint 4 em review (v0.5.0)

Ao concluir o diagnóstico, a pessoa recebe de 1 a 3 trilhas, cada uma com o porquê, escolhe a que vai seguir e a vê na
aba Início. O cálculo roda num Worker à parte, disparado por um evento no RabbitMQ: a API grava o evento na mesma
transação (outbox), responde na hora e nada se perde se a fila cair. O consumidor não repete o efeito de uma mensagem
repetida (inbox), tenta de novo três vezes e manda o que falhou para a fila de falhas. Pela mesma fila sai o e-mail de
recuperação de senha, com link de uso único que encerra as outras sessões.

| Trilhas com o porquê | Trilha atual no Início | Mensagem na fila de falhas |
|---|---|---|
| ![Trilhas para você](docs/img/sprint-04-trilhas.png) | ![Sua trilha](docs/img/sprint-04-inicio-trilha.png) | ![Fila de falhas no RabbitMQ](docs/img/sprint-04-dlq.png) |

### Sprint 3 (v0.4.1)

A pessoa usa o StartTI por um app em Expo, o mesmo código no navegador e no celular: cria a conta, faz o diagnóstico
em etapas (pode parar e continuar em outro aparelho) e vê os seus níveis. No celular, o token de renovação fica no
armazenamento seguro do sistema. O front Angular virou o CMS da curadoria: só contas com perfil de curadoria entram,
e a fila de revisão já lê o serviço Python, que tem banco próprio com pgvector e valida o mesmo JWT da API.

| App: retomada no celular | App: perfil | CMS: fila da curadoria |
|---|---|---|
| ![Início com Continuar](docs/img/sprint-03-app-inicio-retomar.png) | ![Perfil](docs/img/sprint-03-app-perfil.png) | ![Fila de revisão](docs/img/sprint-03-cms-fila.png) |

### Sprint 2 (v0.3.0)

A pessoa responde a um diagnóstico de 15 perguntas em 3 etapas, pode parar e continuar depois (até em outro
aparelho) e vê o próprio perfil em cinco dimensões, com as duas mais fortes explicadas. O questionário é conteúdo
curado em YAML, versionado e validado no CI; as respostas ficam em `jsonb` com concorrência otimista. Os termos
subiram para a versão 2027-01, e quem aceitou a anterior aceita de novo antes de continuar.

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
| 3 | App do usuário em Expo e base do CMS | v0.4.0 | ✅ |
| 4 | Trilhas recomendadas por evento (RabbitMQ) e recuperação de senha | v0.5.0 | 🔍 em review |

As sprints seguintes estão sendo replanejadas a partir do [backlog](docs/scrum/product-backlog.md) e dos épicos de
produto (P01 a P07) nas issues.

## Stack

- **API:** .NET 10 (LTS), Clean Architecture, CQRS (mediador próprio + FluentValidation), EF Core, PostgreSQL + pgvector,
  JWT + refresh token em cookie, Serilog, rate limiting
- **Testes:** xUnit, Testcontainers (Postgres, RabbitMQ e Mailpit reais no .NET; Postgres no Python), jest-expo + Testing Library, Vitest, pytest
- **App:** Expo (React Native + React Native Web), React Navigation, Redux Toolkit + RTK Query, styled-components, react-hook-form + zod, expo-secure-store
- **CMS:** Angular 22 com signals, `httpResource`, Angular Material, interceptors e guards funcionais
- **Conteúdo e IA:** Python 3.13, FastAPI, Pydantic, SQLAlchemy 2, Alembic, PyJWT, uv, Ruff e mypy
- **Conteúdo:** questionário curado em YAML (YamlDotNet), versionado no Git e validado no CI
- **Mensageria:** RabbitMQ (`RabbitMQ.Client`), outbox e inbox, Worker .NET, retry e dead-letter queue, MailKit + Mailpit
- **Infra:** Docker Compose, nginx, GitHub Actions (CI e uma release por sprint)

Para onde cada ação leva (tela → API → caso de uso → banco) está no [mapa dos fluxos](docs/arquitetura/fluxos.md).
As decisões estão em [`docs/adr/`](docs/adr) e o mapa de stacks em [`docs/portfolio/matriz-de-stacks.md`](docs/portfolio/matriz-de-stacks.md).

## Rodando

```bash
./compose/clonar.sh          # clona os outros repositórios ao lado deste
docker compose up --build
```

App em http://localhost:8080 e CMS em http://localhost:8081. O painel do RabbitMQ fica em http://localhost:15672
(`startti` / `startti`) e a caixa de e-mail de teste em http://localhost:8025. Detalhes estão no [`CLAUDE.md`](CLAUDE.md)
e no de cada repositório.
