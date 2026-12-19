namespace StartTI.Infrastructure.Auth;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public const int MinSigningKeyBytes = 32;

    public string Issuer { get; set; } = "startti";

    public string Audience { get; set; } = "startti";

    /// <summary>Chave HMAC de pelo menos 32 bytes. Nunca no git: variável Jwt__SigningKey ou user-secrets.</summary>
    public string SigningKey { get; set; } = string.Empty;

    public int AccessTokenMinutes { get; set; } = 15;

    public int RefreshTokenDays { get; set; } = 7;
}
