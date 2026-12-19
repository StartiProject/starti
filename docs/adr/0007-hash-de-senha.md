# ADR 0007: Hash de senha com PasswordHasher<T>

- **Status:** aceito
- **Data:** 2026-12-19

## Decisão

Senhas usam o `PasswordHasher<T>` de `Microsoft.Extensions.Identity.Core` (PBKDF2 com HMAC-SHA512, formato versionado),
atrás da porta `IPasswordHasher` da Application. Quando o resultado é `SuccessRehashNeeded`, o login atualiza o hash.
E-mail desconhecido também passa por uma verificação de hash fictício, para o tempo de resposta não revelar quem tem conta.

## Alternativas consideradas

- **BCrypt/Argon2 por biblioteca de terceiros:** bons algoritmos, mas sem o rehash automático e com mais uma dependência.
- **ASP.NET Core Identity completo:** traria tabelas, telas e fluxos que o MVP não usa.

## Consequências

- Só o pacote de hash do Identity entra no projeto; usuários e tokens são do nosso domínio.
