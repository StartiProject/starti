# Sprint 1: Sprint Backlog

**Navegação:** [Visão da sprint](README.md) · [Requisitos](requirements.md) · [Desenho](design.md) · [Tarefas](tasks.md)

Cada tarefa cabe numa sessão, vira um PR e termina com o CI verde. A ordem importa: cada uma usa a anterior.
Entre parênteses, a user story (US-01 a US-06) que a tarefa atende. *Pronto quando* é o critério da tarefa;
a [Definition of Done](../../docs/scrum/definition-of-done.md) vale para todas.

## Base

- [x] **T1. ADRs 0005 a 0008.** Registrar as quatro decisões do design (JWT + cookie, CQRS com MediatR,
  hash de senha, Serilog + auditoria). *Pronto quando:* os quatro arquivos estão em `docs/adr/` e a matriz de stacks aponta para eles.
- [x] **T2. Serilog.** Logs estruturados no console, enriquecidos com id da requisição. Destructuring que mascara
  e-mail e omite campos `Password`, `Token` e similares. *Pronto quando:* um teste prova que um objeto com senha
  e e-mail é logado sem a senha e com o e-mail mascarado. (US-06)
- [x] **T3. MediatR + pipeline.** `ValidationBehavior` (FluentValidation) e `LoggingBehavior` (nome do caso de uso e duração),
  e o tipo `Result<T>`. *Pronto quando:* um comando de teste inválido volta como erro de validação sem chegar ao handler.
- [x] **T4. Testcontainers.** Fixture de testes de integração que sobe um Postgres com pgvector, aplica as migrations
  e limpa os dados entre testes. *Pronto quando:* o teste de `/health/ready` passa contra o banco real, local e no CI.

## Domínio e banco

- [x] **T5. Agregado `User` e value object `Email`.** Normalização, validação de nome e e-mail, `Consent`. *Pronto quando:*
  testes de unidade cobrem e-mail inválido, normalização e nome vazio. (US-01, US-02)
- [x] **T6. `RefreshToken` e rotação.** Regras de expiração, revogação, troca e detecção de reuso na família.
  *Pronto quando:* testes de unidade cobrem uso normal, expirado, revogado e reuso. (US-04)
- [x] **T7. `AuditEvent` e persistência.** Configurações EF, repositórios, `IUnitOfWork`, `AuditLog`,
  migration `AddUsersAndAuth` com índice único em `email` e `token_hash`. *Pronto quando:* a checagem de migrations
  do CI passa e um teste de integração grava e lê cada entidade. (US-01, US-02, US-06)

## Casos de uso e API

- [x] **T8. Infraestrutura de autenticação.** `JwtTokenService`, adaptador do `PasswordHasher<T>`, gerador de token
  de renovação, configuração do JWT Bearer, chave via variável de ambiente e user-secrets. *Pronto quando:*
  um token gerado é aceito pelo middleware e um token adulterado é recusado.
- [x] **T9. Cadastro.** `RegisterUser` + validador + `POST /api/auth/register` + cookie + auditoria
  (`user_registered`, `terms_accepted`). *Pronto quando:* os testes de integração cobrem sucesso, e-mail repetido
  (resposta genérica), senha fraca, sem 18+ e versão de termos errada. (US-01, US-02, US-06)
- [x] **T10. Login e rate limiting.** `LoginUser` + `POST /api/auth/login` + política `login` (5/min por IP) + auditoria.
  *Pronto quando:* os testes cobrem sucesso, senha errada, e-mail inexistente (mesma resposta) e a 6ª tentativa com `429`. (US-03, US-06)
- [x] **T11. Renovação, logout e `/api/me`.** `RefreshSession`, `LogoutUser`, `GetCurrentUser`.
  *Pronto quando:* os testes cobrem renovação com troca de cookie, reuso de token revogando a família, logout
  invalidando o cookie e `/api/me` com e sem token. (US-04, US-05, US-06)

## Front

- [x] **T12. Angular Material e `AuthService`.** Tema a partir dos tokens atuais, `AuthService` com signals, interceptor
  com refresh único e guards. *Pronto quando:* os testes provam que dois `401` simultâneos disparam um só refresh e que o
  guard redireciona com `voltar`. (US-04)
- [x] **T13. Telas de cadastro e de login.** Formulários reativos, mensagens de erro por campo e genéricas, resumo dos termos
  com link, botão desabilitado sem 18+ e aceite. Página estática com os termos (versão `2026-12`). *Pronto quando:*
  os testes cobrem as validações e o envio. (US-01, US-02, US-03)
- [x] **T14. Área logada e cabeçalho.** `/inicio` com "Olá, {nome}" e o próximo passo desabilitado, cabeçalho com
  Entrar/Sair, sessão restaurada ao recarregar. *Pronto quando:* testado no `docker compose up`, com captura de tela no PR. (US-04, US-05)

## Fechamento

- [x] **T15. Fechar a sprint.** Versão 0.2.0 nos três arquivos, README (roadmap e captura nova), matriz de stacks,
  review e retrospectiva da sprint e Product Backlog (Google login, recuperação de senha, exclusão de conta).
  *Pronto quando:* o critério de aceite da sprint foi verificado no compose. O merge cria a release `v0.2.0`.
