# Product Backlog

Ordenado pelo Product Owner. As sprints seguem o [roadmap v2](roadmap.md), e os épicos técnicos, com critérios de
aceite, estão em [`specs/epicos/`](../../specs/epicos/README.md).

## Épico: Contas e privacidade (continua após a Sprint 1)

- Exclusão da conta pela própria pessoa (direito da LGPD; hoje o pedido é manual, como dizem os termos). **Sprint 4, antes da demo pública (R-03.5).**
- Recuperação de senha por e-mail (precisa de serviço de envio).
- Login com Google.
- Rate limiting próprio para o cadastro (hoje divide a política `login`). Junto com o rate limiting distribuído (E05, Sprint 5).
- Política de retenção da tabela `audit_events`.

## Qualidade

- Teste e2e com Playwright do fluxo principal, rodando no CI contra o `docker compose`. Vem do roteiro da demo da
  Sprint 2. **Sprint 4 (R-08.4).**

## Itens com gatilho (só entram quando o produto pedir)

- **Kubernetes:** quando o Cloud Run não atender (E04).
- **MongoDB:** quando houver conteúdo editado fora do repositório ou consultas que o `jsonb` atende mal (E06).
- **Microfrontend:** com o painel institucional (E10).
- **Kafka e gRPC:** só o ADR comparativo, salvo necessidade real (E11).

## Depois do MVP

- Agentes, servidor MCP e evals contínuos da camada de IA.
- Painel institucional (B2B) como microfrontend.
- Match com vagas: fase 2 da E09, depende de uma fonte de vagas com uso permitido.
- App mobile (React Native com Expo) consumindo a mesma API.
- Marketplace de mentores e pagamento entre usuários.
- Gamificação: níveis, ranking, comunidade.
