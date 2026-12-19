# Sprint 0: fundação

- **Período:** 2026-12-18 (timebox de 2 semanas, encerrada antes)
- **Sprint Goal:** a aplicação abre: web, API e banco rodando de ponta a ponta, com CI. ✅ atingido
- **Incremento:** v0.1.0 · spec em [`specs/sprint-00-fundacao`](../../../specs/sprint-00-fundacao)

## Sprint Review

- Diagnóstico dos sete repositórios antigos, com pontos de restauração em todas as branches deles.
- Repositório novo com API .NET 10, web Angular 22, Postgres + pgvector e Docker Compose.
- A página inicial mostra o status da API. Demonstrado com `docker compose up` de ponta a ponta.
- CI e workflow de release por sprint. ADRs 0001 a 0004.
- Decisões: .NET 10 (LTS) em vez do .NET 11 (STS), ADR 0002; front e API no mesmo domínio via proxy, ADR 0003.

![Página inicial](../../img/sprint-00-home.png)

## Retrospectiva

| Manter | Melhorar | Ação |
|---|---|---|
| Versões fixadas na linha LTS desde o início | Os repositórios antigos tinham segredos versionados | Regra "segredos fora do git" no `CLAUDE.md` e item na Definition of Done |
| Build sem avisos desde o primeiro commit | — | — |
