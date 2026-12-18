namespace StartTI.Domain.Common;

/// <summary>
/// Base de todas as entidades persistidas. O Id é gerado pela aplicação (UUID v7, ordenável por tempo)
/// e as datas de auditoria são preenchidas pela camada de persistência.
/// </summary>
public abstract class Entity
{
    public Guid Id { get; protected init; } = Guid.CreateVersion7();

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    internal void MarkCreated(DateTimeOffset now)
    {
        CreatedAt = now;
        UpdatedAt = now;
    }

    internal void MarkUpdated(DateTimeOffset now) => UpdatedAt = now;
}
