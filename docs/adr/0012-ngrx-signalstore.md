# ADR 0012: NgRx SignalStore para o estado do diagnóstico

- **Status:** aceito
- **Data:** 2026-12-19

## Decisão

O estado do diagnóstico no front (questionário, bloco atual, respostas, salvando, erro, conflito) fica num
`signalStore` do `@ngrx/signals` (MIT). As telas leem signals do store e chamam os métodos dele; o store fala com a API.

## Alternativas consideradas

- **Serviço com signals soltos** (como o `AuthService`): bom para estado pequeno, mas o assistente tem transições
  e estados de erro que ficam espalhados.
- **NgRx Store clássico** (actions, reducers, effects): mais cerimônia do que o caso pede.

## Consequências

- Estado, valores derivados e métodos ficam num lugar só, testáveis sem renderizar telas.
- Uma dependência a mais no front, mantida pelo time do NgRx e alinhada às versões do Angular.
