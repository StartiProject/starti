# Sprint 2: diagnóstico (v0.3.0)

**Navegação:** [Visão da sprint](README.md) · [Requisitos](requirements.md) · [Desenho](design.md) · [Tarefas](tasks.md)

- **Épico:** Diagnóstico
- **Timebox:** 2 semanas (~20 h)

## Sprint Goal

A pessoa logada responde a um diagnóstico de cerca de 15 perguntas, no seu ritmo, e vê o próprio perfil de afinidades.
É a entrada da Sprint 3, que cruza esse perfil com as trilhas.

## Fora do escopo desta sprint

- Recomendação de trilhas (Sprint 3) e conversa com a IA para esclarecer respostas (Sprint 4).
- Editor de perguntas na interface: o questionário é curado em arquivo versionado no Git.
- Comparar diagnósticos antigos na interface (o histórico fica guardado, mas só o mais recente aparece).

## Premissa a validar (Product Owner)

O doc de estratégia pede conversas com o público antes de fechar as perguntas. A versão 1 do questionário é uma
hipótese. Como cada resposta guarda a versão do questionário, as conversas podem gerar uma versão 2 sem quebrar os
perfis já feitos.

## User stories e critérios de aceite

### US-07. Começar o diagnóstico

Como pessoa logada, quero começar o diagnóstico sabendo quanto tempo leva e para que serve.

- **QUANDO** abro a área logada sem diagnóstico **ENTÃO** o botão "Fazer meu diagnóstico" está habilitado.
- **QUANDO** clico nele **ENTÃO** vejo uma introdução (número de perguntas, cerca de 5 minutos, para que serve)
  e o botão "Começar".

### US-08. Responder em etapas

Como pessoa respondendo, quero perguntas curtas em etapas, para não cansar.

- As perguntas aparecem em blocos (seu momento, afinidades, situações), com indicador de progresso.
- **QUANDO** tento avançar sem responder uma pergunta obrigatória **ENTÃO** vejo qual falta.
- Posso voltar a um bloco anterior e mudar respostas.
- Funciona bem no celular (o público usa principalmente o celular).

### US-09. Continuar depois

Como pessoa que parou no meio, quero voltar de onde parei.

- As respostas são salvas a cada bloco concluído.
- **QUANDO** volto à área logada com um diagnóstico em andamento **ENTÃO** vejo "Continuar meu diagnóstico" e,
  ao clicar, volto ao primeiro bloco incompleto com as respostas anteriores preenchidas.
- **QUANDO** o mesmo diagnóstico é salvo em duas abas ao mesmo tempo **ENTÃO** a segunda é avisada para recarregar,
  sem apagar respostas da primeira.

### US-10. Ver meu perfil

Como pessoa que concluiu o diagnóstico, quero entender o meu perfil.

- **QUANDO** concluo **ENTÃO** vou para "Meu perfil", com a afinidade em cinco dimensões (lógica, visual, pessoas,
  dados, qualidade), de 0 a 100, e uma explicação curta das duas mais fortes.
- O perfil mostra também o contexto informado (momento atual, horas por semana, experiência).
- Uma mensagem avisa que as trilhas recomendadas chegam na próxima versão.
- A área logada passa a mostrar "Ver meu perfil".

### US-11. Refazer o diagnóstico

- **QUANDO** escolho "Refazer o diagnóstico" no perfil **ENTÃO** começa um diagnóstico novo; o anterior continua
  guardado e o perfil exibido passa a ser o do mais recente concluído.

### US-12. Questionário curado e versionado (curadoria)

Como Product Owner, quero mudar perguntas sem mexer em código e sem estragar perfis antigos.

- O questionário fica num arquivo no repositório, com versão. Cada diagnóstico guarda a versão respondida.
- O CI falha se o arquivo tiver erro: id repetido, opção sem peso, dimensão desconhecida, dimensão que nenhuma
  pergunta alcança.
- Uma versão publicada não muda: ajuste de conteúdo vira versão nova.

### US-13. Aceitar a nova versão dos termos (LGPD)

Como titular dos dados, quero saber que as minhas respostas passam a ser coletadas.

- Os termos ganham a versão `2027-01`, que inclui as respostas do diagnóstico entre os dados coletados.
- **QUANDO** alguém que aceitou uma versão anterior entra na área logada **ENTÃO** vê o que mudou e precisa aceitar
  a nova versão antes de continuar. O aceite fica registrado como na Sprint 1.
- Contas novas já aceitam a versão `2027-01` no cadastro.

### US-14. Medir a conclusão (Product Owner)

Como Product Owner, quero saber quantos começam e quantos concluem o diagnóstico (meta do doc: 60%).

- Começar e concluir um diagnóstico ficam registrados na trilha de auditoria (`diagnostic_started`,
  `diagnostic_completed`), com a versão do questionário.
- Uma consulta documentada no repositório devolve a taxa de conclusão por semana.

## Requisitos não funcionais

- **LGPD:** nenhuma pergunta sobre idade, gênero, renda, saúde ou outro dado sensível. Respostas não vão para log.
- **Desempenho:** salvar um bloco responde em menos de 300 ms local (o questionário fica em memória).
- **Acessibilidade:** navegação por teclado e rótulos em todas as opções.

## Critério de aceite da sprint

Além da [Definition of Done](../../docs/scrum/definition-of-done.md): uma pessoa de fora, no celular, cria a conta,
faz o diagnóstico em duas sessões (para no meio, volta depois) e entende o próprio perfil sem ajuda.
