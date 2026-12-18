# ADR 0003: Front e API no mesmo domínio

- **Status:** aceito
- **Data:** 2026-12-18

## Contexto

O protótipo anterior tinha o IP da API fixo no código do front e CORS liberado para qualquer origem.

## Decisão

O front sempre chama URLs relativas (`/api/...`). Em desenvolvimento, o `proxy.conf.json` do `ng serve` encaminha
para a API. No Docker, o nginx que serve o front faz o mesmo papel. O CORS da API só libera as origens listadas
em `Cors:AllowedOrigins` (vazio por padrão).

## Consequências

- O build do front é o mesmo em qualquer ambiente: não há URL de API embutida.
- Sem CORS em produção, há uma classe inteira de configuração e de falhas a menos.
- Se a API for hospedada num domínio separado (por exemplo, num free tier), a origem do front entra em `Cors:AllowedOrigins`.
