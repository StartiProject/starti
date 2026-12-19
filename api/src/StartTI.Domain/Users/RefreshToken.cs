using StartTI.Domain.Common;

namespace StartTI.Domain.Users;

/// <summary>
/// Token de renovação de sessão. Só o hash é guardado. Cada uso troca o token por outro da mesma família;
/// se um token já trocado aparecer de novo, alguém o copiou, e a família inteira deve ser revogada.
/// </summary>
public sealed class RefreshToken : Entity
{
    public const int TokenHashLength = 64;

    private RefreshToken() { }

    private RefreshToken(Guid userId, string tokenHash, Guid familyId, DateTimeOffset expiresAt)
    {
        UserId = userId;
        TokenHash = tokenHash;
        FamilyId = familyId;
        ExpiresAt = expiresAt;
    }

    public Guid UserId { get; private set; }

    public string TokenHash { get; private set; } = string.Empty;

    public Guid FamilyId { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public Guid? ReplacedById { get; private set; }

    public bool IsRevoked => RevokedAt is not null;

    /// <summary>Já foi trocado por outro. Se reaparecer, é uma cópia: sinal de roubo.</summary>
    public bool WasRotated => ReplacedById is not null;

    public bool IsActive(DateTimeOffset now) => !IsRevoked && now < ExpiresAt;

    /// <summary>Primeiro token de uma sessão (login ou cadastro): inicia uma família nova.</summary>
    public static RefreshToken Issue(Guid userId, string tokenHash, DateTimeOffset now, TimeSpan lifetime) =>
        new(userId, tokenHash, Guid.CreateVersion7(), now + lifetime);

    /// <summary>Troca este token por um novo da mesma família. Só vale para token ativo.</summary>
    public RefreshToken Rotate(string newTokenHash, DateTimeOffset now, TimeSpan lifetime)
    {
        if (!IsActive(now))
            throw new InvalidOperationException("Só um token ativo pode ser trocado.");

        var next = new RefreshToken(UserId, newTokenHash, FamilyId, now + lifetime);
        RevokedAt = now;
        ReplacedById = next.Id;
        return next;
    }

    public void Revoke(DateTimeOffset now) => RevokedAt ??= now;
}
