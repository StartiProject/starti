# E02. Arquitetura orientada a eventos + CQRS com modelos de leitura

**Prioridade:** alta · **Sprint:** 6 · **Estimativa:** 10 h

## Necessidade no produto

O CQRS de comandos e consultas já existe (mediador próprio, ADR 0006). O que falta é separar o **modelo de leitura**.
Com o plano de 30 dias, o painel de progresso junta trilha escolhida, check-ins, semanas concluídas e o perfil.
Montar isso a cada acesso com joins é caro e mistura regras. Com eventos (`CheckinRegistrado`, `TrilhaConcluida`,
`PerfilAtualizado`), um projetor mantém uma tabela pronta para a tela.

## O que se aprende

Modelo de leitura (projeção), consistência eventual, reconstrução de projeção, eventos de domínio e de integração.

## Requisitos

- **R-02.1** **WHEN** a pessoa registra um check-in ou conclui uma etapa do plano, o sistema **SHALL** publicar o evento
  correspondente pela outbox (R-01.1).
- **R-02.2** **WHEN** o projetor recebe `CheckinRegistrado`, `TrilhaConcluida` ou `PerfilAtualizado`, o sistema **SHALL**
  atualizar a projeção `painel_progresso` da pessoa.
- **R-02.3** **WHEN** a pessoa abre o painel, o sistema **SHALL** responder lendo só a projeção, sem consultar as tabelas
  de escrita.
- **R-02.4** **WHEN** a projeção ainda não reflete a última ação da pessoa, a tela **SHALL** mostrar a data da última
  atualização e se atualizar sozinha quando a projeção mudar.
- **R-02.5** **WHEN** um administrador roda a reconstrução, o sistema **SHALL** recriar a projeção a partir das tabelas de
  escrita, com o mesmo resultado.
- **R-02.6** **WHEN** uma recomendação de trilhas depende do perfil e o perfil muda (refazer o diagnóstico), o sistema
  **SHALL** recalcular a recomendação a partir do evento (`PerfilAtualizado`).

## Fora de escopo

Event sourcing (o estado continua nas tabelas; eventos são notificação). Ranking entre pessoas: o produto não compara
pessoas, e comparar seria um risco de LGPD sem ganho para quem usa.
