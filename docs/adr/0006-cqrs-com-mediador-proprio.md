# ADR 0006: CQRS com mediador próprio

- **Status:** aceito
- **Data:** 2026-12-19

## Decisão

Cada caso de uso é um comando ou consulta (`IRequest<TResponse>`) com um handler próprio. A validação (FluentValidation)
e o log (nome do caso de uso e duração) ficam em *pipeline behaviors*, executados na ordem em que foram registrados.
Os handlers devolvem `Result`/`Result<T>` em vez de lançar exceção para erro de negócio; o controller converte em
`ProblemDetails`.

O mediador é **próprio** (`StartTI.Application/Messaging`, ~100 linhas), com interfaces no mesmo formato do MediatR
(`IRequest`, `IRequestHandler`, `IPipelineBehavior`, `ISender`).

## Alternativas consideradas

- **MediatR:** era o plano original da spec. Desde a v13 a licença é a RPL 1.5 com edição comercial; para um repositório
  público de portfólio, depender de chave de licença e de termos que podem mudar não compensa. Como as interfaces têm o
  mesmo formato, a troca para o MediatR é mecânica se um dia fizer sentido.
- **Serviços de aplicação com vários métodos:** menos arquivos, mas mistura casos de uso e espalha validação.

## Consequências

- Um caso de uso por classe, testável isoladamente (`tests/StartTI.UnitTests/Application`).
- O mediador é código nosso para manter: os testes de pipeline cobrem a ordem dos behaviors e o curto-circuito da validação.
