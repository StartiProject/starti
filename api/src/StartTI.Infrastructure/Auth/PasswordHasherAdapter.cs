using Microsoft.AspNetCore.Identity;
using StartTI.Application.Abstractions;
using IdentityHasher = Microsoft.AspNetCore.Identity.PasswordHasher<object>;

namespace StartTI.Infrastructure.Auth;

/// <summary>
/// Usa o hasher do ASP.NET Core Identity (PBKDF2 com formato versionado) sem trazer o Identity inteiro.
/// O usuário não entra no cálculo do hash, então um objeto qualquer basta.
/// </summary>
internal sealed class PasswordHasherAdapter : IPasswordHasher
{
    private static readonly object NoUser = new();
    private readonly IdentityHasher hasher = new();

    public string Hash(string password) => hasher.HashPassword(NoUser, password);

    public PasswordCheck Verify(string passwordHash, string password) =>
        hasher.VerifyHashedPassword(NoUser, passwordHash, password) switch
        {
            PasswordVerificationResult.Success => PasswordCheck.Succeeded,
            PasswordVerificationResult.SuccessRehashNeeded => PasswordCheck.SucceededRehashNeeded,
            _ => PasswordCheck.Failed,
        };
}
