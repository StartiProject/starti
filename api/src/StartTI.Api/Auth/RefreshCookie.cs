namespace StartTI.Api.Auth;

/// <summary>
/// O token de renovação só trafega neste cookie: HttpOnly (JavaScript não lê), Secure, SameSite=Strict e
/// restrito às rotas de autenticação.
/// </summary>
internal static class RefreshCookie
{
    public const string Name = "startti_refresh";
    public const string Path = "/api/auth";

    public static void Write(HttpResponse response, string token, DateTimeOffset expiresAt) =>
        response.Cookies.Append(Name, token, Options(expiresAt));

    public static string? Read(HttpRequest request) => request.Cookies[Name];

    public static void Delete(HttpResponse response) => response.Cookies.Delete(Name, Options(null));

    private static CookieOptions Options(DateTimeOffset? expiresAt) => new()
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Path = Path,
        Expires = expiresAt,
        IsEssential = true,
    };
}
