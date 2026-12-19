using System.Net.Mail;
using StartTI.Domain.Common;

namespace StartTI.Domain.Users;

/// <summary>E-mail normalizado (minúsculas, sem espaços nas pontas) e com formato válido.</summary>
public sealed record Email
{
    public const int MaxLength = 254;

    private Email(string value) => Value = value;

    public string Value { get; }

    public static Result<Email> Create(string? input)
    {
        var normalized = input?.Trim().ToLowerInvariant() ?? string.Empty;

        if (normalized.Length is 0 or > MaxLength || !IsValidFormat(normalized))
            return Error.Validation("email", "Informe um e-mail válido.");

        return new Email(normalized);
    }

    /// <summary>Reconstrói a partir do banco, onde o valor já foi validado.</summary>
    public static Email FromTrusted(string value) => new(value);

    /// <summary>E-mail mascarado para logs: a***@example.com.</summary>
    public string Masked()
    {
        var at = Value.IndexOf('@', StringComparison.Ordinal);
        return at <= 0 ? "***" : $"{Value[0]}***{Value[at..]}";
    }

    public override string ToString() => Masked();

    private static bool IsValidFormat(string value)
    {
        if (!MailAddress.TryCreate(value, out var address) || address.Address != value)
            return false;

        var domain = value[(value.IndexOf('@', StringComparison.Ordinal) + 1)..];
        return domain.Contains('.', StringComparison.Ordinal) && !domain.EndsWith('.') && !domain.StartsWith('.');
    }
}
