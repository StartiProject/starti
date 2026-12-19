# E03. Deploy real no GCP

**Prioridade:** alta · **Sprint:** 4 · **Estimativa:** 12 h

## Necessidade no produto

Pessoas reais precisam usar o StartTI para validar o diagnóstico e a recomendação, e a demo pública é o principal
entregável de portfólio.

## Pré-requisito do produto

Com pessoas reais, a **exclusão da conta pela própria pessoa** (LGPD, hoje no Product Backlog como "antes do beta") entra
nesta sprint.

## O que se aprende

Cloud Run, Artifact Registry, Secret Manager, banco gerenciado, identidade sem chave (Workload Identity Federation),
domínio e HTTPS. Pub/Sub entra como comparação no ADR (E11), não como troca.

## Requisitos

- **R-03.1** O sistema **SHALL** rodar a API e o web no Cloud Run, com HTTPS, a partir de imagens no Artifact Registry.
- **R-03.2** O sistema **SHALL** ler a chave JWT, a connection string e as credenciais do broker do Secret Manager, e
  **SHALL NOT** ter segredo de produção no repositório nem em variável de ambiente do workflow.
- **R-03.3** **WHEN** uma nova revisão sobe, o sistema **SHALL** aplicar as migrations antes de receber tráfego e
  **SHALL** manter a revisão anterior se a nova falhar no health check.
- **R-03.4** **WHEN** a API escala para zero e recebe uma requisição, o sistema **SHALL** responder em até 10 segundos
  (cold start medido e registrado no ADR).
- **R-03.5** **WHEN** a pessoa pede a exclusão da conta, o sistema **SHALL** apagar a conta, os consentimentos, os
  diagnósticos e as recomendações, e **SHALL** registrar só um evento anônimo de exclusão na auditoria.
- **R-03.6** O custo mensal **SHALL** ficar dentro das camadas gratuitas, com um alerta de orçamento configurado.

## Decisão em aberto: onde ficam o banco e o broker

O Cloud SQL não tem camada gratuita permanente: só um teste de 30 dias e os créditos de entrada do GCP
([página do Cloud SQL](https://cloud.google.com/sql)). O Cloud Run tem uma camada gratuita mensal
([preços](https://cloud.google.com/run/pricing)).

| Opção | Custo | Comentário |
|---|---|---|
| **Cloud Run + Postgres gerenciado gratuito com pgvector fora do GCP + RabbitMQ gerenciado gratuito** (recomendada) | Zero | A demo fica no ar sem prazo; confirmar os limites dos planos gratuitos na implantação |
| Cloud Run + Cloud SQL | Pago depois do teste | Mais "GCP puro" para o currículo |
| Azure Container Apps + Azure Database for PostgreSQL | Créditos de entrada | Alternativa se uma vaga pedir Azure |

O ADR registra a escolha e como migrar para o Cloud SQL (só a connection string muda).
