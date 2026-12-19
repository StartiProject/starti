# ADR 0005: JWT curto no corpo e token de renovação em cookie HttpOnly

- **Status:** aceito
- **Data:** 2026-12-19

## Decisão

- O login devolve um **token de acesso JWT de 15 minutos** no corpo da resposta. O front guarda só em memória
  (nunca em `localStorage`) e envia no cabeçalho `Authorization: Bearer`.
- O **token de renovação** vai no cookie `startti_refresh`: `HttpOnly`, `Secure`, `SameSite=Strict`, `Path=/api/auth`, 7 dias.
- Cada renovação **troca** o token (rotação). O banco guarda só o SHA-256. Os tokens de uma mesma sessão formam uma família:
  se um token já trocado aparecer de novo, alguém tem uma cópia, e a família inteira é revogada (detecção de reuso).
- Assinatura HS256 com chave de no mínimo 32 bytes, vinda de variável de ambiente ou `user-secrets`.
  Em Development, sem chave configurada, a API gera uma aleatória a cada execução.

## Alternativas consideradas

- **Só cookie de sessão:** mais simples, mas o JWT continua útil para um futuro app nativo e para o servidor MCP.
- **JWT longo no `localStorage`:** exposto a XSS e impossível de revogar.

## Consequências

- Front e API no mesmo domínio (ADR 0003) permitem `SameSite=Strict`, que já protege contra CSRF.
- Recarregar a página perde o token de acesso; o front chama `/api/auth/refresh` ao iniciar para recuperar a sessão.
- Um token revogado por logout ou por reuso não gera novo alerta: só o token trocado e reapresentado conta como reuso.
