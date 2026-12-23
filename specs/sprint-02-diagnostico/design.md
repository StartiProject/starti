# Sprint 2: design

**Navegação:** [Visão da sprint](README.md) · [Requisitos](requirements.md) · [Desenho](design.md) · [Tarefas](tasks.md)

## Decisões (cada uma vira um ADR)

| ADR | Decisão | Alternativa descartada | Por quê |
|---|---|---|---|
| 0010 | **Conteúdo curado como código:** o questionário é um arquivo YAML em `content/`, versionado no Git, lido pela API na inicialização e validado por testes no CI | Tabelas no banco com painel de edição | O doc de estratégia manda a curadoria começar em arquivo versionado. Revisão por PR, histórico e rollback de graça. As trilhas da Sprint 3 seguem o mesmo modelo. YAML porque será editado à mão (YamlDotNet, MIT). |
| 0011 | **Respostas e perfil em `jsonb`, com concorrência otimista (`xmin`)** | Uma linha por resposta | O formato das perguntas muda por versão; o diagnóstico é lido e gravado inteiro. O `xmin` do Postgres detecta duas abas salvando ao mesmo tempo sem coluna extra (US-09). |
| 0012 | **Estado do diagnóstico no front com NgRx SignalStore** (`@ngrx/signals`, MIT) | Serviço com signals soltos | O assistente tem estado de verdade (bloco atual, respostas, salvando, erro, conflito). O SignalStore organiza estado, computeds e métodos com testes simples, e é o padrão de mercado em Angular com signals. |

Também muda: o build Docker da API passa a usar a **raiz do repositório** como contexto (`content/` entra na imagem).
Com isso o `.editorconfig` volta a ser um só, na raiz, e o problema da retro da Sprint 1 some na origem.

## Questionário v1 (`content/diagnostico/v1.yaml`)

```yaml
version: diagnostico-v1
estimatedMinutes: 5
dimensions:
  - id: logica     # nome, descrição curta exibida no perfil
  - id: visual
  - id: pessoas
  - id: dados
  - id: qualidade
blocks:
  - id: momento
    title: Seu momento
    questions:
      - id: situacao
        type: choice          # contexto: não pontua
        options: [...]
  - id: afinidades
    questions:
      - id: logica-quebra-cabeca
        type: scale            # 1 (discordo) a 5 (concordo)
        weights: { logica: 1 } # nota × peso
```

Rascunho das perguntas (o PO revisa o texto no PR da tarefa T2):

| Bloco | Pergunta | Tipo | Pontua em |
|---|---|---|---|
| Seu momento | Qual é o seu momento hoje? (estudando, trabalhando em outra área, procurando trabalho, outro) | escolha | contexto |
| | Quantas horas por semana você consegue estudar? (até 3, 4 a 7, 8 a 14, 15 ou mais) | escolha | contexto |
| | Qual é a sua experiência com tecnologia? (nenhuma, cursos soltos, projetos pequenos, já trabalhei perto da área) | escolha | contexto |
| | O que você mais quer agora? (primeiro emprego na área, mudar de carreira, descobrir se combina comigo, crescer onde estou) | escolha | contexto |
| Afinidades | Gosto de resolver quebra-cabeças e problemas de lógica | escala | lógica |
| | Reparo em cores, espaçamento e no visual das coisas | escala | visual |
| | Quando algo dá errado, gosto de testar até achar a causa | escala | qualidade, lógica |
| | Gosto de explicar coisas e ajudar pessoas a resolver problemas | escala | pessoas |
| | Gosto de planilhas, números e de descobrir padrões | escala | dados |
| | Fico satisfeito quando deixo algo organizado e sem erros | escala | qualidade |
| | Prefiro ver o resultado do meu trabalho rápido, na tela | escala | visual |
| | Gosto de entender como as partes de um sistema se conectam | escala | lógica, dados |
| Situações | Num trabalho em grupo, você costuma… (conferir e organizar; montar a apresentação; fazer as contas; alinhar o time) | escolha | qualidade, visual, dados, pessoas |
| | Um app trava no seu celular. Você… (tenta descobrir a causa; pensa como ele poderia ser mais simples; procura ajuda e explica o problema; anota quando acontece para ver um padrão) | escolha | lógica, visual, pessoas, dados |
| | Qual tarefa parece mais interessante? (criar uma tela fácil de usar; descobrir num relatório por que as vendas caíram; achar falhas antes de um sistema ir ao ar; ajudar alguém com um problema técnico; automatizar uma tarefa repetitiva) | escolha | visual, dados, qualidade, pessoas, lógica |

**Pontuação:** para cada dimensão, soma de (resposta × peso) dividida pelo máximo possível naquela dimensão, de 0 a 100.
O cálculo é uma função pura no domínio (`ProfileCalculator`), testada com respostas fixas. As cinco dimensões preparam
a Sprint 3 (ex.: visual + lógica → front-end; qualidade → QA; dados → dados; pessoas → suporte).

## Modelo de dados

```
diagnostic_attempts
───────────────────
id                     uuid PK
user_id                uuid FK users
questionnaire_version  varchar(40)        (ex.: diagnostico-v1)
status                 varchar(20)        in_progress | completed
answers                jsonb              { "situacao": "trabalhando", "logica-quebra-cabeca": 4, ... }
profile                jsonb null         { "scores": { "logica": 80, ... }, "context": { ... } }
started_at             timestamptz
completed_at           timestamptz null
created_at/updated_at  timestamptz
xmin                   (coluna de sistema do Postgres, token de concorrência)
índice: (user_id, status); no máximo um in_progress por usuário (índice único parcial)
```

Regras do agregado `DiagnosticAttempt`: só aceita respostas enquanto está em andamento; só conclui com todas as
perguntas obrigatórias respondidas e valores válidos para a versão; ao concluir, grava o perfil e fica somente leitura.

## API

| Método e rota | Faz | Respostas |
|---|---|---|
| `GET /api/diagnostic/questionnaire` | Versão atual do questionário (sem os pesos) | 200 |
| `POST /api/diagnostic/attempts` | Começa um diagnóstico ou devolve o que está em andamento | 201 / 200 |
| `GET /api/diagnostic/attempts/current` | Diagnóstico em andamento, com respostas | 200 / 404 |
| `PUT /api/diagnostic/attempts/{id}/answers` | Salva as respostas de um bloco (merge) | 200 / 400 / 409 (conflito) |
| `POST /api/diagnostic/attempts/{id}/complete` | Valida, calcula e grava o perfil | 200 / 400 (faltam respostas) |
| `GET /api/profile` | Perfil do diagnóstico concluído mais recente | 200 / 404 |
| `GET /api/me` | Passa a incluir `pendingTermsVersion` (null quando em dia) | 200 |
| `POST /api/me/consents` | Aceita a versão atual dos termos e devolve o usuário atualizado | 200 / 400 |

Todas exigem login. Um usuário nunca lê nem altera o diagnóstico de outro (404, para não revelar que existe).
Os pesos ficam só na API: o front não precisa deles, e expô-los ensinaria a "acertar" o perfil.

## Código

```
content/diagnostico/v1.yaml
api/src/StartTI.Domain/Diagnostics/      DiagnosticAttempt, Questionnaire (modelo), ProfileCalculator, Profile
api/src/StartTI.Application/Diagnostics/ StartDiagnostic, SaveAnswers, CompleteDiagnostic, GetCurrentDiagnostic,
                                         GetQuestionnaire, GetProfile; IQuestionnaireCatalog (porta)
api/src/StartTI.Application/Users/       AcceptTerms; GetCurrentUser passa a informar termos pendentes
api/src/StartTI.Infrastructure/Content/  YamlQuestionnaireCatalog (carrega e valida na inicialização)
api/src/StartTI.Persistence/             configuração, migration AddDiagnostics
docs/metricas/conclusao-diagnostico.sql  taxa de conclusão por semana (US-14)
```

## Front (Angular)

```
core/diagnostic/  diagnostic.store.ts (SignalStore), diagnostic.api.ts, modelos
pages/diagnostic/ introdução + stepper do Angular Material (um passo por bloco) + revisão
pages/profile/    barras das cinco dimensões, explicação das duas maiores, contexto, "Refazer"
pages/terms-update/ o que mudou + aceite (US-13)
core/auth/        termsGuard: área logada exige termos em dia
pages/start/      botão conforme o estado: começar, continuar ou ver perfil
```

- Perguntas `scale` como 5 botões de opção com rótulos nas pontas; `choice` como lista de opções. Tudo gerado a
  partir do questionário vindo da API (formulário dinâmico), sem pergunta fixa no código.
- Ao avançar um bloco, o store salva; em `409`, mostra "Este diagnóstico foi alterado em outra aba" e recarrega.
- O perfil usa barras simples em CSS (sem biblioteca de gráficos), com o valor em texto para leitores de tela.

## Testes

| Nível | Cobre |
|---|---|
| Unidade (xUnit) | `ProfileCalculator` (casos fixos, máximos e mínimos), regras do `DiagnosticAttempt`, validação do YAML (inclusive o arquivo real do repositório) |
| Integração (Testcontainers) | fluxo começar → salvar → retomar → concluir → perfil; conflito `409`; outro usuário recebe 404; termos pendentes e aceite; eventos de auditoria; a consulta de métrica devolve a taxa certa |
| Front (Vitest) | store (salvar, conflito, retomar), validação por bloco, perfil, guard de termos |

## Riscos

- **Perguntas sem validação com o público:** mitigado pela versão no arquivo e por US-12 (ver premissa nos requisitos).
- **Mudança do contexto do build Docker:** CI e compose mudam juntos na mesma tarefa, com o build das imagens na DoD.
- **Escopo:** US-13 (novo aceite) é obrigação da LGPD, não melhoria; se a sprint apertar, US-11 (refazer) é a primeira a sair.
