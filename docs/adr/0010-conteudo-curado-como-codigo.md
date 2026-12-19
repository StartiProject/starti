# ADR 0010: Conteúdo curado como código

- **Status:** aceito
- **Data:** 2026-12-19

## Decisão

O conteúdo que o produto cura (questionário do diagnóstico agora; trilhas e conteúdos na Sprint 3) fica em arquivos
YAML na pasta `content/` do repositório. A API carrega os arquivos na inicialização, valida e mantém em memória.

- Cada arquivo tem uma **versão** no nome e no conteúdo (`diagnostico-v1`). O que é gravado no banco guarda a versão
  usada, então dados antigos continuam legíveis.
- **Uma versão publicada não muda.** Ajuste de texto ou de peso vira um arquivo novo (`v2`), e a configuração aponta
  qual é a atual.
- **Validação em teste:** ids únicos, opções com valores válidos, pesos só em dimensões declaradas e toda dimensão
  alcançável. O CI roda a validação contra os arquivos reais do repositório, e a API não sobe com arquivo inválido.
- Leitura com YamlDotNet (MIT).

## Alternativas consideradas

- **Tabelas no banco com painel de edição:** o doc de estratégia deixa o painel administrativo fora do MVP.
- **JSON:** sem dependência nova, mas ruim de editar à mão (sem comentários, aspas em tudo).

## Consequências

- Mudar o conteúdo é um PR revisável, com histórico e rollback, sem deploy de banco.
- O build Docker da API passa a usar a raiz do repositório como contexto, para a imagem levar a pasta `content/`.
