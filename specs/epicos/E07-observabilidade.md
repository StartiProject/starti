# E07. Observabilidade com OpenTelemetry

**Prioridade:** média · **Sprint:** 5 · **Estimativa:** 10 h

## Necessidade no produto

Com mensageria (E01) e deploy (E03), um erro pode acontecer longe da requisição que o causou: a conclusão do diagnóstico
responde 200, mas a recomendação não aparece. Sem tracing distribuído, não dá para seguir o caminho.

## O que se aprende

Traces, spans e propagação de contexto pela fila; métricas (RED); logs correlacionados com o trace; exportação para um
backend local e para o Cloud Trace.

## Requisitos

- **R-07.1** **WHEN** uma requisição gera um evento, o sistema **SHALL** propagar o contexto do trace pela mensagem, e o
  trace **SHALL** mostrar API → outbox → RabbitMQ → consumidor → banco como uma só árvore.
- **R-07.2** Os logs do Serilog **SHALL** carregar `trace_id` e `span_id`.
- **R-07.3** O sistema **SHALL** expor métricas de taxa, erros e duração por endpoint, mais o tamanho da outbox e da
  dead-letter queue.
- **R-07.4** **WHEN** alguém roda o compose, o sistema **SHALL** subir um painel local (Aspire Dashboard ou Jaeger) com os
  traces e as métricas.
- **R-07.5** **WHEN** a dead-letter queue recebe uma mensagem ou a outbox passa de 100 pendentes, o sistema **SHALL**
  gerar um alerta.
- **R-07.6** A telemetria **SHALL NOT** carregar senha, token, e-mail ou respostas do diagnóstico (mesma regra dos logs).
