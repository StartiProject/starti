# Sprint 0: design

**Navegação:** [Visão da sprint](README.md) · [Requisitos](requirements.md) · [Desenho](design.md) · [Tarefas](tasks.md)

- **API:** quatro camadas mais o host (ver `CLAUDE.md`). Só há um endpoint de negócio, `GET /api/system/info`,
  que existe para provar a integração front ↔ API. `Entity` (Domain) define Id v7 e datas de auditoria, preenchidas
  pelo `AppDbContext` com `TimeProvider`.
- **Banco:** migration `InitialCreate` só habilita o pgvector. As tabelas chegam na Sprint 1.
- **Web:** `Home` usa `httpResource` (signals) para ler o status da API e trata os estados carregando, online e offline.
- **Integração:** URLs relativas e proxy (ADR 0003).
- **Versão:** `VERSION` + workflow de release (ADR 0004).
