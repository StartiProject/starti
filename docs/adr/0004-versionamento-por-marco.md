# ADR 0004: Versionamento por marco

- **Status:** aceito
- **Data:** 2026-12-18

## Decisão

- Versão semântica única para o produto, no arquivo `VERSION`, repetida em `api/Directory.Build.props` e
  `web/package.json`. O CI falha se os três divergirem.
- Cada marco fechado sobe a versão menor: Marco 0 = 0.1.0, Marco 1 = 0.2.0 e assim por diante.
- Quando `VERSION` muda na `main`, o workflow `release.yml` cria a tag `vX.Y.Z` e uma GitHub Release com notas
  geradas a partir dos PRs. Cada release é um ponto de restauração.

## Consequências

- Voltar a qualquer marco é um `git checkout vX.Y.Z`.
- A API expõe a versão em `/api/system/info`, e o front mostra qual versão está no ar.
