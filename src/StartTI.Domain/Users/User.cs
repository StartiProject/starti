using StartTI.Domain.Common;

namespace StartTI.Domain.Users;

public sealed class User : Entity
{
    public const int NameMaxLength = 100;

    private readonly List<Consent> consents = [];

    private User() { }

    private User(string name, Email email, string passwordHash)
    {
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
    }

    public string Name { get; private set; } = string.Empty;

    public Email Email { get; private set; } = null!;

    public string PasswordHash { get; private set; } = string.Empty;

    public IReadOnlyCollection<Consent> Consents => consents;

    public string FirstName => Name.Split(' ', 2)[0];

    /// <summary>Cria a conta já com o aceite dos termos. A senha chega aqui já transformada em hash.</summary>
    public static Result<User> Register(string? name, Email email, string passwordHash, string termsVersion, DateTimeOffset now)
    {
        var trimmedName = NormalizeName(name);
        if (trimmedName.Length is 0 or > NameMaxLength)
            return Error.Validation("name", $"Informe o seu nome (até {NameMaxLength} caracteres).");

        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
        ArgumentException.ThrowIfNullOrWhiteSpace(termsVersion);

        var user = new User(trimmedName, email, passwordHash);
        user.consents.Add(new Consent(user.Id, termsVersion, now));
        return user;
    }

    /// <summary>Troca o hash quando o algoritmo evolui (rehash transparente no login).</summary>
    public void UpgradePasswordHash(string newHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newHash);
        PasswordHash = newHash;
    }

    private static string NormalizeName(string? name) =>
        string.Join(' ', (name ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
}
