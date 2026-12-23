# Sprint 2: Sprint Backlog

**Navegação:** [Visão da sprint](README.md) · [Requisitos](requirements.md) · [Desenho](design.md) · [Tarefas](tasks.md)

Cada tarefa cabe numa sessão e termina com o CI verde. Entre parênteses, as user stories atendidas.
*Pronto quando* é o critério da tarefa; a [Definition of Done](../../docs/scrum/definition-of-done.md) vale para todas.

## Base

- [x] **T1. ADRs 0010 a 0012.** Conteúdo como código, respostas em `jsonb` com `xmin`, NgRx SignalStore.
  *Pronto quando:* os três arquivos estão em `docs/adr/` e a matriz de stacks aponta para eles.
- [x] **T2. Questionário v1 e catálogo.** `content/diagnostico/v1.yaml` com as 15 perguntas, `YamlQuestionnaireCatalog`,
  validação na inicialização e contexto do build Docker na raiz (CI e compose juntos). *Pronto quando:* testes cobrem
  cada erro de validação e o arquivo real do repositório passa; `docker compose build` funciona. (US-12)

## Domínio e banco

- [x] **T3. `DiagnosticAttempt` e `ProfileCalculator`.** *Pronto quando:* testes de unidade cobrem resposta inválida,
  conclusão incompleta, perfil calculado com casos fixos e somente leitura depois de concluído. (US-08, US-10)
- [x] **T4. Persistência.** Configuração EF com `jsonb`, `xmin`, índice único parcial e migration `AddDiagnostics`.
  *Pronto quando:* a checagem de migrations passa e um teste de integração grava e lê um diagnóstico. (US-09)

## Casos de uso e API

- [x] **T5. Começar, salvar e retomar.** `GET questionnaire`, `POST attempts`, `GET attempts/current`, `PUT answers`,
  auditoria `diagnostic_started`. *Pronto quando:* os testes cobrem começar, retomar o mesmo, salvar por bloco,
  conflito `409` e o 404 para outro usuário. (US-07, US-08, US-09, US-14)
- [x] **T6. Concluir e perfil.** `POST complete`, `GET /api/profile`, refazer, auditoria `diagnostic_completed`.
  *Pronto quando:* os testes cobrem conclusão incompleta (400), perfil gravado e perfil do mais recente. (US-10, US-11, US-14)
- [x] **T7. Termos 2027-01.** `pendingTermsVersion` em `/api/me`, `POST /api/me/consents`, versão nova na configuração.
  *Pronto quando:* os testes cobrem usuário pendente, aceite registrado e cadastro já na versão nova. (US-13)
- [x] **T8. Métrica de conclusão.** `docs/metricas/conclusao-diagnostico.sql`. *Pronto quando:* um teste de integração
  roda a consulta sobre dados conhecidos e confere a taxa. (US-14)

## Front

- [x] **T9. `DiagnosticStore` e API.** SignalStore com carregar, salvar bloco, conflito e concluir. *Pronto quando:*
  os testes cobrem salvar, retomar e `409`. (US-08, US-09)
- [x] **T10. Tela do diagnóstico.** Introdução, stepper por bloco, formulário gerado do questionário, validação,
  voltar e concluir; layout de celular. *Pronto quando:* os testes cobrem pergunta faltando, voltar e conclusão. (US-07, US-08)
- [x] **T11. Perfil e área logada.** `/perfil`, refazer e botão da área logada por estado. *Pronto quando:* os testes
  cobrem os três estados e as barras com valor em texto. (US-10, US-11)
- [x] **T12. Novo aceite dos termos.** Página de termos 2027-01, tela "o que mudou" e `termsGuard`. *Pronto quando:*
  os testes provam que o guard bloqueia a área logada até o aceite. (US-13)

## Fechamento

- [x] **T13. Fechar a sprint.** Versão 0.3.0, README, roadmap, matriz de stacks, review e retrospectiva.
  *Pronto quando:* o critério de aceite da sprint foi verificado no compose, num viewport de celular, com capturas.
