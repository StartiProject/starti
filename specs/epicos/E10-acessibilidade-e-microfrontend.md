# E10. Acessibilidade (WCAG) e microfrontend

**Prioridade:** baixa · **Sprint:** 8 · **Estimativa:** 6 h

## Acessibilidade

O público inclui quem está começando, muitas vezes no celular. O projeto já usa Angular Material, rótulos, valores em
texto no perfil e alvos de toque de 48 px. Falta medir.

- **R-10.1** O CI **SHALL** rodar o axe nas telas principais (cadastro, diagnóstico, perfil) e **SHALL** falhar com
  violação WCAG 2.2 AA.
- **R-10.2** **WHEN** alguém usa só o teclado, o sistema **SHALL** permitir fazer o diagnóstico inteiro, com foco visível.
- **R-10.3** **WHEN** a etapa do diagnóstico muda, o sistema **SHALL** levar o foco ao título da etapa e anunciá-lo ao
  leitor de tela.

## Microfrontend

Fica para o painel institucional (B2B), que é outro público, com outro ciclo de deploy. Esse é o caso real para
microfrontend; antes dele, dividir o front de um time só seria over-engineering. A experiência com microfrontend em Angular
vem da carreira e é citada no README.
