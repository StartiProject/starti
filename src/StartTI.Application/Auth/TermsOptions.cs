namespace StartTI.Application.Auth;

public sealed class TermsOptions
{
    public const string SectionName = "Terms";

    /// <summary>Versão vigente dos termos de uso e da política de privacidade. O cadastro só aceita esta.</summary>
    public string CurrentVersion { get; set; } = string.Empty;
}
