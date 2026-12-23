# Sprint 4: trilhas por evento

**Navegação:** Visão da sprint (este) · [Requisitos](requirements.md) · [Desenho](design.md) · [Tarefas](tasks.md) · [Review e retrospectiva](../../docs/scrum/sprints/sprint-04.md) · [Marco no GitHub](https://github.com/StartiProject/starti/milestone/5)

**Período:** 2026-12-22 a 2027-01-11 (3 semanas) · **Situação:** ✅ concluída · **Incremento:** v0.5.0

## Apresentação

**Objetivo:** quem conclui o diagnóstico recebe de 1 a 3 trilhas, cada uma com o porquê, e escolhe a que vai seguir.
O cálculo roda em segundo plano, disparado por um evento numa fila (RabbitMQ), e não se perde se a fila cair. A mesma
fila envia o e-mail de recuperação de senha.

**O que será feito:**

- Recomendação de trilhas a partir do perfil do diagnóstico ([US-23](#us-23-receber-as-trilhas-recomendadas)).
- Escolha e troca da trilha que a pessoa vai seguir ([US-24](#us-24-escolher-a-minha-trilha)).
- Recuperação de senha por e-mail ([US-30](#us-30-recuperar-a-senha-por-e-mail)).
- Mensageria: eventos numa fila, gravados sem perda e processados sem repetir ([EN-06](#en-06-mensageria-com-outbox-e-inbox)).
- RabbitMQ, o processo Worker e uma caixa de e-mail de teste no compose ([EN-07](#en-07-rabbitmq-worker-e-e-mail-de-teste-no-compose)).

**Fora desta sprint:** o plano de 30 dias, a explicação das trilhas com IA e o envio de e-mail de verdade
([lista completa](requirements.md#fora-do-escopo-desta-sprint)).

## Definition of Done da sprint

Ao terminar a sprint, na aplicação (`docker compose up`, no navegador e no celular), dá para:

- [x] Concluir o diagnóstico e ver "Calculando as suas trilhas…" e, em seguida, de 1 a 3 trilhas com o porquê.
- [x] Seguir uma trilha, ver "Sua trilha: …" na aba Início e trocar por outra.
- [x] Refazer o diagnóstico e receber trilhas novas, com aviso se a trilha atual ficou de fora.
- [x] Pedir "Esqueci a senha", receber o e-mail na caixa de teste e trocar a senha pelo link (que só vale uma vez).
- [x] Concluir o diagnóstico com o RabbitMQ parado, sem erro, e ver as trilhas quando ele volta.
- [x] Ver uma mensagem com falha na fila de falhas (DLQ), no painel do RabbitMQ.

Cada item é um passo do [critério de aceite](requirements.md#critério-de-aceite-da-sprint-para-a-review), demonstrado na
review ([T13](tasks.md#t13)): os seis passaram no navegador, num viewport de celular, e o fluxo foi testado no iPhone
pelo Expo Go. Além dele, valem os itens da [Definition of Done geral](../../docs/scrum/definition-of-done.md)
(testes, CI, versões, review e retro).

## Painel

| Item | Issue | Repositório | Situação |
|---|---|---|---|
| [US-23. Receber as trilhas recomendadas](#us-23-receber-as-trilhas-recomendadas) | [#42](https://github.com/StartiProject/starti/issues/42) | `starti-api`, `starti-app` | ✅ aceita |
| [US-24. Escolher a minha trilha](#us-24-escolher-a-minha-trilha) | [#43](https://github.com/StartiProject/starti/issues/43) | `starti-api`, `starti-app` | ✅ aceita |
| [US-30. Recuperar a senha por e-mail](#us-30-recuperar-a-senha-por-e-mail) | [#49](https://github.com/StartiProject/starti/issues/49) | `starti-api`, `starti-app` | ✅ aceita |
| [EN-06. Mensageria com outbox e inbox](#en-06-mensageria-com-outbox-e-inbox) | [#57](https://github.com/StartiProject/starti/issues/57) | `starti`, `starti-api` | ✅ aceita |
| [EN-07. RabbitMQ, Worker e e-mail de teste no compose](#en-07-rabbitmq-worker-e-e-mail-de-teste-no-compose) | [#58](https://github.com/StartiProject/starti/issues/58) | `starti` | ✅ aceita |

As 13 tarefas (T1 a T13) estão prontas, e a review ([T13](tasks.md#t13)) foi concluída. As
tarefas ficam agrupadas por repositório no [tasks.md](tasks.md). "Código pronto" quer dizer código e testes prontos:
a história só fecha na review, com o sistema inteiro rodando.

---

## US-23. Receber as trilhas recomendadas

**Para a pessoa:** ao concluir o diagnóstico, recebe de 1 a 3 trilhas, da que mais combina para a que menos, cada uma
com o porquê.

[Critérios de aceite](requirements.md#us-23-receber-as-trilhas-recomendadas) · Issue [#42](https://github.com/StartiProject/starti/issues/42) · Fluxos [10](../../docs/arquitetura/fluxos.md#10-concluir-o-diagnóstico), [14](../../docs/arquitetura/fluxos.md#14-calcular-a-recomendação-worker) e [15](../../docs/arquitetura/fluxos.md#15-ver-e-escolher-a-trilha)

| Funcionalidade | Repositório | Desenho | Tarefa | Situação |
|---|---|---|---|---|
| Catálogo com as 7 trilhas | `starti-api` | [Catálogo de trilhas](design.md#catálogo-de-trilhas) | [T1](tasks.md#t1) · [T6](tasks.md#t6) | ✅ |
| Regra: afinidade mínima de 60, até 3 trilhas, aviso de perfil equilibrado | `starti-api` | [Regra da recomendação](design.md#regra-da-recomendação) | [T6](tasks.md#t6) | ✅ |
| Cálculo em segundo plano, disparado pelo evento do diagnóstico | `starti-api` (Worker) | [Recomendação](design.md#recomendação) · [Eventos](design.md#eventos) | [T7](tasks.md#t7) | ✅ |
| Consulta das trilhas: calculando ou pronta, com a anterior | `starti-api` | [Tabela e endpoint](design.md#tabela-e-endpoint) | [T7](tasks.md#t7) | ✅ |
| "Trilhas para você" na aba Níveis, esperando o cálculo por até 30 s | `starti-app` | [App](design.md#app) | [T11](tasks.md#t11) | ✅ |
| Card da trilha no padrão visual novo (piloto) | `starti-app` | [App](design.md#app) | [T11](tasks.md#t11) | ✅ visual aprovado na review |

## US-24. Escolher a minha trilha

**Para a pessoa:** escolhe uma das trilhas recomendadas, troca quando quiser e vê a trilha atual na aba Início.

[Critérios de aceite](requirements.md#us-24-escolher-a-minha-trilha) · Issue [#43](https://github.com/StartiProject/starti/issues/43) · Fluxo [15](../../docs/arquitetura/fluxos.md#15-ver-e-escolher-a-trilha)

| Funcionalidade | Repositório | Desenho | Tarefa | Situação |
|---|---|---|---|---|
| Escolher ou trocar a trilha, só entre as recomendadas, com auditoria | `starti-api` | [Escolha da trilha](design.md#escolha-da-trilha) | [T8](tasks.md#t8) | ✅ |
| Aviso quando a trilha atual sai da recomendação nova | `starti-api` e `starti-app` | [Escolha da trilha](design.md#escolha-da-trilha) | [T8](tasks.md#t8) · [T11](tasks.md#t11) | ✅ |
| "Seguir esta trilha" e o selo "Sua trilha atual" | `starti-app` | [App](design.md#app) | [T11](tasks.md#t11) | ✅ |
| Aba Início: "Sua trilha: …" ou "Escolha a sua trilha" | `starti-app` | [App](design.md#app) | [T11](tasks.md#t11) | ✅ |

## US-30. Recuperar a senha por e-mail

**Para a pessoa:** pede um link por e-mail, define uma senha nova e volta para o login. As outras sessões da conta são
encerradas.

[Critérios de aceite](requirements.md#us-30-recuperar-a-senha-por-e-mail) · Issue [#49](https://github.com/StartiProject/starti/issues/49) · Fluxo [16](../../docs/arquitetura/fluxos.md#16-recuperar-a-senha)

| Funcionalidade | Repositório | Desenho | Tarefa | Situação |
|---|---|---|---|---|
| Pedido com a mesma resposta exista a conta ou não, com limite por IP e por conta | `starti-api` | [Recuperação de senha](design.md#recuperação-de-senha) | [T9](tasks.md#t9) | ✅ |
| Troca pelo link: uso único, vale 30 minutos, encerra as sessões | `starti-api` | [Recuperação de senha](design.md#recuperação-de-senha) | [T9](tasks.md#t9) | ✅ |
| E-mail com o link, enviado pelo Worker | `starti-api` (Worker) | [Recuperação de senha](design.md#recuperação-de-senha) | [T10](tasks.md#t10) | ✅ |
| Telas "Esqueci a senha" e "Nova senha" (web e celular) | `starti-app` | [App](design.md#app) | [T12](tasks.md#t12) | ✅ |

## EN-06. Mensageria com outbox e inbox

**Para o sistema:** a requisição responde na hora e nenhum evento se perde, mesmo com a fila ou um serviço externo fora
do ar. É a base técnica da US-23 e da US-30.

[Critérios R-06.1 a R-06.8](requirements.md#en-06-mensageria-com-outbox-e-inbox) · Issue [#57](https://github.com/StartiProject/starti/issues/57) · Fluxos [13](../../docs/arquitetura/fluxos.md#13-publicar-os-eventos-da-outbox-worker) e [14](../../docs/arquitetura/fluxos.md#14-calcular-a-recomendação-worker)

| Funcionalidade | Repositório | Desenho | Tarefa | Situação |
|---|---|---|---|---|
| Decisão registrada (RabbitMQ, outbox e inbox próprios) | `starti` | [ADR 0018](design.md#adr-0018) | [T1](tasks.md#t1) | ✅ |
| Outbox: o evento é gravado na mesma transação da mudança | `starti-api` | [Outbox](design.md#outbox) | [T3](tasks.md#t3) | ✅ |
| Eventos com versão e só com ids, sem dado pessoal | `starti-api` | [Eventos](design.md#eventos) | [T3](tasks.md#t3) · [T10](tasks.md#t10) | ✅ |
| Worker publica no RabbitMQ, com confirmação e nova tentativa | `starti-api` (Worker) | [Topologia no RabbitMQ](design.md#topologia-no-rabbitmq) | [T4](tasks.md#t4) | ✅ |
| Inbox: mensagem repetida não repete o efeito | `starti-api` (Worker) | [Inbox](design.md#inbox) | [T5](tasks.md#t5) | ✅ |
| 3 novas tentativas (5 s, 30 s, 2 min) e depois a fila de falhas (DLQ) | `starti-api` (Worker) | [Topologia no RabbitMQ](design.md#topologia-no-rabbitmq) | [T5](tasks.md#t5) | ✅ |

## EN-07. RabbitMQ, Worker e e-mail de teste no compose

**Para quem desenvolve:** um `docker compose up` sobe o sistema inteiro, com a fila, o Worker e uma caixa de e-mail de
teste.

[Critérios de aceite](requirements.md#en-07-rabbitmq-worker-e-e-mail-de-teste-no-compose) · Issue [#58](https://github.com/StartiProject/starti/issues/58)

| Funcionalidade | Repositório | Desenho | Tarefa | Situação |
|---|---|---|---|---|
| RabbitMQ, Worker e Mailpit no compose, com healthchecks | `starti` | [Compose da plataforma](design.md#compose-da-plataforma) | [T2](tasks.md#t2) | ✅ |
| O Worker só sobe com a API saudável (as tabelas vêm das migrations dela) | `starti` | [Compose da plataforma](design.md#compose-da-plataforma) | [T2](tasks.md#t2) | ✅ |

## O que foi entregue

| Repositório | Versão | O que entrou |
|---|---|---|
| `starti` | 0.4.1 → 0.5.0 | ADR 0018, compose com oito serviços, mapa dos fluxos 10 e 13 a 16 |
| `starti-api` | 0.4.0 → 0.5.0 | Outbox e inbox, Worker, recomendação e escolha da trilha, recuperação de senha |
| `starti-app` | 0.2.0 → 0.3.0 | Trilhas na aba Níveis, trilha atual no Início, "Esqueci a senha" e "Nova senha" |

- **Testes:**
  - API: 63 de unidade, 64 de integração e 11 do Worker (Postgres, RabbitMQ e Mailpit reais);
  - app: 44.
- **Mudanças em relação ao plano:**
  - a resposta das trilhas ganhou o nome da trilha atual (`chosenTrailName`), para o Início mostrá-la mesmo fora da
    recomendação nova;
  - YamlDotNet atualizado no `starti-api`: a versão antiga tem uma falha de segurança que quebrava o build;
  - o cliente HTTP do app passou a aceitar resposta de sucesso sem corpo (o `202` do pedido de recuperação), bug achado
    pela captura;
  - a API ganhou healthcheck no compose, e o Worker espera por ele: na primeira subida ele procurava a tabela da outbox
    antes de a API criá-la.
- **Teste no iPhone (Expo Go):** feito pelo Product Owner; o card de trilha foi aprovado. Dele saíram dois itens no
  Product Backlog: diagnóstico v2 com mais perguntas e o próximo passo depois de escolher a trilha.
- **Fechamento:** merge na `main` dos três repositórios em 2026-12-23, com as releases v0.5.0 (`starti` e
  `starti-api`) e v0.3.0 (`starti-app`). O CI da API caiu numa regra nova do SDK (CA2026, em dois testes) e foi
  corrigido logo depois. A imagem da API no GHCR não publicou, como já acontecia na Sprint 3: falta ajustar as
  permissões do pacote.
- Review e retrospectiva: [`docs/scrum/sprints/sprint-04.md`](../../docs/scrum/sprints/sprint-04.md).

| Trilhas com o porquê | Trilha atual no Início | E-mail no Mailpit | Mensagem na DLQ |
|---|---|---|---|
| ![Trilhas para você](../../docs/img/sprint-04-trilhas.png) | ![Sua trilha](../../docs/img/sprint-04-inicio-trilha.png) | ![Caixa do Mailpit](../../docs/img/sprint-04-mailpit.png) | ![Fila de falhas](../../docs/img/sprint-04-dlq.png) |
