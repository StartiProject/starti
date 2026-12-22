# ADR 0017: o app parte da versão inicial do projeto

- **Status:** aceito
- **Data:** 2026-12-21
- **Complementa:** o ADR 0014 (a escolha do Expo continua)

## Contexto

Na Sprint 3, o `starti-app` foi feito do zero com expo-router e TanStack Query (v0.1.0). O projeto já tinha um app
anterior em Expo, a versão inicial, com identidade visual, abas e componentes próprios, mas sem o fluxo novo de
conta e diagnóstico. O Product Owner decidiu manter a versão inicial como base e levar para dentro dela o fluxo
novo, em vez de manter duas bases de telas.

## Decisão

- **Base:** a versão inicial, com o fluxo de conta, termos e diagnóstico da v0.1.0 levado para dentro (v0.2.0). O
  histórico das duas fica no repositório: o merge tem a v0.1.0 como segundo pai.
- **Navegação:** React Navigation (pilha por situação da sessão e abas), com endereços na web pelo `linking`.
- **Estado:** Redux Toolkit para quem está logado e o tema; RTK Query para os dados da API.
- **Visual:** styled-components com o tema do Redux.
- **Continua igual:** sessão do ADR 0015, react-hook-form + zod, jest-expo + Testing Library com o app inteiro.

## Alternativas consideradas

- **Manter a v0.1.0 e redesenhar depois:** jogaria fora a identidade visual que já existia.
- **Manter as duas bases:** dois apps para a mesma pessoa usuária.

## Consequências

- O layout é de 2022 e precisa de uma revisão de UX, registrada no Product Backlog.
- Com styled-components na nova arquitetura do React Native, props comuns chegam à `View` como estilo: valores
  só do styled-components usam props transientes (`$top`), com teste que barra a volta do erro (issue #56).
