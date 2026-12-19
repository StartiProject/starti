# Sprint 1: contas

- **Período:** 2026-12-19 (timebox de 2 semanas, encerrada antes)
- **Sprint Goal:** uma pessoa cria a conta, aceita os termos e entra com segurança. ✅ atingido
- **Incremento:** v0.2.0 · spec em [`specs/sprint-01-contas`](../../../specs/sprint-01-contas)

## Sprint Review

User stories aceitas: US-01 a US-06 (criar conta, consentimento LGPD, entrar, continuar logado e sair,
área logada, trilha de auditoria).

- Demonstrado no `docker compose up` com Playwright: cadastro, recarga mantendo a sessão, sair, redirecionamento
  com `voltar`, mensagem genérica para senha errada e e-mail repetido, rate limiting pelo nginx, auditoria gravada
  e logs sem dados sensíveis.
- Testes: 22 de unidade, 20 de integração com Postgres real (Testcontainers) e 24 do front (Vitest).
- ADRs 0005 a 0008. Matriz de stacks atualizada.

| Cadastro | Área logada |
|---|---|
| ![Cadastro](../../img/sprint-01-cadastro.png) | ![Área logada](../../img/sprint-01-inicio.png) |

### Mudanças em relação ao planejado

- **Mediador próprio em vez do MediatR** (ADR 0006): a licença do MediatR passou a ser RPL 1.5 com edição comercial.
  As interfaces seguem o mesmo formato, então a troca é mecânica.
- O cadastro divide a política de rate limiting `login`. Item novo no Product Backlog.

## Retrospectiva

| Manter | Melhorar | Ação |
|---|---|---|
| Testes de integração com banco real: pegaram um alerta de reuso de token contado duas vezes | A licença de uma dependência só foi checada na implementação | Item na Definition of Done: licença verificada antes de a dependência entrar |
| Spec aprovada antes do código evitou retrabalho | O build Docker da API quebraria no CI (as regras do analisador ficavam fora do contexto do build) e só apareceu na demo | Item na Definition of Done: imagens Docker constroem antes do fim da sprint; regras de C# em `api/.editorconfig` |
| — | Nome "marco" não comunicava o processo | Adotado Scrum (ADR 0009) |
