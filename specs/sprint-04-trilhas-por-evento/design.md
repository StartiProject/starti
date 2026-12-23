# Sprint 4: desenho

**Navegação:** [Visão da sprint](README.md) · [Requisitos](requirements.md) · Desenho (este) · [Tarefas](tasks.md) · [Marco no GitHub](https://github.com/StartiProject/starti/milestone/5)

## Visão geral

> **Atende:** [US-23](requirements.md#us-23-receber-as-trilhas-recomendadas) · [US-30](requirements.md#us-30-recuperar-a-senha-por-e-mail) · [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) · **Tarefas:** [T3](tasks.md#t3) a [T10](tasks.md#t10)

```mermaid
flowchart TD
  app["App: Concluir diagnóstico"]:::front --> api["API: POST .../complete"]:::api
  api --> tx[("mesma transação:<br/>diagnostic_attempts + outbox_messages")]:::db
  tx -.-> relay["Worker: relay da outbox<br/>(a cada 1 s)"]:::infra
  relay --> ex[["exchange startti.events<br/>diagnostico.concluido"]]:::mq
  ex --> q[["fila recomendacao.diagnostico-concluido"]]:::mq
  q --> cons["Worker: consumidor<br/>inbox + TrailRecommender"]:::app
  cons --> rec[("recommendations")]:::db
  q -. falhou 3 vezes .-> dlq[["...dlq"]]:::mq
  app2["App: aba Níveis"]:::front --> get["API: GET /api/recommendation"]:::api --> rec
  ex --> q2[["fila conta.recuperacao-de-senha"]]:::mq
  q2 --> mail["Worker: gera o link e envia o e-mail"]:::app --> smtp["SMTP<br/>(servidor de teste no compose)"]:::infra
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
  classDef infra fill:#fce4ec,stroke:#ad1457,color:#880e4f
  classDef mq fill:#fff3e0,stroke:#ef6c00,color:#e65100
```

A API não conhece o RabbitMQ: ela só grava na outbox. O Worker faz as duas pontas (publica a outbox e consome as
filas). O pedido de recuperação de senha segue o mesmo caminho até a fila `conta.recuperacao-de-senha`.
Assim a API não cai nem fica lenta se o broker cair (R-06.3), e o `docker compose` sem o Worker continua servindo o app.

## Projetos no `starti-api`

> **Atende:** [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) · **Tarefas:** [T4](tasks.md#t4)

| Projeto | Papel nesta sprint |
|---|---|
| `StartTI.Domain` | `TrailCatalog`, `TrailRecommender` (regra pura), `Recommendation`, `TrailChoice` e `PasswordResetToken` |
| `StartTI.Application` | eventos de integração, porta `IOutbox`, casos de uso `RecommendTrails`, `GetRecommendation`, `ChooseTrail`, `RequestPasswordReset`, `SendPasswordResetEmail` e `ResetPassword`; porta `IEmailSender` |
| `StartTI.Persistence` | tabelas `outbox_messages`, `inbox_messages`, `recommendations`, `trail_choices`, `password_reset_tokens` e a migration |
| `StartTI.Infrastructure` | catálogo de trilhas lido do YAML (como o questionário, ADR 0010) e `SmtpEmailSender` (MailKit) |
| `StartTI.Messaging.RabbitMq` (novo) | conexão, topologia, publicador com confirmação e consumidor com retry e DLQ |
| `StartTI.Worker` (novo) | `BackgroundService` do relay e do consumidor; imagem Docker própria |

`StartTI.Messaging.RabbitMq` é a única referência ao `RabbitMQ.Client`. A troca por outra biblioteca fica isolada nele.

## Outbox

> **Atende:** [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) (R-06.1 a R-06.3) · **Tarefas:** [T3](tasks.md#t3) · [T4](tasks.md#t4)

`outbox_messages`: `id` (uuid, vira o `messageId`), `type`, `payload` (jsonb), `occurred_at`, `sent_at`, `attempts`,
`last_error`.

- `CompleteDiagnosticHandler` chama `IOutbox.Add(new DiagnosticoConcluido(...))` antes do `Commit`. O `IOutbox` só
  adiciona a linha no `DbContext`: o evento sai na mesma transação que conclui o diagnóstico.
- O relay do Worker lê até 50 pendentes com `FOR UPDATE SKIP LOCKED` (duas instâncias não publicam a mesma), publica
  com *publisher confirms* e grava `sent_at`. Se o broker não confirma, soma `attempts`, grava `last_error` e tenta no
  próximo ciclo, com espera crescente de até 30 s.
- A entrega é **pelo menos uma vez**: se o Worker cai entre publicar e gravar `sent_at`, a mensagem sai de novo. Quem
  garante o efeito único é a inbox.

## Eventos

> **Atende:** [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) (R-06.7, R-06.8) · **Tarefas:** [T3](tasks.md#t3) · [T9](tasks.md#t9)

```json
{ "messageId": "…", "type": "diagnostico.concluido.v1", "occurredAt": "…",
  "data": { "diagnosticId": "…", "userId": "…", "questionnaireVersion": "v1" } }
```

`recuperacao-de-senha.solicitada.v1` leva só `requestId` e `userId`. Nos dois, o consumidor lê o resto do banco, então
nenhum dado pessoal nem segredo fica na fila nem na DLQ.

## Topologia no RabbitMQ

> **Atende:** [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) (R-06.5) · **Tarefas:** [T4](tasks.md#t4) · [T5](tasks.md#t5)

| Nome | Tipo | Para quê |
|---|---|---|
| `startti.events` | exchange topic, durável | todos os eventos de integração |
| `recomendacao.diagnostico-concluido` | fila quorum, ligada por `diagnostico.concluido.*` | o consumidor da recomendação |
| `recomendacao.diagnostico-concluido.retry.{1,2,3}` | filas com TTL de 5 s, 30 s e 2 min, que devolvem à fila principal | retry com intervalo crescente |
| `recomendacao.diagnostico-concluido.dlq` | fila durável | mensagem que falhou 3 vezes, com o erro no cabeçalho |
| `conta.recuperacao-de-senha` (+ `.retry.{1,2,3}` e `.dlq`) | as mesmas regras | o consumidor do e-mail de recuperação |

O Worker declara a topologia ao subir (idempotente), com o mesmo código para as duas filas. Consumidor com `ack` manual e `prefetch` 10: confirma só depois de
gravar. Em falha, publica na fila de retry da tentativa seguinte (cabeçalho `x-attempt`) e confirma a original; na
quarta falha, publica na DLQ.

## Inbox

> **Atende:** [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) (R-06.4) · [US-30](requirements.md#us-30-recuperar-a-senha-por-e-mail) · **Tarefas:** [T5](tasks.md#t5) · [T7](tasks.md#t7) · [T10](tasks.md#t10)

`inbox_messages`: `message_id` + `consumer` (chave composta), `processed_at`. Se a chave já existe, o consumidor
confirma a mensagem e não faz nada.

- **Recomendação:** grava a inbox e a recomendação na mesma transação.
- **E-mail de recuperação:** o envio por SMTP não entra numa transação do banco. A ordem é: grava (ou substitui) o
  token do `requestId` → envia o e-mail → grava a inbox. Se o SMTP falha, a inbox não foi gravada, e o retry gera um
  token novo para o mesmo pedido (o anterior nunca chegou a ninguém). Se o e-mail saiu e a inbox falhou, a pessoa pode
  receber dois e-mails, e só o último link vale. É o preço do "pelo menos uma vez", e fica escrito no ADR.

## Recomendação

> **Atende:** [US-23](requirements.md#us-23-receber-as-trilhas-recomendadas) · **Tarefas:** [T1](tasks.md#t1) · [T6](tasks.md#t6) · [T7](tasks.md#t7)

### Catálogo de trilhas

Arquivo `content/trilhas/v1.yaml`. Conteúdo curado como código (ADR 0010), validado no CI como o questionário. Cada trilha tem pesos sobre as cinco
dimensões do perfil (somam 1). Proposta para o Product Owner revisar na T1:

| Trilha | Lógica | Visual | Pessoas | Dados | Qualidade |
|---|---|---|---|---|---|
| Desenvolvimento back-end | 0,6 | — | — | 0,2 | 0,2 |
| Desenvolvimento front-end | 0,4 | 0,4 | — | — | 0,2 |
| Dados e análise | 0,3 | — | — | 0,6 | 0,1 |
| Qualidade e testes | 0,3 | — | — | — | 0,7 |
| UX e design de interfaces | — | 0,6 | 0,3 | — | 0,1 |
| Suporte e infraestrutura | 0,3 | — | 0,4 | — | 0,3 |
| Produto e agilidade | — | 0,1 | 0,5 | 0,3 | 0,1 |

### Regra da recomendação

`TrailRecommender`, regra pura no domínio:

1. Afinidade de cada trilha = soma de `peso × nota da dimensão` (de 0 a 100).
2. Entram as trilhas com afinidade de pelo menos 60, da maior para a menor, no máximo 3.
3. Se nenhuma passa de 60, entra só a de maior afinidade, com `balanced = true` (o aviso de perfil equilibrado).
4. O porquê de cada trilha são as duas dimensões que mais contribuíram (`peso × nota`), com o nome e a nota.

Empate é decidido pela ordem do catálogo, para o resultado ser sempre o mesmo.

### Tabela e endpoint

`recommendations`: `id`, `user_id`, `diagnostic_id` (único), `catalog_version`, `items` (jsonb), `balanced`,
`created_at`.

`GET /api/recommendation` lê a recomendação do último diagnóstico concluído da pessoa:

| Situação | Resposta |
|---|---|
| Sem diagnóstico concluído | `404` (ProblemDetails) |
| Diagnóstico concluído, recomendação ainda não calculada | `200` com `{ "status": "pending", "previous": <a anterior ou null> }` |
| Pronta | `200` com `{ "status": "ready", "diagnosticId", "createdAt", "balanced", "trails": [...], "chosenTrailId" }` |

Cada item de `trails`: `id`, `name`, `description`, `affinity`, `reasons` (`[{ dimensionId, name, score }]`).
`chosenTrailId` é a trilha atual (US-24), ou `null`. A trilha atual vem também em `pending`.

## Escolha da trilha

> **Atende:** [US-24](requirements.md#us-24-escolher-a-minha-trilha) · **Tarefas:** [T8](tasks.md#t8) · [T11](tasks.md#t11)

`trail_choices`: `user_id` (chave), `trail_id`, `recommendation_id`, `chosen_at`. Uma linha por pessoa: trocar é
atualizar.

`PUT /api/recommendation/choice` com `{ "trailId": "dados" }`:

- `204` se a trilha está na recomendação pronta mais recente da pessoa; grava ou troca a escolha e o evento de
  auditoria `TrailChosen`.
- `400` (ProblemDetails) se a trilha não está nela; `404` se não há recomendação pronta.

Refazer o diagnóstico não apaga a escolha. O `GET` diz se a trilha atual está fora da recomendação nova
(`chosenTrailOutdated: true`), para o aviso da US-24.

## Recuperação de senha

> **Atende:** [US-30](requirements.md#us-30-recuperar-a-senha-por-e-mail) · **Tarefas:** [T9](tasks.md#t9) · [T10](tasks.md#t10) · [T12](tasks.md#t12)

```mermaid
flowchart TD
  t1["App: Esqueci a senha"]:::front --> e1["POST /api/auth/password-reset<br/>com rate limiting"]:::api
  e1 --> u1["RequestPasswordReset:<br/>conta existe?"]:::app
  u1 -->|sim| o1[("outbox: recuperacao-de-senha.solicitada")]:::db
  e1 --> r1["202, a mesma resposta nos dois casos"]:::front
  o1 -.-> w1["Worker: SendPasswordResetEmail"]:::app
  w1 --> tk[("password_reset_tokens:<br/>hash, expira em 30 min")]:::db
  w1 --> m1["e-mail com o link"]:::infra
  m1 --> t2["App: /redefinir-senha?token=…"]:::front --> e2["POST /api/auth/password-reset/confirm"]:::api
  e2 --> u2["ResetPassword: troca a senha,<br/>usa o token, revoga as sessões"]:::app
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
  classDef infra fill:#fce4ec,stroke:#ad1457,color:#880e4f
```

- **Pedido:** `POST /api/auth/password-reset` com `{ "email" }` responde sempre `202`, com o mesmo tempo de resposta
  aproximado, para não revelar quem tem conta. Política de rate limiting própria (`password-reset`), por IP e por
  e-mail. Se a conta existe, grava o evento na outbox e o evento de auditoria `PasswordResetRequested`.
- **Token:** o consumidor gera 32 bytes aleatórios e grava só o hash (SHA-256) em `password_reset_tokens`
  (`id`, `user_id`, `token_hash`, `expires_at`, `used_at`, `request_id`). Um token novo invalida os anteriores da
  mesma conta. O token em claro só existe no e-mail.
- **Link:** `{App:PublicUrl}/redefinir-senha?token=…`. Na web, abre a tela pelo `linking` do app; no celular, o mesmo
  endereço com o prefixo `startti://`. `App:PublicUrl` vem da configuração (no compose, `http://localhost:8080`).
- **Troca:** `POST /api/auth/password-reset/confirm` com `{ "token", "newPassword" }`. Valida a senha com as regras do
  cadastro (`PasswordRules`), confere hash, validade e uso, troca o hash da senha, marca o token como usado, revoga
  todos os refresh tokens da conta e grava `PasswordReset` na auditoria. Token inválido, usado ou vencido responde
  `400` com a mesma mensagem.
- **E-mail:** `IEmailSender` na Application, `SmtpEmailSender` com MailKit na Infrastructure. Texto simples e HTML, em
  português, sem dado além do primeiro nome. Nunca vai para o log o token nem o e-mail completo (regra do ADR 0008).

## App

> **Atende:** [US-23](requirements.md#us-23-receber-as-trilhas-recomendadas) · [US-24](requirements.md#us-24-escolher-a-minha-trilha) · [US-30](requirements.md#us-30-recuperar-a-senha-por-e-mail) · **Tarefas:** [T11](tasks.md#t11) · [T12](tasks.md#t12)

- `startiApi` ganha `useRecommendationQuery`. Com `status: "pending"`, a consulta repete a cada 2 s por até 30 s
  (`pollingInterval`), depois para e mostra o aviso da US-23.
- A aba Níveis ganha a seção "Trilhas para você", acima das notas. Enquanto `pending`, mostra a anterior (se houver)
  com o aviso "Calculando as suas trilhas…".
- **Piloto do padrão visual novo:** a seção usa um `TrailCard` novo, com tokens de espaçamento, raio e tipografia
  definidos num arquivo próprio do tema. Se o Product Owner aprovar o visual na review, ele vira a base da revisão de UX.
- Ao concluir o diagnóstico, o cache de `recommendation` é invalidado.
- **US-24:** o `TrailCard` ganha "Seguir esta trilha" (ou o selo "Sua trilha atual"). A aba Início mostra a trilha
  atual ou "Escolha a sua trilha" como próximo passo.
- **US-30:** o login ganha o link "Esqueci a senha", que abre a tela `EsqueciSenha` (e-mail). A tela `RedefinirSenha`
  (`/redefinir-senha`) lê o token do endereço e pede a senha nova duas vezes, com as regras do cadastro em zod. As
  duas telas ficam na pilha de quem não tem sessão, e também abrem com sessão (o link pode chegar com a pessoa logada).

## Compose da plataforma

> **Atende:** [EN-07](requirements.md#en-07-rabbitmq-worker-e-e-mail-de-teste-no-compose) · **Tarefas:** [T2](tasks.md#t2)

- `rabbitmq`: imagem `rabbitmq:4-management`, painel em `:15672`, com healthcheck. Usuário e senha só locais, no
  compose, como os do banco.
- `worker`: imagem do `starti-api` com o alvo `worker` no Dockerfile, `depends_on` com `condition: service_healthy`
  no banco, no RabbitMQ, no Mailpit e na API. A API ganha um healthcheck (`/health/ready`): ela só abre a porta depois
  de aplicar as migrations, que criam as tabelas da outbox e da inbox.
- `mailpit`: servidor de e-mail de teste. Recebe o SMTP do Worker em `:1025` e mostra a caixa de entrada em `:8025`.
  Não entrega nada para fora.

## ADR 0018

> **Atende:** [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) · **Tarefas:** [T1](tasks.md#t1)

Mensageria com RabbitMQ: `RabbitMQ.Client` com outbox e inbox próprios, relay no Worker. Compara com MassTransit
(o que ele faria por nós, com o código lado a lado) e com Kafka (fila × log), para a conversa de entrevista.

## Mapa dos fluxos

> **Tarefas:** [T13](tasks.md#t13)

- Fluxo 10 (concluir o diagnóstico) passa a gravar o evento na outbox.
- Fluxos novos: 13 (publicar eventos da outbox), 14 (calcular a recomendação, com retry e DLQ), 15 (ver e escolher a
  trilha) e 16 (recuperar a senha).
