# Mapa dos fluxos

Para onde cada ação da pessoa leva: tela → endpoint → caso de uso → regra → tabelas. Não explica o código; serve para
saber **onde abrir**. Cada diagrama tem, logo abaixo, a tabela com os links para os arquivos (funciona no app do GitHub
no celular).

Cores das caixas, iguais em todos os diagramas:

```mermaid
flowchart LR
  F["Front (app Expo ou CMS Angular)"]:::front --> C["API: controller"]:::api --> U["Application: caso de uso"]:::app --> D["Domain: regra"]:::dom --> P[("Persistence: tabela")]:::db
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
2. [Status da API](#2-status-da-api)
3. [Criar conta](#3-criar-conta)
4. [Entrar](#4-entrar)
5. [Continuar logado (renovar a sessão)](#5-continuar-logado-renovar-a-sessão)
6. [Sair](#6-sair)
7. [Aceitar termos novos](#7-aceitar-termos-novos)
8. [Começar o diagnóstico](#8-começar-o-diagnóstico)
9. [Salvar uma etapa](#9-salvar-uma-etapa)
10. [Concluir o diagnóstico](#10-concluir-o-diagnóstico)
11. [Ver os níveis](#11-ver-os-níveis)
12. [Curadoria: entrar no CMS e ver a fila](#12-curadoria-entrar-no-cms-e-ver-a-fila)
13. [Publicar os eventos da outbox (Worker)](#13-publicar-os-eventos-da-outbox-worker)
14. [Calcular a recomendação (Worker)](#14-calcular-a-recomendação-worker)
15. [Ver e escolher a trilha](#15-ver-e-escolher-a-trilha)
16. [Recuperar a senha](#16-recuperar-a-senha)

---

## 1. Mapa das telas

Duas portas de entrada, com a mesma API e a mesma sessão (ADR 0016):

- **App da pessoa usuária** (`starti-app`, Expo): web em `:8080` e celular. As telas ficam no React Navigation: uma
  pilha por situação da sessão e, logada, as abas (Níveis, Pesquisas, Início, Chat e Perfil). Na web, cada tela tem
  o seu endereço.
- **CMS da curadoria** (`starti-web`, Angular): `:8081`, só para contas com perfil `curator` (fluxo 12).

```mermaid
flowchart TD
  g{{"RouterView: situação da sessão"}} -->|sem sessão| entrar["/entrar"]
  entrar -->|Criar conta| cadastro["/cadastro"]
  cadastro -.->|link| termos["/termos"]
  g -->|termos pendentes| atual["/termos-atualizados"]
  atual -->|Aceitar| inicio
  g -->|logada| inicio["Aba Início (/inicio)"]
  entrar --> inicio
  cadastro --> inicio
  inicio -->|"Fazer / Continuar o diagnóstico"| diag["/diagnostico"]
  inicio -->|Ver meus níveis| niveis["Aba Níveis (/niveis)"]
  diag -->|Concluir| niveis
  niveis -->|Refazer| diag
  perfil["Aba Perfil (/perfil): conta, tema, Sair"] -.->|link| termos
  classDef default fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
```

O `RouterView` só registra as telas que a situação permite: sem sessão, login e cadastro; com termos pendentes, o
novo aceite; logada, as abas e o diagnóstico. Um endereço da área logada aberto sem sessão é retomado depois do login.
As abas Pesquisas (`/pesquisas`) e Chat (`/chat`) ainda são só a tela de "em breve".

| O quê | Arquivo |
|---|---|
| Provedores (Redux, sessão, fonte) | [StarterView.tsx](https://github.com/StartiProject/starti-app/blob/main/src/starter/StarterView.tsx) |
| Telas por situação da sessão, abas e endereços |  [RouterView.tsx](https://github.com/StartiProject/starti-app/blob/main/src/starter/RouterView.tsx) · [linking.ts](https://github.com/StartiProject/starti-app/blob/main/src/starter/linking.ts) |
| Token em toda chamada e renovação no 401 | [client.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/api/client.ts) |

---

## 2. Status da API

Nenhum front mostra mais o status: ele serve ao compose, ao deploy e ao monitoramento.

```mermaid
flowchart TD
  T["Compose, deploy, monitoramento"]:::infra --> E["GET /health/live · /health/ready<br/>GET /api/system/info"]:::api
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef infra fill:#fce4ec,stroke:#ad1457,color:#880e4f
```

| Camada | Arquivo |
|---|---|
| API | [SystemController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/SystemController.cs) · [Program.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Program.cs) (health checks) |
| Serviço Python | [health.py](https://github.com/StartiProject/starti-cms-api/blob/main/src/starti_cms_api/api/health.py) |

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
| Tela | [Register.tsx](https://github.com/StartiProject/starti-app/blob/main/src/pages/Register/Register.tsx) · [session.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/auth/session.ts) · [refresh-token-store.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/auth/refresh-token-store.ts) |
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
| Tela | [Login.tsx](https://github.com/StartiProject/starti-app/blob/main/src/pages/Login/Login.tsx) · [session.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/auth/session.ts) · [refresh-token-store.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/auth/refresh-token-store.ts) |
| API | [AuthController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/AuthController.cs) |
| Caso de uso | [LoginUser.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Auth/LoginUser.cs) · [SessionIssuer.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Auth/SessionIssuer.cs) |
| Domínio | [User.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Users/User.cs) · [RefreshToken.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Users/RefreshToken.cs) |

---

## 5. Continuar logado (renovar a sessão)

Acontece em dois momentos: ao abrir ou recarregar o app e quando uma chamada recebe 401 com o token vencido. O token
de acesso vive só em memória. O de renovação fica no cookie `HttpOnly` na web; no celular, o app manda
`X-StartTI-Client: native`, recebe o token no corpo e o guarda no `expo-secure-store` (ADR 0015).

```mermaid
flowchart TD
  T["App abre ou recebe 401"]:::front --> E["POST /api/auth/refresh<br/>com o cookie (web) ou o token no corpo (celular)"]:::api
  E --> U["RefreshSession"]:::app
  U --> D{"token válido?"}:::dom
  D -->|sim| R["gira o token: o antigo é revogado,<br/>um novo é emitido"]:::dom
  R --> P[("refresh_tokens")]:::db
  R --> F["novo JWT + novo token de renovação;<br/>a chamada original é repetida"]:::front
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
| Front | [session.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/auth/session.ts) · [refresh-token-store.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/auth/refresh-token-store.ts) · [client.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/api/client.ts) |
| API | [AuthController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/AuthController.cs) · [RefreshCookie.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Auth/RefreshCookie.cs) |
| Caso de uso | [RefreshSession.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Auth/RefreshSession.cs) |
| Domínio | [RefreshToken.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Users/RefreshToken.cs) |
| Decisão | [ADR 0005](../adr/0005-jwt-e-cookie-de-renovacao.md) (sessão com JWT curto e refresh em cookie) · [ADR 0015](../adr/0015-token-de-renovacao-no-app-nativo.md) (token no app nativo) |

---

## 6. Sair

```mermaid
flowchart TD
  T["Botão Sair"]:::front --> E["POST /api/auth/logout"]:::api --> U["LogoutUser: revoga o refresh token"]:::app --> P[("refresh_tokens")]:::db
  E --> C["apaga o cookie"]:::api --> F["limpa a sessão, o cache de consultas<br/>e o token guardado; vai para /entrar"]:::front
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
```

| Camada | Arquivo |
|---|---|
| Front | [RouterView.tsx](https://github.com/StartiProject/starti-app/blob/main/src/starter/RouterView.tsx) · [session.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/auth/session.ts) · [refresh-token-store.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/auth/refresh-token-store.ts) · [startiApi.ts](https://github.com/StartiProject/starti-app/blob/main/src/redux/api/startiApi.ts) (o cache das consultas é limpo ao sair) |
| API | [AuthController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/AuthController.cs) |
| Caso de uso | [LogoutUser.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Auth/LogoutUser.cs) |

---

## 7. Aceitar termos novos

Quando a versão dos termos muda (`Terms:CurrentVersion` na API), quem aceitou a anterior recebe
`pendingTermsVersion` na sessão, e o app só mostra a tela de novo aceite.

```mermaid
flowchart TD
  G["RouterView: pendingTermsVersion?"]:::front --> T["Tela /termos-atualizados"]:::front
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
| Front | [RouterView.tsx](https://github.com/StartiProject/starti-app/blob/main/src/starter/RouterView.tsx) (termos pendentes) · [TermsUpdate.tsx](https://github.com/StartiProject/starti-app/blob/main/src/pages/TermsUpdate/TermsUpdate.tsx) · [Terms.tsx](https://github.com/StartiProject/starti-app/blob/main/src/pages/Terms/Terms.tsx) (texto e versão) |
| API | [MeController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/MeController.cs) |
| Caso de uso | [GetCurrentUser.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Users/GetCurrentUser.cs) (`AcceptTerms`) · [AuthResult.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Auth/AuthResult.cs) (`pendingTermsVersion`) |
| Domínio | [User.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Users/User.cs) · [Consent.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Users/Consent.cs) |

---

## 8. Começar o diagnóstico

Ao abrir a aba Início, a aba Níveis ou o diagnóstico, as consultas (RTK Query) carregam três coisas em paralelo: o questionário, o diagnóstico
em andamento e o último perfil. Com isso, a tela sabe se mostra "Fazer", "Continuar" ou "Ver meus níveis".

```mermaid
flowchart TD
  T["Tela /diagnostico"]:::front --> L["useQuestionnaireQuery · useCurrentDiagnosticQuery · useProfileQuery"]:::front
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
| Tela | [Diagnostic.tsx](https://github.com/StartiProject/starti-app/blob/main/src/pages/Diagnostic/Diagnostic.tsx) · [rules.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/diagnostic/rules.ts) · [Home.tsx](https://github.com/StartiProject/starti-app/blob/main/src/pages/Home/Home.tsx) (botão da aba Início) · [useDiagnosticStage.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/diagnostic/useDiagnosticStage.ts) |
| Estado e API do front | [startiApi.ts](https://github.com/StartiProject/starti-app/blob/main/src/redux/api/startiApi.ts) · [diagnostic-api.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/diagnostic/diagnostic-api.ts) |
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
| Tela e estado | [Diagnostic.tsx](https://github.com/StartiProject/starti-app/blob/main/src/pages/Diagnostic/Diagnostic.tsx) (`next`) · [diagnostic-api.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/diagnostic/diagnostic-api.ts) (`saveAnswers`) |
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
  U --> P3[("outbox_messages: diagnostico.concluido.v1<br/>(mesma transação, fluxo 13)")]:::db
  C --> F["vai para a aba Níveis"]:::front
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
| Front | [Diagnostic.tsx](https://github.com/StartiProject/starti-app/blob/main/src/pages/Diagnostic/Diagnostic.tsx) · [diagnostic-api.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/diagnostic/diagnostic-api.ts) (`complete`) |
| API | [DiagnosticController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/DiagnosticController.cs) |
| Caso de uso | [DiagnosticUseCases.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Diagnostics/DiagnosticUseCases.cs) (`CompleteDiagnostic`) |
| Domínio | [DiagnosticAttempt.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Diagnostics/DiagnosticAttempt.cs) (`Complete`) · [DiagnosticProfile.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Diagnostics/DiagnosticProfile.cs) (cálculo do perfil) |
| Evento | [IntegrationEvents.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Events/IntegrationEvents.cs) (`DiagnosticoConcluido`, `IOutbox`) · [OutboxWriter.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Persistence/Outbox/OutboxWriter.cs) |

---

## 11. Ver os níveis

```mermaid
flowchart TD
  T["Aba Níveis"]:::front --> E["GET /api/profile"]:::api --> U["GetProfile:<br/>último diagnóstico concluído"]:::app --> P[("diagnostic_attempts")]:::db
  U --> R["5 dimensões, as 2 mais fortes,<br/>o contexto (momento, horas, objetivo)"]:::front
  R -->|Refazer| N["POST /api/diagnostic/attempts<br/>(fluxo 8); o perfil atual fica até o novo ser concluído"]:::api
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
```

| Camada | Arquivo |
|---|---|
| Tela | [Levels.tsx](https://github.com/StartiProject/starti-app/blob/main/src/pages/Home/Levels.tsx) |
| API | [DiagnosticController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/DiagnosticController.cs) (`ProfileController`, no fim do arquivo) |
| Caso de uso | [DiagnosticUseCases.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Diagnostics/DiagnosticUseCases.cs) (`GetProfile`) |
| Domínio | [DiagnosticProfile.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Diagnostics/DiagnosticProfile.cs) |

---

## 12. Curadoria: entrar no CMS e ver a fila

O CMS usa o mesmo login da API. O perfil vem no JWT (claim `role`) e em `/api/me`; ele é dado pela lista
`Curatorship:Emails`, no cadastro ou ao subir a API (ADR 0016). O serviço Python valida o mesmo token.

```mermaid
flowchart TD
  T["CMS /entrar"]:::front --> E["POST /api/auth/login"]:::api --> F["JWT com role"]:::front
  F --> G{"curatorGuard: role = curator?"}:::front
  G -->|não| X["encerra a sessão;<br/>/entrar?motivo=sem-acesso"]:::front
  G -->|sim| Q["CMS /fila"]:::front
  Q --> C["GET /cms-api/api/rascunhos<br/>(nginx tira o prefixo)"]:::api
  C --> V{"JWT válido e role = curator?"}:::app
  V -->|sem token ou inválido| R1["401"]:::api
  V -->|outro perfil| R2["403"]:::api
  V -->|sim| P[("startti_cms.rascunhos")]:::db
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
```

| Camada | Arquivo |
|---|---|
| CMS | [app.routes.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/app.routes.ts) · [auth.guards.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/core/auth/auth.guards.ts) (`curatorGuard`) · [auth.interceptor.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/core/auth/auth.interceptor.ts) · [review-queue.ts](https://github.com/StartiProject/starti-web/blob/main/src/app/pages/review-queue/review-queue.ts) · [nginx.conf](https://github.com/StartiProject/starti-web/blob/main/nginx.conf) |
| API (perfil) | [UserRole.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Users/UserRole.cs) · [GrantConfiguredCurators.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Users/GrantConfiguredCurators.cs) · [JwtAccessTokenService.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Infrastructure/Auth/JwtAccessTokenService.cs) (claim `role`) |
| Serviço Python | [auth.py](https://github.com/StartiProject/starti-cms-api/blob/main/src/starti_cms_api/api/auth.py) · [rascunhos.py](https://github.com/StartiProject/starti-cms-api/blob/main/src/starti_cms_api/api/rascunhos.py) · [database.py](https://github.com/StartiProject/starti-cms-api/blob/main/src/starti_cms_api/infrastructure/database.py) · [0001_rascunhos.py](https://github.com/StartiProject/starti-cms-api/blob/main/src/starti_cms_api/migrations/versions/0001_rascunhos.py) |
| Decisão | [ADR 0016](../adr/0016-perfil-de-curadoria.md) |

---

Ao criar um fluxo novo, acrescente a seção aqui na mesma tarefa (regra do [CLAUDE.md](../../CLAUDE.md)).

---

## 13. Publicar os eventos da outbox (Worker)

O Worker é um processo à parte (ADR 0018): a API só grava o evento na outbox, e nada na requisição espera o RabbitMQ.

```mermaid
flowchart TD
  L["OutboxRelay, a cada 1 s"]:::app --> Q[("outbox_messages pendentes<br/>FOR UPDATE SKIP LOCKED")]:::db
  Q --> P["RabbitMqPublisher: exchange startti.events,<br/>routing key = tipo do evento"]:::infra
  P --> K{"o broker confirmou?"}:::dom
  K -->|sim| S[("sent_at preenchido")]:::db
  K -->|não| R[("attempts + 1, last_error,<br/>nova tentativa em 1 s, 2 s, 4 s… até 30 s")]:::db
  S --> F["fila recomendacao.diagnostico-concluido<br/>(fluxo 14)"]:::infra
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef dom fill:#fff8e1,stroke:#f9a825,color:#6d4c00
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
  classDef infra fill:#fce4ec,stroke:#ad1457,color:#880e4f
```

| Camada | Arquivo |
|---|---|
| Relay | [OutboxRelay.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Worker/Outbox/OutboxRelay.cs) |
| RabbitMQ | [RabbitMqPublisher.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Messaging.RabbitMq/RabbitMqPublisher.cs) · [Topology.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Messaging.RabbitMq/Topology.cs) |
| Tabela | [OutboxMessage.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Persistence/Outbox/OutboxMessage.cs) |

---

## 14. Calcular a recomendação (Worker)

```mermaid
flowchart TD
  M["mensagem diagnostico.concluido.v1"]:::infra --> H["RabbitMqConsumerHost<br/>ack manual, prefetch 10"]:::infra
  H --> I{"inbox: já processada?"}:::dom
  I -->|sim| A["ack, sem efeito"]:::infra
  I -->|não| U["RecommendationConsumer → RecommendTrails"]:::app
  U --> D["TrailRecommender: afinidade = peso × nota,<br/>mínimo 60, até 3, ou perfil equilibrado"]:::dom
  D --> P[("recommendations + inbox_messages<br/>(mesma transação)")]:::db
  P --> A
  U -->|falhou| R["fila .retry.1, .2, .3<br/>(5 s, 30 s, 2 min)"]:::infra
  R -->|4ª falha| X["fila .dlq, com o erro no cabeçalho x-error"]:::infra
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef dom fill:#fff8e1,stroke:#f9a825,color:#6d4c00
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
  classDef infra fill:#fce4ec,stroke:#ad1457,color:#880e4f
```

| Camada | Arquivo |
|---|---|
| Consumidor | [RecommendationConsumer.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Worker/Consumers/RecommendationConsumer.cs) · [IdempotentHandler.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Worker/Consumers/IdempotentHandler.cs) (inbox) |
| Retry e DLQ | [RabbitMqConsumerHost.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Messaging.RabbitMq/RabbitMqConsumerHost.cs) |
| Caso de uso | [RecommendationUseCases.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Recommendations/RecommendationUseCases.cs) (`RecommendTrails`) |
| Domínio | [TrailRecommender.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Recommendations/TrailRecommender.cs) · [TrailCatalog.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Recommendations/TrailCatalog.cs) |
| Conteúdo | [content/trilhas/v1.yaml](https://github.com/StartiProject/starti-api/blob/main/content/trilhas/v1.yaml) · [YamlTrailCatalog.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Infrastructure/Content/YamlTrailCatalog.cs) |

---

## 15. Ver e escolher a trilha

No app, a seção "Trilhas para você" da aba Níveis repete a consulta a cada 2 s enquanto a recomendação está `pending`,
por até 30 s; depois para e avisa, sem erro. Concluir o diagnóstico invalida o cache da recomendação.

```mermaid
flowchart TD
  E["GET /api/recommendation"]:::api --> U["GetRecommendation:<br/>último diagnóstico concluído"]:::app
  U -->|nenhum| N["404"]:::front
  U --> Q[("recommendations do diagnóstico")]:::db
  Q -->|ainda não calculada| W["pending, com a anterior em previous"]:::front
  W -.->|app: de novo a cada 2 s, até 30 s| E
  Q -->|pronta| R["ready: trilhas, afinidade, o porquê,<br/>chosenTrailId, chosenTrailName e chosenTrailOutdated"]:::front
  R --> T["App: TrailCard na aba Níveis;<br/>aba Início: Sua trilha ou Escolha a sua trilha"]:::front
  T -->|Seguir esta trilha| C["PUT /api/recommendation/choice"]:::api --> H["ChooseTrail"]:::app
  H --> V{"a trilha está na recomendação<br/>pronta mais recente?"}:::dom
  V -->|não| B["400 no campo trailId"]:::front
  V -->|sim| P[("trail_choices (uma por pessoa)<br/>+ audit_events: trail_chosen")]:::db
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef dom fill:#fff8e1,stroke:#f9a825,color:#6d4c00
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
  classDef infra fill:#fce4ec,stroke:#ad1457,color:#880e4f
```

| Camada | Arquivo |
|---|---|
| API | [RecommendationController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/RecommendationController.cs) |
| Caso de uso | [RecommendationUseCases.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Recommendations/RecommendationUseCases.cs) (`GetRecommendation`, `ChooseTrail`) |
| Domínio | [Recommendation.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Recommendations/Recommendation.cs) (`Recommendation`, `TrailChoice`) |
| App | [TrailsSection.tsx](https://github.com/StartiProject/starti-app/blob/main/src/pages/Home/TrailsSection.tsx) · [TrailCard.tsx](https://github.com/StartiProject/starti-app/blob/main/src/components/TrailCard/TrailCard.tsx) · [useRecommendation.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/recommendation/useRecommendation.ts) (espera do cálculo) · [Home.tsx](https://github.com/StartiProject/starti-app/blob/main/src/pages/Home/Home.tsx) |

---

## 16. Recuperar a senha

No app, o login leva a "Esqueci a senha" (`/esqueci-senha`), e o link do e-mail abre `/redefinir-senha` (na web) ou
`startti://redefinir-senha` (no celular), com ou sem sessão. O e-mail sai pelo Worker; no
compose, ele cai no Mailpit (http://localhost:8025).

```mermaid
flowchart TD
  A["App: Esqueci a senha"]:::front --> P["POST /api/auth/password-reset<br/>(limite por IP)"]:::api --> U["RequestPasswordReset"]:::app
  U --> R["202, exista a conta ou não"]:::front
  U -->|conta existe, até 3 pedidos em 15 min| O[("outbox: recuperacao-de-senha.solicitada.v1<br/>+ audit_events: password_reset_requested")]:::db
  O -.->|fluxo 13| C["PasswordResetConsumer → SendPasswordResetEmail"]:::app
  C --> T[("password_reset_tokens: só o hash, 30 min<br/>(nova tentativa troca o token)")]:::db
  T --> M["SmtpEmailSender: e-mail com<br/>App:PublicUrl/redefinir-senha?token=…"]:::infra
  M --> I[("inbox_messages, só depois do envio")]:::db
  M --> F["App: /redefinir-senha?token=…<br/>senha nova duas vezes"]:::front --> L["POST /api/auth/password-reset/confirm"]:::api --> H["ResetPassword"]:::app
  H --> V{"token existe, não usado, não vencido<br/>e o mais novo da conta?"}:::dom
  V -->|não| B["400, a mesma mensagem;<br/>app oferece pedir outro link"]:::front
  V -->|sim| S[("users: senha nova; token usado;<br/>refresh_tokens revogados; audit_events: password_reset")]:::db
  classDef front fill:#e3f2fd,stroke:#1565c0,color:#0d47a1
  classDef api fill:#ede7f6,stroke:#5e35b1,color:#311b92
  classDef app fill:#e8f5e9,stroke:#2e7d32,color:#1b5e20
  classDef dom fill:#fff8e1,stroke:#f9a825,color:#6d4c00
  classDef db fill:#eceff1,stroke:#546e7a,color:#263238
  classDef infra fill:#fce4ec,stroke:#ad1457,color:#880e4f
```

| Camada | Arquivo |
|---|---|
| API | [AuthController.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Controllers/AuthController.cs) (`password-reset`) · [AuthConfiguration.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Api/Auth/AuthConfiguration.cs) (limite por IP) |
| Caso de uso | [PasswordReset.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Application/Auth/PasswordReset.cs) (`RequestPasswordReset`, `ResetPassword`, `SendPasswordResetEmail`, texto do e-mail) |
| Consumidor | [PasswordResetConsumer.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Worker/Consumers/PasswordResetConsumer.cs) |
| Domínio | [PasswordResetToken.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Users/PasswordResetToken.cs) · [User.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Domain/Users/User.cs) (`ChangePassword`) |
| E-mail | [SmtpEmailSender.cs](https://github.com/StartiProject/starti-api/blob/main/src/StartTI.Infrastructure/Email/SmtpEmailSender.cs) (MailKit) |
| App | [ForgotPassword.tsx](https://github.com/StartiProject/starti-app/blob/main/src/pages/ForgotPassword/ForgotPassword.tsx) · [ResetPassword.tsx](https://github.com/StartiProject/starti-app/blob/main/src/pages/ResetPassword/ResetPassword.tsx) · [password-rules.ts](https://github.com/StartiProject/starti-app/blob/main/src/core/auth/password-rules.ts) |
