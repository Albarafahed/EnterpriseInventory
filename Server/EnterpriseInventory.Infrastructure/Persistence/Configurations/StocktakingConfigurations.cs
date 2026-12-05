using EnterpriseInventory.Domain.Entities.Stocktakings;
using EnterpriseInventory.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseInventory.Infrastructure.Persistence.Configurations;

public sealed class StocktakingConfiguration : IEntityTypeConfiguration<Stocktaking>
{
    public void Configure(EntityTypeBuilder<Stocktaking> builder)
    {
        builder.ToTable("Stocktaking");
        builder.HasKey(e => e.StocktakingId);

        builder.HasIndex(e => new { e.WarehouseId, e.Status, e.BalanceSnapshotAt }, "IX_Stocktaking_Warehouse_Status");
        builder.HasIndex(e => e.WarehouseId, "UX_Stocktaking_OneActiveFullPerWarehouse")
            .IsUnique()
            .HasFilter("([Scope]=(1) AND ([Status] IN ((1), (2))))");

        builder.Property(e => e.Status)
            .HasDefaultValue(StocktakingStatus.Open, "DF_Stocktaking_Status")
            .HasSentinel((StocktakingStatus)0);
        builder.Property(e => e.Purpose).HasMaxLength(300);
        builder.Property(e => e.BalanceSnapshotAt).HasPrecision(3);
        builder.Property(e => e.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();

        builder.HasOne(d => d.CreatedByUser)
            .WithMany(p => p.CreatedStocktakings)
            .HasForeignKey(d => d.CreatedByUserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Stocktaking_CreatedBy");

        builder.HasOne(d => d.SubmittedByUser)
            .WithMany(p => p.SubmittedStocktakings)
            .HasForeignKey(d => d.SubmittedByUserId)
            .HasConstraintName("FK_Stocktaking_SubmittedBy");

        // Fixed from scaffold: 1 Warehouse has many historical Stocktakings
        builder.HasOne(d => d.Warehouse)
            .WithMany(p => p.Stocktakings)
            .HasForeignKey(d => d.WarehouseId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Stocktaking_Warehouse");

        builder.Navigation(e => e.Details).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class StocktakingDetailConfiguration : IEntityTypeConfiguration<StocktakingDetail>
{
    public void Configure(EntityTypeBuilder<StocktakingDetail> builder)
    {
        builder.ToTable("StocktakingDetail");
        builder.HasKey(e => e.StocktakingDetailId);

        builder.HasIndex(e => e.BatchId, "IX_StocktakingDetail_BatchId");
        builder.HasIndex(e => new { e.StocktakingId, e.BatchId }, "UQ_StocktakingDetail_Stocktaking_Batch").IsUnique();

        builder.Property(e => e.SystemQuantity).HasColumnType("decimal(18, 3)");
        builder.Property(e => e.CountedQuantity).HasColumnType("decimal(18, 3)");
        builder.Property(e => e.VarianceQuantity)
            .HasComputedColumnSql("([CountedQuantity]-[SystemQuantity])", true)
            .HasColumnType("decimal(19, 3)");

        builder.HasOne(d => d.Batch)
            .WithMany(p => p.StocktakingDetails)
            .HasForeignKey(d => d.BatchId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_StocktakingDetail_Batch");

        builder.HasOne(d => d.CountedByUser)
            .WithMany(p => p.CountedStocktakingDetails)
            .HasForeignKey(d => d.CountedByUserId)
            .HasConstraintName("FK_StocktakingDetail_CountedBy");

        builder.HasOne(d => d.Stocktaking)
            .WithMany(p => p.Details)
            .HasForeignKey(d => d.StocktakingId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_StocktakingDetail_Stocktaking");
    }
}
