# Sprint 3: Sprint Backlog

**Navegação:** [Visão da sprint](README.md) · [Requisitos](requirements.md) · [Desenho](design.md) · [Tarefas](tasks.md)

Cada tarefa termina com o CI verde no repositório dela. Entre parênteses, os itens atendidos.
A [Definition of Done](../../docs/scrum/definition-of-done.md) vale para todas.

## Plataforma

- [x] **T1. ADRs 0013 a 0016.** Repositórios separados (substitui o 0001), stacks por repositório, token no app nativo,
  perfil de curadoria. *Pronto quando:* os arquivos estão em `docs/adr/` e o 0001 aponta para o 0013. (EN-04)
- [x] **T2. `starti` como plataforma.** Sai `api/`, `web/` e `content/`; compose com os cinco serviços a partir dos
  clones irmãos; README, CLAUDE.md, mapa dos fluxos e CI de documentação. *Pronto quando:* o compose sobe o sistema e o
  CI verifica os links. (EN-04)

## API (`starti-api`)

- [x] **T3. Token de renovação no app nativo.** Cabeçalho `X-StartTI-Client: native`, token no corpo em login e
  renovação, corpo aceito em renovação e saída. *Pronto quando:* testes de integração cobrem login, rotação, reuso e
  saída no modo nativo, e os testes da web continuam passando. (US-15)
- [x] **T4. Perfil de curadoria.** `users.role`, migration, claim `role`, `role` em `/api/me`, promoção por
  `Curatorship:Emails` com auditoria. *Pronto quando:* testes cobrem cadastro com e-mail da lista, promoção na
  inicialização e conta comum como `member`. (US-18)

## App (`starti-app`)

- [x] **T5. Projeto Expo.** Repositório, Expo SDK 58 com `expo-router`, lint, Prettier, testes, CI, imagem web com
  nginx. *Pronto quando:* o CI roda lint, tipos, testes e o export web. (EN-01)
- [x] **T6. Sessão e contas.** Cliente HTTP, `AuthProvider`, entrar, cadastro, termos, termos atualizados e sair.
  *Pronto quando:* os testes cobrem erro por campo, termos pendentes e renovação em `401`. (US-15)
- [x] **T7. Diagnóstico.** Introdução, bloco a bloco com progresso, salvar, retomar e `409`. *Pronto quando:* os testes
  cobrem pergunta faltando, retomada e conflito. (US-16)
- [x] **T8. Perfil e início.** Afinidades com valor em texto, refazer e botão do início por estado. *Pronto quando:* os
  testes cobrem os três estados. (US-17)

## CMS (`starti-web`) e serviço Python (`starti-cms-api`)

- [x] **T9. Angular vira CMS.** Sai o que é da pessoa usuária; `curatorGuard`; tela da fila. *Pronto quando:* os testes
  provam que conta comum é barrada e que a curadoria vê a fila. (EN-02, US-18)
- [x] **T10. Banco e token no serviço Python.** SQLAlchemy, Alembic com pgvector, tabela `rascunhos`, validação do
  JWT e `GET /api/rascunhos`. *Pronto quando:* os testes cobrem `401`, `403`, `200` com lista vazia e a migration roda
  num Postgres real. (EN-03, US-18)

## Fechamento

- [x] **T11. Fechar a sprint.** Versões, README de cada repositório, review com capturas, retrospectiva, issues e
  marco. *Pronto quando:* o critério de aceite da sprint foi verificado no compose da plataforma.
