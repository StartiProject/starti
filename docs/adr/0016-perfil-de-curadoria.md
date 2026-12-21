# ADR 0016: Perfil de curadoria e token aceito pelo serviço Python

- **Status:** aceito
- **Data:** 2026-12-21

## Contexto

O CMS precisa saber quem é da curadoria, e o serviço Python precisa confiar em quem chama sem ter um segundo
cadastro de usuários.

## Decisão

- `users.role` com `member` (padrão) ou `curator`. O JWT leva a claim `role` e `/api/me` devolve o campo.
- O perfil é concedido por configuração (`Curatorship:Emails`): na inicialização, a API promove as contas com esses
  e-mails e registra `role_granted` na auditoria; um cadastro com e-mail da lista já nasce curadoria.
- O serviço Python valida o mesmo JWT (HS256, mesma chave, emissor e audiência `startti`) e exige `role = curator`.

## Alternativas consideradas

- **Tela de administração de perfis:** desnecessária enquanto a curadoria for uma ou duas pessoas.
- **Chave assimétrica com JWKS:** é o melhor desenho a longo prazo, porque o serviço Python só precisaria da chave
  pública. Fica para quando houver um terceiro serviço validando tokens ou o deploy no GCP (E03).

## Consequências

- Quem tem a chave compartilhada consegue emitir tokens. Ela vem de segredo, nunca do repositório.
- Tirar um e-mail da lista não rebaixa a conta: isso é feito no banco, até existir a tela.
