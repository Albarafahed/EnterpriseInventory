using EnterpriseInventory.Domain.Entities.Quotas;
using EnterpriseInventory.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseInventory.Infrastructure.Persistence.Configurations;

public sealed class DeviceItemQuotaConfiguration : IEntityTypeConfiguration<DeviceItemQuota>
{
    public void Configure(EntityTypeBuilder<DeviceItemQuota> builder)
    {
        builder.ToTable("DeviceItemQuota");
        builder.HasKey(e => e.DeviceItemQuotaId);

        builder.HasIndex(e => e.ItemId, "IX_DeviceItemQuota_ItemId");
        builder.HasIndex(e => new { e.DeviceId, e.ItemId }, "UQ_DeviceItemQuota_Device_Item").IsUnique();

        builder.Property(e => e.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();

        builder.HasOne(d => d.Device)
            .WithMany(p => p.Quotas)
            .HasForeignKey(d => d.DeviceId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_DeviceItemQuota_Device");

        builder.HasOne(d => d.Item)
            .WithMany(p => p.DeviceQuotas)
            .HasForeignKey(d => d.ItemId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_DeviceItemQuota_Item");

        builder.Navigation(e => e.Versions).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class QuotaRequestConfiguration : IEntityTypeConfiguration<QuotaRequest>
{
    public void Configure(EntityTypeBuilder<QuotaRequest> builder)
    {
        builder.ToTable("QuotaRequest");
        builder.HasKey(e => e.QuotaRequestId);

        builder.HasIndex(e => new { e.Status, e.CreatedAt }, "IX_QuotaRequest_Status_CreatedAt");
        builder.HasIndex(e => new { e.DeviceId, e.ItemId }, "UX_QuotaRequest_OnePendingPerDeviceItem")
            .IsUnique()
            .HasFilter("([Status]=(1))");

        builder.Property(e => e.RequestedQuantity).HasColumnType("decimal(18, 3)");
        builder.Property(e => e.ApprovedQuantity).HasColumnType("decimal(18, 3)");
        builder.Property(e => e.Status)
            .HasDefaultValue(QuotaRequestStatus.Pending, "DF_QuotaRequest_Status")
            .HasSentinel((QuotaRequestStatus)0);
        builder.Property(e => e.DecisionReason).HasMaxLength(500);
        builder.Property(e => e.CreatedAt)
            .HasPrecision(3)
            .HasDefaultValueSql("(sysutcdatetime())", "DF_QuotaRequest_CreatedAt");
        builder.Property(e => e.DecidedAt).HasPrecision(3);
        builder.Property(e => e.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();

        builder.HasOne(d => d.CreatedByUser)
            .WithMany(p => p.CreatedQuotaRequests)
            .HasForeignKey(d => d.CreatedByUserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_QuotaRequest_CreatedBy");

        builder.HasOne(d => d.DecidedByUser)
            .WithMany(p => p.DecidedQuotaRequests)
            .HasForeignKey(d => d.DecidedByUserId)
            .HasConstraintName("FK_QuotaRequest_DecidedBy");

        builder.HasOne(d => d.Device)
            .WithMany(p => p.QuotaRequests)
            .HasForeignKey(d => d.DeviceId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_QuotaRequest_Device");

        builder.HasOne(d => d.Item)
            .WithMany(p => p.QuotaRequests)
            .HasForeignKey(d => d.ItemId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_QuotaRequest_Item");
    }
}

public sealed class DeviceItemQuotaVersionConfiguration : IEntityTypeConfiguration<DeviceItemQuotaVersion>
{
    public void Configure(EntityTypeBuilder<DeviceItemQuotaVersion> builder)
    {
        builder.ToTable("DeviceItemQuotaVersion");
        builder.HasKey(e => e.DeviceItemQuotaVersionId);

        builder.HasIndex(e => new { e.QuotaId, e.VersionNumber }, "UQ_DeviceItemQuotaVersion_Quota_Version").IsUnique();
        builder.HasIndex(e => e.QuotaId, "UX_DeviceItemQuotaVersion_OnePendingAck")
            .IsUnique()
            .HasFilter("([AcknowledgedAt] IS NULL)");
        builder.HasIndex(e => e.QuotaRequestId, "UX_DeviceItemQuotaVersion_QuotaRequest")
            .IsUnique()
            .HasFilter("([QuotaRequestId] IS NOT NULL)");

        builder.Property(e => e.TargetQuantity).HasColumnType("decimal(18, 3)");
        builder.Property(e => e.CreatedAt)
            .HasPrecision(3)
            .HasDefaultValueSql("(sysutcdatetime())", "DF_QuotaVersion_CreatedAt");
        builder.Property(e => e.AcknowledgedAt).HasPrecision(3);

        // Fixed from scaffold: 1 DeviceItemQuota has many Versions
        builder.HasOne(d => d.Quota)
            .WithMany(p => p.Versions)
            .HasForeignKey(d => d.QuotaId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_DeviceItemQuotaVersion_Quota");

        builder.HasOne(d => d.QuotaRequest)
            .WithOne(p => p.ProducedVersion)
            .HasForeignKey<DeviceItemQuotaVersion>(d => d.QuotaRequestId)
            .HasConstraintName("FK_DeviceItemQuotaVersion_QuotaRequest");
    }
}
