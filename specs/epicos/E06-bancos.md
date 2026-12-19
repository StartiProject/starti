# E06. PostgreSQL como banco principal; MongoDB só com gatilho

**Prioridade:** média · **Sprint:** 8 (decisão) · **Estimativa:** 2 h

## Situação

O PostgreSQL já é o banco principal desde a Sprint 0, com `jsonb`, índices parciais, concorrência com `xmin` e pgvector
(ADRs 0002 e 0011). A experiência com SQL Server vem da carreira; o projeto mostra a outra metade.

## Por que o MongoDB não entra agora

A proposta era usar MongoDB para o conteúdo flexível (questionários). O conteúdo já é flexível como YAML versionado no
Git (ADR 0010), e as respostas, que variam por questionário, já estão em `jsonb`. Um segundo banco hoje seria tecnologia
sem necessidade.

**Gatilho para reavaliar:** conteúdo editado por pessoas fora do repositório (um painel de curadoria) ou documentos que
precisem de consultas que o `jsonb` atende mal.

## Requisitos

- **R-06.1** O ADR **SHALL** comparar `jsonb` e MongoDB para os dados do StartTI, com consultas reais medidas.
- **R-06.2** **WHEN** o gatilho acima acontece, o Product Owner **SHALL** decidir pela adoção com base nesse ADR.
- **R-06.3** As consultas mais usadas (perfil, recomendação, painel) **SHALL** ter `EXPLAIN ANALYZE` registrado com massa
  de dados realista (10 mil pessoas), com o índice que as atende.
