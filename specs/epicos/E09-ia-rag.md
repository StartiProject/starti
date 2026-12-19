# E09. IA aplicada: RAG e explicação das trilhas

**Prioridade:** média · **Sprint:** 7 · **Estimativa:** 20 h (a sprint inteira)

## Necessidade no produto

É o diferencial do StartTI. A recomendação por regras (Sprint 3) diz **quais** trilhas; a IA explica **por que** cada uma
combina com a pessoa, citando o conteúdo curado, e responde perguntas curtas sobre ela.

## O que se aprende

Embeddings com pgvector, busca semântica, RAG com citação da fonte, `Microsoft.Extensions.AI` com provedor trocável,
resiliência com Polly, evals e custo por chamada.

## Requisitos

- **R-09.1** **WHEN** o conteúdo curado de trilhas muda, o sistema **SHALL** gerar os embeddings dos trechos e gravá-los no
  pgvector, por versão do conteúdo.
- **R-09.2** **WHEN** a recomendação é gravada (evento da E01), o sistema **SHALL** gerar a explicação de cada trilha a
  partir do perfil e dos trechos recuperados, e **SHALL** mostrar os trechos usados como fonte.
- **R-09.3** **IF** o provedor de IA falhar ou demorar mais de 15 segundos, **THEN** o sistema **SHALL** mostrar a
  recomendação por regras com uma explicação padrão, sem erro para a pessoa.
- **R-09.4** O sistema **SHALL** ter um conjunto de avaliação (perfis de exemplo e respostas esperadas) rodando no CI, e
  **SHALL** falhar se a nota cair abaixo do limite definido no ADR.
- **R-09.5** O sistema **SHALL** enviar ao provedor só o perfil calculado, nunca nome, e-mail ou respostas brutas.
- **R-09.6** O custo **SHALL** ficar dentro de um teto mensal configurado; ao atingi-lo, **SHALL** valer o R-09.3.

## Fase 2 (fora deste épico): match com vagas

O match com vagas está no Product Backlog. Ele precisa de uma fonte de vagas com uso permitido, que ainda não existe.
Quando existir, reaproveita os embeddings e a busca desta sprint.
