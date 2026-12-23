# Sprint 2: diagnóstico

**Navegação:** Visão da sprint (este) · [Requisitos](requirements.md) · [Desenho](design.md) · [Tarefas](tasks.md) · [Review e retrospectiva](../../docs/scrum/sprints/sprint-02.md) · [Marco no GitHub](https://github.com/StartiProject/starti/milestone/3)

**Período:** 2026-12-19 · **Situação:** ✅ concluída · **Incremento:** v0.3.0

## Apresentação

**Objetivo:** a pessoa logada responde a um diagnóstico de cerca de 15 perguntas, no seu ritmo, e vê o próprio perfil de
afinidades. É a entrada da recomendação de trilhas.

**O que foi feito:**

- Começar, responder em etapas e continuar depois ([US-07](#us-07-começar-o-diagnóstico), [US-08](#us-08-responder-em-etapas), [US-09](#us-09-continuar-depois)).
- Perfil em cinco dimensões e refazer o diagnóstico ([US-10](#us-10-ver-meu-perfil), [US-11](#us-11-refazer-o-diagnóstico)).
- Questionário curado num arquivo versionado ([US-12](#us-12-questionário-curado-e-versionado-curadoria)).
- Novo aceite dos termos, que passam a incluir as respostas ([US-13](#us-13-aceitar-a-nova-versão-dos-termos-lgpd)).
- Taxa de conclusão do diagnóstico para o Product Owner ([US-14](#us-14-medir-a-conclusão-product-owner)).

**Fora desta sprint:** recomendação de trilhas, conversa com a IA e editor de perguntas
([lista completa](requirements.md#fora-do-escopo-desta-sprint)).

## Definition of Done da sprint

Ao terminar a sprint, na aplicação web (`docker compose up`, em tela de celular), dava para:

- [x] Começar o diagnóstico pela área logada, com a introdução (15 perguntas em 3 etapas).
- [x] Parar no meio, voltar em outro navegador e continuar da etapa onde parou.
- [x] Concluir e ver o perfil: cinco dimensões de 0 a 100, as duas mais fortes e o contexto.
- [x] Refazer o diagnóstico.
- [x] Aceitar a nova versão dos termos antes de continuar, para quem tinha aceitado a anterior.

O [critério de aceite](requirements.md#critério-de-aceite-da-sprint) foi demonstrado na
[review](../../docs/scrum/sprints/sprint-02.md#sprint-review), passo a passo.

## Painel

| História | Issue | Situação |
|---|---|---|
| [US-07. Começar o diagnóstico](#us-07-começar-o-diagnóstico) | [#8](https://github.com/StartiProject/starti/issues/8) | ✅ |
| [US-08. Responder em etapas](#us-08-responder-em-etapas) | [#9](https://github.com/StartiProject/starti/issues/9) | ✅ |
| [US-09. Continuar depois](#us-09-continuar-depois) | [#10](https://github.com/StartiProject/starti/issues/10) | ✅ |
| [US-10. Ver meu perfil](#us-10-ver-meu-perfil) | [#11](https://github.com/StartiProject/starti/issues/11) | ✅ |
| [US-11. Refazer o diagnóstico](#us-11-refazer-o-diagnóstico) | [#12](https://github.com/StartiProject/starti/issues/12) | ✅ |
| [US-12. Questionário curado e versionado](#us-12-questionário-curado-e-versionado-curadoria) | [#13](https://github.com/StartiProject/starti/issues/13) | ✅ |
| [US-13. Aceitar a nova versão dos termos](#us-13-aceitar-a-nova-versão-dos-termos-lgpd) | [#14](https://github.com/StartiProject/starti/issues/14) | ✅ |
| [US-14. Medir a conclusão](#us-14-medir-a-conclusão-product-owner) | [#15](https://github.com/StartiProject/starti/issues/15) | ✅ |

As 13 tarefas (T1 a T13) estão prontas. Nesta sprint elas ficam agrupadas por camada no [tasks.md](tasks.md).

---

## US-07. Começar o diagnóstico

**Para a pessoa:** começa sabendo quanto tempo leva e para que serve.

[Critérios de aceite](requirements.md#us-07-começar-o-diagnóstico) · Issue [#8](https://github.com/StartiProject/starti/issues/8)

| Funcionalidade | Desenho | Tarefa | Situação |
|---|---|---|---|
| Começar ou retomar o diagnóstico na API | [API](design.md#api) | [T5](tasks.md#casos-de-uso-e-api) | ✅ |
| Introdução com o número de perguntas e o tempo | [Front](design.md#front-angular) | [T10](tasks.md#front) | ✅ |

## US-08. Responder em etapas

**Para a pessoa:** perguntas curtas, em blocos, sem cansar, também no celular.

[Critérios de aceite](requirements.md#us-08-responder-em-etapas) · Issue [#9](https://github.com/StartiProject/starti/issues/9)

| Funcionalidade | Desenho | Tarefa | Situação |
|---|---|---|---|
| Regras das respostas no domínio | [Código](design.md#código) | [T3](tasks.md#domínio-e-banco) | ✅ |
| Etapas com progresso, pergunta faltando apontada e voltar | [Front](design.md#front-angular) | [T9 e T10](tasks.md#front) | ✅ |

## US-09. Continuar depois

**Para a pessoa:** volta de onde parou, em qualquer aparelho.

[Critérios de aceite](requirements.md#us-09-continuar-depois) · Issue [#10](https://github.com/StartiProject/starti/issues/10)

| Funcionalidade | Desenho | Tarefa | Situação |
|---|---|---|---|
| Respostas salvas a cada bloco, em `jsonb` | [Modelo de dados](design.md#modelo-de-dados) | [T4](tasks.md#domínio-e-banco) · [T5](tasks.md#casos-de-uso-e-api) | ✅ |
| Aviso quando outra aba salvou antes (`409`) | [Decisões](design.md#decisões-cada-uma-vira-um-adr) | [T5](tasks.md#casos-de-uso-e-api) · [T9](tasks.md#front) | ✅ |

## US-10. Ver meu perfil

**Para a pessoa:** entende o próprio perfil de afinidades.

[Critérios de aceite](requirements.md#us-10-ver-meu-perfil) · Issue [#11](https://github.com/StartiProject/starti/issues/11)

| Funcionalidade | Desenho | Tarefa | Situação |
|---|---|---|---|
| Cálculo do perfil em cinco dimensões | [Código](design.md#código) | [T3](tasks.md#domínio-e-banco) | ✅ |
| Concluir e `GET /api/profile` | [API](design.md#api) | [T6](tasks.md#casos-de-uso-e-api) | ✅ |
| Tela do perfil com o valor em texto | [Front](design.md#front-angular) | [T11](tasks.md#front) | ✅ |

## US-11. Refazer o diagnóstico

**Para a pessoa:** começa de novo, e o perfil mostrado passa a ser o mais recente.

[Critérios de aceite](requirements.md#us-11-refazer-o-diagnóstico) · Issue [#12](https://github.com/StartiProject/starti/issues/12)

| Funcionalidade | Desenho | Tarefa | Situação |
|---|---|---|---|
| Diagnóstico novo, com o anterior guardado | [API](design.md#api) | [T6](tasks.md#casos-de-uso-e-api) | ✅ |
| Botão "Refazer" no perfil | [Front](design.md#front-angular) | [T11](tasks.md#front) | ✅ |

## US-12. Questionário curado e versionado (curadoria)

**Para o Product Owner:** muda as perguntas sem mexer em código e sem estragar perfis antigos.

[Critérios de aceite](requirements.md#us-12-questionário-curado-e-versionado-curadoria) · Issue [#13](https://github.com/StartiProject/starti/issues/13)

| Funcionalidade | Desenho | Tarefa | Situação |
|---|---|---|---|
| Questionário v1 num arquivo YAML versionado | [Questionário v1](design.md#questionário-v1-contentdiagnosticov1yaml) | [T1 e T2](tasks.md#base) | ✅ |
| Validação do arquivo na inicialização e no CI | [Decisões](design.md#decisões-cada-uma-vira-um-adr) | [T2](tasks.md#base) | ✅ |

## US-13. Aceitar a nova versão dos termos (LGPD)

**Para a pessoa:** sabe que as respostas passam a ser coletadas.

[Critérios de aceite](requirements.md#us-13-aceitar-a-nova-versão-dos-termos-lgpd) · Issue [#14](https://github.com/StartiProject/starti/issues/14)

| Funcionalidade | Desenho | Tarefa | Situação |
|---|---|---|---|
| Termos `2027-01` e o novo aceite na API | [API](design.md#api) | [T7](tasks.md#casos-de-uso-e-api) | ✅ |
| Tela "o que mudou", que barra a área logada até o aceite | [Front](design.md#front-angular) | [T12](tasks.md#front) | ✅ |

## US-14. Medir a conclusão (Product Owner)

**Para o Product Owner:** quantos começam e quantos concluem o diagnóstico (meta de 60%).

[Critérios de aceite](requirements.md#us-14-medir-a-conclusão-product-owner) · Issue [#15](https://github.com/StartiProject/starti/issues/15)

| Funcionalidade | Desenho | Tarefa | Situação |
|---|---|---|---|
| Início e conclusão na trilha de auditoria | [Modelo de dados](design.md#modelo-de-dados) | [T5 e T6](tasks.md#casos-de-uso-e-api) | ✅ |
| Consulta da taxa de conclusão por semana, coberta por teste | [Código](design.md#código) | [T8](tasks.md#casos-de-uso-e-api) | ✅ |

## O que foi entregue

- **Incremento:** v0.3.0.
- **Testes:** 48 de unidade, 37 de integração com Postgres real e 48 do front.
- **Decisões:** ADRs 0010 (conteúdo curado como código), 0011 (`jsonb` com `xmin`) e 0012 (NgRx SignalStore).
- **Mudanças em relação ao plano:** o aceite dos termos devolve o usuário atualizado; o tipo de pergunta `single`
  virou `choice`; a captura no celular achou dois defeitos visuais, corrigidos antes do fechamento.

| Retomada na etapa 2 | Perfil | Novo aceite |
|---|---|---|
| ![Etapa 2](../../docs/img/sprint-02-diagnostico-etapa.png) | ![Perfil](../../docs/img/sprint-02-perfil.png) | ![Termos](../../docs/img/sprint-02-termos-atualizados.png) |

- **Depois:** na [Sprint 3](../sprint-03-app-e-cms/README.md), o diagnóstico e o perfil foram refeitos no app em
  Expo; o perfil virou a aba Níveis.
