using Microsoft.EntityFrameworkCore;
using StartTI.Application.Abstractions;
using StartTI.Domain.Auditing;
using StartTI.Domain.Diagnostics;
using StartTI.Domain.Users;

namespace StartTI.Persistence.Repositories;

internal sealed class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        db.Users.Include(u => u.Consents).FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<User?> GetByEmailAsync(Email email, CancellationToken cancellationToken) =>
        db.Users.Include(u => u.Consents).FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public Task<bool> ExistsAsync(Email email, CancellationToken cancellationToken) =>
        db.Users.AnyAsync(u => u.Email == email, cancellationToken);

    public void Add(User user) => db.Users.Add(user);
}

internal sealed class RefreshTokenRepository(AppDbContext db) : IRefreshTokenRepository
{
    public Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken) =>
        db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

    public async Task RevokeFamilyAsync(Guid familyId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var active = await db.RefreshTokens
            .Where(t => t.FamilyId == familyId && t.RevokedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var token in active)
            token.Revoke(now);
    }

    public void Add(RefreshToken token) => db.RefreshTokens.Add(token);
}

internal sealed class AuditLog(AppDbContext db, TimeProvider timeProvider) : IAuditLog
{
    public void Record(AuditEventType type, Guid? userId, IReadOnlyDictionary<string, string>? details = null) =>
        db.AuditEvents.Add(new AuditEvent(type, userId, timeProvider.GetUtcNow(), details));
}

internal sealed class DiagnosticRepository(AppDbContext db) : IDiagnosticRepository
{
    public Task<DiagnosticAttempt?> GetAsync(Guid id, Guid userId, CancellationToken cancellationToken) =>
        db.DiagnosticAttempts.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId, cancellationToken);

    public Task<DiagnosticAttempt?> GetInProgressAsync(Guid userId, CancellationToken cancellationToken) =>
        db.DiagnosticAttempts.FirstOrDefaultAsync(a => a.UserId == userId && a.Status == DiagnosticStatus.InProgress, cancellationToken);

    public Task<DiagnosticAttempt?> GetLatestCompletedAsync(Guid userId, CancellationToken cancellationToken) =>
        db.DiagnosticAttempts
            .Where(a => a.UserId == userId && a.Status == DiagnosticStatus.Completed)
            .OrderByDescending(a => a.CompletedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public void Add(DiagnosticAttempt attempt) => db.DiagnosticAttempts.Add(attempt);
}

internal sealed class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (DbUpdateConcurrencyException e)
        {
            throw new ConcurrencyConflictException("O registro foi alterado por outra gravação.", e);
        }
    }
}
