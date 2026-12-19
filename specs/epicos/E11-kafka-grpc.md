# E11. Kafka e gRPC: comparação documentada

**Prioridade:** baixa · **Sprint:** 8 · **Estimativa:** 6 h

## Objetivo

Não trocar o que funciona: entender os trade-offs com um experimento pequeno e medido, e registrar num ADR.

## Requisitos

- **R-11.1** O ADR **SHALL** comparar RabbitMQ, Kafka e Pub/Sub para os eventos do StartTI: modelo (fila ou log),
  ordenação, reprocessamento, custo e operação.
- **R-11.2** Um experimento numa branch **SHALL** publicar `DiagnosticoConcluido` também no Kafka (container local) e
  medir latência e reprocessamento a partir de um offset.
- **R-11.3** O ADR **SHALL** comparar REST e gRPC para a chamada entre a API e um serviço de recomendação separado, com
  medição de latência e tamanho de payload.
- **R-11.4** O experimento **SHALL NOT** entrar na `main` se não houver necessidade do produto; o que fica é o ADR.
