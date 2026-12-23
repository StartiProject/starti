# Sprint 1: design

**Navegação:** [Visão da sprint](README.md) · [Requisitos](requirements.md) · [Desenho](design.md) · [Tarefas](tasks.md)

## Visão geral

```
Angular                       API (.NET 10)                                  PostgreSQL
───────                       ─────────────                                  ──────────
/cadastro  ──POST /api/auth/register──▶ AuthController ─▶ RegisterUser (comando) ─▶ users, consents, audit_events
/entrar    ──POST /api/auth/login─────▶ AuthController ─▶ LoginUser (comando) ────▶ users, refresh_tokens, audit_events
(silencioso)─POST /api/auth/refresh───▶ AuthController ─▶ RefreshSession ────────▶ refresh_tokens
"Sair"     ──POST /api/auth/logout────▶ AuthController ─▶ LogoutUser ────────────▶ refresh_tokens, audit_events
/inicio    ──GET  /api/me─────────────▶ MeController   ─▶ GetCurrentUser (consulta)─▶ users
```

## Decisões (cada uma vira um ADR)

| ADR | Decisão | Alternativa descartada | Por quê |
|---|---|---|---|
| 0005 | **Token de acesso JWT (15 min) no corpo + token de renovação em cookie `HttpOnly`** | Só cookie de sessão; JWT de longa duração no `localStorage` | O JWT continua útil para um futuro app nativo e para o servidor MCP. O cookie `HttpOnly` protege o token de renovação de XSS. Front e API no mesmo domínio (ADR 0003) permitem `SameSite=Strict`. |
| 0006 | **CQRS com MediatR**: comandos e consultas como classes separadas, com validação num *pipeline behavior* | Serviços de aplicação com vários métodos | Um caso de uso por classe, testável isoladamente. A validação e o log ficam num só lugar (behaviors). O MediatR exige licença desde a v13: a edição Community é gratuita para uso pessoal e pequenas empresas; a chave fica fora do git. Se a licença virar problema, um mediador próprio de ~50 linhas substitui sem mexer nos handlers. |
| 0007 | **Hash de senha com `PasswordHasher<T>` do ASP.NET Core Identity** (PBKDF2, formato versionado) | BCrypt; Identity completo | Mantido pela Microsoft e com rehash automático quando o algoritmo evolui. O Identity completo traria tabelas e telas que o MVP não usa. |
| 0008 | **Serilog com logs estruturados e trilha de auditoria em tabela** | Só `ILogger` padrão; auditoria só em log | Log é para operar (efêmero, pode ir para Seq). Auditoria é registro de negócio (permanente, consultável), exigido pela LGPD para o consentimento. |

## Modelo de dados

```
users                         consents                       refresh_tokens
─────                         ────────                       ──────────────
id            uuid PK         id            uuid PK          id             uuid PK
name          varchar(100)    user_id       uuid FK users    user_id        uuid FK users
email         varchar(254) UQ terms_version varchar(20)      token_hash     varchar(64) UQ   (SHA-256 do token)
password_hash text            accepted_at   timestamptz      family_id      uuid              (detecta reuso)
created_at    timestamptz     created_at    timestamptz      expires_at     timestamptz
updated_at    timestamptz     updated_at    timestamptz      revoked_at     timestamptz null
                                                             replaced_by_id uuid null
                                                             created_at / updated_at

audit_events
────────────
id           uuid PK
user_id      uuid null       (login recusado de e-mail inexistente não tem usuário)
type         varchar(50)     (user_registered, terms_accepted, login_succeeded, login_failed, logout, refresh_reuse_detected)
occurred_at  timestamptz
details      jsonb           (nunca senha, token ou e-mail completo)
```

- `User` é um agregado do Domain: o construtor valida nome e e-mail normalizado. A senha entra já como hash.
- O token de renovação é aleatório (32 bytes), enviado ao navegador só no cookie e guardado só como SHA-256.
- **Rotação com detecção de reuso:** cada `refresh` revoga o token usado e cria outro na mesma família.
  Se um token já revogado for usado de novo, a família inteira é revogada (alguém copiou o token) e o evento é auditado.

## API

| Método e rota | Corpo | Resposta | Erros |
|---|---|---|---|
| `POST /api/auth/register` | `{ name, email, password, isAdult, acceptedTermsVersion }` | `201` + `AuthResponse` + cookie | `400` validação (ProblemDetails com erros por campo); `409` genérico se o e-mail existe |
| `POST /api/auth/login` | `{ email, password }` | `200` + `AuthResponse` + cookie | `401` genérico; `429` acima de 5/min por IP |
| `POST /api/auth/refresh` | (cookie) | `200` + `AuthResponse` + cookie novo | `401` se ausente, expirado ou revogado |
| `POST /api/auth/logout` | (cookie) | `204` e cookie apagado | sempre `204` |
| `GET /api/me` | — (Bearer) | `200` + `{ id, name, email }` | `401` |

`AuthResponse = { accessToken, expiresAt, user: { id, name, email } }`

- Cookie: `startti_refresh`, `HttpOnly`, `Secure`, `SameSite=Strict`, `Path=/api/auth`, 7 dias.
- JWT: `sub` = id do usuário, `name`, emissor e audiência configurados, chave em variável de ambiente
  (`Jwt__SigningKey`). Em desenvolvimento, `dotnet user-secrets`; no compose, uma chave local de exemplo.
- Rate limiting nativo do ASP.NET Core (janela fixa) na política `login`.
- A versão vigente dos termos fica em configuração (`Terms:CurrentVersion`, ex.: `2026-12`). O cadastro recusa outra versão.

## Organização do código

```
StartTI.Domain/Users/          User, Consent, RefreshToken, Email (value object)
StartTI.Domain/Auditing/       AuditEvent, AuditEventType
StartTI.Application/Auth/      RegisterUser, LoginUser, RefreshSession, LogoutUser  (comando + handler + validador)
StartTI.Application/Users/     GetCurrentUser (consulta + handler)
StartTI.Application/Abstractions/  IUserRepository, IRefreshTokenRepository, IAuditLog, IPasswordHasher,
                                    ITokenService, IUnitOfWork, ICurrentUser
StartTI.Application/Behaviors/ ValidationBehavior, LoggingBehavior
StartTI.Infrastructure/Auth/   JwtTokenService, PasswordHasherAdapter, RefreshTokenGenerator
StartTI.Persistence/           configurações EF, repositórios, AuditLog, migration AddUsersAndAuth
StartTI.Api/Controllers/       AuthController, MeController
StartTI.Api/Auth/              RefreshCookie (escrever/ler/apagar), CurrentUser (lê o JWT)
```

Os handlers devolvem `Result<T>` (sucesso ou erro de negócio tipado). O controller converte o erro em
ProblemDetails com o status certo, sem exceções para fluxo esperado.

## Front (Angular)

```
core/auth/      AuthService (signals: currentUser, isAuthenticated), authInterceptor, authGuard, guestGuard
pages/register/ formulário reativo com validações iguais às da API
pages/login/
pages/start/    área logada ("Olá, {nome}" e próximo passo)
layout/header/  mostra "Entrar" ou "Olá, {nome} · Sair"
```

- O token de acesso fica **só em memória** (signal), nunca em `localStorage`.
- Ao abrir o app, o `AuthService` chama `refresh` uma vez: se o cookie for válido, a sessão volta.
- O interceptor anexa o `Bearer`. Num `401`, tenta um único `refresh` (requisições simultâneas esperam o mesmo
  refresh) e repete a requisição. Se falhar, limpa a sessão e leva para `/entrar?voltar=...`.
- Angular Material para campos, botões e mensagens de erro, com o tema dos tokens atuais.

## Testes

| Nível | Ferramenta | Cobre |
|---|---|---|
| Unidade (Domain/Application) | xUnit | `User`, `Email`, rotação de token, validadores, handlers com dublês |
| Integração (API + banco) | xUnit + WebApplicationFactory + **Testcontainers** (pgvector) | fluxos US-01 a US-04 de ponta a ponta, rate limiting, reuso de refresh token, auditoria gravada |
| Front | Vitest | AuthService, interceptor (refresh único), guards, validações dos formulários |

## Riscos

- **Licença do MediatR:** confirmar os termos da edição Community no momento da instalação. Plano B no ADR 0006.
  *Resolvido na implementação:* a licença é RPL 1.5 com edição comercial; adotado o plano B (mediador próprio, ADR 0006).
- **Testcontainers no CI:** os runners do GitHub têm Docker, então funciona sem configuração extra.
- **Cookie `Secure` em `http://localhost`:** os navegadores aceitam em localhost. No compose (porta 8080) também.
