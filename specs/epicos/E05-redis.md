# E05. Cache distribuído e rate limiting com Redis

**Prioridade:** alta · **Sprint:** 5 · **Estimativa:** 8 h

## Necessidade no produto

No Cloud Run (E03), a API roda em várias instâncias. O rate limiting do login (Sprint 1) é em memória: com 3 instâncias,
quem ataca ganha 3 vezes o limite. Esse é o problema real que traz o Redis. Na mesma infraestrutura, o cache da
recomendação de trilhas evita recalcular a cada acesso.

O catálogo de trilhas **não** vai para o Redis: ele é carregado do YAML na subida (ADR 0010), já está em memória e é igual
em todas as instâncias.

## O que se aprende

`IDistributedCache` e `HybridCache`, invalidação por evento, TTL, rate limiting distribuído, degradação quando o cache cai.

## Requisitos

- **R-05.1** **WHEN** as tentativas de login de um IP passam do limite, somando todas as instâncias, o sistema **SHALL**
  responder `429`.
- **R-05.2** **WHEN** a pessoa abre a recomendação de trilhas, o sistema **SHALL** servi-la do cache se existir, e da
  base, gravando no cache, se não existir.
- **R-05.3** **WHEN** chega `PerfilAtualizado` ou uma nova recomendação é gravada, o sistema **SHALL** invalidar o cache
  daquela pessoa.
- **R-05.4** **IF** o Redis está fora do ar, **THEN** o sistema **SHALL** continuar funcionando: lê da base e usa o rate
  limiting em memória, com um aviso no log.
- **R-05.5** O cache **SHALL NOT** guardar dados pessoais além do id da pessoa e da recomendação.
