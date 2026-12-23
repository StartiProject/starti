# Sprint 4: trilhas calculadas por um evento

**Navegação:** [Visão da sprint](README.md) · Requisitos (este) · [Desenho](design.md) · [Tarefas](tasks.md) · [Marco no GitHub](https://github.com/StartiProject/starti/milestone/5)

- **Marco:** [Sprint 4 · Trilhas por evento](https://github.com/StartiProject/starti/milestone/5)
- **Épicos:** P04 Recomendação de trilhas ([#30](https://github.com/StartiProject/starti/issues/30)) e Contas e privacidade ([#27](https://github.com/StartiProject/starti/issues/27))
- **Período:** 2026-12-22 a 2027-01-11 (3 semanas)
- **Timebox:** ~32 h (estimativa de 34,5 h, com a folga definida no [tasks.md](tasks.md))

## Sprint Goal

Quem conclui o diagnóstico recebe de 1 a 3 trilhas, cada uma com o porquê, e escolhe a que vai seguir. O cálculo
roda em segundo plano, disparado por um evento numa fila (RabbitMQ), sem se perder se a fila estiver fora do ar. A
mesma fila envia o e-mail de recuperação de senha.

## Sprint Backlog (escolhido na Planning de 2026-12-22)

| Issue | Item | Tarefas | Estimativa |
|---|---|---|---|
| [#42](https://github.com/StartiProject/starti/issues/42) | [US-23. Receber as trilhas recomendadas](#us-23-receber-as-trilhas-recomendadas) | [T1](tasks.md#t1) · [T6](tasks.md#t6) · [T7](tasks.md#t7) · [T11](tasks.md#t11) | 8,5 h |
| [#43](https://github.com/StartiProject/starti/issues/43) | [US-24. Escolher a minha trilha](#us-24-escolher-a-minha-trilha) | [T8](tasks.md#t8) · [T11](tasks.md#t11) | 2,5 h |
| [#49](https://github.com/StartiProject/starti/issues/49) | [US-30. Recuperar a senha por e-mail](#us-30-recuperar-a-senha-por-e-mail) | [T9](tasks.md#t9) · [T10](tasks.md#t10) · [T12](tasks.md#t12) | 7 h |
| [#57](https://github.com/StartiProject/starti/issues/57) | [EN-06. Mensageria com outbox e inbox](#en-06-mensageria-com-outbox-e-inbox) | [T1](tasks.md#t1) · [T3](tasks.md#t3) · [T4](tasks.md#t4) · [T5](tasks.md#t5) · [T10](tasks.md#t10) | 12,5 h |
| [#58](https://github.com/StartiProject/starti/issues/58) | [EN-07. RabbitMQ, Worker e e-mail de teste no compose](#en-07-rabbitmq-worker-e-e-mail-de-teste-no-compose) | [T2](tasks.md#t2) | 1,5 h |
| — | Review, retrospectiva e documentação | [T13](tasks.md#t13) | 2,5 h |
| | **Total** | | **34,5 h** |

A sprint passa de 2 para 3 semanas para caber as cinco histórias (decisão do Product Owner). Cada tarefa está no
[tasks.md](tasks.md), com o link de volta para a história e para o desenho.

## Por que mensageria agora

A recomendação é o primeiro trabalho do StartTI que não precisa acontecer dentro da requisição da pessoa. Na sprint
de IA, ela ganha uma explicação gerada por LLM, que é lenta e pode falhar. O e-mail de recuperação depende de um
serviço externo que também pode falhar. Com eventos, a requisição responde na hora e não quebra por causa disso, e
consumidores novos entram depois sem mudar quem publica.

## Decisões do Product Owner (2026-12-22)

- **Consumidor:** um projeto Worker separado na solução do `starti-api`, com imagem e serviço próprios no compose.
- **Biblioteca:** `RabbitMQ.Client`, com outbox e inbox próprios (sem MassTransit: o v8 perde a manutenção no fim de
  2026 e o v9 é comercial).
- **Cálculo:** regras na API .NET, sobre as cinco dimensões do perfil. A explicação com IA fica no serviço Python, na
  sprint de RAG.

## Fora do escopo desta sprint

- O plano de 30 dias (US-25 em diante): a trilha escolhida ainda não gera plano.
- Explicação das trilhas com IA: o porquê desta sprint vem das regras.
- Serviço de envio de e-mail de verdade: os e-mails vão para um servidor de teste local. Entra com o deploy público.
- Kafka, saga e ordenação garantida entre eventos de pessoas diferentes.
- Revisão de UX do app inteiro: só as telas novas saem no padrão visual novo (piloto).

## User stories e critérios de aceite

### US-23. Receber as trilhas recomendadas

> **Issue:** [#42](https://github.com/StartiProject/starti/issues/42) · **Tarefas:** [T6](tasks.md#t6) · [T7](tasks.md#t7) · [T11](tasks.md#t11) · **Desenho:** [Recomendação](design.md#recomendação) · [Tabela e endpoint](design.md#tabela-e-endpoint) · [App](design.md#app)

- **QUANDO** a pessoa conclui o diagnóstico **ENTÃO** a resposta chega sem esperar o cálculo, e a aba Níveis mostra
  "Calculando as suas trilhas…" até a recomendação ficar pronta.
- **QUANDO** a recomendação fica pronta **ENTÃO** a aba Níveis mostra de 1 a 3 trilhas, da que mais combina para a que
  menos combina, cada uma com o nome, uma descrição curta e as dimensões do perfil que levaram a ela.
- **QUANDO** nenhuma trilha passa do mínimo de afinidade **ENTÃO** a pessoa recebe a trilha que mais combina, com um
  aviso de que o perfil está equilibrado.
- **QUANDO** a pessoa refaz o diagnóstico **ENTÃO** a recomendação é recalculada a partir do novo, e a anterior
  continua aparecendo até a nova ficar pronta.
- **QUANDO** a recomendação demora mais de 30 segundos **ENTÃO** o app para de esperar e mostra "As trilhas ainda
  estão sendo calculadas. Volte daqui a pouco.", sem erro.

### US-24. Escolher a minha trilha

> **Issue:** [#43](https://github.com/StartiProject/starti/issues/43) · **Tarefas:** [T8](tasks.md#t8) · [T11](tasks.md#t11) · **Desenho:** [Escolha da trilha](design.md#escolha-da-trilha) · [App](design.md#app)

- **QUANDO** a pessoa toca em "Seguir esta trilha" numa das trilhas recomendadas **ENTÃO** ela vira a trilha atual,
  marcada na aba Níveis e mostrada na aba Início ("Sua trilha: …").
- **QUANDO** a pessoa escolhe outra trilha da recomendação **ENTÃO** a trilha atual é trocada, sem perguntar de novo.
- **QUANDO** a pessoa tenta escolher uma trilha que não está na recomendação atual **ENTÃO** a API recusa (`400`).
- **QUANDO** a pessoa refaz o diagnóstico e a trilha atual não aparece na nova recomendação **ENTÃO** a trilha atual
  continua, com o aviso "Sua trilha atual não está entre as novas recomendações".
- **QUANDO** a pessoa ainda não escolheu **ENTÃO** a aba Início mostra "Escolha a sua trilha" como próximo passo.

### US-30. Recuperar a senha por e-mail

> **Issue:** [#49](https://github.com/StartiProject/starti/issues/49) · **Tarefas:** [T9](tasks.md#t9) · [T10](tasks.md#t10) · [T12](tasks.md#t12) · **Desenho:** [Recuperação de senha](design.md#recuperação-de-senha) · [App](design.md#app)

- **QUANDO** a pessoa toca em "Esqueci a senha" e informa o e-mail **ENTÃO** vê "Se houver uma conta com esse e-mail,
  enviamos um link" na hora, exista a conta ou não.
- **QUANDO** a conta existe **ENTÃO** chega um e-mail com um link de uso único, que expira em 30 minutos.
- **QUANDO** a pessoa abre o link (no navegador ou no celular) **ENTÃO** define uma senha nova, com as mesmas regras do
  cadastro, e volta para o login.
- **QUANDO** a senha é trocada **ENTÃO** todas as sessões abertas da conta são encerradas.
- **QUANDO** o link já foi usado, expirou ou foi substituído por um pedido mais novo **ENTÃO** a tela diz que o link não
  vale mais e oferece pedir outro.
- **QUANDO** alguém pede a recuperação muitas vezes seguidas **ENTÃO** o pedido é limitado (rate limiting), como o login.

### EN-06. Mensageria com outbox e inbox

> **Issue:** [#57](https://github.com/StartiProject/starti/issues/57) · **Tarefas:** [T1](tasks.md#t1) · [T3](tasks.md#t3) · [T4](tasks.md#t4) · [T5](tasks.md#t5) · [T10](tasks.md#t10) · **Desenho:** [Outbox](design.md#outbox) · [Eventos](design.md#eventos) · [Topologia](design.md#topologia-no-rabbitmq) · [Inbox](design.md#inbox) · [ADR 0018](design.md#adr-0018)

Critérios no formato EARS (WHEN/IF … SHALL), com ids para citar nos commits:

- **R-06.1** **WHEN** um caso de uso grava uma mudança que gera evento de integração, o sistema **SHALL** gravar o
  evento na tabela `outbox_messages` na mesma transação.
- **R-06.2** **WHEN** existe evento pendente na outbox, o Worker **SHALL** publicá-lo no RabbitMQ, com confirmação do
  broker, e marcá-lo como enviado em até 5 segundos.
- **R-06.3** **IF** o RabbitMQ está fora do ar, **THEN** o sistema **SHALL** manter o evento na outbox e tentar de
  novo, sem perder o evento e sem falhar a requisição da pessoa.
- **R-06.4** **WHEN** o consumidor recebe uma mensagem já processada (mesmo `messageId`), o sistema **SHALL** confirmar
  a mensagem sem repetir o efeito.
- **R-06.5** **IF** o processamento de uma mensagem falha, **THEN** o sistema **SHALL** tentar de novo 3 vezes, com
  intervalo crescente, e depois **SHALL** mover a mensagem para a dead-letter queue.
- **R-06.6** O sistema **SHALL** ter testes de integração com RabbitMQ e Postgres reais (Testcontainers) para R-06.1 a
  R-06.5.
- **R-06.7** Nenhum dado pessoal nem segredo vai na mensagem, só ids: o consumidor lê o resto do banco. O link de
  recuperação de senha é gerado pelo consumidor, nunca trafega na fila.
- **R-06.8** Os dois primeiros eventos são `DiagnosticoConcluido` (US-23) e `RecuperacaoDeSenhaSolicitada` (US-30).

### EN-07. RabbitMQ, Worker e e-mail de teste no compose

> **Issue:** [#58](https://github.com/StartiProject/starti/issues/58) · **Tarefas:** [T2](tasks.md#t2) · **Desenho:** [Compose da plataforma](design.md#compose-da-plataforma)

- **QUANDO** o `docker compose up --build` da plataforma sobe **ENTÃO** o RabbitMQ, o Worker e o servidor de e-mail de
  teste sobem junto, e o Worker espera o RabbitMQ e o banco ficarem prontos.
- **QUANDO** o Worker está fora do ar **ENTÃO** a API continua funcionando, e os eventos esperam na outbox.
- **QUANDO** o Worker envia um e-mail **ENTÃO** ele aparece na caixa de entrada do servidor de teste, que não entrega
  nada a ninguém de verdade.

## Critério de aceite da sprint (para a review)

> **Tarefa:** [T13](tasks.md#t13)

Pelo compose da plataforma, num roteiro Playwright no viewport de celular, e no Expo Go:

1. Cadastro, diagnóstico concluído: a aba Níveis mostra "Calculando…" e, em seguida, as trilhas com o porquê.
2. "Seguir esta trilha": a aba Início mostra a trilha atual. Trocar por outra funciona.
3. Com o RabbitMQ parado (`docker compose stop rabbitmq`), outra conta conclui o diagnóstico sem erro. Ao subir o
   RabbitMQ de novo, as trilhas aparecem.
4. Refazer o diagnóstico com outras respostas: a recomendação muda, e a trilha atual continua com o aviso, se for o caso.
5. "Esqueci a senha": o e-mail chega no servidor de teste, o link abre a tela de senha nova, a senha troca e a sessão
   antiga cai. O mesmo link usado de novo é recusado.
6. Uma mensagem forçada a falhar aparece na dead-letter queue, no painel do RabbitMQ.
