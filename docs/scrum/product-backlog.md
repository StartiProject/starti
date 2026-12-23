# Product Backlog

Ordenado pelo Product Owner. Os épicos do MVP seguem o [roadmap](roadmap.md); o resto só é refinado depois da
Sprint 5 (regra do doc de estratégia: nada fora do MVP antes da semana 12).

## Épico: Contas e privacidade (continua após a Sprint 1)

- Exclusão da conta pela própria pessoa (direito da LGPD; hoje o pedido é manual, como dizem os termos). **Antes do beta.**
- Serviço de envio de e-mail de verdade (a recuperação de senha da Sprint 4 usa um servidor de teste local). Entra com o deploy público.
- Login com Google.
- Rate limiting próprio para o cadastro (hoje divide a política `login`).
- Política de retenção da tabela `audit_events`.
- A exclusão da conta precisa levar junto os diagnósticos (a FK já é em cascata).

## Qualidade

- Teste e2e com Playwright do fluxo principal rodando no CI, contra o `docker compose` da plataforma: app (cadastro →
  diagnóstico em duas sessões → perfil) e CMS (curadoria vê a fila, conta comum barrada). Vem dos roteiros das demos
  das Sprints 2 e 3, que acharam defeitos de tela que os testes de unidade não pegavam. Cuidar do rate limiting do
  login (retro da Sprint 3).

## Diagnóstico e recomendação

Vindos do teste da Sprint 4 no iPhone, feito pelo Product Owner na review (2026-12-23).

- **Diagnóstico v2: mais perguntas por dimensão e calibração da recomendação.** Hoje são 15 perguntas, mas só 11
  pontuam, pouco mais de 2 por dimensão. O sinal fica fraco: no teste, o perfil saiu equilibrado e a melhor trilha
  ficou com afinidade 49, abaixo do mínimo de 60, e veio uma trilha só. Escopo: um `content/diagnostico/v2.yaml` no
  `starti-api` com mais perguntas que pontuam e pesos revistos (a v1 não muda, ADR 0010), e a revisão do limite
  `MinimumAffinity` e do vínculo das trilhas com as dimensões (`content/trilhas`), conferidos com perfis de exemplo.
  Cuidar do tempo de resposta (hoje cerca de 5 minutos).
- **O que vem depois de escolher a trilha.** A jornada para na escolha: o Início mostra "Sua trilha: …" e mais nada.
  Até o plano de 30 dias existir (épico Plano e demo), o app diz à pessoa o próximo passo, por exemplo "Em breve: o
  seu plano de 30 dias" no Início. Pequeno, no `starti-app`.

## Experiência do app

- Revisão de UX e design do `starti-app` com padrões atuais: tema e componentes base, revisão das telas (login,
  cadastro, abas, diagnóstico) e contraste conferido nos dois temas. O layout vem da versão inicial, de 2022
  (ADR 0017). Começa por uma referência visual das telas principais, aprovada pelo Product Owner. **Antes da demo
  pública.** As telas novas já saem no padrão novo.
- Pesquisas e Chat: as abas existem, mas são só a tela de "em breve".

## Épicos do MVP

- **Diagnóstico** (Sprint 2), **Recomendação** (Sprint 3), **IA** (Sprint 4), **Plano e demo** (Sprint 5).
  As user stories são escritas no refinamento, ao fim da sprint anterior.

## Depois do MVP

- Agentes, servidor MCP e evals contínuos da camada de IA.
- Painel institucional (B2B) como microfrontend.
- Match com empresas e vagas.
- Marketplace de mentores e pagamento entre usuários.
- Gamificação: níveis, ranking, comunidade.
