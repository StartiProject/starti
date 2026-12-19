# Definition of Done

Uma user story ou um incremento só está pronto quando tudo abaixo vale. A retrospectiva acrescenta itens quando
um problema escapa.

## Para cada user story

- [ ] Critérios de aceite atendidos e verificados.
- [ ] Testes: unidade para regra de negócio, integração (com Postgres real) para endpoints, Vitest para telas e serviços.
- [ ] Build sem avisos (`TreatWarningsAsErrors`) e front formatado (Prettier).
- [ ] Mudança de modelo com migration; checagem de migrations sem pendências.
- [ ] Nenhum segredo no git; logs sem senha, token ou dado pessoal aberto.
- [ ] Dependência nova com licença verificada e versão fixada. *(Retro da Sprint 1)*
- [ ] Decisão de arquitetura registrada em ADR.

## Para o incremento (fim da sprint)

- [ ] CI verde.
- [ ] Imagens Docker constroem e o Sprint Goal foi demonstrado no `docker compose up`. *(Retro da Sprint 1)*
- [ ] Versão igual em `VERSION`, `api/Directory.Build.props` e `web/package.json`.
- [ ] README (estado atual e capturas), roadmap e matriz de stacks atualizados.
- [ ] Review e retrospectiva escritas em `docs/scrum/sprints/`.
- [ ] Merge na `main`, que cria a release (ponto de restauração).
