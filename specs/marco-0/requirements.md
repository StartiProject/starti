# Marco 0: a aplicação abre

## Objetivo

Ter a base do projeto rodando de ponta a ponta para que os próximos marcos só acrescentem funcionalidade.

## Critérios de aceite

- [x] `docker compose up --build` sobe web, API e banco sem passos manuais.
- [x] A página inicial apresenta o StartTI e mostra se a API está online, com versão e ambiente.
- [x] A API aplica as migrations no início (quando configurada) e habilita a extensão `vector` no Postgres.
- [x] `/health/live` responde sem depender do banco; `/health/ready` verifica o banco.
- [x] Nenhum segredo versionado.
- [x] CI roda build, testes, formatação e a checagem de migrations em todo PR.
- [x] `CLAUDE.md`, ADRs iniciais e diário de bordo no repositório.
