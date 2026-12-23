# Sprint 4: Sprint Backlog

**Navegação:** [Visão da sprint](README.md) · [Requisitos](requirements.md) · [Desenho](design.md) · Tarefas (este) · [Marco no GitHub](https://github.com/StartiProject/starti/milestone/5)

De 2026-12-22 a 2027-01-11 (3 semanas, ~32 h). Cada tarefa termina com o CI verde no repositório dela, e a
[Definition of Done](../../docs/scrum/definition-of-done.md) vale para todas. Ordem: o contrato primeiro (API), depois
quem consome (app); a mensageria vem antes das histórias que a usam.

## Índice

| Tarefa | Repositório | Atende | Estimativa |
|---|---|---|---|
| [T1. ADR 0018 e catálogo de trilhas](#t1) | `starti` | [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) · [US-23](requirements.md#us-23-receber-as-trilhas-recomendadas) | 1,5 h |
| [T2. RabbitMQ, Worker e Mailpit no compose](#t2) | `starti` | [EN-07](requirements.md#en-07-rabbitmq-worker-e-e-mail-de-teste-no-compose) | 1,5 h |
| [T3. Outbox](#t3) | `starti-api` | [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) | 2,5 h |
| [T4. Projeto de mensageria e Worker](#t4) | `starti-api` | [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) | 4 h |
| [T5. Consumidor com inbox, retry e DLQ](#t5) | `starti-api` | [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) | 4,5 h |
| [T6. Recomendação no domínio](#t6) | `starti-api` | [US-23](requirements.md#us-23-receber-as-trilhas-recomendadas) | 3 h |
| [T7. Consumidor da recomendação e endpoint](#t7) | `starti-api` | [US-23](requirements.md#us-23-receber-as-trilhas-recomendadas) | 2,5 h |
| [T8. Escolha da trilha](#t8) | `starti-api` | [US-24](requirements.md#us-24-escolher-a-minha-trilha) | 1,5 h |
| [T9. Pedido e troca de senha na API](#t9) | `starti-api` | [US-30](requirements.md#us-30-recuperar-a-senha-por-e-mail) | 3 h |
| [T10. Consumidor do e-mail](#t10) | `starti-api` | [US-30](requirements.md#us-30-recuperar-a-senha-por-e-mail) · [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) | 2 h |
| [T11. Trilhas na aba Níveis e escolha](#t11) | `starti-app` | [US-23](requirements.md#us-23-receber-as-trilhas-recomendadas) · [US-24](requirements.md#us-24-escolher-a-minha-trilha) | 4 h |
| [T12. Esqueci a senha](#t12) | `starti-app` | [US-30](requirements.md#us-30-recuperar-a-senha-por-e-mail) | 2 h |
| [T13. Review e retrospectiva](#t13) | todos | a sprint inteira | 2,5 h |
| | | **Total** | **34,5 h** |

**Folga, nesta ordem, se apertar** (a sprint não estica além de 11/01):

1. As três filas de retry com intervalo crescente da [T5](#t5) viram uma só; o intervalo crescente volta para o
   backlog.
2. O aviso de trilha fora da recomendação ([T8](#t8) e [T11](#t11)) volta para o backlog.

---

## Plataforma (`starti`)

<a id="t1"></a>
### T1. ADR 0018 e catálogo de trilhas

- [x] **Pronto quando:** o ADR da mensageria está em `docs/adr/`, e o Product Owner aprovou as trilhas e os pesos.
- **Atende:** [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) ([#57](https://github.com/StartiProject/starti/issues/57)) · [US-23](requirements.md#us-23-receber-as-trilhas-recomendadas) ([#42](https://github.com/StartiProject/starti/issues/42))
- **Desenho:** [ADR 0018](design.md#adr-0018) · [Catálogo de trilhas](design.md#catálogo-de-trilhas)
- **Estimativa:** 1,5 h

<a id="t2"></a>
### T2. RabbitMQ, Worker e Mailpit no compose

- [x] **Pronto quando:** o compose sobe os oito serviços, com healthchecks e `depends_on`; o painel do RabbitMQ abre em
  `:15672` e a caixa do Mailpit em `:8025`.
- **Atende:** [EN-07](requirements.md#en-07-rabbitmq-worker-e-e-mail-de-teste-no-compose) ([#58](https://github.com/StartiProject/starti/issues/58))
- **Desenho:** [Compose da plataforma](design.md#compose-da-plataforma)
- **Estimativa:** 1,5 h

## API (`starti-api`): mensageria

<a id="t3"></a>
### T3. Outbox

- [x] **Pronto quando:** a tabela `outbox_messages`, a migration e o `IOutbox` existem, `CompleteDiagnostic` grava
  `DiagnosticoConcluido`, e um teste de integração mostra o evento e a conclusão na mesma transação, e nenhum dos dois
  quando o `Commit` falha.
- **Atende:** [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) ([#57](https://github.com/StartiProject/starti/issues/57)), R-06.1
- **Desenho:** [Outbox](design.md#outbox) · [Eventos](design.md#eventos)
- **Estimativa:** 2,5 h

<a id="t4"></a>
### T4. Projeto de mensageria e Worker

- [x] **Pronto quando:** `StartTI.Messaging.RabbitMq` (conexão, topologia, publicador com confirmação) e
  `StartTI.Worker` com o relay existem, o Dockerfile tem o alvo `worker`, e testes com RabbitMQ real cobrem a
  publicação em até 5 s e o broker fora do ar sem perder o evento.
- **Atende:** [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) ([#57](https://github.com/StartiProject/starti/issues/57)), R-06.2 e R-06.3
- **Desenho:** [Projetos no starti-api](design.md#projetos-no-starti-api) · [Outbox](design.md#outbox) · [Topologia no RabbitMQ](design.md#topologia-no-rabbitmq)
- **Estimativa:** 4 h

<a id="t5"></a>
### T5. Consumidor com inbox, retry e DLQ

- [x] **Pronto quando:** a base de consumidor tem `ack` manual, filas de retry e DLQ, e testes com RabbitMQ real
  cobrem mensagem repetida sem efeito duplo e 3 falhas indo para a DLQ.
- **Atende:** [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) ([#57](https://github.com/StartiProject/starti/issues/57)), R-06.4 a R-06.6
- **Desenho:** [Topologia no RabbitMQ](design.md#topologia-no-rabbitmq) · [Inbox](design.md#inbox)
- **Estimativa:** 4,5 h

## API (`starti-api`): trilhas

<a id="t6"></a>
### T6. Recomendação no domínio

- [x] **Pronto quando:** `content/trilhas/v1.yaml` é validado no CI, `TrailCatalog` e `TrailRecommender` existem, e
  testes de unidade cobrem o mínimo de 60, o máximo de 3, o perfil equilibrado, o empate e o porquê.
- **Atende:** [US-23](requirements.md#us-23-receber-as-trilhas-recomendadas) ([#42](https://github.com/StartiProject/starti/issues/42))
- **Desenho:** [Catálogo de trilhas](design.md#catálogo-de-trilhas) · [Regra da recomendação](design.md#regra-da-recomendação)
- **Estimativa:** 3 h

<a id="t7"></a>
### T7. Consumidor da recomendação e endpoint

- [x] **Pronto quando:** `RecommendTrails` roda no Worker e grava em `recommendations`, `GET /api/recommendation`
  responde `pending`, `ready` e `404`, e testes de integração cobrem as três situações, a anterior durante o recálculo
  e o refazer.
- **Atende:** [US-23](requirements.md#us-23-receber-as-trilhas-recomendadas) ([#42](https://github.com/StartiProject/starti/issues/42))
- **Desenho:** [Tabela e endpoint](design.md#tabela-e-endpoint) · [Inbox](design.md#inbox)
- **Estimativa:** 2,5 h

<a id="t8"></a>
### T8. Escolha da trilha

- [x] **Pronto quando:** a tabela `trail_choices`, o `PUT /api/recommendation/choice`, o `chosenTrailId` e o
  `chosenTrailOutdated` no `GET` e a auditoria `TrailChosen` existem, e testes cobrem escolher, trocar, trilha fora da
  recomendação (`400`) e a escolha que fica depois de refazer.
- **Atende:** [US-24](requirements.md#us-24-escolher-a-minha-trilha) ([#43](https://github.com/StartiProject/starti/issues/43))
- **Desenho:** [Escolha da trilha](design.md#escolha-da-trilha)
- **Estimativa:** 1,5 h

## API (`starti-api`): senha

<a id="t9"></a>
### T9. Pedido e troca de senha na API

- [x] **Pronto quando:** `POST /api/auth/password-reset` (sempre `202`, rate limiting próprio) e
  `POST /api/auth/password-reset/confirm` existem, com a tabela `password_reset_tokens`, a revogação das sessões e a
  auditoria; testes cobrem conta inexistente com a mesma resposta, token usado, vencido e substituído, senha fraca e as
  sessões revogadas.
- **Atende:** [US-30](requirements.md#us-30-recuperar-a-senha-por-e-mail) ([#49](https://github.com/StartiProject/starti/issues/49))
- **Desenho:** [Recuperação de senha](design.md#recuperação-de-senha) · [Eventos](design.md#eventos)
- **Estimativa:** 3 h

<a id="t10"></a>
### T10. Consumidor do e-mail

- [x] **Pronto quando:** `SendPasswordResetEmail` roda no Worker com o `IEmailSender` (MailKit) e o link usa
  `App:PublicUrl`; um teste de integração com o Mailpit (Testcontainers) recebe o e-mail com um link que funciona na
  [T9](#t9), e o retry depois de uma falha do SMTP envia um link novo.
- **Atende:** [US-30](requirements.md#us-30-recuperar-a-senha-por-e-mail) ([#49](https://github.com/StartiProject/starti/issues/49)) · [EN-06](requirements.md#en-06-mensageria-com-outbox-e-inbox) ([#57](https://github.com/StartiProject/starti/issues/57)), R-06.7
- **Desenho:** [Recuperação de senha](design.md#recuperação-de-senha) · [Inbox](design.md#inbox)
- **Estimativa:** 2 h

## App (`starti-app`)

As telas novas são abertas no Expo Go (Android e iPhone) antes de a tarefa ser dada por pronta.

<a id="t11"></a>
### T11. Trilhas na aba Níveis e escolha

- [x] **Pronto quando:** `useRecommendationQuery` repete por até 30 s, a aba Níveis tem a seção "Trilhas para você" com
  o `TrailCard` no padrão visual novo e "Seguir esta trilha", e a aba Início mostra a trilha atual; testes cobrem
  calculando, pronta, equilibrada, tempo esgotado, a anterior durante o recálculo, escolher, trocar e o aviso de trilha
  fora da recomendação.
- **Atende:** [US-23](requirements.md#us-23-receber-as-trilhas-recomendadas) ([#42](https://github.com/StartiProject/starti/issues/42)) · [US-24](requirements.md#us-24-escolher-a-minha-trilha) ([#43](https://github.com/StartiProject/starti/issues/43))
- **Desenho:** [App](design.md#app) · [Tabela e endpoint](design.md#tabela-e-endpoint) · [Escolha da trilha](design.md#escolha-da-trilha)
- **Estimativa:** 4 h

<a id="t12"></a>
### T12. Esqueci a senha

- [x] **Pronto quando:** o login tem o link "Esqueci a senha", as telas `EsqueciSenha` e `RedefinirSenha` existem
  (endereço `/redefinir-senha` na web e `startti://` no celular), e testes cobrem a mesma mensagem com ou sem conta,
  senha fraca, link inválido e a volta para o login.
- **Atende:** [US-30](requirements.md#us-30-recuperar-a-senha-por-e-mail) ([#49](https://github.com/StartiProject/starti/issues/49))
- **Desenho:** [App](design.md#app) · [Recuperação de senha](design.md#recuperação-de-senha)
- **Estimativa:** 2 h

## Fechamento

<a id="t13"></a>
### T13. Review e retrospectiva

- [ ] **Pronto quando:** o roteiro do critério de aceite passou (inclusive com o RabbitMQ parado e o e-mail no
  Mailpit), e o mapa dos fluxos (10, 13, 14, 15 e 16), a matriz de stacks, o README, as versões e as releases estão
  atualizados.
- **Atende:** a sprint inteira · [Critério de aceite da sprint](requirements.md#critério-de-aceite-da-sprint-para-a-review)
- **Desenho:** [Mapa dos fluxos](design.md#mapa-dos-fluxos)
- **Estimativa:** 2,5 h
