# Sprint 4: desenho

## Visão geral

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
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
  classDef infra fill:#fce4ec,stroke:#ad1457,color:#880e4f
  classDef mq fill:#fff3e0,stroke:#ef6c00,color:#e65100
```

A API não conhece o RabbitMQ: ela só grava na outbox. O Worker faz as duas pontas (publica a outbox e consome a fila).
Assim a API não cai nem fica lenta se o broker cair (R-06.3), e o `docker compose` sem o Worker continua servindo o app.

## Projetos no `starti-api`

| Projeto | Papel nesta sprint |
|---|---|
| `StartTI.Domain` | `TrailCatalog`, `TrailRecommender` (regra pura) e o agregado `Recommendation` |
| `StartTI.Application` | `DiagnosticoConcluido` (evento de integração), porta `IOutbox`, caso de uso `RecommendTrails` e `GetRecommendation` |
| `StartTI.Persistence` | tabelas `outbox_messages`, `inbox_messages`, `recommendations` e a migration |
| `StartTI.Infrastructure` | catálogo de trilhas lido do YAML (como o questionário, ADR 0010) |
| `StartTI.Messaging.RabbitMq` (novo) | conexão, topologia, publicador com confirmação e consumidor com retry e DLQ |
| `StartTI.Worker` (novo) | `BackgroundService` do relay e do consumidor; imagem Docker própria |

`StartTI.Messaging.RabbitMq` é a única referência ao `RabbitMQ.Client`. A troca por outra biblioteca fica isolada nele.

## Outbox (R-06.1 a R-06.3)

`outbox_messages`: `id` (uuid, vira o `messageId`), `type`, `payload` (jsonb), `occurred_at`, `sent_at`, `attempts`,
`last_error`.

- `CompleteDiagnosticHandler` chama `IOutbox.Add(new DiagnosticoConcluido(...))` antes do `Commit`. O `IOutbox` só
  adiciona a linha no `DbContext`: o evento sai na mesma transação que conclui o diagnóstico.
- O relay do Worker lê até 50 pendentes com `FOR UPDATE SKIP LOCKED` (duas instâncias não publicam a mesma), publica
  com *publisher confirms* e grava `sent_at`. Se o broker não confirma, soma `attempts`, grava `last_error` e tenta no
  próximo ciclo, com espera crescente de até 30 s.
- A entrega é **pelo menos uma vez**: se o Worker cai entre publicar e gravar `sent_at`, a mensagem sai de novo. Quem
  garante o efeito único é a inbox.

## Evento `DiagnosticoConcluido` (R-06.7)

```json
{ "messageId": "…", "type": "diagnostico.concluido.v1", "occurredAt": "…",
  "data": { "diagnosticId": "…", "userId": "…", "questionnaireVersion": "v1" } }
```

Só ids e a versão. O consumidor lê o perfil do banco, então nenhum dado pessoal fica na fila nem na DLQ.

## Topologia no RabbitMQ (R-06.5)

| Nome | Tipo | Para quê |
|---|---|---|
| `startti.events` | exchange topic, durável | todos os eventos de integração |
| `recomendacao.diagnostico-concluido` | fila quorum, ligada por `diagnostico.concluido.*` | o consumidor da recomendação |
| `recomendacao.diagnostico-concluido.retry.{1,2,3}` | filas com TTL de 5 s, 30 s e 2 min, que devolvem à fila principal | retry com intervalo crescente |
| `recomendacao.diagnostico-concluido.dlq` | fila durável | mensagem que falhou 3 vezes, com o erro no cabeçalho |

O Worker declara a topologia ao subir (idempotente). Consumidor com `ack` manual e `prefetch` 10: confirma só depois de
gravar. Em falha, publica na fila de retry da tentativa seguinte (cabeçalho `x-attempt`) e confirma a original; na
quarta falha, publica na DLQ.

## Inbox (R-06.4)

`inbox_messages`: `message_id` + `consumer` (chave composta), `processed_at`. O consumidor grava a inbox e a
recomendação na mesma transação. Se a chave já existe, confirma a mensagem e não faz nada.

## Recomendação

### Catálogo de trilhas (`content/trilhas/v1.yaml`)

Conteúdo curado como código (ADR 0010), validado no CI como o questionário. Cada trilha tem pesos sobre as cinco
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

### `TrailRecommender` (regra pura, no domínio)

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
| Pronta | `200` com `{ "status": "ready", "diagnosticId", "createdAt", "balanced", "trails": [...] }` |

Cada item de `trails`: `id`, `name`, `description`, `affinity`, `reasons` (`[{ dimensionId, name, score }]`).

## App (`starti-app`)

- `startiApi` ganha `useRecommendationQuery`. Com `status: "pending"`, a consulta repete a cada 2 s por até 30 s
  (`pollingInterval`), depois para e mostra o aviso da US-23.
- A aba Níveis ganha a seção "Trilhas para você", acima das notas. Enquanto `pending`, mostra a anterior (se houver)
  com o aviso "Calculando as suas trilhas…".
- **Piloto do padrão visual novo:** a seção usa um `TrailCard` novo, com tokens de espaçamento, raio e tipografia
  definidos num arquivo próprio do tema. Se o Product Owner aprovar o visual na review, ele vira a base da revisão de UX.
- Ao concluir o diagnóstico, o cache de `recommendation` é invalidado.

## Compose da plataforma (EN-07)

- `rabbitmq`: imagem `rabbitmq:4-management`, painel em `:15672`, com healthcheck. Usuário e senha só locais, no
  compose, como os do banco.
- `worker`: imagem do `starti-api` com o alvo `worker` no Dockerfile, `depends_on` com `condition: service_healthy`
  no banco e no RabbitMQ.

## ADR 0018

Mensageria com RabbitMQ: `RabbitMQ.Client` com outbox e inbox próprios, relay no Worker. Compara com MassTransit
(o que ele faria por nós, com o código lado a lado) e com Kafka (fila × log), para a conversa de entrevista.

## Mapa dos fluxos

- Fluxo 10 (concluir o diagnóstico) passa a gravar o evento na outbox.
- Fluxos novos: 13 (publicar eventos da outbox), 14 (calcular a recomendação, com retry e DLQ) e 15 (ver as trilhas).
