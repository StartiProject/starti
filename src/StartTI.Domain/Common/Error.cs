namespace StartTI.Domain.Common;

public enum ErrorType
{
    Validation,
    Conflict,
    Unauthorized,
    NotFound,
}

/// <summary>Erro de negócio esperado. Fluxos previstos (e-mail repetido, senha errada) não usam exceção.</summary>
public sealed record Error(string Code, string Message, ErrorType Type)
{
    /// <summary>Erros por campo, só para <see cref="ErrorType.Validation"/>.</summary>
    public IReadOnlyDictionary<string, string[]> Fields { get; init; } = new Dictionary<string, string[]>();

    public static Error Validation(string field, string message) =>
        new("validation", message, ErrorType.Validation) { Fields = new Dictionary<string, string[]> { [field] = [message] } };

    public static Error Validation(IReadOnlyDictionary<string, string[]> fields) =>
        new("validation", "Um ou mais campos são inválidos.", ErrorType.Validation) { Fields = fields };
}
