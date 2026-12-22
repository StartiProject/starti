# Sprint 4: Sprint Backlog

Marco: [Sprint 4 · Trilhas por evento](https://github.com/StartiProject/starti/milestone/5), de 2026-12-22 a
2027-01-11 (3 semanas, ~32 h).

Cada tarefa termina com o CI verde no repositório dela. Entre parênteses, os itens atendidos e a estimativa.
A [Definition of Done](../../docs/scrum/definition-of-done.md) vale para todas. Ordem: o contrato primeiro (API),
depois quem consome (app). A mensageria vem antes das histórias que a usam.

## Plataforma

- [ ] **T1. ADR 0018 e catálogo de trilhas revisado.** ADR da mensageria; o Product Owner revisa as trilhas e os pesos
  do desenho. *Pronto quando:* o ADR está em `docs/adr/` e o catálogo está aprovado. (#57, #42 · 1,5 h)
- [ ] **T2. RabbitMQ, Worker e Mailpit no compose.** Serviços `rabbitmq`, `worker` e `mailpit`, healthchecks,
  `depends_on`. *Pronto quando:* o compose sobe os oito serviços, o painel do RabbitMQ abre em `:15672` e a caixa do
  Mailpit em `:8025`. (#58 · 1,5 h)

## API (`starti-api`)

### Mensageria (EN-06)

- [ ] **T3. Outbox.** Tabela, migration, `IOutbox`, `DiagnosticoConcluido` gravado em `CompleteDiagnostic`. *Pronto
  quando:* um teste de integração mostra o evento e a conclusão na mesma transação, e nenhum dos dois quando o
  `Commit` falha. (R-06.1 · 2,5 h)
- [ ] **T4. Projeto de mensageria e Worker.** `StartTI.Messaging.RabbitMq` (conexão, topologia, publicador com
  confirmação) e `StartTI.Worker` com o relay. Alvo `worker` no Dockerfile. *Pronto quando:* testes com RabbitMQ real
  cobrem a publicação em até 5 s e o broker fora do ar sem perder o evento. (R-06.2, R-06.3 · 4 h)
- [ ] **T5. Consumidor genérico com inbox, retry e DLQ.** Base de consumidor com `ack` manual, filas de retry e DLQ.
  *Pronto quando:* testes com RabbitMQ real cobrem mensagem repetida sem efeito duplo e 3 falhas indo para a DLQ.
  (R-06.4, R-06.5, R-06.6 · 4,5 h)

### Trilhas (US-23 e US-24)

- [ ] **T6. Recomendação no domínio.** `content/trilhas/v1.yaml` com validação no CI, `TrailCatalog` e
  `TrailRecommender`. *Pronto quando:* testes de unidade cobrem o mínimo de 60, o máximo de 3, o perfil equilibrado,
  o empate e o porquê. (#42 · 3 h)
- [ ] **T7. Consumidor da recomendação e `GET /api/recommendation`.** `RecommendTrails` no Worker, tabela
  `recommendations`, endpoint com `pending`, `ready` e `404`. *Pronto quando:* testes de integração cobrem as três
  situações, a anterior durante o recálculo e o refazer. (#42 · 2,5 h)
- [ ] **T8. Escolha da trilha.** Tabela `trail_choices`, `PUT /api/recommendation/choice`, `chosenTrailId` e
  `chosenTrailOutdated` no `GET`, auditoria `TrailChosen`. *Pronto quando:* testes cobrem escolher, trocar, trilha fora
  da recomendação (`400`) e a escolha que fica depois de refazer. (#43 · 1,5 h)

### Senha (US-30)

- [ ] **T9. Pedido e troca de senha na API.** `POST /api/auth/password-reset` (sempre `202`, rate limiting próprio) e
  `POST /api/auth/password-reset/confirm`, tabela `password_reset_tokens`, revogação das sessões, auditoria. *Pronto
  quando:* testes cobrem conta inexistente com a mesma resposta, token usado, vencido e substituído, senha fraca e as
  sessões revogadas. (#49 · 3 h)
- [ ] **T10. Consumidor do e-mail.** `SendPasswordResetEmail` no Worker, `IEmailSender` com MailKit, link com
  `App:PublicUrl`. *Pronto quando:* um teste de integração com o Mailpit (Testcontainers) recebe o e-mail com um link
  que funciona na T9, e o retry depois de uma falha do SMTP envia um link novo. (#49, R-06.7 · 2 h)

## App (`starti-app`)

- [ ] **T11. Trilhas na aba Níveis e escolha.** `useRecommendationQuery` com repetição por até 30 s, seção "Trilhas
  para você", `TrailCard` no padrão visual novo com "Seguir esta trilha", trilha atual na aba Início. *Pronto quando:*
  testes cobrem calculando, pronta, equilibrada, tempo esgotado, a anterior durante o recálculo, escolher, trocar e o
  aviso de trilha fora da recomendação. (#42, #43 · 4 h)
- [ ] **T12. Esqueci a senha.** Link no login, telas `EsqueciSenha` e `RedefinirSenha` (endereço `/redefinir-senha`
  na web e `startti://` no celular). *Pronto quando:* testes cobrem a mesma mensagem com ou sem conta, senha fraca,
  link inválido e a volta para o login. (#49 · 2 h)

As telas novas das T11 e T12 são abertas no Expo Go (Android e iPhone) antes de a tarefa ser dada por pronta.

## Fechamento

- [ ] **T13. Review e retrospectiva.** Roteiro do critério de aceite (inclusive com o RabbitMQ parado e o e-mail no
  Mailpit), mapa dos fluxos (10, 13, 14, 15 e 16), matriz de stacks, README, versões e releases. (2,5 h)

**Total:** ~34,5 h, contra ~32 h da timebox. **Folga, nesta ordem, se apertar:**

1. As três filas de retry com intervalo crescente da T5 viram uma só fila de retry; o intervalo crescente volta para o
   backlog.
2. O aviso de trilha fora da recomendação (T8 e T11) volta para o backlog.

A sprint não estica além de 11/01.
