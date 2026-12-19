-- Taxa de conclusão do diagnóstico por semana de início (US-14). Meta do doc de estratégia: 60%.
-- Cada linha é uma coorte: diagnósticos começados na semana e quantos deles já foram concluídos.
-- Separado por versão do questionário, para comparar a v1 com versões futuras.
-- Rodar: psql "$CONNECTION_STRING" -f docs/metricas/conclusao-diagnostico.sql
select
    date_trunc('week', started_at)::date                                       as semana,
    questionnaire_version                                                      as versao,
    count(*)                                                                   as comecaram,
    count(*) filter (where status = 'completed')                               as concluiram,
    round(100.0 * count(*) filter (where status = 'completed') / count(*), 1)  as taxa_conclusao
from diagnostic_attempts
group by 1, 2
order by 1, 2;
