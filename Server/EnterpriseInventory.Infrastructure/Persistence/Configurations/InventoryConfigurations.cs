using EnterpriseInventory.Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseInventory.Infrastructure.Persistence.Configurations;

public sealed class BatchConfiguration : IEntityTypeConfiguration<Batch>
{
    public void Configure(EntityTypeBuilder<Batch> builder)
    {
        builder.ToTable("Batch");
        builder.HasKey(e => e.BatchId);

        builder.HasIndex(e => e.ExpiryDate, "IX_Batch_ExpiryDate").HasFilter("([ExpiryDate] IS NOT NULL)");
        builder.HasIndex(e => new { e.ItemId, e.ExpiryDate, e.CreatedAt }, "IX_Batch_Item_FEFO_FIFO");
        builder.HasIndex(e => new { e.ItemId, e.BatchId }, "UQ_Batch_Item_BatchId").IsUnique();
        builder.HasIndex(e => new { e.ItemId, e.BatchNumber }, "UQ_Batch_Item_BatchNumber").IsUnique();

        builder.Property(e => e.BatchNumber).HasMaxLength(100);
        builder.Property(e => e.SupplierBatchNumber).HasMaxLength(100);
        builder.Property(e => e.CreatedAt)
            .HasPrecision(3)
            .HasDefaultValueSql("(sysutcdatetime())", "DF_Batch_CreatedAt");

        builder.HasOne(d => d.Item)
            .WithMany(p => p.Batches)
            .HasForeignKey(d => d.ItemId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Batch_Item");
    }
}

public sealed class StockBalanceConfiguration : IEntityTypeConfiguration<StockBalance>
{
    public void Configure(EntityTypeBuilder<StockBalance> builder)
    {
        builder.ToTable("StockBalance");
        builder.HasKey(e => e.StockBalanceId);

        builder.HasIndex(e => e.BatchId, "IX_StockBalance_BatchId");
        builder.HasIndex(e => new { e.WarehouseId, e.ItemId }, "IX_StockBalance_Warehouse_Item");
        builder.HasIndex(e => new { e.WarehouseId, e.BatchId }, "UQ_StockBalance_Warehouse_Batch").IsUnique();

        builder.Property(e => e.Quantity).HasColumnType("decimal(18, 3)");
        builder.Property(e => e.UpdatedAt)
            .HasPrecision(3)
            .HasDefaultValueSql("(sysutcdatetime())", "DF_StockBalance_UpdatedAt");

        builder.HasOne(d => d.Warehouse)
            .WithMany(p => p.StockBalances)
            .HasForeignKey(d => d.WarehouseId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_StockBalance_Warehouse");

        builder.HasOne(d => d.Batch)
            .WithMany(p => p.StockBalances)
            .HasPrincipalKey(p => new { p.ItemId, p.BatchId })
            .HasForeignKey(d => new { d.ItemId, d.BatchId })
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_StockBalance_Item_Batch");
    }
}

public sealed class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovement");
        builder.HasKey(e => e.StockMovementId);

        builder.HasIndex(e => new { e.WarehouseId, e.BatchId, e.EffectiveOccurredAt }, "IX_StockMovement_Warehouse_Batch_Occurred");
        builder.HasIndex(e => new { e.WarehouseId, e.ItemId, e.EffectiveOccurredAt }, "IX_StockMovement_Warehouse_Item_Occurred");
        builder.HasIndex(e => e.InventoryAdjustmentDetailId, "UX_StockMovement_AdjustmentDetail")
            .IsUnique()
            .HasFilter("([InventoryAdjustmentDetailId] IS NOT NULL)");
        builder.HasIndex(e => e.OperationDetailId, "UX_StockMovement_OperationDetail")
            .IsUnique()
            .HasFilter("([OperationDetailId] IS NOT NULL)");
        builder.HasIndex(e => new { e.InventoryTransferDetailId, e.MovementType }, "UX_StockMovement_TransferDetail_Type")
            .IsUnique()
            .HasFilter("([InventoryTransferDetailId] IS NOT NULL)");

        builder.Property(e => e.Quantity).HasColumnType("decimal(18, 3)");
        builder.Property(e => e.EffectiveOccurredAt).HasPrecision(3);
        builder.Property(e => e.CreatedAt)
            .HasPrecision(3)
            .HasDefaultValueSql("(sysutcdatetime())", "DF_StockMovement_CreatedAt");

        builder.HasOne(d => d.InventoryAdjustmentDetail)
            .WithOne(p => p.StockMovement)
            .HasForeignKey<StockMovement>(d => d.InventoryAdjustmentDetailId)
            .HasConstraintName("FK_StockMovement_AdjustmentDetail");

        builder.HasOne(d => d.InventoryTransferDetail)
            .WithMany(p => p.StockMovements)
            .HasForeignKey(d => d.InventoryTransferDetailId)
            .HasConstraintName("FK_StockMovement_TransferDetail");

        builder.HasOne(d => d.OperationDetail)
            .WithOne(p => p.StockMovement)
            .HasForeignKey<StockMovement>(d => d.OperationDetailId)
            .HasConstraintName("FK_StockMovement_OperationDetail");

        builder.HasOne(d => d.Warehouse)
            .WithMany(p => p.StockMovements)
            .HasForeignKey(d => d.WarehouseId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_StockMovement_Warehouse");

        builder.HasOne(d => d.Batch)
            .WithMany(p => p.StockMovements)
            .HasPrincipalKey(p => new { p.ItemId, p.BatchId })
            .HasForeignKey(d => new { d.ItemId, d.BatchId })
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_StockMovement_Item_Batch");
    }
}
