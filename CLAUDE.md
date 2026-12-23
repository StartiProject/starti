# StartTI: regras do repositório

O StartTI é um orientador de carreira em tecnologia com IA. Ele descobre o perfil de quem quer entrar na área,
indica de 1 a 3 trilhas e acompanha um plano de 30 dias. O repositório também é um portfólio: cada stack
precisa resolver um problema real do produto e ter a decisão registrada num ADR.

## Repositórios do sistema (ADR 0013)

Este é o repositório da **plataforma**: não tem código de aplicação. Cada parte do sistema tem o seu repositório na
organização StartiProject, com CI, versão e `CLAUDE.md` próprios:

| Repositório | Stack | Papel |
|---|---|---|
| `starti-api` | .NET 10, Clean Architecture | API principal: contas, diagnóstico, planos |
| `starti-app` | Expo (React Native + web) | App da pessoa usuária, no navegador e no celular |
| `starti-web` (a renomear para `starti-cms`) | Angular 22 | CMS: curadoria e revisão do conteúdo |
| `starti-cms-api` | Python 3.13 + FastAPI | Conteúdo e toda a camada de IA (RAG, geração, evals) |
| `starti` (este) | Markdown, Docker Compose | Specs, ADRs, Scrum, mapa dos fluxos e o compose do sistema |

```
specs/               uma pasta por sprint (sprint-NN-tema): README.md (visão da sprint), requirements.md, design.md, tasks.md
docs/adr/            decisões de arquitetura, uma por arquivo
docs/arquitetura/    mapa dos fluxos (fluxos.md): para onde cada ação leva, com links para os arquivos
docs/scrum/          processo: roadmap, Product Backlog, Definition of Done, review e retro de cada sprint
docs/portfolio/      matriz de stacks: onde cada uma está no código e qual ADR a justifica
compose/             script de clone e inicialização do banco usados pelo docker-compose.yml
```

## Regras

- **Nenhum código de aplicação aqui.** Regra de código fica no `CLAUDE.md` do repositório do código.
- **Uma story que atravessa repositórios** vira uma tarefa em cada um. Entregue primeiro quem fornece o contrato
  (a API), depois quem consome.
- **Links para código** apontam para o repositório certo (`https://github.com/StartiProject/<repo>/blob/main/...`).
- **Mapa dos fluxos:** fluxo novo ou alterado (endpoint, caso de uso, tabela, tela) atualiza
  `docs/arquitetura/fluxos.md` na mesma tarefa, com diagrama Mermaid vertical (lido no celular) e links para os arquivos.
- **Segredos fora do git:** as credenciais e a chave do compose são só para o ambiente local.
- **Sem dados de empregadores ou clientes:** o projeto recria padrões a partir do zero.
- **Escopo:** ideia nova que não está na spec vai para `docs/scrum/product-backlog.md`, não para o código.
- **Decisão estrutural** (repositórios, stacks, escopo) é perguntada ao Product Owner antes, nunca embutida num plano.

## Como rodar o sistema inteiro

```bash
./compose/clonar.sh                # clona os outros repositórios ao lado deste
docker compose up --build          # app :8080, CMS :8081, API :5080, Python :5090, RabbitMQ :15672, e-mail :8025
```

A conta de curadoria local é a do e-mail `curadoria@startti.local` (ou o de `CURATOR_EMAIL`): cadastre-a pelo app e
entre no CMS. Para desenvolver uma parte com recarga, siga o `CLAUDE.md` do repositório dela.

## Verificações (o CI roda as mesmas)

```bash
python3 .github/scripts/checar_links.py
```

## Fluxo de trabalho (Scrum, ver `docs/scrum/README.md`)

1. **Planning:** o Product Owner escolhe quais itens saem do Product Backlog e entram na sprint. Com a escolha, crie o
   marco (milestone) da sprint e ligue as issues a ele. Nunca escreva a spec antes dessa escolha.
2. **Spec:** escreva `specs/sprint-NN-tema/` (requisitos, desenho e tarefas) das histórias escolhidas, na branch
   `sprint-NN/spec`. Histórias, seções do desenho e tarefas apontam umas para as outras e para as issues, e as issues
   ganham a seção "Na spec". O `README.md` da pasta é a visão da sprint, lida no nível de história:
   apresentação (objetivo e o que será feito), Definition of Done da sprint (o que dá para fazer na aplicação ao
   terminar), painel e, por história, as funcionalidades com desenho, tarefa e situação (modelo: `specs/README.md`).
   Só comece o código depois da aprovação do Product Owner.
3. **Desenvolvimento:** branch `sprint-NN/feat` em cada repositório tocado, uma tarefa por vez, com testes. Commits citam a tarefa ou a story
   (`T10: ...`). Marque a caixa no `tasks.md` e atualize a situação na visão da sprint.
4. **Definition of Done:** confira `docs/scrum/definition-of-done.md` antes de dar uma story ou a sprint por pronta.
5. **Fechamento:** cada repositório tocado na sprint sobe a própria versão. O `VERSION` deste repositório é a versão
   do sistema (o incremento da sprint); o merge na `main` cria a tag e a release, o ponto de restauração.
6. **Review e retrospectiva** em `docs/scrum/sprints/sprint-NN.md`, e a seção "O que foi entregue" da visão da sprint
   preenchida. Decisão de arquitetura vira ADR.
7. Se um erro da IA se repetir, corrija a regra neste arquivo (ação de retrospectiva), não só o código.
