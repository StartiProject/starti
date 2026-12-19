using StartTI.Domain.Common;

namespace StartTI.Domain.Users;

/// <summary>Registro de aceite de uma versão dos termos de uso e da política de privacidade (LGPD).</summary>
public sealed class Consent : Entity
{
    private Consent() { }

    internal Consent(Guid userId, string termsVersion, DateTimeOffset acceptedAt)
    {
        UserId = userId;
        TermsVersion = termsVersion;
        AcceptedAt = acceptedAt;
    }

    public const int TermsVersionMaxLength = 20;

    public Guid UserId { get; private set; }

    public string TermsVersion { get; private set; } = string.Empty;

    public DateTimeOffset AcceptedAt { get; private set; }
}
