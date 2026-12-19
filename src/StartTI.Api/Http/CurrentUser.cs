using System.Security.Claims;

namespace StartTI.Api.Http;

internal static class CurrentUser
{
    /// <summary>Id da pessoa logada (claim <c>sub</c> do JWT). Só é chamado em rotas com <c>[Authorize]</c>.</summary>
    public static Guid Id(this ClaimsPrincipal user) =>
        Guid.TryParse(user.FindFirst("sub")?.Value, out var id)
            ? id
            : throw new InvalidOperationException("Token sem o claim 'sub'.");
}
