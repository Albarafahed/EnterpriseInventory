using EnterpriseInventory.Domain.Entities.Operations;
using EnterpriseInventory.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseInventory.Infrastructure.Persistence.Configurations;

public sealed class StockOperationConfiguration : IEntityTypeConfiguration<StockOperation>
{
    public void Configure(EntityTypeBuilder<StockOperation> builder)
    {
        builder.ToTable("StockOperation");
        builder.HasKey(e => e.StockOperationId);

        builder.HasIndex(e => new { e.DeviceId, e.EffectiveOccurredAt }, "IX_StockOperation_Device_Effective");
        builder.HasIndex(e => new { e.CentralStatus, e.ServerReceivedAt }, "IX_StockOperation_Status_Received");
        builder.HasIndex(e => new { e.UserId, e.EffectiveOccurredAt }, "IX_StockOperation_User_Effective");
        builder.HasIndex(e => new { e.DeviceId, e.OperationId }, "UQ_StockOperation_Device_OperationId").IsUnique();
        builder.HasIndex(e => new { e.DeviceId, e.DeviceSequenceNo }, "UQ_StockOperation_Device_Sequence").IsUnique();
        builder.HasIndex(e => e.OriginalOperationId, "UX_StockOperation_SingleCorrection")
            .IsUnique()
            .HasFilter("([OriginalOperationId] IS NOT NULL)");

        builder.Property(e => e.ClientCreatedAt).HasPrecision(3);
        builder.Property(e => e.ClientOccurredAt).HasPrecision(3);
        builder.Property(e => e.ServerReceivedAt)
            .HasPrecision(3)
            .HasDefaultValueSql("(sysutcdatetime())", "DF_StockOperation_ServerReceivedAt");
        builder.Property(e => e.EffectiveOccurredAt).HasPrecision(3);
        builder.Property(e => e.CentralStatus)
            .HasDefaultValue(OperationCentralStatus.Received, "DF_StockOperation_CentralStatus")
            .HasSentinel((OperationCentralStatus)0);
        builder.Property(e => e.DecidedAt).HasPrecision(3);

        builder.HasOne(d => d.Device)
            .WithMany(p => p.StockOperations)
            .HasForeignKey(d => d.DeviceId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_StockOperation_Device");

        builder.HasOne(d => d.OriginalOperation)
            .WithOne(p => p.CorrectionOperation)
            .HasForeignKey<StockOperation>(d => d.OriginalOperationId)
            .HasConstraintName("FK_StockOperation_Original");

        builder.HasOne(d => d.User)
            .WithMany(p => p.StockOperations)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_StockOperation_User");

        builder.Navigation(e => e.Details).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class OperationDetailConfiguration : IEntityTypeConfiguration<OperationDetail>
{
    public void Configure(EntityTypeBuilder<OperationDetail> builder)
    {
        builder.ToTable("OperationDetail");
        builder.HasKey(e => e.OperationDetailId);

        builder.HasIndex(e => new { e.ItemId, e.BatchId }, "IX_OperationDetail_Item_Batch");
        builder.HasIndex(e => new { e.StockOperationId, e.BatchId }, "UX_OperationDetail_Operation_Batch")
            .IsUnique()
            .HasFilter("([BatchId] IS NOT NULL)");
        builder.HasIndex(e => new { e.StockOperationId, e.ItemId, e.ProposedBatchNumber }, "UX_OperationDetail_Operation_ProposedBatch")
            .IsUnique()
            .HasFilter("([BatchId] IS NULL AND [ProposedBatchNumber] IS NOT NULL)");

        builder.Property(e => e.Quantity).HasColumnType("decimal(18, 3)");
        builder.Property(e => e.ProposedBatchNumber).HasMaxLength(100);
        builder.Property(e => e.ProposedSupplierBatchNumber).HasMaxLength(100);

        builder.HasOne(d => d.Item)
            .WithMany(p => p.OperationDetails)
            .HasForeignKey(d => d.ItemId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_OperationDetail_Item");

        builder.HasOne(d => d.StockOperation)
            .WithMany(p => p.Details)
            .HasForeignKey(d => d.StockOperationId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_OperationDetail_StockOperation");

        builder.HasOne(d => d.Batch)
            .WithMany(p => p.OperationDetails)
            .HasPrincipalKey(p => new { p.ItemId, p.BatchId })
            .HasForeignKey(d => new { d.ItemId, d.BatchId })
            .HasConstraintName("FK_OperationDetail_Item_Batch");
    }
}

public sealed class RejectedOperationReviewConfiguration : IEntityTypeConfiguration<RejectedOperationReview>
{
    public void Configure(EntityTypeBuilder<RejectedOperationReview> builder)
    {
        builder.ToTable("RejectedOperationReview");
        builder.HasKey(e => e.RejectedOperationReviewId);

        builder.HasIndex(e => e.ReviewStatus, "IX_RejectedOperationReview_Pending").HasFilter("([ReviewStatus]=(1))");
        builder.HasIndex(e => e.StockOperationId, "UQ_RejectedOperationReview_Operation").IsUnique();

        builder.Property(e => e.ReasonCode).HasMaxLength(50).IsUnicode(false);
        builder.Property(e => e.RejectionReason).HasMaxLength(500);
        builder.Property(e => e.ReviewStatus)
            .HasDefaultValue(RejectedOperationReviewStatus.PendingReview, "DF_RejectedOpReview_Status")
            .HasSentinel((RejectedOperationReviewStatus)0);
        builder.Property(e => e.ReviewDecisionReason).HasMaxLength(500);
        builder.Property(e => e.ReviewedAt).HasPrecision(3);
        builder.Property(e => e.ArchivedAt).HasPrecision(3);

        builder.HasOne(d => d.ReviewedByUser)
            .WithMany(p => p.ReviewedRejections)
            .HasForeignKey(d => d.ReviewedByUserId)
            .HasConstraintName("FK_RejectedOperationReview_ReviewedBy");

        builder.HasOne(d => d.StockOperation)
            .WithOne(p => p.RejectedOperationReview)
            .HasForeignKey<RejectedOperationReview>(d => d.StockOperationId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_RejectedOperationReview_Operation");
    }
}
