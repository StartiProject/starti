# ADR 0015: Token de renovação no app nativo

- **Status:** aceito
- **Data:** 2026-12-21
- **Complementa:** ADR 0005

## Contexto

O ADR 0005 guarda o token de renovação num cookie `HttpOnly`. No navegador isso protege contra XSS e CSRF, mas no
app nativo (iOS e Android) não há um navegador cuidando do cookie, e a sessão precisa sobreviver ao app fechado.

## Decisão

- O app nativo envia `X-StartTI-Client: native` nas chamadas de autenticação.
- Com esse cabeçalho, `login` e `refresh` devolvem o `refreshToken` no corpo e não gravam cookie; `refresh` e
  `logout` aceitam o token no corpo.
- O app guarda o token no `expo-secure-store` (Keychain e Keystore). O token de acesso fica só em memória.
- Rotação, família e detecção de reuso continuam iguais.
- No navegador, o app web usa o fluxo do cookie, como antes.

## Alternativas consideradas

- **Cookie também no nativo:** depende do comportamento de cada plataforma e não sobrevive bem ao app fechado.
- **Token longo sem renovação:** impossível de revogar sem consultar o banco em toda requisição.

## Consequências

- O cabeçalho não dá privilégio nenhum: só muda onde o token de renovação viaja.
- Um XSS no app web não alcança o token, porque o app web não usa esse modo.
