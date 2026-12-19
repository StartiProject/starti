using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using StartTI.Application.Abstractions;

namespace StartTI.Infrastructure.Auth;

/// <summary>Token aleatório de 32 bytes (base64url). O banco só guarda o SHA-256 em hexadecimal.</summary>
internal sealed class RefreshTokenGenerator(IOptions<JwtOptions> options) : IRefreshTokenGenerator
{
    public TimeSpan Lifetime => TimeSpan.FromDays(options.Value.RefreshTokenDays);

    public GeneratedRefreshToken Generate()
    {
        var value = Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        return new GeneratedRefreshToken(value, Hash(value));
    }

    public string Hash(string token) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
