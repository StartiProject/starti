using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace StartTI.Infrastructure.Auth;

/// <summary>Mesma chave para assinar (JwtAccessTokenService) e validar (middleware JWT Bearer da API).</summary>
public static class SigningKeys
{
    public static SymmetricSecurityKey FromSecret(string signingKey) => new(Encoding.UTF8.GetBytes(signingKey));
}
