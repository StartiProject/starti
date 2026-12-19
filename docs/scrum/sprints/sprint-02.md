# Sprint 2: diagnóstico

- **Período:** 2026-12-19 (timebox de 2 semanas, encerrada antes)
- **Sprint Goal:** a pessoa responde ao diagnóstico e vê o próprio perfil (sem IA). ✅ atingido
- **Incremento:** v0.3.0 · spec em [`specs/sprint-02-diagnostico`](../../../specs/sprint-02-diagnostico)

## Sprint Review

User stories aceitas: US-07 a US-14 (começar, responder por etapas, continuar depois, ver o perfil, refazer,
questionário curado e versionado, novo aceite dos termos 2027-01, métrica de conclusão).

**Critério de aceite da sprint:** uma pessoa faz o diagnóstico no celular em duas sessões. Verificado no
`docker compose up` com Playwright num viewport de Pixel 7:

1. Cadastro → `/inicio` mostra "Fazer meu diagnóstico" → introdução com 15 perguntas em 3 etapas.
2. Etapa incompleta não avança e marca as perguntas sem resposta.
3. Responde a etapa 1 e fecha o navegador (fim da sessão 1).
4. Novo navegador, sem cookies: entra, `/inicio` mostra "Continuar o diagnóstico" e o diagnóstico abre na etapa 2.
5. Conclui as etapas 2 e 3 → `/perfil` com as cinco dimensões, valores em texto, as duas mais fortes e o contexto.
6. `/inicio` passa a mostrar "Ver meu perfil".
7. Com o aceite da conta rebaixado para 2026-12 no banco, o login leva a "Os termos mudaram"; depois do aceite,
   volta para `/perfil`, e `consents` e `audit_events` registram a versão 2027-01.

| Retomada na etapa 2 | Perfil | Novo aceite |
|---|---|---|
| ![Etapa 2](../../img/sprint-02-diagnostico-etapa.png) | ![Perfil](../../img/sprint-02-perfil.png) | ![Termos](../../img/sprint-02-termos-atualizados.png) |

- Testes: 48 de unidade, 37 de integração com Postgres real (Testcontainers) e 48 do front (Vitest).
- ADRs 0010 (conteúdo curado como código), 0011 (`jsonb` com `xmin`) e 0012 (NgRx SignalStore). Matriz de stacks atualizada.
- Métrica da US-14 em [`docs/metricas/conclusao-diagnostico.sql`](../../metricas/conclusao-diagnostico.sql),
  coberta por teste de integração.

### Mudanças em relação ao planejado

- `POST /api/me/consents` devolve `200` com o usuário atualizado, e não `204`: o front tira a pendência da sessão
  sem outra chamada a `/api/me`.
- O tipo de pergunta `single` virou `choice`: `Single` colide com um nome de tipo do .NET (regra CA1720).
- No celular o stepper fica vertical; no desktop, horizontal.
- A demo achou dois defeitos visuais que os testes não pegavam. O ícone de etapa concluída aparecia como o texto
  "cr", porque o app não carrega a fonte Material Icons. E na escala o número ficava antes do círculo, então o "4"
  parecia ser do círculo do 5. Os dois foram corrigidos antes do fechamento.

## Retrospectiva

| Manter | Melhorar | Ação |
|---|---|---|
| Testes de integração com banco real: provaram o `xmin` do Npgsql, o índice de um diagnóstico em andamento e a consulta da métrica | Os defeitos visuais só apareceram na captura do celular | Product Backlog: o roteiro Playwright da demo vira teste e2e no CI (refinamento da Sprint 3) |
| Mudança do contexto do build Docker feita junto com o CI, como pedia a DoD | Um commit passou com o Prettier falhando, porque o `tail` do comando escondeu o código de saída | Rodar as verificações sem pipe antes do commit (o CI pegaria, mas o commit já estava feito) |
| Questionário como dado: trocar texto ou peso não mexe em código | — | — |
