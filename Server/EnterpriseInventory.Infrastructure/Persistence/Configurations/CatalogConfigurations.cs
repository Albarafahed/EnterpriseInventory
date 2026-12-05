using EnterpriseInventory.Domain.Entities.Catalog;
using EnterpriseInventory.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseInventory.Infrastructure.Persistence.Configurations;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Category");
        builder.HasKey(e => e.CategoryId);

        builder.HasIndex(e => e.Code, "UQ_Category_Code").IsUnique();
        builder.HasIndex(e => e.Name, "UQ_Category_Name").IsUnique();

        builder.Property(e => e.Code).HasMaxLength(50);
        builder.Property(e => e.Name).HasMaxLength(150);
        builder.Property(e => e.Status)
            .HasDefaultValue(CatalogStatus.Active, "DF_Category_Status")
            .HasSentinel((CatalogStatus)0);
    }
}

public sealed class UnitOfMeasureConfiguration : IEntityTypeConfiguration<UnitOfMeasure>
{
    public void Configure(EntityTypeBuilder<UnitOfMeasure> builder)
    {
        builder.ToTable("UnitOfMeasure");
        builder.HasKey(e => e.UnitOfMeasureId);

        builder.HasIndex(e => e.Code, "UQ_UnitOfMeasure_Code").IsUnique();
        builder.HasIndex(e => e.Name, "UQ_UnitOfMeasure_Name").IsUnique();

        builder.Property(e => e.Code).HasMaxLength(30);
        builder.Property(e => e.Name).HasMaxLength(100);
        builder.Property(e => e.DecimalPlaces).HasDefaultValue((byte)0, "DF_UnitOfMeasure_DecimalPlaces");
        builder.Property(e => e.Status)
            .HasDefaultValue(CatalogStatus.Active, "DF_UnitOfMeasure_Status")
            .HasSentinel((CatalogStatus)0);
    }
}

public sealed class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.ToTable("Item");
        builder.HasKey(e => e.ItemId);

        builder.HasIndex(e => e.BaseUnitOfMeasureId, "IX_Item_BaseUnitOfMeasureId");
        builder.HasIndex(e => e.CategoryId, "IX_Item_CategoryId");
        builder.HasIndex(e => e.Name, "IX_Item_Name");
        builder.HasIndex(e => e.Code, "UQ_Item_Code").IsUnique();

        builder.Property(e => e.Code).HasMaxLength(50);
        builder.Property(e => e.Name).HasMaxLength(200);
        builder.Property(e => e.Description).HasMaxLength(500);
        builder.Property(e => e.Status)
            .HasDefaultValue(CatalogStatus.Active, "DF_Item_Status")
            .HasSentinel((CatalogStatus)0);

        builder.HasOne(d => d.BaseUnitOfMeasure)
            .WithMany(p => p.Items)
            .HasForeignKey(d => d.BaseUnitOfMeasureId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Item_UnitOfMeasure");

        builder.HasOne(d => d.Category)
            .WithMany(p => p.Items)
            .HasForeignKey(d => d.CategoryId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Item_Category");
    }
}

public sealed class StockLimitConfiguration : IEntityTypeConfiguration<StockLimit>
{
    public void Configure(EntityTypeBuilder<StockLimit> builder)
    {
        builder.ToTable("StockLimit");
        builder.HasKey(e => e.StockLimitId);

        builder.HasIndex(e => e.ItemId, "IX_StockLimit_ItemId");
        builder.HasIndex(e => new { e.WarehouseId, e.ItemId }, "UQ_StockLimit_Warehouse_Item").IsUnique();

        builder.Property(e => e.MinQuantity).HasColumnType("decimal(18, 3)");
        builder.Property(e => e.MaxQuantity).HasColumnType("decimal(18, 3)");

        builder.HasOne(d => d.Item)
            .WithMany(p => p.StockLimits)
            .HasForeignKey(d => d.ItemId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_StockLimit_Item");

        builder.HasOne(d => d.Warehouse)
            .WithMany(p => p.StockLimits)
            .HasForeignKey(d => d.WarehouseId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_StockLimit_Warehouse");
    }
}
