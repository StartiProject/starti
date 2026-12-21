# ADR 0014: Expo no app, Angular no CMS e Python na IA

- **Status:** aceito
- **Data:** 2026-12-21
- **Substitui:** a linha "Web" do ADR 0002

## Contexto

O ADR 0002 escolheu Angular para o front da pessoa usuária, com o React em aberto. O Product Owner tinha definido
antes outro padrão: React para quem usa o produto, pela facilidade de levar o mesmo código ao celular, e Angular para o
gestor da plataforma. Ele também quer uma segunda stack de back-end, além do .NET, e o conteúdo do StartTI vai ser
gerado com IA e revisado por pessoas.

## Decisão

- **App da pessoa usuária:** Expo (React Native + React Native Web). Um código serve o navegador e o celular.
- **CMS:** Angular. O front Angular atual vira a base, aproveitando autenticação, infraestrutura e testes.
- **Conteúdo e IA:** serviço em Python com FastAPI. Ele recebe as fontes, gera embeddings, escreve rascunhos com LLM e
  RAG e roda as avaliações. **Toda a IA fica nele**; a API .NET só chama esse serviço.
- **Revisão humana:** nada gerado por IA chega à pessoa usuária sem aprovação no CMS.

## Alternativas consideradas

- **React só para web, com React Native depois:** duas bases de telas para manter.
- **Go no serviço de conteúdo:** ótimo para infraestrutura e concorrência, mas fraco no ecossistema de IA.
- **IA dividida entre .NET e Python:** mostra IA também em .NET, mas duplica prompts e avaliações.

## Consequências

- O ADR 0012 (NgRx SignalStore) passa a valer só para o CMS.
- O E09 (IA aplicada) é implementado em Python.
- Três linguagens no sistema: o compose e o CI de cada repositório precisam ser simples de rodar.
