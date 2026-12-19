# ADR 0011: Respostas e perfil em jsonb, com concorrência otimista pelo xmin

- **Status:** aceito
- **Data:** 2026-12-19

## Decisão

- Um diagnóstico é uma linha em `diagnostic_attempts`. As respostas (`answers`) e o perfil calculado (`profile`)
  ficam em colunas `jsonb`.
- O controle de concorrência usa a coluna de sistema `xmin` do Postgres como token: se duas abas salvam o mesmo
  diagnóstico, a segunda recebe `409` e recarrega, em vez de apagar as respostas da primeira.
- Um índice único parcial garante no máximo um diagnóstico em andamento por pessoa.

## Alternativas consideradas

- **Uma linha por resposta:** normaliza, mas o formato das perguntas muda a cada versão do questionário e o
  diagnóstico é sempre lido e gravado inteiro.
- **Coluna de versão própria:** funciona, mas o `xmin` já existe e é atualizado pelo próprio banco.

## Consequências

- Consultas por resposta específica usam operadores de `jsonb`; para as métricas do MVP isso basta.
- O `xmin` é específico do Postgres: trocar de banco exige uma coluna de versão.
