# ADR 0013: Um repositório por parte do sistema, todos na organização

- **Status:** aceito
- **Data:** 2026-12-21
- **Substitui:** ADR 0001

## Contexto

O ADR 0001 juntou API e web num repositório único. Isso foi decidido sem o Product Owner perceber e contraria a
essência do projeto: mostrar um sistema dividido de verdade, em que cada parte tem o seu ciclo de vida, o seu CI e a
sua versão, e conversa com as outras por contrato.

## Decisão

Cada parte tem um repositório próprio na organização StartiProject:

| Repositório | Papel |
|---|---|
| `starti-api` | API .NET principal |
| `starti-app` | App da pessoa usuária (web e celular) |
| `starti-web`, a renomear para `starti-cms` | Front do CMS |
| `starti-cms-api` | Serviço Python de conteúdo e IA |
| `starti` | Plataforma: specs, ADRs, Scrum, mapa dos fluxos e o compose do sistema |

- O código da API e do front saiu do monorepo com o histórico filtrado (`git filter-repo`), sem segredos.
- Os repositórios pessoais antigos ficam fora da organização, só como referência. Toda evolução acontece aqui.
- Uma story que atravessa repositórios vira uma tarefa em cada um. O contrato é a API (OpenAPI) e, depois, os eventos.

## Consequências

- Cada repositório tem CI, release e imagem no GHCR próprios.
- Mudanças que quebram contrato precisam de versão e de ordem de entrega: primeiro quem fornece, depois quem consome.
- O compose do `starti` sobe tudo a partir dos repositórios clonados lado a lado.
