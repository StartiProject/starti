# Sprint 3: desenho

**Navegação:** [Visão da sprint](README.md) · [Requisitos](requirements.md) · [Desenho](design.md) · [Tarefas](tasks.md)

## Repositórios e serviços

| Repositório | Stack | No compose da plataforma |
|---|---|---|
| `starti-api` | .NET 10 | `api` (:8080 interno) |
| `starti-app` | Expo (React Native + web), TypeScript | `app`: export web servido por nginx em :8080, com `/api` → `api` |
| `starti-web` → `starti-cms` | Angular 22 | `cms`: nginx em :8081, com `/api` → `api` e `/cms-api` → `cms-api` |
| `starti-cms-api` | Python 3.13 + FastAPI | `cms-api` (:8080 interno) |
| `starti` | documentação e compose | sobe tudo a partir dos clones irmãos (`../starti-api` etc.) |

O renome de `starti-web` para `starti-cms` é feito pelo Product Owner nas configurações do GitHub. Até lá, o código
do CMS fica no `starti-web`.

## Autenticação

### No navegador (app web e CMS)

Continua o ADR 0005: token de acesso em memória e token de renovação no cookie `HttpOnly`, `SameSite=Strict`.
Cada front é servido pelo nginx com `/api` no mesmo domínio (ADR 0003), então não há CORS.

### No celular (ADR 0015)

O app nativo não tem cookie de navegador confiável. Ele se identifica com o cabeçalho `X-StartTI-Client: native`:

- `POST /api/auth/login` e `POST /api/auth/refresh` devolvem também `refreshToken` no corpo, e não gravam o cookie.
- `POST /api/auth/refresh` e `POST /api/auth/logout` aceitam `{ "refreshToken": "..." }` no corpo.
- O app guarda o token de renovação no `expo-secure-store` (Keychain no iOS, Keystore no Android). O token de acesso
  fica só em memória, como na web.
- Rotação e detecção de reuso não mudam: a família de tokens é a mesma.

Sem o cabeçalho, nada muda para os clientes web.

### Perfil de curadoria (ADR 0016)

- `users.role` (`member` ou `curator`, padrão `member`), com migration.
- O JWT ganha a claim `role`. `GET /api/me` devolve `role`.
- O perfil é concedido por configuração: `Curatorship:Emails` (lista). Na inicialização, a API promove as contas
  existentes com esses e-mails e registra `role_granted` na auditoria; no cadastro, um e-mail da lista já nasce
  curadoria. Não há tela para isso nesta sprint.
- O `starti-cms-api` valida o mesmo JWT: HS256, mesma chave (`CMS_JWT_SIGNING_KEY` = `Jwt__SigningKey`), emissor e
  audiência `startti`, e exige `role = curator`. Chave assimétrica com JWKS fica registrada como evolução.

## App (`starti-app`)

- **Expo SDK 58**, `expo-router` (rotas por arquivo), TypeScript estrito.
- **Estado do servidor:** TanStack Query (cache, recarga e estados de carregamento e erro).
- **Sessão:** um `AuthProvider` (React Context) com o token de acesso em memória e a renovação automática em `401`.
- **Formulários:** `react-hook-form` com `zod`, espelhando as regras dos validadores da API.
- **Cliente HTTP:** `fetch` com base relativa na web (`/api`) e `EXPO_PUBLIC_API_URL` no nativo; erros no formato
  Problem Details viram mensagens por campo.
- **Telas:** entrar, cadastro, termos, termos atualizados, início, diagnóstico (bloco a bloco), perfil.
- **Testes:** `jest-expo` + React Testing Library (Native). Lint com ESLint (config do Expo) e Prettier.
- **Web:** `npx expo export -p web` gera estáticos, servidos por nginx com o mesmo `nginx.conf` do front atual.

## CMS (`starti-web`)

- Sai: cadastro, termos da pessoa usuária, diagnóstico, perfil e área logada.
- Fica: login, sessão (interceptor e renovação), layout, testes, CI e Docker.
- Novo: `curatorGuard` (exige `role = curator` em `/api/me`; se não tiver, encerra a sessão e mostra o motivo) e a
  tela "Fila de revisão", que lista `GET /cms-api/api/rascunhos`.

## Serviço Python (`starti-cms-api`)

- **Banco:** PostgreSQL com pgvector, no mesmo servidor da API e em outro banco (`startti_cms`), para os serviços não
  dividirem tabelas. SQLAlchemy 2 e Alembic, com a extensão `vector` criada na primeira migration.
- **Primeira tabela:** `rascunhos` (id, tipo, título, corpo, status, criado_em). Ela existe para a fila e será
  preenchida pela US-20.
- **Rotas:** `GET /health` (já existe) e `GET /api/rascunhos` (curadoria, lista paginada, vazia por enquanto).
- **Testes:** pytest com PostgreSQL real via Testcontainers, como na API .NET.

## Compose da plataforma

`docker compose up --build` no `starti` sobe `db`, `api`, `cms-api`, `app` (:8080) e `cms` (:8081). Ele espera os
repositórios clonados lado a lado. O e-mail de curadoria local vem de `CURATOR_EMAIL` (padrão `curadoria@startti.local`).
