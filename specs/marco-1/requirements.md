# Marco 1: cadastro e login (v0.2.0)

## Objetivo

Uma pessoa cria a conta, aceita os termos, entra e sai do StartTI com segurança. É a base para salvar o
diagnóstico (Marco 2) no perfil de alguém.

## Fora do escopo deste marco

- Login com Google (vai para o backlog do Marco 1.x).
- Recuperação de senha por e-mail e confirmação de e-mail (precisam de um serviço de envio; ficam para depois do MVP).
- Edição de perfil e exclusão de conta pela interface (a exclusão entra antes do beta, por causa da LGPD).

## Histórias e critérios de aceite

### H1. Criar conta

Como pessoa interessada em tecnologia, quero criar uma conta com nome, e-mail e senha para guardar meu progresso.

- **QUANDO** envio nome, e-mail, senha, confirmação de idade (18+) e aceite dos termos válidos
  **ENTÃO** a conta é criada, já entro logado e vou para a área logada.
- **QUANDO** o e-mail já está cadastrado **ENTÃO** vejo "Não foi possível criar a conta com esses dados"
  (mensagem genérica, que não confirma se o e-mail existe).
- **QUANDO** a senha tem menos de 8 caracteres, ou não tem letra e número **ENTÃO** vejo o motivo no próprio campo.
- **QUANDO** não confirmo ter 18 anos ou mais, ou não aceito os termos **ENTÃO** não consigo enviar o formulário.
- O e-mail é guardado em minúsculas e sem espaços nas pontas. A senha nunca é guardada em texto: só o hash.

### H2. Consentimento (LGPD)

Como titular dos dados, quero saber com o que estou concordando e ter isso registrado.

- O formulário mostra um resumo dos termos e da política de privacidade, com link para o texto completo.
- **QUANDO** a conta é criada **ENTÃO** fica registrado qual versão dos termos aceitei e quando.
- Só são coletados nome, e-mail e senha. Não é pedida data de nascimento: só a declaração de ter 18 anos ou mais.

### H3. Entrar

Como pessoa cadastrada, quero entrar com e-mail e senha.

- **QUANDO** e-mail e senha estão corretos **ENTÃO** entro e vou para a área logada.
- **QUANDO** e-mail ou senha estão errados **ENTÃO** vejo "E-mail ou senha incorretos" (sem dizer qual dos dois).
- **QUANDO** há mais de 5 tentativas de login em 1 minuto a partir do mesmo endereço **ENTÃO** as próximas são
  recusadas com "Muitas tentativas, aguarde um minuto".

### H4. Continuar logado e sair

- **QUANDO** recarrego a página ou volto no dia seguinte (até 7 dias) **ENTÃO** continuo logado, sem digitar a senha.
- **QUANDO** clico em "Sair" **ENTÃO** a sessão é encerrada neste navegador e preciso entrar de novo.
- **QUANDO** tento abrir a área logada sem estar logado **ENTÃO** sou levado para a tela de entrar e,
  depois de entrar, volto para onde queria ir.

### H5. Área logada

- **QUANDO** estou logado **ENTÃO** vejo "Olá, {primeiro nome}" no cabeçalho e um botão "Sair".
- A área logada mostra o próximo passo ("Fazer meu diagnóstico"), que fica desabilitado até o Marco 2.

### H6. Trilha de auditoria

Como responsável pelo produto, quero saber o que aconteceu com cada conta, sem expor dados pessoais nos logs.

- Ficam registrados em banco: conta criada, termos aceitos, login com sucesso, login recusado, logout.
- Cada registro tem tipo do evento, data, id do usuário (quando houver) e detalhes não sensíveis.
- Os logs da aplicação são estruturados e não contêm senha, token nem e-mail completo (o e-mail aparece mascarado: `d***@gmail.com`).

## Requisitos não funcionais

- **Segurança:** senha com hash adaptativo; token de acesso de vida curta; token de renovação em cookie
  `HttpOnly` + `Secure` + `SameSite=Strict`, trocado a cada uso e revogável.
- **Testes:** regras de negócio com testes de unidade; endpoints com testes de integração contra um Postgres real
  (Testcontainers); telas e serviços do front com Vitest.
- **CI verde** e versão 0.2.0 em `VERSION`, `api/Directory.Build.props` e `web/package.json`.

## Critério de pronto

Uma pessoa de fora cria a conta, sai, entra de novo, recarrega a página e continua logada, sem ajuda.
