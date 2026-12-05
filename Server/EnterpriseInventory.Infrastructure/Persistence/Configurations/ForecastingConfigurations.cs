using EnterpriseInventory.Domain.Entities.Forecasting;
using EnterpriseInventory.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseInventory.Infrastructure.Persistence.Configurations;

public sealed class AiModelVersionConfiguration : IEntityTypeConfiguration<AiModelVersion>
{
    public void Configure(EntityTypeBuilder<AiModelVersion> builder)
    {
        builder.ToTable("AIModelVersion");
        builder.HasKey(e => e.AiModelVersionId);

        builder.HasIndex(e => e.VersionLabel, "UQ_AIModelVersion_Label").IsUnique();
        builder.HasIndex(e => e.IsCurrent, "UX_AIModelVersion_SingleCurrent")
            .IsUnique()
            .HasFilter("([IsCurrent]=(1))");

        builder.Property(e => e.AiModelVersionId).HasColumnName("AIModelVersionId");
        builder.Property(e => e.VersionLabel).HasMaxLength(50);
        builder.Property(e => e.Algorithm).HasMaxLength(100);
        builder.Property(e => e.ApprovalStatus)
            .HasDefaultValue(AiModelApprovalStatus.Training, "DF_AIModelVersion_Status")
            .HasSentinel((AiModelApprovalStatus)0);
        builder.Property(e => e.TrainingStartedAt)
            .HasPrecision(3)
            .HasDefaultValueSql("(sysutcdatetime())", "DF_AIModelVersion_StartedAt");
        builder.Property(e => e.TrainingEndedAt).HasPrecision(3);
        builder.Property(e => e.ModelArtifactPath).HasMaxLength(500);
        builder.Property(e => e.FailureMessage).HasMaxLength(1000);
        builder.Property(e => e.DecisionReason).HasMaxLength(500);
        builder.Property(e => e.DecidedAt).HasPrecision(3);

        builder.HasOne(d => d.DecidedByUser)
            .WithMany(p => p.DecidedAiModels)
            .HasForeignKey(d => d.DecidedByUserId)
            .HasConstraintName("FK_AIModelVersion_DecidedBy");

        builder.HasOne(d => d.RequestedByUser)
            .WithMany(p => p.RequestedAiModels)
            .HasForeignKey(d => d.RequestedByUserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_AIModelVersion_RequestedBy");
    }
}

public sealed class ForecastRunConfiguration : IEntityTypeConfiguration<ForecastRun>
{
    public void Configure(EntityTypeBuilder<ForecastRun> builder)
    {
        builder.ToTable("ForecastRun");
        builder.HasKey(e => e.ForecastRunId);

        builder.HasIndex(e => e.StartedAt, "IX_ForecastRun_StartedAt").IsDescending();
        builder.HasIndex(e => e.Status, "UX_ForecastRun_SingleRunning")
            .IsUnique()
            .HasFilter("([Status]=(1))");

        builder.Property(e => e.AiModelVersionId).HasColumnName("AIModelVersionId");
        builder.Property(e => e.Status)
            .HasDefaultValue(ForecastRunStatus.Running, "DF_ForecastRun_Status")
            .HasSentinel((ForecastRunStatus)0);
        builder.Property(e => e.StartedAt)
            .HasPrecision(3)
            .HasDefaultValueSql("(sysutcdatetime())", "DF_ForecastRun_StartedAt");
        builder.Property(e => e.EndedAt).HasPrecision(3);
        builder.Property(e => e.FailureReason).HasMaxLength(1000);

        builder.HasOne(d => d.AiModelVersion)
            .WithMany(p => p.ForecastRuns)
            .HasForeignKey(d => d.AiModelVersionId)
            .HasConstraintName("FK_ForecastRun_ModelVersion");

        builder.HasOne(d => d.RequestedByUser)
            .WithMany(p => p.ForecastRuns)
            .HasForeignKey(d => d.RequestedByUserId)
            .HasConstraintName("FK_ForecastRun_RequestedBy");

        builder.HasOne(d => d.Warehouse)
            .WithMany(p => p.ForecastRuns)
            .HasForeignKey(d => d.WarehouseId)
            .HasConstraintName("FK_ForecastRun_Warehouse");
    }
}

public sealed class ForecastConfiguration : IEntityTypeConfiguration<Forecast>
{
    public void Configure(EntityTypeBuilder<Forecast> builder)
    {
        builder.ToTable("Forecast");
        builder.HasKey(e => e.ForecastId);

        builder.HasIndex(e => new { e.WarehouseId, e.ItemId, e.ForecastStartDate }, "IX_Forecast_Warehouse_Item_Start")
            .IsDescending(false, false, true);
        builder.HasIndex(e => new { e.ForecastRunId, e.WarehouseId, e.ItemId }, "UQ_Forecast_Run_Warehouse_Item").IsUnique();

        builder.Property(e => e.Week1Quantity).HasColumnType("decimal(18, 3)");
        builder.Property(e => e.Week2Quantity).HasColumnType("decimal(18, 3)");
        builder.Property(e => e.Week3Quantity).HasColumnType("decimal(18, 3)");
        builder.Property(e => e.Week4Quantity).HasColumnType("decimal(18, 3)");

        builder.HasOne(d => d.ForecastRun)
            .WithMany(p => p.Forecasts)
            .HasForeignKey(d => d.ForecastRunId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Forecast_Run");

        builder.HasOne(d => d.Item)
            .WithMany(p => p.Forecasts)
            .HasForeignKey(d => d.ItemId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Forecast_Item");

        builder.HasOne(d => d.Warehouse)
            .WithMany(p => p.Forecasts)
            .HasForeignKey(d => d.WarehouseId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Forecast_Warehouse");
    }
}
