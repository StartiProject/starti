# Sprint 3: app do usuário e base do CMS

- **Período:** 2026-12-20 a 2026-12-21 (timebox de 2 semanas, encerrada antes)
- **Sprint Goal:** a pessoa usa o StartTI pelo app em Expo (web e celular) e a curadoria entra no CMS. ✅ atingido
- **Incremento:** v0.4.0, e v0.4.1 com o app sobre a versão inicial (abaixo) · spec em [`specs/sprint-03-app-e-cms`](../../../specs/sprint-03-app-e-cms)

| Repositório | Versão | O que entrou |
|---|---|---|
| `starti` | 0.4.0 | Plataforma: compose dos cinco serviços, ADRs 0013 a 0016, mapa dos fluxos com o app e o CMS |
| `starti-api` | 0.4.0 | Token de renovação no corpo para o app nativo (ADR 0015) e perfil de curadoria (ADR 0016) |
| `starti-app` | 0.1.0 → 0.2.0 | App Expo: conta, termos, diagnóstico em etapas com retomada, perfil. Na v0.2.0, sobre a versão inicial |
| `starti-web` | 0.4.0 | Vira o CMS: só curadoria (`curatorGuard`) e a fila de revisão |
| `starti-cms-api` | 0.2.0 | Banco próprio com Alembic e pgvector, JWT da API validado, `GET /api/rascunhos` |

## Sprint Review

Itens aceitos: EN-01 (#50), EN-02 (#51), EN-03 (#52), EN-04 (#53), US-15 (#34), US-16 (#35), US-17 (#36) e
US-18 (#37).

**Critério de aceite da sprint:** verificado no `docker compose up --build` da plataforma, com as imagens dos quatro
repositórios, por um roteiro Playwright:

1. App num viewport de iPhone 13: cadastro → `/inicio` → introdução → responde a etapa 1 e fecha o navegador.
2. Novo navegador, sem cookies: entra, `/inicio` mostra "Continuar o diagnóstico" e o diagnóstico abre na etapa 2,
   a primeira sem resposta salva.
3. Conclui as etapas 2 e 3 → `/perfil` com as cinco dimensões e os valores em texto.
4. A conta com o e-mail de `Curatorship:Emails` nasce `curator`. No CMS (`:8081`), ela entra e vê a fila vazia; a
   chamada passa pelo nginx do CMS até o serviço Python, que valida o mesmo JWT.
5. Uma conta comum que entra no CMS tem a sessão encerrada (o refresh seguinte responde `401`) e volta para
   `/entrar` com o motivo.

| App: retomada no celular | App: perfil | CMS: fila da curadoria | CMS: conta comum barrada |
|---|---|---|---|
| ![Início com Continuar](../../img/sprint-03-app-inicio-retomar.png) | ![Perfil](../../img/sprint-03-app-perfil.png) | ![Fila de revisão](../../img/sprint-03-cms-fila.png) | ![Conta comum](../../img/sprint-03-cms-conta-comum.png) |

- Testes: API com 49 de unidade e 46 de integração (Postgres real); app com 22 (jest-expo, pelas rotas reais);
  CMS com 25 (Vitest); serviço Python com 13 (pytest, Postgres real com pgvector via Testcontainers).
- CI verde no `starti-app` (lint, tipos, Prettier, testes, export web e imagem Docker).
- ADRs 0013 (repositórios separados, substitui o 0001), 0014 (stacks por repositório), 0015 (token no app nativo) e
  0016 (perfil de curadoria). Matriz de stacks, roadmap e Definition of Done atualizados para vários repositórios.

### Mudanças em relação ao planejado

- **O app não reaproveita o `nginx.conf` do front Angular:** escuta em `8080` (a porta do compose) e só encaminha
  `/api`.
- **Dev web do app sem proxy:** o `expo start --web` (porta 8081) não tem proxy como o `ng serve`. Em
  desenvolvimento o app chama a API em `:5080` com `credentials: 'include'`, e a API libera essa origem só no
  `appsettings.Development.json`. Publicado, continua tudo no mesmo domínio.
- **O CMS perdeu o NgRx SignalStore:** só o diagnóstico usava. O ADR 0012 continua valendo para quando o CMS tiver
  estado compartilhado.
- **Formato da fila:** o serviço Python responde em português e `snake_case` (`itens`, `criado_em`), a língua do
  domínio de conteúdo. A API .NET segue em inglês e `camelCase`.
- **Um bug achado pelos testes do app:** responder a última pergunta de uma etapa pulava para a seguinte, porque a
  etapa era calculada das respostas em edição. Agora vem das respostas salvas na API.
- **Dois defeitos achados na captura do CMS, não nos testes:** a tela de login ficava travada em "Entrando…" quando o
  `curatorGuard` devolvia a conta comum (o Angular reaproveita a tela), e o aviso encostava no campo de e-mail.
  Corrigidos, com teste novo para o primeiro.

## Retrospectiva

| Manter | Melhorar | Ação |
|---|---|---|
| Testes do app pelas rotas reais (`renderRouter`) com a API simulada por rotas: pegaram o salto de etapa | Defeitos de tela reaproveitada e de layout só apareceram na captura, de novo (como na Sprint 2) | DoD: olhar a captura antes da review. Product Backlog: o roteiro Playwright desta review vira o e2e no CI |
| Contrato primeiro: a API entregou `role` e o modo nativo antes dos fronts | O push para `starti-api` e `starti-app` precisou de ponte e de aprovação manual, porque os nomes colidem com repositórios pessoais | Product Owner arquiva os repositórios pessoais antigos; a ponte some quando a colisão acabar |
| Testcontainers também no Python: a migration roda num Postgres real com pgvector | O rate limiting do login barrou o roteiro da demo, que entrava várias vezes do mesmo IP | O e2e do backlog usa contas e logins mínimos, ou uma política própria no compose de teste |

## Depois da review (v0.4.1)

O Product Owner decidiu que o app parte da versão inicial do projeto, com o fluxo novo de conta e diagnóstico
dentro dela (ADR 0017). O `starti-app` sobe para a v0.2.0:

- **Base:** React Navigation com abas (Níveis, Pesquisas, Início, Chat e Perfil), Redux Toolkit + RTK Query e
  styled-components. O perfil do diagnóstico passa a ser a aba Níveis.
- **Logo:** "Starti", com o "ti" nas cores da marca.
- **Testado no celular de verdade**, pelo Expo Go no Android e no iPhone, contra a API do compose. Foi o que achou os
  dois bugs abaixo, que a web e os testes não mostravam:
  - [#55](https://github.com/StartiProject/starti/issues/55): o app não abria no Expo Go por causa de plugins do
    Babel em modo `loose`.
  - [#56](https://github.com/StartiProject/starti/issues/56): cabeçalho e rodapé das abas deslocados pela área
    segura. Ganhou um teste que barra a volta do erro.
- **Testes do app:** 24, com o app inteiro aberto num link (`renderApp`).
- **Mapa dos fluxos, matriz de stacks e README** atualizados para os arquivos novos.

**Lição para a próxima sprint:** tela de app só está pronta depois de aberta no celular, não só na web. Entra na
Definition of Done.
