# Sprint 4: trilhas por evento

- **Período:** 2026-12-22 a 2026-12-23 (timebox de 3 semanas, até 2027-01-11)
- **Sprint Goal:** quem conclui o diagnóstico recebe de 1 a 3 trilhas com o porquê, calculadas por um evento numa fila
  que não perde mensagens, escolhe a sua e recupera a senha por e-mail. ✅ atingido
- **Incremento:** v0.5.0 · spec em [`specs/sprint-04-trilhas-por-evento`](../../../specs/sprint-04-trilhas-por-evento)
  · [visão da sprint](../../../specs/sprint-04-trilhas-por-evento/README.md)

| Repositório | Versão | O que entrou |
|---|---|---|
| `starti` | 0.4.1 → 0.5.0 | ADR 0018, compose com oito serviços (RabbitMQ, Worker e Mailpit), mapa dos fluxos 10, 13 a 16 |
| `starti-api` | 0.4.0 → 0.5.0 | Outbox e inbox, Worker, recomendação de trilhas e escolha, recuperação de senha com e-mail pela fila |
| `starti-app` | 0.2.0 → 0.3.0 | "Trilhas para você" na aba Níveis, trilha atual no Início, telas "Esqueci a senha" e "Nova senha" |
| `starti-web` | 0.4.0 | Sem mudança |
| `starti-cms-api` | 0.2.0 | Sem mudança |

## Sprint Review

Itens demonstrados: US-23 (#42), US-24 (#43), US-30 (#49), EN-06 (#57) e EN-07 (#58).

**Critério de aceite da sprint:** verificado no `docker compose up` da plataforma, com as imagens construídas das
branches da sprint, por um roteiro Playwright num viewport de iPhone 13:

1. Cadastro e diagnóstico concluído: a aba Níveis mostra "Calculando as suas trilhas…" e, em seguida, três trilhas
   com o porquê.
2. "Seguir esta trilha": o Início mostra "Sua trilha: Desenvolvimento back-end". Trocar pela terceira trilha funciona.
3. Com o RabbitMQ parado (`docker stop`), outra conta conclui o diagnóstico sem erro. Depois de 30 s o app avisa que
   as trilhas ainda estão sendo calculadas. Ao subir o RabbitMQ, a outbox é publicada e as trilhas aparecem.
4. Refazer o diagnóstico com outras respostas: a recomendação muda de três trilhas para uma (perfil equilibrado), e o
   app avisa que a trilha atual não está entre as novas.
5. "Esqueci a senha": o e-mail chega no Mailpit, o link abre "Nova senha", a senha troca e a sessão aberta em outro
   navegador cai. O mesmo link usado de novo é recusado.
6. Uma mensagem de "diagnóstico concluído" com um diagnóstico que não existe falha quatro vezes (5 s, 30 s e 2 min de
   espera) e aparece na fila de falhas, no painel do RabbitMQ, com o erro no cabeçalho `x-error`.

| Calculando | Trilhas com o porquê | Trilha atual no Início | Aviso depois de refazer |
|---|---|---|---|
| ![Calculando as suas trilhas](../../img/sprint-04-calculando.png) | ![Trilhas para você](../../img/sprint-04-trilhas.png) | ![Sua trilha](../../img/sprint-04-inicio-trilha.png) | ![Trilha fora da recomendação](../../img/sprint-04-aviso-trilha.png) |

| RabbitMQ parado | E-mail no Mailpit | Senha trocada | Mensagem na DLQ |
|---|---|---|---|
| ![Ainda calculando](../../img/sprint-04-rabbitmq-parado.png) | ![Caixa do Mailpit](../../img/sprint-04-mailpit.png) | ![Senha trocada](../../img/sprint-04-senha-trocada.png) | ![Fila de falhas](../../img/sprint-04-dlq.png) |

- **Testes:** API com 63 de unidade, 64 de integração (Postgres real) e 11 do Worker (Postgres, RabbitMQ e Mailpit
  reais via Testcontainers); app com 44 (jest-expo, pelas rotas reais).
- **ADR 0018:** RabbitMQ com `RabbitMQ.Client`, outbox e inbox próprios, sem MassTransit. A matriz de stacks e o
  roadmap foram atualizados.
- **No iPhone, pelo Expo Go:** o Product Owner rodou o roteiro no celular de verdade, com o compose e o Expo no
  computador dele, na mesma rede: diagnóstico, trilha recomendada, escolha e troca de senha pelo link do e-mail. Tudo
  funcionou. O Android não foi testado nesta sprint.
- **Card da trilha (piloto do padrão visual novo):** aprovado pelo Product Owner.
- **Fechamento:** merge na `main` dos três repositórios, com as releases v0.5.0 (`starti` e `starti-api`) e v0.3.0
  (`starti-app`). O CI da API caiu numa regra de análise nova do SDK do GitHub Actions (CA2026, em dois testes que não
  descartavam o `JsonDocument`), corrigida em seguida. A imagem da API no GHCR não publicou, a mesma falha da release
  da Sprint 3: as permissões do pacote ficam com o Product Owner.

### Mudanças em relação ao planejado

- **A resposta das trilhas ganhou o nome da trilha atual** (`chosenTrailName`), para o Início mostrá-la mesmo quando
  ela sai da recomendação nova.
- **YamlDotNet atualizado no `starti-api`:** a versão antiga tinha uma falha de segurança que quebrava o build.
- **Um bug achado pela captura, não pelos testes:** o pedido de recuperação responde `202` sem corpo, e o cliente HTTP
  do app tratava isso como erro. Corrigido, com teste que falha sem a correção.
- **Um defeito achado ao subir o sistema inteiro:** na primeira subida, o Worker procurava a tabela da outbox antes de
  a API aplicar as migrations. A API ganhou healthcheck no compose (pelo bash, porque a imagem não tem curl), e o
  Worker espera por ele.
- **Dois itens novos no Product Backlog, vindos do teste no iPhone:** com 11 perguntas que pontuam, o perfil do
  Product Owner saiu equilibrado e veio uma trilha só (diagnóstico v2 com mais perguntas e calibração); e a jornada
  para depois de escolher a trilha (indicar o próximo passo até o plano existir).
- **Terminou antes do timebox:** a sprint foi planejada para 3 semanas e o código ficou pronto em dois dias.

## Retrospectiva

| Manter | Melhorar | Ação |
|---|---|---|
| Testes do Worker com RabbitMQ e Mailpit reais: cobriram retry, DLQ, inbox e o e-mail de ponta a ponta | Os limites de cadastro e de recuperação de senha barraram o roteiro da review de novo, como na Sprint 3 | O e2e do backlog sobe o compose com limites maiores (`RateLimiting:*:PermitLimit` já vem da configuração) |
| Subir o sistema inteiro antes da review: achou a ordem de subida do Worker, que os testes isolados não mostram | Muitas especificações (requisitos, desenho, tarefas, ADR, fluxos, issues) dificultaram acompanhar a sprint | Visão da sprint por história (o `README.md` da pasta da spec), já adotada como padrão em todas as sprints |
| Teste no celular de verdade pelo Product Owner: achou as lacunas de produto (poucas perguntas, nada depois da escolha) que o roteiro automatizado não mostra | O Product Owner esperava o e-mail de recuperação no Gmail: não estava claro que, no ambiente local, todo e-mail cai no Mailpit | O roteiro de teste no celular diz onde abrir a caixa de teste (`http://<ip-do-computador>:8025`) e por que o e-mail não sai |
| Contrato primeiro: a API entregou recomendação e recuperação antes do app | O código da API e do app ainda passa por uma ponte e pelo computador do Product Owner para chegar à organização | Mantida a ação da Sprint 3: arquivar os repositórios pessoais antigos, para a ponte sumir |
