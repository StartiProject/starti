# Sprint 3: app do usuário e base do CMS

**Navegação:** [Visão da sprint](README.md) · [Requisitos](requirements.md) · [Desenho](design.md) · [Tarefas](tasks.md)

- **Épicos:** P03 App do usuário (#29), P05 Conteúdo com IA e revisão no CMS (#31)
- **Timebox:** ~32 h (a sprint passa de 2 para 3 semanas, ver o fim deste arquivo)

## Sprint Goal

A pessoa usuária faz tudo o que fazia na web Angular (cadastro, termos, diagnóstico e perfil) num app React feito em
Expo, que roda no navegador e no celular. O Angular vira a base do CMS: a curadoria entra com um perfil próprio e vê a
fila de revisão, servida pelo serviço Python. O sistema inteiro sobe a partir do repositório da plataforma.

## Fora do escopo desta sprint

- Fontes, rascunhos com IA, revisão e publicação (US-19 a US-22): a fila de revisão chega vazia.
- Publicação nas lojas (App Store e Google Play): o app roda no navegador e no Expo Go.
- Cadastro de curadoria pela interface: o perfil é concedido por configuração (ADR 0016).

## Ordem de execução

O produto nunca fica sem as telas da pessoa usuária: o Angular só perde essas telas depois que o app tem todas.

1. EN-04 → 2. mudanças na API → 3. EN-01, US-15, US-16, US-17 → 4. EN-02 → 5. EN-03 → 6. US-18.

## User stories e critérios de aceite

### US-15. Criar conta e entrar pelo app (#34)

- **QUANDO** a pessoa se cadastra pelo app **ENTÃO** as regras são as mesmas da Sprint 1: nome, e-mail, senha com
  letras e números, aceite dos termos e confirmação de 18 anos ou mais. Os erros aparecem no campo.
- **QUANDO** entra com e-mail e senha corretos **ENTÃO** vai para a área logada. Com dados errados, vê uma mensagem
  que não revela se o e-mail existe.
- **QUANDO** o app no celular é fechado e aberto de novo **ENTÃO** a pessoa continua logada até a sessão expirar
  (ADR 0015). No navegador, vale o cookie da Sprint 1.
- **QUANDO** a pessoa tem termos pendentes **ENTÃO** vê o que mudou e precisa aceitar antes de continuar (US-13).
- **QUANDO** toca em "Sair" **ENTÃO** a sessão é revogada na API e o token sai do aparelho.

### US-16. Fazer o diagnóstico pelo app (#35)

- **QUANDO** a pessoa começa **ENTÃO** vê a introdução e responde bloco a bloco, com o progresso visível.
- **QUANDO** avança de bloco **ENTÃO** as respostas são salvas na API; ao voltar outro dia, retoma no primeiro bloco
  incompleto.
- **QUANDO** falta resposta num bloco **ENTÃO** o app aponta a pergunta e não avança.
- **QUANDO** o diagnóstico foi alterado em outra aba ou aparelho (`409`) **ENTÃO** o app avisa e recarrega.

### US-17. Ver o meu perfil no app (#36)

- **QUANDO** o diagnóstico está concluído **ENTÃO** o app mostra as afinidades com o valor em texto ("N de 100"),
  o ponto mais forte e o contexto, e permite refazer.
- **QUANDO** não há diagnóstico concluído **ENTÃO** a área logada mostra o botão do estado certo (começar ou continuar).

### US-18. Entrar no CMS como curadoria (#37)

- **QUANDO** uma conta sem o perfil de curadoria entra no CMS **ENTÃO** o acesso é negado com uma mensagem clara,
  e a sessão é encerrada.
- **QUANDO** a curadoria entra **ENTÃO** vê a fila de revisão, que vem do serviço Python e começa vazia.
- **QUANDO** o serviço Python recebe uma chamada sem token válido ou sem o perfil de curadoria **ENTÃO** responde
  `401` ou `403`.

## Itens técnicos

- **EN-04 (#53).** O `starti` fica só com specs, ADRs, Scrum, mapa dos fluxos e o compose do sistema.
- **EN-01 (#50).** Repositório `starti-app` na organização, com lint, testes, CI e imagem web.
- **EN-02 (#51).** O `starti-web` vira o CMS: sai o que é da pessoa usuária e ficam autenticação e infraestrutura.
- **EN-03 (#52).** Banco (PostgreSQL + pgvector, migrations) e validação do token no `starti-cms-api`.

## Critério de aceite da sprint

No compose da plataforma: uma conta nova faz cadastro, diagnóstico em duas sessões e vê o perfil pelo app web, num
viewport de celular; uma conta de curadoria entra no CMS e vê a fila vazia; uma conta comum é barrada no CMS.
O app também é aberto no Expo Go, ou num build nativo, quando houver como testar (registrado na review).

## Timebox

As ~32 h passam das ~20 h de uma sprint de 2 semanas no ritmo de ~10 h por semana. O marco foi estendido para
3 semanas, até 17/01/2027.
