using EnterpriseInventory.Domain.Entities.Transfers;
using EnterpriseInventory.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseInventory.Infrastructure.Persistence.Configurations;

public sealed class InventoryTransferConfiguration : IEntityTypeConfiguration<InventoryTransfer>
{
    public void Configure(EntityTypeBuilder<InventoryTransfer> builder)
    {
        builder.ToTable("InventoryTransfer");
        builder.HasKey(e => e.InventoryTransferId);

        builder.HasIndex(e => new { e.DestinationWarehouseId, e.Status, e.CreatedAt }, "IX_InventoryTransfer_Dest_Status");
        builder.HasIndex(e => new { e.SourceWarehouseId, e.Status, e.CreatedAt }, "IX_InventoryTransfer_Source_Status");

        builder.Property(e => e.Status)
            .HasDefaultValue(InventoryTransferStatus.Draft, "DF_InventoryTransfer_Status")
            .HasSentinel((InventoryTransferStatus)0);
        builder.Property(e => e.CreatedAt)
            .HasPrecision(3)
            .HasDefaultValueSql("(sysutcdatetime())", "DF_InventoryTransfer_CreatedAt");
        builder.Property(e => e.SentAt).HasPrecision(3);
        builder.Property(e => e.ReceivedAt).HasPrecision(3);
        builder.Property(e => e.ClosedAt).HasPrecision(3);
        builder.Property(e => e.CancelledAt).HasPrecision(3);
        builder.Property(e => e.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();

        builder.HasOne(d => d.SourceWarehouse)
            .WithMany(p => p.OutgoingTransfers)
            .HasForeignKey(d => d.SourceWarehouseId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_InventoryTransfer_SourceWh");

        builder.HasOne(d => d.DestinationWarehouse)
            .WithMany(p => p.IncomingTransfers)
            .HasForeignKey(d => d.DestinationWarehouseId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_InventoryTransfer_DestWh");

        builder.HasOne(d => d.CreatedByUser)
            .WithMany(p => p.CreatedTransfers)
            .HasForeignKey(d => d.CreatedByUserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_InventoryTransfer_CreatedBy");

        builder.HasOne(d => d.SentByUser)
            .WithMany(p => p.SentTransfers)
            .HasForeignKey(d => d.SentByUserId)
            .HasConstraintName("FK_InventoryTransfer_SentByUser");

        builder.HasOne(d => d.ReceivedByUser)
            .WithMany(p => p.ReceivedTransfers)
            .HasForeignKey(d => d.ReceivedByUserId)
            .HasConstraintName("FK_InventoryTransfer_RecvByUser");

        builder.HasOne(d => d.SentByDevice)
            .WithMany(p => p.SentTransfers)
            .HasForeignKey(d => d.SentByDeviceId)
            .HasConstraintName("FK_InventoryTransfer_SentByDevice");

        builder.HasOne(d => d.ReceivedByDevice)
            .WithMany(p => p.ReceivedTransfers)
            .HasForeignKey(d => d.ReceivedByDeviceId)
            .HasConstraintName("FK_InventoryTransfer_RecvByDevice");

        builder.Navigation(e => e.Details).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class InventoryTransferDetailConfiguration : IEntityTypeConfiguration<InventoryTransferDetail>
{
    public void Configure(EntityTypeBuilder<InventoryTransferDetail> builder)
    {
        builder.ToTable("InventoryTransferDetail");
        builder.HasKey(e => e.InventoryTransferDetailId);

        builder.HasIndex(e => e.BatchId, "IX_InventoryTransferDetail_BatchId");
        builder.HasIndex(e => new { e.InventoryTransferId, e.BatchId }, "UQ_InventoryTransferDetail_Transfer_Batch").IsUnique();

        builder.Property(e => e.SentQuantity).HasColumnType("decimal(18, 3)");
        builder.Property(e => e.ReceivedQuantity).HasColumnType("decimal(18, 3)");

        builder.Ignore(e => e.InTransitQuantity);
        builder.Ignore(e => e.DiscrepancyQuantity);

        builder.HasOne(d => d.Batch)
            .WithMany(p => p.TransferDetails)
            .HasForeignKey(d => d.BatchId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_InventoryTransferDetail_Batch");

        builder.HasOne(d => d.InventoryTransfer)
            .WithMany(p => p.Details)
            .HasForeignKey(d => d.InventoryTransferId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_InventoryTransferDetail_Transfer");
    }
}
