# Sprint 4: trilhas calculadas por um evento

- **Épico:** P04 Recomendação de trilhas (#30)
- **Período:** 2026-12-22 a 2027-01-04 (2 semanas)
- **Timebox:** ~20 h

## Sprint Goal

Quem conclui o diagnóstico recebe de 1 a 3 trilhas, cada uma com o porquê. A conclusão responde na hora: o cálculo
roda em segundo plano, disparado pelo evento `DiagnosticoConcluido`, que passa por uma fila no RabbitMQ sem se
perder, mesmo se a fila estiver fora do ar.

## Por que mensageria agora

A recomendação é o primeiro trabalho do StartTI que não precisa acontecer dentro da requisição da pessoa. Na sprint
de IA, ela ganha uma explicação gerada por LLM, que é lenta e pode falhar. Com o evento, a conclusão do diagnóstico não
espera nem quebra por causa disso, e outros consumidores (projeções, IA) entram depois sem mudar quem publica.

## Decisões do Product Owner (2026-12-22)

- **Consumidor:** um projeto Worker separado na solução do `starti-api`, com imagem e serviço próprios no compose.
- **Biblioteca:** `RabbitMQ.Client`, com outbox e inbox próprios (sem MassTransit: o v8 perde a manutenção no fim de
  2026 e o v9 é comercial).
- **Cálculo:** regras na API .NET, sobre as cinco dimensões do perfil. A explicação com IA fica no serviço Python, na
  sprint de RAG.

## Fora do escopo desta sprint

- Escolher uma trilha (US-24) e o plano de 30 dias (US-25 em diante).
- Explicação das trilhas com IA: o porquê desta sprint vem das regras.
- Kafka, saga e ordenação garantida entre eventos de pessoas diferentes.
- Revisão de UX do app inteiro: só a seção nova sai no padrão visual novo (piloto).

## User stories e critérios de aceite

### US-23. Receber as trilhas recomendadas (#42)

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

### EN-06. Mensageria com outbox e inbox

Critérios no formato EARS (WHEN/IF … SHALL), com ids para citar nos commits:

- **R-06.1** **WHEN** a conclusão do diagnóstico é gravada, o sistema **SHALL** gravar o evento `DiagnosticoConcluido`
  na tabela `outbox_messages` na mesma transação.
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
- **R-06.7** Nenhum dado pessoal além dos ids vai na mensagem: o consumidor lê o perfil do banco.

### EN-07. RabbitMQ e Worker no compose da plataforma

- **QUANDO** o `docker compose up --build` da plataforma sobe **ENTÃO** o RabbitMQ e o Worker sobem junto, e o Worker
  espera o RabbitMQ e o banco ficarem prontos.
- **QUANDO** o Worker está fora do ar **ENTÃO** a API continua funcionando, e os eventos esperam na outbox.

## Critério de aceite da sprint (para a review)

Pelo compose da plataforma, num roteiro Playwright no viewport de celular, e no Expo Go:

1. Cadastro, diagnóstico concluído: a aba Níveis mostra "Calculando…" e, em seguida, as trilhas com o porquê.
2. Com o RabbitMQ parado (`docker compose stop rabbitmq`), outra conta conclui o diagnóstico sem erro. Ao subir o
   RabbitMQ de novo, as trilhas aparecem.
3. Refazer o diagnóstico com outras respostas: a recomendação muda.
4. Uma mensagem forçada a falhar aparece na dead-letter queue, no painel do RabbitMQ.
