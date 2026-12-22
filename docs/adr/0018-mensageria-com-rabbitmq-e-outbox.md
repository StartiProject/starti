# ADR 0018: Mensageria com RabbitMQ, outbox e inbox próprios

- **Status:** aceito
- **Data:** 2026-12-22
- **Spec:** [Sprint 4](../../specs/sprint-04-trilhas-por-evento/design.md)

## Contexto

Na Sprint 4, dois trabalhos deixam de caber dentro da requisição da pessoa: calcular a recomendação de trilhas depois
do diagnóstico (e, mais tarde, explicá-la com IA) e enviar o e-mail de recuperação de senha. Os dois podem ser lentos
ou falhar por causa de algo externo. O StartTI precisa responder na hora, não perder o trabalho se a fila cair e não
repetir o efeito quando a mesma mensagem chegar duas vezes.

## Decisão

- **Broker:** RabbitMQ, com uma exchange topic `startti.events`, uma fila por consumidor, filas de retry com TTL e uma
  dead-letter queue por consumidor.
- **Biblioteca:** `RabbitMQ.Client`, isolado no projeto `StartTI.Messaging.RabbitMq`. A Application só conhece as
  portas `IOutbox` e o contrato dos eventos.
- **Outbox:** o caso de uso grava o evento em `outbox_messages` na mesma transação da mudança. A API não fala com o
  RabbitMQ.
- **Worker:** um processo .NET separado (`StartTI.Worker`), com imagem própria, publica a outbox (com *publisher
  confirms*) e roda os consumidores.
- **Inbox:** cada consumidor grava o `messageId` em `inbox_messages` e ignora a mensagem repetida.
- **Entrega:** pelo menos uma vez. O efeito único é garantido pela inbox, não pelo broker.
- **Conteúdo das mensagens:** só ids e versões, nunca dado pessoal nem segredo. O link de recuperação de senha é
  gerado pelo consumidor e só existe no e-mail.

## Alternativas consideradas

| Opção | Por que não agora |
|---|---|
| **MassTransit v8** | É o nome que mais aparece nas vagas .NET e traria outbox, retry e consumidores prontos. Mas perde a manutenção oficial no fim de 2026 |
| **MassTransit v9** | Mantido, mas com licença comercial: o mesmo motivo que tirou o MediatR (ADR 0006) |
| **Wolverine ou Rebus** | Open source e com outbox, mas pouco pedidos nas vagas brasileiras |
| **Kafka** | É um log, não uma fila: ótimo para reprocessar e para muito volume, mas pesado para dois eventos. Comparação medida no épico E11 |
| **Chamar o trabalho direto na API, em segundo plano** (`BackgroundService` no mesmo processo) | Simples, mas perde o trabalho quando a API reinicia e não separa a escala da API da dos consumidores |

O que o MassTransit faria por nós, e que aqui é código próprio (cerca de 300 linhas): o relay da outbox, a topologia,
o retry com intervalo, a DLQ e a inbox. Com a porta `IOutbox`, trocar para ele depois fica restrito ao
`StartTI.Messaging.RabbitMq` e ao Worker.

## Consequências

- O compose da plataforma ganha o RabbitMQ (painel em `:15672`) e o Worker.
- Se o Worker cai depois de publicar e antes de marcar a mensagem como enviada, ela sai de novo. Os consumidores
  precisam ser idempotentes (inbox).
- No e-mail, o envio por SMTP fica fora da transação do banco: em casos raros, a pessoa recebe dois e-mails, e só o
  último link vale.
- Ordem entre mensagens não é garantida. Nenhum consumidor desta sprint depende dela.
- O Worker é mais uma imagem para construir, testar e publicar no CI do `starti-api`.
