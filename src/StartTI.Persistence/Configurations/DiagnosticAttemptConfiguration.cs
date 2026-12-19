using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StartTI.Domain.Diagnostics;
using StartTI.Domain.Users;

namespace StartTI.Persistence.Configurations;

/// <summary>Respostas e perfil em jsonb, com o xmin como token de concorrência (ADR 0011).</summary>
internal sealed class DiagnosticAttemptConfiguration : IEntityTypeConfiguration<DiagnosticAttempt>
{
    private const string InProgress = "in_progress";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public void Configure(EntityTypeBuilder<DiagnosticAttempt> builder)
    {
        builder.ToTable("diagnostic_attempts");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();

        builder.Property(a => a.QuestionnaireVersion).HasMaxLength(40).IsRequired();

        builder.Property(a => a.Status)
            .HasConversion(s => s == DiagnosticStatus.InProgress ? InProgress : "completed",
                v => v == InProgress ? DiagnosticStatus.InProgress : DiagnosticStatus.Completed)
            .HasMaxLength(20)
            .IsRequired();

        // O agregado troca o dicionário inteiro a cada mudança, então comparar a referência basta.
        builder.Ignore(a => a.Answers);
        builder.Property<Dictionary<string, DiagnosticAnswer>>("answers")
            .HasColumnName("answers")
            .HasColumnType("jsonb")
            .HasConversion(
                d => JsonSerializer.Serialize(d, Json),
                v => JsonSerializer.Deserialize<Dictionary<string, DiagnosticAnswer>>(v, Json) ?? new Dictionary<string, DiagnosticAnswer>(),
                ByReference<Dictionary<string, DiagnosticAnswer>>())
            .IsRequired();

        builder.Property(a => a.Profile)
            .HasColumnType("jsonb")
            .HasConversion(
                p => p == null ? null : JsonSerializer.Serialize(p, Json),
                v => v == null ? null : JsonSerializer.Deserialize<DiagnosticProfile>(v, Json),
                ByReference<DiagnosticProfile?>());

        builder.Property(a => a.Version).IsRowVersion().HasColumnName("xmin");

        builder.HasIndex(a => new { a.UserId, a.Status });
        builder.HasIndex(a => a.UserId)
            .IsUnique()
            .HasFilter($"status = '{InProgress}'")
            .HasDatabaseName("ux_diagnostic_attempts_one_in_progress");

        builder.HasOne<User>().WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Cascade);
    }

    private static ValueComparer<T> ByReference<T>() =>
        new((a, b) => ReferenceEquals(a, b), v => v == null ? 0 : v.GetHashCode(), v => v);
}
