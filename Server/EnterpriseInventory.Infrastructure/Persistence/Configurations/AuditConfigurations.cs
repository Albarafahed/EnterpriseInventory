using EnterpriseInventory.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseInventory.Infrastructure.Persistence.Configurations;

public sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLog");
        builder.HasKey(e => e.AuditLogId);

        builder.HasIndex(e => e.OccurredAt, "IX_AuditLog_OccurredAt").IsDescending();
        builder.HasIndex(e => new { e.EntityType, e.EntityId, e.OccurredAt }, "IX_AuditLog_Entity").IsDescending(false, false, true);
        builder.HasIndex(e => new { e.DeviceId, e.OccurredAt }, "IX_AuditLog_DeviceId")
            .IsDescending(false, true)
            .HasFilter("([DeviceId] IS NOT NULL)");
        builder.HasIndex(e => new { e.UserId, e.OccurredAt }, "IX_AuditLog_UserId")
            .IsDescending(false, true)
            .HasFilter("([UserId] IS NOT NULL)");

        builder.Property(e => e.EventType).HasMaxLength(80).IsUnicode(false);
        builder.Property(e => e.EntityType).HasMaxLength(80).IsUnicode(false);
        builder.Property(e => e.EntityId).HasMaxLength(64);
        builder.Property(e => e.OccurredAt)
            .HasPrecision(3)
            .HasDefaultValueSql("(sysutcdatetime())", "DF_AuditLog_OccurredAt");

        builder.HasOne(d => d.Device)
            .WithMany(p => p.AuditLogs)
            .HasForeignKey(d => d.DeviceId)
            .HasConstraintName("FK_AuditLog_Device");

        builder.HasOne(d => d.User)
            .WithMany(p => p.AuditLogs)
            .HasForeignKey(d => d.UserId)
            .HasConstraintName("FK_AuditLog_User");
    }
}
