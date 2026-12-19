using StartTI.Domain.Auditing;
using StartTI.Domain.Users;

namespace StartTI.Application.Abstractions;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<User?> GetByEmailAsync(Email email, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(Email email, CancellationToken cancellationToken);

    void Add(User user);
}

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken);

    /// <summary>Revoga todos os tokens ativos de uma família (sessão) de uma só vez.</summary>
    Task RevokeFamilyAsync(Guid familyId, DateTimeOffset now, CancellationToken cancellationToken);

    void Add(RefreshToken token);
}

/// <summary>Grava eventos de auditoria junto com a transação do caso de uso.</summary>
public interface IAuditLog
{
    void Record(AuditEventType type, Guid? userId, IReadOnlyDictionary<string, string>? details = null);
}

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
