# Definition of Done

Uma user story ou um incremento só está pronto quando tudo abaixo vale. A retrospectiva acrescenta itens quando
um problema escapa.

Esta é a parte que vale para toda sprint. O que cada sprint entrega na aplicação fica na **Definition of Done da
sprint**, na visão da sprint (`specs/sprint-NN-tema/README.md`), e é demonstrado na review.

## Para cada user story

- [ ] Critérios de aceite atendidos e verificados.
- [ ] Testes: unidade para regra de negócio, integração (com Postgres real) para endpoints, e testes de tela em cada front
  (jest-expo no app, Vitest no CMS).
- [ ] Build e lint sem avisos em cada repositório (`TreatWarningsAsErrors`, ESLint, Ruff, mypy) e código formatado.
- [ ] Mudança de modelo com migration; checagem de migrations sem pendências.
- [ ] Nenhum segredo no git; logs sem senha, token ou dado pessoal aberto.
- [ ] Dependência nova com licença verificada e versão fixada. *(Retro da Sprint 1)*
- [ ] Decisão de arquitetura registrada em ADR.

## Para o incremento (fim da sprint)

- [ ] Definition of Done da sprint (na visão da sprint) demonstrada, item por item.
- [ ] CI verde.
- [ ] Imagens Docker constroem e o Sprint Goal foi demonstrado no `docker compose up`. *(Retro da Sprint 1)*
- [ ] Cada repositório tocado sobe a própria versão; o `VERSION` do `starti` é a versão do sistema. *(ADR 0013)*
- [ ] README (estado atual e capturas), roadmap e matriz de stacks atualizados.
- [ ] Review e retrospectiva escritas em `docs/scrum/sprints/`, e "O que foi entregue" preenchido na visão da sprint.
- [ ] Merge na `main` de cada repositório tocado, que cria as releases (pontos de restauração).
- [ ] Captura de tela olhada antes da review: telas reaproveitadas e avisos sobrepostos só aparecem nela. *(Retro da Sprint 3)*
- [ ] Tela nova ou alterada do app aberta no celular (Expo Go, Android e iPhone), não só na web: a nova arquitetura do
  React Native e o Babel se comportam diferente. *(Depois da review da Sprint 3)*
