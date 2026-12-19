# Épicos técnicos (roadmap v2)

Cada épico traz uma stack para o StartTI **porque o produto precisa dela**, e só no momento em que precisa. As regras:

- **Evolução incremental:** cada sprint entrega um incremento usável, nunca só infraestrutura.
- **Sem over-engineering:** se a necessidade ainda não existe, o item espera no Product Backlog com o gatilho que o
  traz de volta (ex.: Redis entra quando a API roda em mais de uma instância).
- **Toda escolha vira ADR curto**, com a alternativa descartada e o porquê.
- **Ritmo:** ~10 h por semana, sprints de 2 semanas (~20 h). A estimativa de cada épico está no próprio arquivo.

Os épicos dizem **o quê** e **com que critério de aceite**. Na Sprint Planning, a sprint detalha o design e as tarefas
em `specs/sprint-NN-tema/`, como nas sprints anteriores.

## Formato dos critérios

Requisitos no formato EARS, com as palavras-chave em inglês e o texto em português:

- **WHEN** <gatilho>, o sistema **SHALL** <resposta>. (evento)
- **IF** <condição indesejada>, **THEN** o sistema **SHALL** <resposta>. (falha)
- O sistema **SHALL** <resposta>. (sempre)

Cada requisito tem um id (`R-01.1`) para ser citado nas user stories e nos commits.

## Épicos

| # | Épico | Prioridade | Sprint | Estimativa |
|---|---|---|---|---|
| E01 | [Mensageria com outbox](E01-mensageria.md) | Alta | 3 | 12 h |
| E02 | [Eventos + CQRS com modelos de leitura](E02-eventos-e-cqrs.md) | Alta | 6 | 10 h |
| E03 | [Deploy real no GCP](E03-cloud-gcp.md) | Alta | 4 | 12 h |
| E04 | [Ambiente local completo em containers](E04-containers.md) | Alta | 3 → 5 (contínuo) | 2 h por serviço |
| E05 | [Cache distribuído e rate limiting com Redis](E05-redis.md) | Alta | 5 | 8 h |
| E06 | [PostgreSQL como banco principal; MongoDB só com gatilho](E06-bancos.md) | Média | 8 (decisão) | 2 h |
| E07 | [Observabilidade com OpenTelemetry](E07-observabilidade.md) | Média | 5 | 10 h |
| E08 | [CI/CD até produção com cobertura mínima](E08-ci-cd.md) | Média | 4 | 6 h |
| E09 | [IA aplicada: RAG e explicação das trilhas](E09-ia-rag.md) | Média | 7 | 20 h |
| E10 | [Acessibilidade (WCAG) e microfrontend](E10-acessibilidade-e-microfrontend.md) | Baixa | 8 | 6 h |
| E11 | [Kafka e gRPC: comparação documentada](E11-kafka-grpc.md) | Baixa | 8 | 6 h |

A ordem das sprints está no [roadmap](../../docs/scrum/roadmap.md). Ela não segue só a prioridade: segue a ordem em que o
produto cria a necessidade. O deploy (E03) vem antes do Redis (E05) porque é o deploy em várias instâncias que cria a
necessidade do Redis; o CQRS com modelos de leitura (E02) vem com o plano de 30 dias, que é quando surge um painel de
progresso para ler.
