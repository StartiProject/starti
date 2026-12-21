# ADR 0001: Repositório único e repositórios antigos como legado

- **Status:** substituído pelo [ADR 0013](0013-repositorios-separados-na-organizacao.md)
- **Data:** 2026-12-18

## Contexto

O projeto existia em sete repositórios: uma API .NET, uma API Django que duplicava a primeira, um CMS Angular,
um app Expo, uma biblioteca de componentes com um único componente e dois repositórios vazios. Nenhum fluxo
funcionava de ponta a ponta. O histórico de um deles contém segredos commitados, o que impede torná-lo público.
O produto também mudou de foco: de um app de artigos para um orientador de carreira com IA.

## Decisão

- Um repositório novo, público, com `api/` e `web/` lado a lado, um único `CLAUDE.md`, um CI e uma pasta de specs.
- O código útil dos repositórios antigos é trazido de forma seletiva, sem o histórico.
- Os repositórios antigos ficam arquivados como referência. Cada branch deles ganhou um ponto de restauração
  (`claude/restore-2026-12-18-<branch>`) antes da mudança.

## Consequências

- Uma mudança que atravessa API e front cabe num só PR, revisado e testado junto.
- O histórico antigo não acompanha o código novo. Ele continua acessível nos repositórios arquivados.
- Os segredos antigos precisam ser trocados mesmo assim, porque continuam no histórico daqueles repositórios.
