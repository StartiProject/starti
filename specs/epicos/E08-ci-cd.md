# E08. CI/CD até produção com cobertura mínima

**Prioridade:** média · **Sprint:** 4 · **Estimativa:** 6 h

## Necessidade no produto

Com pessoas reais usando (E03), o deploy manual vira risco. O CI já roda build, testes, checagem de migrations e build das
imagens; falta chegar à produção e medir cobertura. A retrospectiva da Sprint 2 também pediu o teste e2e do fluxo principal.

## Requisitos

- **R-08.1** **WHEN** um merge entra na `main` e o CI passa, o sistema **SHALL** publicar as imagens e fazer o deploy no
  Cloud Run sem passo manual.
- **R-08.2** O workflow **SHALL** se autenticar no GCP por Workload Identity Federation, sem chave de conta de serviço
  guardada no GitHub.
- **R-08.3** **IF** a cobertura de linhas de Domain e Application cair abaixo de 80%, **THEN** o CI **SHALL** falhar.
- **R-08.4** O CI **SHALL** rodar o teste e2e com Playwright (cadastro → diagnóstico em duas sessões → perfil) contra o
  compose completo.
- **R-08.5** **WHEN** o deploy termina, o workflow **SHALL** checar o health check da produção e, se falhar, **SHALL**
  voltar o tráfego para a revisão anterior.
