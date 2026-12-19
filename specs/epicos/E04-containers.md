# E04. Ambiente local completo em containers

**Prioridade:** alta · **Sprint:** contínuo (3 a 5) · **Estimativa:** ~2 h por serviço novo

## Necessidade no produto

O `docker compose up --build` já sobe web, API e Postgres (Sprint 0). Cada serviço novo entra no compose na mesma tarefa
que o usa, para quem clonar o repositório rodar tudo com um comando.

## Requisitos

- **R-04.1** **WHEN** alguém roda `docker compose up --build` num clone novo, o sistema **SHALL** subir web, API, Postgres
  e todos os serviços de apoio ativos (RabbitMQ na Sprint 3, Redis e coletor de telemetria na Sprint 5), com health checks.
- **R-04.2** **WHEN** um serviço de apoio ainda não está saudável, a API **SHALL** esperar por ele (dependência com
  `condition: service_healthy`) ou funcionar degradada sem falhar a subida.
- **R-04.3** O CI **SHALL** construir todas as imagens a cada push na `main` (já existe) e **SHALL** subir o compose
  completo para o teste e2e (E08).
- **R-04.4** As imagens **SHALL** rodar com usuário sem privilégios e **SHALL** ter tamanho registrado no README.

## Fora de escopo

Kubernetes. O Cloud Run atende o MVP. Gatilho para reavaliar: precisar de algo que o Cloud Run não oferece (ex.: workers
com estado ou um serviço sem HTTP). Até lá, um ADR explica por que não.
