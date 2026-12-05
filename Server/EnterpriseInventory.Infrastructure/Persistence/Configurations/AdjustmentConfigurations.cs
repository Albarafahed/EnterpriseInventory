using EnterpriseInventory.Domain.Entities.Adjustments;
using EnterpriseInventory.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseInventory.Infrastructure.Persistence.Configurations;

public sealed class InventoryAdjustmentConfiguration : IEntityTypeConfiguration<InventoryAdjustment>
{
    public void Configure(EntityTypeBuilder<InventoryAdjustment> builder)
    {
        builder.ToTable("InventoryAdjustment");
        builder.HasKey(e => e.InventoryAdjustmentId);

        builder.HasIndex(e => e.StocktakingId, "IX_InventoryAdjustment_StocktakingId").HasFilter("([StocktakingId] IS NOT NULL)");
        builder.HasIndex(e => e.InventoryTransferId, "IX_InventoryAdjustment_TransferId").HasFilter("([InventoryTransferId] IS NOT NULL)");
        builder.HasIndex(e => new { e.WarehouseId, e.Status, e.SubmittedAt }, "IX_InventoryAdjustment_Warehouse_Status");
        builder.HasIndex(e => e.StocktakingId, "UX_InventoryAdjustment_OneActivePerStocktake")
            .IsUnique()
            .HasFilter("([StocktakingId] IS NOT NULL AND ([Status] IN ((1), (2))))");
        builder.HasIndex(e => e.InventoryTransferId, "UX_InventoryAdjustment_OneActivePerTransfer")
            .IsUnique()
            .HasFilter("([InventoryTransferId] IS NOT NULL AND ([Status] IN ((1), (2))))");

        builder.Property(e => e.Status)
            .HasDefaultValue(InventoryAdjustmentStatus.PendingApproval, "DF_InventoryAdjustment_Status")
            .HasSentinel((InventoryAdjustmentStatus)0);
        builder.Property(e => e.Reason).HasMaxLength(500);
        builder.Property(e => e.SubmittedAt)
            .HasPrecision(3)
            .HasDefaultValueSql("(sysutcdatetime())", "DF_InventoryAdjustment_SubmittedAt");
        builder.Property(e => e.ApprovedAt).HasPrecision(3);
        builder.Property(e => e.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();

        builder.HasOne(d => d.ApprovedByUser)
            .WithMany(p => p.ApprovedAdjustments)
            .HasForeignKey(d => d.ApprovedByUserId)
            .HasConstraintName("FK_InventoryAdjustment_ApprovedBy");

        builder.HasOne(d => d.CreatedByUser)
            .WithMany(p => p.CreatedAdjustments)
            .HasForeignKey(d => d.CreatedByUserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_InventoryAdjustment_CreatedBy");

        // Fixed from scaffold: 1 Transfer can have multiple adjustments if previous was rejected
        builder.HasOne(d => d.InventoryTransfer)
            .WithMany(p => p.Adjustments)
            .HasForeignKey(d => d.InventoryTransferId)
            .HasConstraintName("FK_InventoryAdjustment_Transfer");

        // Fixed from scaffold: 1 Stocktaking can have multiple adjustments if previous was rejected
        builder.HasOne(d => d.Stocktaking)
            .WithMany(p => p.Adjustments)
            .HasForeignKey(d => d.StocktakingId)
            .HasConstraintName("FK_InventoryAdjustment_Stocktake");

        builder.HasOne(d => d.Warehouse)
            .WithMany(p => p.InventoryAdjustments)
            .HasForeignKey(d => d.WarehouseId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_InventoryAdjustment_Warehouse");

        builder.Navigation(e => e.Details).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class InventoryAdjustmentDetailConfiguration : IEntityTypeConfiguration<InventoryAdjustmentDetail>
{
    public void Configure(EntityTypeBuilder<InventoryAdjustmentDetail> builder)
    {
        builder.ToTable("InventoryAdjustmentDetail");
        builder.HasKey(e => e.InventoryAdjustmentDetailId);

        builder.HasIndex(e => e.BatchId, "IX_InventoryAdjustmentDetail_BatchId");
        builder.HasIndex(e => new { e.InventoryAdjustmentId, e.BatchId }, "UQ_InventoryAdjustmentDetail_Adj_Batch").IsUnique();

        builder.Property(e => e.Quantity).HasColumnType("decimal(18, 3)");

        builder.HasOne(d => d.Batch)
            .WithMany(p => p.AdjustmentDetails)
            .HasForeignKey(d => d.BatchId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_InventoryAdjustmentDetail_Batch");

        builder.HasOne(d => d.InventoryAdjustment)
            .WithMany(p => p.Details)
            .HasForeignKey(d => d.InventoryAdjustmentId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_InventoryAdjustmentDetail_Adj");
    }
}
