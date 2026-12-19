using Serilog.Core;
using Serilog.Events;

namespace StartTI.Api.Logging;

/// <summary>
/// Última barreira contra dados pessoais nos logs: remove propriedades de senha e token e mascara e-mails,
/// inclusive dentro de objetos estruturados. Os casos de uso já evitam logar essas informações.
/// </summary>
public sealed class SensitiveDataEnricher : ILogEventEnricher
{
    private static readonly string[] RemovedFragments = ["password", "senha", "token", "secret", "cookie", "authorization"];

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        ArgumentNullException.ThrowIfNull(logEvent);

        foreach (var (name, value) in logEvent.Properties.ToList())
        {
            if (ShouldRemove(name))
                logEvent.RemovePropertyIfPresent(name);
            else
                logEvent.AddOrUpdateProperty(new LogEventProperty(name, Sanitize(name, value)));
        }
    }

    private static bool ShouldRemove(string name) =>
        RemovedFragments.Any(f => name.Contains(f, StringComparison.OrdinalIgnoreCase));

    private static LogEventPropertyValue Sanitize(string name, LogEventPropertyValue value) => value switch
    {
        ScalarValue { Value: string text } when name.Contains("email", StringComparison.OrdinalIgnoreCase) =>
            new ScalarValue(MaskEmail(text)),
        StructureValue structure => new StructureValue(
            structure.Properties.Where(p => !ShouldRemove(p.Name)).Select(p => new LogEventProperty(p.Name, Sanitize(p.Name, p.Value))),
            structure.TypeTag),
        SequenceValue sequence => new SequenceValue(sequence.Elements.Select(e => Sanitize(name, e))),
        DictionaryValue dictionary => new DictionaryValue(dictionary.Elements
            .Where(e => e.Key.Value is not string key || !ShouldRemove(key))
            .Select(e => new KeyValuePair<ScalarValue, LogEventPropertyValue>(e.Key, Sanitize(e.Key.Value?.ToString() ?? name, e.Value)))),
        _ => value,
    };

    public static string MaskEmail(string email)
    {
        var at = email.IndexOf('@', StringComparison.Ordinal);
        return at <= 0 ? "***" : $"{email[0]}***{email[at..]}";
    }
}
