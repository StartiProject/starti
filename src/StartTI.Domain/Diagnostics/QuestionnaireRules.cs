namespace StartTI.Domain.Diagnostics;

/// <summary>
/// Regras que um questionário precisa cumprir para ser publicado (US-12). Rodam na inicialização da API
/// e nos testes, contra os arquivos reais do repositório.
/// </summary>
public static class QuestionnaireRules
{
    public static IReadOnlyList<string> Validate(Questionnaire questionnaire)
    {
        ArgumentNullException.ThrowIfNull(questionnaire);
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(questionnaire.Version))
            errors.Add("O questionário precisa de uma versão.");
        if (questionnaire.EstimatedMinutes <= 0)
            errors.Add("estimatedMinutes precisa ser positivo.");
        if (questionnaire.Dimensions.Count == 0)
            errors.Add("Declare pelo menos uma dimensão.");
        if (questionnaire.Blocks.Count == 0)
            errors.Add("Declare pelo menos um bloco.");

        Duplicates(questionnaire.Dimensions.Select(d => d.Id), "dimensão", errors);
        Duplicates(questionnaire.Blocks.Select(b => b.Id), "bloco", errors);
        Duplicates(questionnaire.Questions.Select(q => q.Id), "pergunta", errors);

        var dimensions = questionnaire.Dimensions.Select(d => d.Id).ToHashSet(StringComparer.Ordinal);
        var reached = new HashSet<string>(StringComparer.Ordinal);

        foreach (var block in questionnaire.Blocks)
        {
            if (block.Questions.Count == 0)
                errors.Add($"Bloco '{block.Id}' não tem perguntas.");

            foreach (var question in block.Questions)
                ValidateQuestion(question, dimensions, reached, errors);
        }

        foreach (var dimension in dimensions.Where(d => !reached.Contains(d)))
            errors.Add($"Nenhuma pergunta pontua na dimensão '{dimension}'.");

        return errors;
    }

    private static void ValidateQuestion(Question question, HashSet<string> dimensions, HashSet<string> reached, List<string> errors)
    {
        var where = $"Pergunta '{question.Id}'";
        if (string.IsNullOrWhiteSpace(question.Text))
            errors.Add($"{where} não tem texto.");

        void CheckWeights(IReadOnlyDictionary<string, int> weights, string owner)
        {
            foreach (var (dimension, weight) in weights)
            {
                if (!dimensions.Contains(dimension))
                    errors.Add($"{owner} usa a dimensão desconhecida '{dimension}'.");
                else if (weight <= 0)
                    errors.Add($"{owner} tem peso não positivo em '{dimension}'.");
                else
                    reached.Add(dimension);
            }
        }

        switch (question.Type)
        {
            case QuestionType.Scale:
                if (question.Options.Count > 0)
                    errors.Add($"{where} é de escala e não pode ter opções.");
                if (question.Weights.Count == 0)
                    errors.Add($"{where} é de escala e precisa de pesos.");
                CheckWeights(question.Weights, where);
                break;

            case QuestionType.Choice:
                if (question.Options.Count < 2)
                    errors.Add($"{where} precisa de pelo menos duas opções.");
                if (question.Weights.Count > 0)
                    errors.Add($"{where} é de escolha: os pesos ficam nas opções.");
                Duplicates(question.Options.Select(o => o.Id), $"opção em '{question.Id}'", errors);

                var scored = question.Options.Count(o => o.Weights.Count > 0);
                if (question.ContextLabel is null && scored != question.Options.Count)
                    errors.Add($"{where} pontua: toda opção precisa de peso (ou marque a pergunta como contexto).");
                if (question.ContextLabel is not null && scored > 0)
                    errors.Add($"{where} é de contexto e não pode pontuar.");

                foreach (var option in question.Options)
                {
                    if (string.IsNullOrWhiteSpace(option.Text))
                        errors.Add($"{where}, opção '{option.Id}', não tem texto.");
                    CheckWeights(option.Weights, $"{where}, opção '{option.Id}',");
                }
                break;
        }
    }

    private static void Duplicates(IEnumerable<string> ids, string kind, List<string> errors)
    {
        foreach (var id in ids.GroupBy(i => i, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key))
            errors.Add($"Id de {kind} repetido: '{id}'.");
    }
}
