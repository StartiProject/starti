# Sprint 3: app do usuário e base do CMS

**Navegação:** Visão da sprint (este) · [Requisitos](requirements.md) · [Desenho](design.md) · [Tarefas](tasks.md) · [Review e retrospectiva](../../docs/scrum/sprints/sprint-03.md) · [Marco no GitHub](https://github.com/StartiProject/starti/milestone/4)

**Período:** 2026-12-20 a 2026-12-21 · **Situação:** ✅ concluída · **Incremento:** v0.4.0, e v0.4.1 depois da review

## Apresentação

**Objetivo:** a pessoa usuária faz tudo o que fazia na web Angular (cadastro, termos, diagnóstico e perfil) num app
feito em Expo, que roda no navegador e no celular. O Angular vira a base do CMS: a curadoria entra com um perfil
próprio e vê a fila de revisão, servida pelo serviço Python. O sistema inteiro sobe a partir deste repositório.

**O que foi feito:**

- Cada parte do sistema no seu repositório, e este como a plataforma ([EN-04](#en-04-starti-como-repositório-da-plataforma)).
- App em Expo: conta, diagnóstico e perfil ([EN-01](#en-01-criar-o-starti-app), [US-15](#us-15-criar-conta-e-entrar-pelo-app), [US-16](#us-16-fazer-o-diagnóstico-pelo-app), [US-17](#us-17-ver-o-meu-perfil-no-app)).
- CMS em Angular, só para a curadoria, com a fila do serviço Python ([EN-02](#en-02-transformar-o-starti-web-na-base-do-cms), [EN-03](#en-03-banco-e-autenticação-no-starti-cms-api), [US-18](#us-18-entrar-no-cms-como-curadoria)).

**Fora desta sprint:** fontes, rascunhos com IA e publicação (a fila chega vazia), lojas de aplicativos e cadastro
de curadoria pela interface ([lista completa](requirements.md#fora-do-escopo-desta-sprint)).

## Definition of Done da sprint

Ao terminar a sprint, no compose da plataforma, dava para:

- [x] Pelo app, no navegador em tela de celular: criar a conta, fazer o diagnóstico em duas sessões e ver o perfil.
- [x] Pelo app no celular de verdade (Expo Go, Android e iPhone): o mesmo fluxo.
- [x] Entrar no CMS com a conta de curadoria e ver a fila de revisão, vazia.
- [x] Ser barrado no CMS com uma conta comum, com o motivo.

O [critério de aceite](requirements.md#critério-de-aceite-da-sprint) foi demonstrado na
[review](../../docs/scrum/sprints/sprint-03.md#sprint-review); o teste no celular, [depois dela](../../docs/scrum/sprints/sprint-03.md#depois-da-review-v041).

## Painel

| Item | Issue | Repositório | Situação |
|---|---|---|---|
| [EN-04. starti como repositório da plataforma](#en-04-starti-como-repositório-da-plataforma) | [#53](https://github.com/StartiProject/starti/issues/53) | `starti` | ✅ |
| [US-15. Criar conta e entrar pelo app](#us-15-criar-conta-e-entrar-pelo-app) | [#34](https://github.com/StartiProject/starti/issues/34) | `starti-api`, `starti-app` | ✅ |
| [US-16. Fazer o diagnóstico pelo app](#us-16-fazer-o-diagnóstico-pelo-app) | [#35](https://github.com/StartiProject/starti/issues/35) | `starti-app` | ✅ |
| [US-17. Ver o meu perfil no app](#us-17-ver-o-meu-perfil-no-app) | [#36](https://github.com/StartiProject/starti/issues/36) | `starti-app` | ✅ |
| [US-18. Entrar no CMS como curadoria](#us-18-entrar-no-cms-como-curadoria) | [#37](https://github.com/StartiProject/starti/issues/37) | `starti-api`, `starti-web`, `starti-cms-api` | ✅ |
| [EN-01. Criar o starti-app](#en-01-criar-o-starti-app) | [#50](https://github.com/StartiProject/starti/issues/50) | `starti-app` | ✅ |
| [EN-02. Transformar o starti-web na base do CMS](#en-02-transformar-o-starti-web-na-base-do-cms) | [#51](https://github.com/StartiProject/starti/issues/51) | `starti-web` | ✅ |
| [EN-03. Banco e autenticação no starti-cms-api](#en-03-banco-e-autenticação-no-starti-cms-api) | [#52](https://github.com/StartiProject/starti/issues/52) | `starti-cms-api` | ✅ |

As 11 tarefas (T1 a T11) estão prontas. Nesta sprint elas ficam agrupadas por repositório no [tasks.md](tasks.md).

---

## US-15. Criar conta e entrar pelo app

**Para a pessoa:** cria a conta, entra, continua logada no celular e sai, pelo app.

[Critérios de aceite](requirements.md#us-15-criar-conta-e-entrar-pelo-app-34) · Issue [#34](https://github.com/StartiProject/starti/issues/34)

| Funcionalidade | Repositório | Desenho | Tarefa | Situação |
|---|---|---|---|---|
| Token de renovação no corpo para o app nativo (ADR 0015) | `starti-api` | [No celular](design.md#no-celular-adr-0015) | [T3](tasks.md#api-starti-api) | ✅ |
| Entrar, cadastro, termos, termos atualizados e sair no app | `starti-app` | [App](design.md#app-starti-app) | [T6](tasks.md#app-starti-app) | ✅ |

## US-16. Fazer o diagnóstico pelo app

**Para a pessoa:** responde o diagnóstico bloco a bloco e retoma de onde parou.

[Critérios de aceite](requirements.md#us-16-fazer-o-diagnóstico-pelo-app-35) · Issue [#35](https://github.com/StartiProject/starti/issues/35)

| Funcionalidade | Repositório | Desenho | Tarefa | Situação |
|---|---|---|---|---|
| Introdução, etapas com progresso, retomada e aviso de conflito | `starti-app` | [App](design.md#app-starti-app) | [T7](tasks.md#app-starti-app) | ✅ |

## US-17. Ver o meu perfil no app

**Para a pessoa:** vê as afinidades com o valor em texto e refaz o diagnóstico.

[Critérios de aceite](requirements.md#us-17-ver-o-meu-perfil-no-app-36) · Issue [#36](https://github.com/StartiProject/starti/issues/36)

| Funcionalidade | Repositório | Desenho | Tarefa | Situação |
|---|---|---|---|---|
| Perfil (hoje a aba Níveis) e o botão do início pelo estado do diagnóstico | `starti-app` | [App](design.md#app-starti-app) | [T8](tasks.md#app-starti-app) | ✅ |

## US-18. Entrar no CMS como curadoria

**Para a curadoria:** entra no CMS e vê a fila de revisão; quem não é curadoria é barrado.

[Critérios de aceite](requirements.md#us-18-entrar-no-cms-como-curadoria-37) · Issue [#37](https://github.com/StartiProject/starti/issues/37)

| Funcionalidade | Repositório | Desenho | Tarefa | Situação |
|---|---|---|---|---|
| Perfil de curadoria no token e em `/api/me` (ADR 0016) | `starti-api` | [Perfil de curadoria](design.md#perfil-de-curadoria-adr-0016) | [T4](tasks.md#api-starti-api) | ✅ |
| CMS só para a curadoria, com a tela da fila | `starti-web` | [CMS](design.md#cms-starti-web) | [T9](tasks.md#cms-starti-web-e-serviço-python-starti-cms-api) | ✅ |
| Fila servida pelo serviço Python, que valida o mesmo token | `starti-cms-api` | [Serviço Python](design.md#serviço-python-starti-cms-api) | [T10](tasks.md#cms-starti-web-e-serviço-python-starti-cms-api) | ✅ |

## EN-04. starti como repositório da plataforma

**Para quem desenvolve:** cada parte no seu repositório, e o sistema inteiro sobe daqui.

[Critério](requirements.md#itens-técnicos) · Issue [#53](https://github.com/StartiProject/starti/issues/53)

| Funcionalidade | Repositório | Desenho | Tarefa | Situação |
|---|---|---|---|---|
| ADRs 0013 a 0016 (repositórios, stacks, token no celular, curadoria) | `starti` | [Repositórios e serviços](design.md#repositórios-e-serviços) | [T1](tasks.md#plataforma) | ✅ |
| Compose dos cinco serviços, mapa dos fluxos e CI de documentação | `starti` | [Compose da plataforma](design.md#compose-da-plataforma) | [T2](tasks.md#plataforma) | ✅ |

## EN-01. Criar o starti-app

**Para quem desenvolve:** o repositório do app, com lint, testes, CI e imagem web.

[Critério](requirements.md#itens-técnicos) · Issue [#50](https://github.com/StartiProject/starti/issues/50)

| Funcionalidade | Repositório | Desenho | Tarefa | Situação |
|---|---|---|---|---|
| Projeto Expo com CI e imagem web com nginx | `starti-app` | [App](design.md#app-starti-app) | [T5](tasks.md#app-starti-app) | ✅ |

## EN-02. Transformar o starti-web na base do CMS

**Para quem desenvolve:** o Angular fica só com o que é da curadoria.

[Critério](requirements.md#itens-técnicos) · Issue [#51](https://github.com/StartiProject/starti/issues/51)

| Funcionalidade | Repositório | Desenho | Tarefa | Situação |
|---|---|---|---|---|
| Sai o que é da pessoa usuária; ficam a autenticação e a infraestrutura | `starti-web` | [CMS](design.md#cms-starti-web) | [T9](tasks.md#cms-starti-web-e-serviço-python-starti-cms-api) | ✅ |

## EN-03. Banco e autenticação no starti-cms-api

**Para quem desenvolve:** o serviço Python com banco próprio e o mesmo login da API.

[Critério](requirements.md#itens-técnicos) · Issue [#52](https://github.com/StartiProject/starti/issues/52)

| Funcionalidade | Repositório | Desenho | Tarefa | Situação |
|---|---|---|---|---|
| PostgreSQL com pgvector, migrations e validação do token | `starti-cms-api` | [Serviço Python](design.md#serviço-python-starti-cms-api) | [T10](tasks.md#cms-starti-web-e-serviço-python-starti-cms-api) | ✅ |

## O que foi entregue

| Repositório | Versão | O que entrou |
|---|---|---|
| `starti` | 0.4.0 | Plataforma: compose dos cinco serviços, ADRs 0013 a 0016, mapa dos fluxos |
| `starti-api` | 0.4.0 | Token no corpo para o app nativo e perfil de curadoria |
| `starti-app` | 0.1.0 → 0.2.0 | App Expo; na v0.2.0, sobre a versão inicial do projeto (ADR 0017) |
| `starti-web` | 0.4.0 | Vira o CMS: só curadoria e a fila de revisão |
| `starti-cms-api` | 0.2.0 | Banco próprio, token da API validado e a fila |

- **Testes:**
  - API: 49 de unidade e 46 de integração;
  - app: 22 na v0.1.0 e 24 na v0.2.0;
  - CMS: 25;
  - serviço Python: 13.
- **Mudanças em relação ao plano:** o app passou a partir da versão inicial do projeto, com abas e o perfil como aba
  Níveis (v0.4.1). O teste no celular achou dois bugs que a web não mostrava
  ([#55](https://github.com/StartiProject/starti/issues/55) e [#56](https://github.com/StartiProject/starti/issues/56)),
  corrigidos.

| App: retomada no celular | App: perfil | CMS: fila da curadoria | CMS: conta comum barrada |
|---|---|---|---|
| ![Início com Continuar](../../docs/img/sprint-03-app-inicio-retomar.png) | ![Perfil](../../docs/img/sprint-03-app-perfil.png) | ![Fila de revisão](../../docs/img/sprint-03-cms-fila.png) | ![Conta comum](../../docs/img/sprint-03-cms-conta-comum.png) |
