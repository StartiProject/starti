# Sprint 1: contas

**Navegação:** Visão da sprint (este) · [Requisitos](requirements.md) · [Desenho](design.md) · [Tarefas](tasks.md) · [Review e retrospectiva](../../docs/scrum/sprints/sprint-01.md) · [Marco no GitHub](https://github.com/StartiProject/starti/milestone/2)

**Período:** 2026-12-19 · **Situação:** ✅ concluída · **Incremento:** v0.2.0

## Apresentação

**Objetivo:** uma pessoa cria a conta, aceita os termos, entra e sai do StartTI com segurança. É a base para guardar o
diagnóstico da Sprint 2 no perfil de alguém.

**O que foi feito:**

- Cadastro com nome, e-mail, senha, 18+ e aceite dos termos ([US-01](#us-01-criar-conta), [US-02](#us-02-consentimento-lgpd)).
- Entrar, continuar logado e sair, com proteção contra excesso de tentativas ([US-03](#us-03-entrar), [US-04](#us-04-continuar-logado-e-sair)).
- Área logada com o próximo passo ([US-05](#us-05-área-logada)).
- Registro do que acontece com cada conta, sem dado pessoal nos logs ([US-06](#us-06-trilha-de-auditoria)).

**Fora desta sprint:** login com Google, recuperação de senha e exclusão de conta
([lista completa](requirements.md#fora-do-escopo-desta-sprint)).

## Definition of Done da sprint

Ao terminar a sprint, na aplicação web (`docker compose up`), dava para:

- [x] Criar a conta e já entrar logado.
- [x] Sair, entrar de novo e recarregar a página sem perder a sessão.
- [x] Ver "Olá, {nome}" e o próximo passo na área logada.
- [x] Receber a mesma mensagem para senha errada e para e-mail que não existe, e ser barrado depois de 5 tentativas em
  1 minuto.

O [critério de aceite](requirements.md#critério-de-aceite-da-sprint) era uma pessoa de fora fazer isso sozinha, e foi
demonstrado na [review](../../docs/scrum/sprints/sprint-01.md#sprint-review).

## Painel

| História | Issue | Situação |
|---|---|---|
| [US-01. Criar conta](#us-01-criar-conta) | [#2](https://github.com/StartiProject/starti/issues/2) | ✅ |
| [US-02. Consentimento (LGPD)](#us-02-consentimento-lgpd) | [#3](https://github.com/StartiProject/starti/issues/3) | ✅ |
| [US-03. Entrar](#us-03-entrar) | [#4](https://github.com/StartiProject/starti/issues/4) | ✅ |
| [US-04. Continuar logado e sair](#us-04-continuar-logado-e-sair) | [#5](https://github.com/StartiProject/starti/issues/5) | ✅ |
| [US-05. Área logada](#us-05-área-logada) | [#6](https://github.com/StartiProject/starti/issues/6) | ✅ |
| [US-06. Trilha de auditoria](#us-06-trilha-de-auditoria) | [#7](https://github.com/StartiProject/starti/issues/7) | ✅ |

As 15 tarefas (T1 a T15) estão prontas. Nesta sprint elas ficam agrupadas por camada no [tasks.md](tasks.md).

---

## US-01. Criar conta

**Para a pessoa:** cria a conta com nome, e-mail e senha para guardar o progresso.

[Critérios de aceite](requirements.md#us-01-criar-conta) · Issue [#2](https://github.com/StartiProject/starti/issues/2)

| Funcionalidade | Desenho | Tarefa | Situação |
|---|---|---|---|
| Conta com e-mail normalizado e senha só em hash | [Modelo de dados](design.md#modelo-de-dados) | [T5 e T7](tasks.md#domínio-e-banco) | ✅ |
| `POST /api/auth/register`, com mensagem genérica para e-mail repetido | [API](design.md#api) | [T8 e T9](tasks.md#casos-de-uso-e-api) | ✅ |
| Tela de cadastro com erro por campo | [Front](design.md#front-angular) | [T13](tasks.md#front) | ✅ |

## US-02. Consentimento (LGPD)

**Para a pessoa:** sabe com o que concorda, e o aceite fica registrado.

[Critérios de aceite](requirements.md#us-02-consentimento-lgpd) · Issue [#3](https://github.com/StartiProject/starti/issues/3)

| Funcionalidade | Desenho | Tarefa | Situação |
|---|---|---|---|
| Aceite com a versão dos termos e a data | [Modelo de dados](design.md#modelo-de-dados) | [T5, T7 e T9](tasks.md#domínio-e-banco) | ✅ |
| Resumo dos termos no cadastro e página com o texto completo | [Front](design.md#front-angular) | [T13](tasks.md#front) | ✅ |

## US-03. Entrar

**Para a pessoa:** entra com e-mail e senha.

[Critérios de aceite](requirements.md#us-03-entrar) · Issue [#4](https://github.com/StartiProject/starti/issues/4)

| Funcionalidade | Desenho | Tarefa | Situação |
|---|---|---|---|
| `POST /api/auth/login` com a mesma mensagem para qualquer erro | [API](design.md#api) | [T10](tasks.md#casos-de-uso-e-api) | ✅ |
| Limite de 5 tentativas por minuto por IP | [Decisões](design.md#decisões-cada-uma-vira-um-adr) | [T10](tasks.md#casos-de-uso-e-api) | ✅ |
| Tela de login | [Front](design.md#front-angular) | [T13](tasks.md#front) | ✅ |

## US-04. Continuar logado e sair

**Para a pessoa:** continua logada por até 7 dias e sai quando quiser.

[Critérios de aceite](requirements.md#us-04-continuar-logado-e-sair) · Issue [#5](https://github.com/StartiProject/starti/issues/5)

| Funcionalidade | Desenho | Tarefa | Situação |
|---|---|---|---|
| Token de renovação em cookie `HttpOnly`, trocado a cada uso e revogável | [Decisões](design.md#decisões-cada-uma-vira-um-adr) | [T6](tasks.md#domínio-e-banco) · [T11](tasks.md#casos-de-uso-e-api) | ✅ |
| Renovação única no front e volta para a página pedida depois do login | [Front](design.md#front-angular) | [T12](tasks.md#front) | ✅ |

## US-05. Área logada

**Para a pessoa:** vê o próprio nome e o próximo passo.

[Critérios de aceite](requirements.md#us-05-área-logada) · Issue [#6](https://github.com/StartiProject/starti/issues/6)

| Funcionalidade | Desenho | Tarefa | Situação |
|---|---|---|---|
| `GET /api/me` | [API](design.md#api) | [T11](tasks.md#casos-de-uso-e-api) | ✅ |
| `/inicio` com "Olá, {nome}" e o cabeçalho com Entrar e Sair | [Front](design.md#front-angular) | [T14](tasks.md#front) | ✅ |

## US-06. Trilha de auditoria

**Para o produto:** saber o que aconteceu com cada conta, sem expor dados pessoais.

[Critérios de aceite](requirements.md#us-06-trilha-de-auditoria) · Issue [#7](https://github.com/StartiProject/starti/issues/7)

| Funcionalidade | Desenho | Tarefa | Situação |
|---|---|---|---|
| Eventos de conta gravados em `audit_events` | [Modelo de dados](design.md#modelo-de-dados) | [T7](tasks.md#domínio-e-banco) | ✅ |
| Logs estruturados, com e-mail mascarado e sem senha ou token | [Decisões](design.md#decisões-cada-uma-vira-um-adr) | [T2](tasks.md#base) | ✅ |

## O que foi entregue

- **Incremento:** v0.2.0.
- **Testes:** 22 de unidade, 20 de integração com Postgres real e 24 do front.
- **Decisões:** ADRs 0005 a 0008 (JWT com cookie, casos de uso em CQRS, hash de senha, logs e auditoria).
- **Mudanças em relação ao plano:** mediador próprio em vez do MediatR, que passou a ter licença comercial (ADR 0006).

| Cadastro | Área logada |
|---|---|
| ![Cadastro](../../docs/img/sprint-01-cadastro.png) | ![Área logada](../../docs/img/sprint-01-inicio.png) |

- **Depois:** na [Sprint 3](../sprint-03-app-e-cms/README.md), essas telas foram refeitas no app em Expo, e o Angular
  virou o CMS.
