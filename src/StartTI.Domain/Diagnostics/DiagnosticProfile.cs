namespace StartTI.Domain.Diagnostics;

/// <summary>Uma resposta de contexto como aparece no perfil (ex.: "Horas por semana" → "De 4 a 7 horas").</summary>
public sealed record ProfileContextItem(string Label, string Value);

/// <summary>
/// Perfil calculado ao concluir o diagnóstico: afinidade de 0 a 100 por dimensão e o contexto informado.
/// Guarda os textos como foram respondidos, para o perfil não mudar se o questionário ganhar outra versão.
/// </summary>
public sealed record DiagnosticProfile(IReadOnlyDictionary<string, int> Scores, IReadOnlyList<ProfileContextItem> Context);

/// <summary>
/// Cálculo do perfil (função pura). Em escala, 1 vale 0 e 5 vale o peso inteiro; em escolha, vale o peso da opção.
/// Cada dimensão é dividida pelo máximo que o questionário permite nela, então fica entre 0 e 100.
/// </summary>
public static class ProfileCalculator
{
    public static DiagnosticProfile Calculate(Questionnaire questionnaire, IReadOnlyDictionary<string, DiagnosticAnswer> answers)
    {
        ArgumentNullException.ThrowIfNull(questionnaire);
        ArgumentNullException.ThrowIfNull(answers);

        var earned = questionnaire.Dimensions.ToDictionary(d => d.Id, _ => 0d, StringComparer.Ordinal);
        var maximum = questionnaire.Dimensions.ToDictionary(d => d.Id, _ => 0d, StringComparer.Ordinal);
        var context = new List<ProfileContextItem>();

        foreach (var question in questionnaire.Questions)
        {
            answers.TryGetValue(question.Id, out var answer);

            if (question.Type == QuestionType.Scale)
            {
                var fraction = answer?.Scale is { } value
                    ? (value - Question.ScaleMin) / (double)(Question.ScaleMax - Question.ScaleMin)
                    : 0;
                foreach (var (dimension, weight) in question.Weights)
                {
                    maximum[dimension] += weight;
                    earned[dimension] += fraction * weight;
                }
                continue;
            }

            var chosen = question.Options.FirstOrDefault(o => o.Id == answer?.OptionId);
            if (question.ContextLabel is not null)
            {
                if (chosen is not null)
                    context.Add(new ProfileContextItem(question.ContextLabel, chosen.Text));
                continue;
            }

            foreach (var dimension in questionnaire.Dimensions.Select(d => d.Id))
                maximum[dimension] += question.Options.Max(o => o.Weights.GetValueOrDefault(dimension));
            foreach (var (dimension, weight) in chosen?.Weights ?? new Dictionary<string, int>())
                earned[dimension] += weight;
        }

        var scores = questionnaire.Dimensions.ToDictionary(
            d => d.Id,
            d => maximum[d.Id] == 0 ? 0 : (int)Math.Round(100 * earned[d.Id] / maximum[d.Id], MidpointRounding.AwayFromZero),
            StringComparer.Ordinal);

        return new DiagnosticProfile(scores, context);
    }
}
