using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StartTI.Domain.Auditing;
using StartTI.Domain.Users;

namespace StartTI.Persistence.Configurations;

internal sealed class AuditEventConfiguration : IEntityTypeConfiguration<AuditEvent>
{
    public void Configure(EntityTypeBuilder<AuditEvent> builder)
    {
        builder.ToTable("audit_events");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();

        // Gravado como texto em snake_case (login_failed), legível direto no banco.
        builder.Property(e => e.Type)
            .HasConversion(t => JsonNamingPolicy.SnakeCaseLower.ConvertName(t.ToString()), v => ParseType(v))
            .HasMaxLength(AuditEvent.TypeMaxLength)
            .IsRequired();

        builder.Property(e => e.Details)
            .HasColumnType("jsonb")
            .HasConversion(
                d => JsonSerializer.Serialize(d, JsonSerializerOptions.Default),
                v => JsonSerializer.Deserialize<Dictionary<string, string>>(v, JsonSerializerOptions.Default) ?? new Dictionary<string, string>(),
                new ValueComparer<Dictionary<string, string>>(
                    (a, b) => a!.Count == b!.Count && !a.Except(b).Any(),
                    d => d.Aggregate(0, (hash, pair) => HashCode.Combine(hash, pair.Key, pair.Value)),
                    d => new Dictionary<string, string>(d)));

        builder.HasIndex(e => new { e.UserId, e.OccurredAt });
        builder.HasOne<User>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.SetNull);
    }

    private static AuditEventType ParseType(string value) =>
        Enum.Parse<AuditEventType>(value.Replace("_", string.Empty, StringComparison.Ordinal), ignoreCase: true);
}
