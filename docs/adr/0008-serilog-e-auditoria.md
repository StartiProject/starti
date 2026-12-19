# ADR 0008: Serilog para operação e tabela de auditoria para o negócio

- **Status:** aceito
- **Data:** 2026-12-19

## Decisão

- **Logs** com Serilog, estruturados: texto legível em Development e JSON compacto nos outros ambientes.
  Um enricher (`SensitiveDataEnricher`) remove propriedades com senha, token, segredo, cookie ou autorização
  e mascara e-mails (`a***@example.com`). `Email.ToString()` também devolve a forma mascarada.
- **Auditoria** na tabela `audit_events`: cadastro, aceite dos termos (com a versão), login com sucesso e com falha,
  logout e reuso de token. Os detalhes ficam em `jsonb`.

## Alternativas consideradas

- **Só `ILogger` padrão:** sem enrichers e com menos controle do formato.
- **Auditoria só em log:** log é efêmero e para operar. O aceite dos termos é registro exigido pela LGPD e precisa
  ser permanente e consultável.

## Consequências

- Os logs podem ir para Seq ou outro coletor depois, só por configuração.
- A tabela de auditoria cresce com o uso; retenção entra no backlog quando houver usuários reais.
