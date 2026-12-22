# Sprint 4: Sprint Backlog

Cada tarefa termina com o CI verde no repositório dela. Entre parênteses, os itens atendidos e a estimativa.
A [Definition of Done](../../docs/scrum/definition-of-done.md) vale para todas. Ordem: o contrato primeiro (API),
depois quem consome (app).

## Plataforma

- [ ] **T1. ADR 0018 e catálogo de trilhas revisado.** ADR da mensageria; o Product Owner revisa as trilhas e os pesos
  do desenho. *Pronto quando:* o ADR está em `docs/adr/` e o catálogo está aprovado. (EN-06, US-23 · 1,5 h)
- [ ] **T2. RabbitMQ e Worker no compose.** Serviços `rabbitmq` e `worker`, healthchecks, `depends_on`. *Pronto
  quando:* o compose sobe os sete serviços e o painel do RabbitMQ abre em `:15672`. (EN-07 · 1 h)

## API (`starti-api`)

- [ ] **T3. Recomendação no domínio.** `content/trilhas/v1.yaml` com validação no CI, `TrailCatalog` e
  `TrailRecommender`. *Pronto quando:* testes de unidade cobrem o mínimo de 60, o máximo de 3, o perfil equilibrado,
  o empate e o porquê. (US-23 · 3 h)
- [ ] **T4. Outbox.** Tabela, migration, `IOutbox`, evento gravado em `CompleteDiagnostic`. *Pronto quando:* um teste
  de integração mostra o evento e a conclusão na mesma transação, e nenhum dos dois quando o `Commit` falha.
  (R-06.1 · 2,5 h)
- [ ] **T5. Projeto de mensageria e Worker.** `StartTI.Messaging.RabbitMq` (conexão, topologia, publicador com
  confirmação) e `StartTI.Worker` com o relay. Alvo `worker` no Dockerfile. *Pronto quando:* testes com RabbitMQ real
  cobrem a publicação em até 5 s e o broker fora do ar sem perder o evento. (R-06.2, R-06.3 · 4 h)
- [ ] **T6. Consumidor com inbox, retry e DLQ.** `RecommendTrails`, tabelas `inbox_messages` e `recommendations`.
  *Pronto quando:* testes com RabbitMQ real cobrem mensagem repetida sem efeito duplo e 3 falhas indo para a DLQ.
  (R-06.4, R-06.5, R-06.6 · 4 h)
- [ ] **T7. `GET /api/recommendation`.** `pending`, `ready` com a anterior e `404`. *Pronto quando:* testes de
  integração cobrem as três situações e o refazer. (US-23 · 1,5 h)

## App (`starti-app`)

- [ ] **T8. Trilhas na aba Níveis.** `useRecommendationQuery` com repetição por até 30 s, seção "Trilhas para você",
  `TrailCard` no padrão visual novo, cache invalidado ao concluir. *Pronto quando:* testes cobrem calculando, pronta,
  equilibrada, tempo esgotado e a anterior durante o recálculo, e a tela foi aberta no Expo Go (Android e iPhone).
  (US-23 · 3 h)

## Fechamento

- [ ] **T9. Review e retrospectiva.** Roteiro do critério de aceite (inclusive com o RabbitMQ parado), mapa dos fluxos
  (10, 13, 14 e 15), matriz de stacks, README, versões e releases. (1,5 h)

**Total:** ~22 h. **Folga:** se apertar, as filas de retry com intervalo crescente da T6 viram uma só fila de retry,
e o intervalo crescente volta para o backlog. A sprint não estica.
