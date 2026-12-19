using StartTI.Domain.Common;

namespace StartTI.Application.Auth;

/// <summary>Mensagens genéricas de propósito: não revelam se um e-mail está cadastrado.</summary>
public static class AuthErrors
{
    public static readonly Error RegistrationRejected =
        new("auth.registration_rejected", "Não foi possível criar a conta com esses dados.", ErrorType.Conflict);

    public static readonly Error InvalidCredentials =
        new("auth.invalid_credentials", "E-mail ou senha incorretos.", ErrorType.Unauthorized);

    public static readonly Error InvalidSession =
        new("auth.invalid_session", "Sessão expirada. Entre novamente.", ErrorType.Unauthorized);
}
