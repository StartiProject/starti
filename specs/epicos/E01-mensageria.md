# E01. Mensageria com outbox

**Prioridade:** alta · **Sprint:** 3 · **Estimativa:** 12 h

## Necessidade no produto

Quando a pessoa conclui o diagnóstico, o StartTI precisa calcular a recomendação de trilhas (Sprint 3) e, mais tarde,
gerar a explicação com IA (E09), que é lenta e pode falhar. Fazer isso dentro da requisição deixaria a conclusão lenta e
frágil. O evento `DiagnosticoConcluido` desacopla: a conclusão responde na hora, e um consumidor calcula a recomendação.
Na Sprint 6 entram `CheckinRegistrado` e `TrilhaConcluida` (E02).

## O que se aprende

Publicar e consumir, exchange e fila, retry com intervalo, dead-letter queue, idempotência no consumidor (inbox) e
Outbox pattern (o evento só sai se a transação gravou).

## Requisitos

- **R-01.1** **WHEN** um caso de uso grava uma mudança que gera evento de integração, o sistema **SHALL** gravar o evento
  na tabela `outbox_messages` na mesma transação da mudança.
- **R-01.2** **WHEN** existe evento pendente na outbox, o sistema **SHALL** publicá-lo no RabbitMQ e marcá-lo como
  enviado em até 5 segundos.
- **R-01.3** **IF** o RabbitMQ está fora do ar, **THEN** o sistema **SHALL** manter o evento na outbox e tentar de novo,
  sem perder o evento nem falhar a requisição da pessoa.
- **R-01.4** **WHEN** o consumidor recebe uma mensagem já processada (mesmo `messageId`), o sistema **SHALL** descartá-la
  sem repetir o efeito.
- **R-01.5** **IF** o processamento de uma mensagem falha, **THEN** o sistema **SHALL** tentar de novo 3 vezes com
  intervalo crescente e, se continuar falhando, **SHALL** mover a mensagem para a dead-letter queue.
- **R-01.6** **WHEN** o diagnóstico é concluído, o sistema **SHALL** publicar `DiagnosticoConcluido` (id do diagnóstico,
  id da pessoa, versão do questionário, data) e o consumidor **SHALL** gravar a recomendação de trilhas.
- **R-01.7** O sistema **SHALL** ter teste de integração com RabbitMQ real (Testcontainers) para R-01.1 a R-01.5.

## Fora de escopo

Saga e orquestração de processos longos; ordenação garantida entre eventos de pessoas diferentes.

## Decisão em aberto: biblioteca de mensageria

O MassTransit v8 deixa de ter manutenção oficial no fim de 2026, e o v9 é comercial
([anúncio](https://masstransit.io/introduction/v9-announcement)). É a mesma situação do MediatR (ADR 0006).

| Opção | Prós | Contras |
|---|---|---|
| **`RabbitMQ.Client` + outbox e inbox próprios** (recomendada) | Ensina os conceitos no nível do protocolo; sem risco de licença; segue o ADR 0006 | Mais código para manter (~300 linhas) |
| MassTransit v8 | É o nome que aparece nas vagas | Entra no projeto já sem manutenção |
| MassTransit v9 | Mantido | Licença comercial |
| Wolverine ou Rebus | Open source, com outbox | Pouco pedidos nas vagas brasileiras |

Com a porta `IEventBus` na Application, a troca de biblioteca fica isolada na Infrastructure. O ADR da Sprint 3 compara
o código próprio com a API do MassTransit, para a conversa de entrevista.
