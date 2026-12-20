# StartTI: regras do repositório

O StartTI é um orientador de carreira em tecnologia com IA. Ele descobre o perfil de quem quer entrar na área,
indica de 1 a 3 trilhas e acompanha um plano de 30 dias. O repositório também é um portfólio: cada stack
precisa resolver um problema real do produto e ter a decisão registrada num ADR.

## Estrutura

```
api/                 .NET 10 (LTS), Clean Architecture
  src/StartTI.Domain          entidades e regras de negócio puras. Não depende de nada.
  src/StartTI.Application     casos de uso e interfaces (portas). Depende só do Domain.
  src/StartTI.Infrastructure  serviços externos: JWT, hash de senha, camada de IA. Implementa portas da Application.
  src/StartTI.Persistence     EF Core + PostgreSQL (pgvector). Implementa portas da Application.
  src/StartTI.Api             controllers, composição de DI, configuração. Única camada que conhece todas.
  tests/StartTI.UnitTests     domínio, pipeline e serviços, sem banco
  tests/StartTI.Api.Tests     integração: WebApplicationFactory + Postgres real via Testcontainers (precisa de Docker)
content/             conteúdo curado em YAML (questionário; trilhas na Sprint 3), versionado (ADR 0010)
web/                 Angular 22 (standalone, signals, zoneless)
  src/app/core/      serviços e contratos com a API
  src/app/layout/    casca da aplicação (header etc.)
  src/app/pages/     uma pasta por tela, carregada sob demanda
specs/               uma pasta por sprint (sprint-NN-tema): requirements.md, design.md, tasks.md
docs/adr/            decisões de arquitetura, uma por arquivo
docs/arquitetura/    mapa dos fluxos (fluxos.md): para onde cada ação leva, com links para os arquivos
docs/scrum/          processo: roadmap, Product Backlog, Definition of Done, review e retro de cada sprint
docs/portfolio/      matriz de stacks: onde cada uma está no código e qual ADR a justifica
```

## Regras

- **Dependências entre camadas:** Domain ← Application ← (Infrastructure, Persistence) ← Api. Nunca o contrário.
- **Controller fino:** só recebe a requisição, chama o caso de uso e devolve a resposta. Lógica de negócio no controller é proibida.
- **Contratos explícitos:** a API devolve records de resposta (`XxxResponse`), nunca entidades do domínio.
- **Segredos fora do git:** nada de chave, senha real ou connection string de produção em `appsettings*.json`.
  Use variáveis de ambiente ou `dotnet user-secrets`. As credenciais `startti/startti` do compose são só para o ambiente local.
- **Datas** em UTC com `DateTimeOffset`, obtidas de `TimeProvider` (testável). **Ids** são `Guid` v7 gerados pela aplicação.
- **Banco:** nomes em snake_case (convenção aplicada pelo EF). Toda mudança de modelo vem com migration;
  o CI falha se o modelo e as migrations divergirem.
- **Front:** URLs da API sempre relativas (`/api/...`). Em dev o `proxy.conf.json` encaminha; em produção, o nginx.
- **Sem dados de empregadores ou clientes:** o projeto recria padrões a partir do zero. Não copie código, nomes internos
  ou estruturas de sistemas corporativos.
- **Escopo:** ideia nova que não está na spec vai para `docs/scrum/product-backlog.md`, não para o código.
- **Conteúdo curado:** versão publicada em `content/` não muda. Ajuste vira arquivo novo (`v2.yaml`) e a configuração
  aponta a versão atual. O build Docker da API usa a raiz do repositório como contexto para levar `content/`.
- **Casos de uso:** um comando ou consulta por classe (`IRequest<T>` + handler), validação em FluentValidation,
  erro de negócio como `Result`, nunca exceção. Mediador próprio em `Application/Messaging` (ADR 0006).
- **Dados sensíveis:** senha, token e cookie nunca vão para log; e-mail só mascarado. Evento de conta vai para `audit_events`.
- **Mapa dos fluxos:** fluxo novo ou alterado (endpoint, caso de uso, tabela, tela) atualiza
  `docs/arquitetura/fluxos.md` na mesma tarefa, com diagrama Mermaid vertical (lido no celular) e links para os arquivos.
- **Build sem avisos:** o .NET compila com `TreatWarningsAsErrors`. Não desligue regras sem justificar no `.editorconfig`.

## Como rodar

```bash
docker compose up --build          # tudo: web em :8080, API em :5080, Postgres em :5432
```

Desenvolvimento com recarga:

```bash
docker compose up -d db
cd api && dotnet run --project src/StartTI.Api     # http://localhost:5080 (aplica migrations em Development)
cd web && npm start                                # http://localhost:4200 (proxy para a API)
```

Sem `Jwt:SigningKey`, a API em Development gera uma chave aleatória a cada execução (as sessões caem ao reiniciar).
Para manter uma chave fixa na sua máquina:

```bash
cd api && dotnet user-secrets set "Jwt:SigningKey" "$(openssl rand -base64 48)" --project src/StartTI.Api
```

## Testes e verificações (o CI roda os mesmos)

```bash
cd api && dotnet build && dotnet test
cd api && dotnet tool restore && dotnet ef migrations has-pending-model-changes --project src/StartTI.Persistence --startup-project src/StartTI.Api
cd web && npx prettier --check "src/**/*.{ts,html,scss}" && npm run build && npm run test:ci
```

Nova migration:

```bash
cd api && dotnet ef migrations add NomeDaMudanca --project src/StartTI.Persistence --startup-project src/StartTI.Api -o Migrations
```

## Fluxo de trabalho (Scrum, ver `docs/scrum/README.md`)

1. **Planning:** escreva `specs/sprint-NN-tema/` (Sprint Goal, user stories `US-NN`, design, Sprint Backlog) na branch
   `sprint-NN/spec`. Só comece o código depois da aprovação do Product Owner.
2. **Desenvolvimento:** branch `sprint-NN/feat`, uma tarefa por vez, com testes. Commits citam a tarefa ou a story
   (`T10: ...`). Marque a caixa no `tasks.md`.
3. **Definition of Done:** confira `docs/scrum/definition-of-done.md` antes de dar uma story ou a sprint por pronta.
4. **Fechamento:** atualize `VERSION`, `api/Directory.Build.props` e `web/package.json` com o mesmo número.
   O merge na `main` cria a tag e a release (o incremento, ponto de restauração).
5. **Review e retrospectiva** em `docs/scrum/sprints/sprint-NN.md`. Decisão de arquitetura vira ADR.
6. Se um erro da IA se repetir, corrija a regra neste arquivo (ação de retrospectiva), não só o código.
