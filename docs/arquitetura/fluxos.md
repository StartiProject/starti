# Mapa dos fluxos

Para onde cada ação da pessoa leva: tela → endpoint → caso de uso → regra → tabelas. Não explica o código; serve para
saber **onde abrir**. Cada diagrama tem, logo abaixo, a tabela com os links para os arquivos (funciona no app do GitHub
no celular).

Cores das caixas, iguais em todos os diagramas:

```mermaid
flowchart LR
  F["Front (Angular)"]:::front --> C["API: controller"]:::api --> U["Application: caso de uso"]:::app --> D["Domain: regra"]:::dom --> P[("Persistence: tabela")]:::db
  U --> I["Infrastructure: JWT, hash, YAML"]:::infra
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef dom fill:#fff8e1,stroke:#f9a825,color:#6d4c00
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
  classDef infra fill:#fce4ec,stroke:#ad1457,color:#880e4f
```

**Atalho para ler qualquer fluxo:** comece no controller; o nome do comando em `sender.Send(new XXX(...))` leva ao
arquivo do caso de uso, onde ficam juntos o comando, o validador e o handler. Antes de chegar ao handler, toda chamada
passa pelo [LoggingBehavior](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Behaviors/LoggingBehavior.cs) e pelo
[ValidationBehavior](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Behaviors/ValidationBehavior.cs).

## Sumário

1. [Mapa das telas](#1-mapa-das-telas)
2. [Página inicial e status da API](#2-página-inicial-e-status-da-api)
3. [Criar conta](#3-criar-conta)
4. [Entrar](#4-entrar)
5. [Continuar logado (renovar a sessão)](#5-continuar-logado-renovar-a-sessão)
6. [Sair](#6-sair)
7. [Aceitar termos novos](#7-aceitar-termos-novos)
8. [Começar o diagnóstico](#8-começar-o-diagnóstico)
9. [Salvar uma etapa](#9-salvar-uma-etapa)
10. [Concluir o diagnóstico](#10-concluir-o-diagnóstico)
11. [Ver o perfil](#11-ver-o-perfil)

---

## 1. Mapa das telas

Quais telas existem, como se chega a cada uma e quais guards decidem o caminho.

```mermaid
flowchart TD
  home["/ Início"] -->|Criar conta| cadastro["/cadastro"]
  home -->|Entrar| entrar["/entrar"]
  cadastro --> inicio["/inicio (área logada)"]
  entrar --> inicio
  inicio -->|"Fazer / Continuar o diagnóstico"| diag["/diagnostico"]
  inicio -->|Ver meu perfil| perfil["/perfil"]
  diag -->|Concluir| perfil
  perfil -->|Refazer| diag
  cadastro -.->|link| termos["/termos"]
  gAuth{{"authGuard: tem sessão?"}} -.->|não| entrar
  gTerms{{"termsGuard: termos em dia?"}} -.->|não| atual["/termos/atualizacao"]
  atual -->|Aceitar| inicio
  classDef default fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
```

`/inicio`, `/diagnostico` e `/perfil` passam pelos dois guards; `/cadastro` e `/entrar` mandam quem já está logado
para `/inicio` (guestGuard).

| O quê | Arquivo |
|---|---|
| Rotas | [app.routes.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/app.routes.ts) |
| Guards | [auth.guards.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/core/auth/auth.guards.ts) |
| Token em toda chamada e renovação no 401 | [auth.interceptor.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/core/auth/auth.interceptor.ts) |
| Cabeçalho (Entrar, Criar conta, Sair) | [header.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/layout/header/header.ts) |

---

## 2. Página inicial e status da API

```mermaid
flowchart TD
  T["Tela /"]:::front --> E["GET /api/system/info"]:::api --> R["nome, versão, ambiente"]:::api
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
```

| Camada | Arquivo |
|---|---|
| Tela | [home.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/pages/home/home.ts) · [system-info.service.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/core/system/system-info.service.ts) |
| API | [SystemController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/SystemController.cs) |

Os health checks (`/health/live` e `/health/ready`) ficam no [Program.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Program.cs).

---

## 3. Criar conta

```mermaid
flowchart TD
  T["Tela /cadastro"]:::front --> E["POST /api/auth/register<br/>com rate limiting"]:::api
  E --> U["RegisterUser"]:::app
  U --> D["User + Consent<br/>(e-mail normalizado, 18+, termos)"]:::dom
  U --> H["hash da senha"]:::infra
  U --> S["SessionIssuer: JWT + refresh token"]:::infra
  D --> P1[("users, consents")]:::db
  S --> P2[("refresh_tokens")]:::db
  U --> P3[("audit_events: user_registered")]:::db
  E --> C["cookie HttpOnly com o refresh token"]:::api
  C --> F["vai para /inicio"]:::front
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef dom fill:#fff8e1,stroke:#f9a825,color:#6d4c00
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
  classDef infra fill:#fce4ec,stroke:#ad1457,color:#880e4f
```

**Saídas de erro:** e-mail repetido → mensagem genérica (400); senha fraca ou campo inválido → erro no campo (400);
muitas tentativas → 429.

| Camada | Arquivo |
|---|---|
| Tela | [register.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/pages/register/register.ts) · [auth.service.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/core/auth/auth.service.ts) |
| API | [AuthController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/AuthController.cs) · [RefreshCookie.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Auth/RefreshCookie.cs) · [AuthConfiguration.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Auth/AuthConfiguration.cs) (rate limiting) |
| Caso de uso | [RegisterUser.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Auth/RegisterUser.cs) · [SessionIssuer.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Auth/SessionIssuer.cs) |
| Domínio | [User.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Users/User.cs) · [Email.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Users/Email.cs) · [Consent.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Users/Consent.cs) · [AuditEvent.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Auditing/AuditEvent.cs) |
| Infraestrutura | [PasswordHasherAdapter.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Infrastructure/Auth/PasswordHasherAdapter.cs) · [JwtAccessTokenService.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Infrastructure/Auth/JwtAccessTokenService.cs) · [RefreshTokenGenerator.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Infrastructure/Auth/RefreshTokenGenerator.cs) |
| Banco | [UserConfiguration.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Persistence/Configurations/UserConfiguration.cs) · [Repositories.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Persistence/Repositories/Repositories.cs) |

---

## 4. Entrar

```mermaid
flowchart TD
  T["Tela /entrar"]:::front --> E["POST /api/auth/login<br/>com rate limiting"]:::api
  E --> U["LoginUser"]:::app
  U --> H["confere o hash da senha"]:::infra
  H -->|ok| S["SessionIssuer: JWT + refresh token"]:::infra
  S --> P1[("refresh_tokens")]:::db
  U --> P2[("audit_events: login_succeeded / login_failed")]:::db
  S --> F["cookie + volta para onde estava (?voltar=)"]:::front
  H -->|errado| X["mensagem genérica, sem dizer se o e-mail existe"]:::front
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
  classDef infra fill:#fce4ec,stroke:#ad1457,color:#880e4f
```

| Camada | Arquivo |
|---|---|
| Tela | [login.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/pages/login/login.ts) · [auth.service.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/core/auth/auth.service.ts) |
| API | [AuthController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/AuthController.cs) |
| Caso de uso | [LoginUser.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Auth/LoginUser.cs) · [SessionIssuer.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Auth/SessionIssuer.cs) |
| Domínio | [User.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Users/User.cs) · [RefreshToken.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Users/RefreshToken.cs) |

---

## 5. Continuar logado (renovar a sessão)

Acontece em dois momentos: ao abrir ou recarregar o app (`restore()`) e quando uma chamada recebe 401 com o token
vencido (interceptor). O token de acesso vive só em memória; o de renovação, só no cookie.

```mermaid
flowchart TD
  T["App abre ou recebe 401"]:::front --> E["POST /api/auth/refresh<br/>com o cookie"]:::api
  E --> U["RefreshSession"]:::app
  U --> D{"token válido?"}:::dom
  D -->|sim| R["gira o token: o antigo é revogado,<br/>um novo é emitido"]:::dom
  R --> P[("refresh_tokens")]:::db
  R --> F["novo JWT + novo cookie;<br/>a chamada original é repetida"]:::front
  D -->|reuso de token já girado| X["revoga todos os tokens da pessoa"]:::dom
  X --> A[("audit_events: refresh_reuse_detected")]:::db
  D -->|vencido ou desconhecido| L["vai para /entrar"]:::front
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef dom fill:#fff8e1,stroke:#f9a825,color:#6d4c00
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
```

| Camada | Arquivo |
|---|---|
| Front | [auth.service.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/core/auth/auth.service.ts) (`restore`, `refresh`) · [auth.interceptor.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/core/auth/auth.interceptor.ts) |
| API | [AuthController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/AuthController.cs) · [RefreshCookie.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Auth/RefreshCookie.cs) |
| Caso de uso | [RefreshSession.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Auth/RefreshSession.cs) |
| Domínio | [RefreshToken.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Users/RefreshToken.cs) |
| Decisão | [ADR 0005](../adr/0005-jwt-e-cookie-de-renovacao.md) (sessão com JWT curto e refresh em cookie) |

---

## 6. Sair

```mermaid
flowchart TD
  T["Botão Sair"]:::front --> E["POST /api/auth/logout"]:::api --> U["LogoutUser: revoga o refresh token"]:::app --> P[("refresh_tokens")]:::db
  E --> C["apaga o cookie"]:::api --> F["limpa a sessão e o diagnóstico em memória;<br/>vai para /entrar"]:::front
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
```

| Camada | Arquivo |
|---|---|
| Front | [header.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/layout/header/header.ts) · [auth.service.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/core/auth/auth.service.ts) · [diagnostic.store.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/core/diagnostic/diagnostic.store.ts) (esquece o diagnóstico ao trocar de conta) |
| API | [AuthController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/AuthController.cs) |
| Caso de uso | [LogoutUser.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Auth/LogoutUser.cs) |

---

## 7. Aceitar termos novos

Quando a versão dos termos muda (`Terms:CurrentVersion` na API), quem aceitou a anterior recebe
`pendingTermsVersion` na sessão, e o termsGuard leva para a tela de novo aceite.

```mermaid
flowchart TD
  G["termsGuard: pendingTermsVersion?"]:::front --> T["Tela /termos/atualizacao"]:::front
  T --> E["POST /api/me/consents"]:::api --> U["AcceptTerms"]:::app
  U --> D["User.AcceptTerms: uma vez por versão"]:::dom
  D --> P1[("consents")]:::db
  U --> P2[("audit_events: terms_accepted")]:::db
  E --> F["usuário sem pendência;<br/>volta para onde ia"]:::front
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef dom fill:#fff8e1,stroke:#f9a825,color:#6d4c00
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
```

| Camada | Arquivo |
|---|---|
| Front | [auth.guards.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/core/auth/auth.guards.ts) (`termsGuard`) · [terms-update.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/pages/terms-update/terms-update.ts) · [terms.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/pages/terms/terms.ts) (texto e versão) |
| API | [MeController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/MeController.cs) |
| Caso de uso | [GetCurrentUser.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Users/GetCurrentUser.cs) (`AcceptTerms`) · [AuthResult.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Auth/AuthResult.cs) (`pendingTermsVersion`) |
| Domínio | [User.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Users/User.cs) · [Consent.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Users/Consent.cs) |

---

## 8. Começar o diagnóstico

Ao abrir `/inicio`, `/diagnostico` ou `/perfil`, o store carrega três coisas em paralelo: o questionário, o diagnóstico
em andamento e o último perfil. Com isso, a tela sabe se mostra "Começar", "Continuar" ou "Ver meu perfil".

```mermaid
flowchart TD
  T["Tela /diagnostico"]:::front --> L["DiagnosticStore.load()"]:::front
  L --> Q["GET /api/diagnostic/questionnaire"]:::api --> QU["GetQuestionnaire"]:::app --> Y["questionário do YAML,<br/>carregado na subida"]:::infra
  L --> C["GET /api/diagnostic/attempts/current"]:::api
  L --> PR["GET /api/profile"]:::api
  T -->|Começar| S["POST /api/diagnostic/attempts"]:::api --> SU["StartDiagnostic:<br/>devolve o em andamento ou cria um"]:::app
  SU --> P1[("diagnostic_attempts")]:::db
  SU --> P2[("audit_events: diagnostic_started")]:::db
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
  classDef infra fill:#fce4ec,stroke:#ad1457,color:#880e4f
```

| Camada | Arquivo |
|---|---|
| Tela | [diagnostic.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/pages/diagnostic/diagnostic.ts) · [diagnostic.html](https://github.com/StartiProject/starti-web/blob/main/src/app/pages/diagnostic/diagnostic.html) · [start.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/pages/start/start.ts) (botão do /inicio) |
| Estado e API do front | [diagnostic.store.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/core/diagnostic/diagnostic.store.ts) · [diagnostic.api.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/core/diagnostic/diagnostic.api.ts) |
| API | [DiagnosticController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/DiagnosticController.cs) |
| Caso de uso | [DiagnosticUseCases.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Diagnostics/DiagnosticUseCases.cs) (todos os do diagnóstico) |
| Domínio | [DiagnosticAttempt.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Diagnostics/DiagnosticAttempt.cs) · [Questionnaire.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Diagnostics/Questionnaire.cs) |
| Conteúdo | [content/diagnostico/v1.yaml](https://github.com/StartiProject/starti-api/blob/main/content/diagnostico/v1.yaml) · [YamlQuestionnaireCatalog.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Infrastructure/Content/YamlQuestionnaireCatalog.cs) · [QuestionnaireRules.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Diagnostics/QuestionnaireRules.cs) (validação do YAML) |

---

## 9. Salvar uma etapa

Cada "Continuar" grava as respostas daquela etapa. A gravação leva a versão da linha (`xmin`): se outra aba gravou
antes, a API recusa e o front recarrega.

```mermaid
flowchart TD
  T["Continuar"]:::front --> V{"etapa completa?"}:::front
  V -->|não| X["marca as perguntas sem resposta"]:::front
  V -->|sim| E["PUT /api/diagnostic/attempts/{id}/answers<br/>com a versão"]:::api
  E --> U["SaveDiagnosticAnswers"]:::app --> D["DiagnosticAttempt.SaveAnswers:<br/>resposta válida para a pergunta?"]:::dom
  D --> P[("diagnostic_attempts.answers (jsonb)")]:::db
  P -->|gravou| N["próxima etapa"]:::front
  P -->|"outra aba gravou antes (409)"| R["aviso + recarrega as respostas"]:::front
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef dom fill:#fff8e1,stroke:#f9a825,color:#6d4c00
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
```

| Camada | Arquivo |
|---|---|
| Tela e estado | [diagnostic.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/pages/diagnostic/diagnostic.ts) (`next`) · [diagnostic.store.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/core/diagnostic/diagnostic.store.ts) (`saveAnswers`) |
| API | [DiagnosticController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/DiagnosticController.cs) |
| Caso de uso | [DiagnosticUseCases.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Diagnostics/DiagnosticUseCases.cs) (`SaveDiagnosticAnswers`) |
| Domínio | [DiagnosticAttempt.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Diagnostics/DiagnosticAttempt.cs) |
| Banco | [DiagnosticAttemptConfiguration.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Persistence/Configurations/DiagnosticAttemptConfiguration.cs) (`jsonb`, `xmin`) · [Repositories.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Persistence/Repositories/Repositories.cs) |
| Decisão | [ADR 0011](../adr/0011-diagnostico-em-jsonb-com-xmin.md) |

---

## 10. Concluir o diagnóstico

```mermaid
flowchart TD
  T["Concluir (última etapa)"]:::front --> S["salva a etapa (fluxo 9)"]:::front
  S --> E["POST /api/diagnostic/attempts/{id}/complete"]:::api --> U["CompleteDiagnostic"]:::app
  U --> D{"todas as perguntas respondidas?"}:::dom
  D -->|não| X["400 com as perguntas faltando"]:::front
  D -->|sim| C["ProfileCalculator: 5 dimensões de 0 a 100"]:::dom
  C --> P1[("diagnostic_attempts: status completed + profile (jsonb)")]:::db
  U --> P2[("audit_events: diagnostic_completed")]:::db
  C --> F["vai para /perfil"]:::front
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef dom fill:#fff8e1,stroke:#f9a825,color:#6d4c00
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
```

A taxa de conclusão (começaram × concluíram) sai dos eventos de auditoria:
[conclusao-diagnostico.sql](../metricas/conclusao-diagnostico.sql).

| Camada | Arquivo |
|---|---|
| Estado | [diagnostic.store.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/core/diagnostic/diagnostic.store.ts) (`complete`) |
| API | [DiagnosticController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/DiagnosticController.cs) |
| Caso de uso | [DiagnosticUseCases.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Diagnostics/DiagnosticUseCases.cs) (`CompleteDiagnostic`) |
| Domínio | [DiagnosticAttempt.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Diagnostics/DiagnosticAttempt.cs) (`Complete`) · [DiagnosticProfile.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Diagnostics/DiagnosticProfile.cs) (cálculo do perfil) |

---

## 11. Ver o perfil

```mermaid
flowchart TD
  T["Tela /perfil"]:::front --> E["GET /api/profile"]:::api --> U["GetProfile:<br/>último diagnóstico concluído"]:::app --> P[("diagnostic_attempts")]:::db
  U --> R["5 dimensões, as 2 mais fortes,<br/>o contexto (momento, horas, objetivo)"]:::front
  R -->|Refazer| N["POST /api/diagnostic/attempts<br/>(fluxo 8); o perfil atual fica até o novo ser concluído"]:::api
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
```

| Camada | Arquivo |
|---|---|
| Tela | [profile.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/pages/profile/profile.ts) · [profile.html](https://github.com/StartiProject/starti-web/blob/main/src/app/pages/profile/profile.html) |
| API | [DiagnosticController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/DiagnosticController.cs) (`ProfileController`, no fim do arquivo) |
| Caso de uso | [DiagnosticUseCases.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Diagnostics/DiagnosticUseCases.cs) (`GetProfile`) |
| Domínio | [DiagnosticProfile.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Diagnostics/DiagnosticProfile.cs) |

---

Ao criar um fluxo novo, acrescente a seção aqui na mesma tarefa (regra do [CLAUDE.md](../../CLAUDE.md)).
