using EnterpriseInventory.Domain.Entities.Organization;
using EnterpriseInventory.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseInventory.Infrastructure.Persistence.Configurations;

public sealed class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("Warehouse");
        builder.HasKey(e => e.WarehouseId);

        builder.HasIndex(e => e.Code, "UQ_Warehouse_Code").IsUnique();
        builder.HasIndex(e => e.Name, "UQ_Warehouse_Name").IsUnique();

        builder.Property(e => e.Code).HasMaxLength(50);
        builder.Property(e => e.Name).HasMaxLength(150);
        builder.Property(e => e.IsActive).HasDefaultValue(true, "DF_Warehouse_IsActive");
        builder.Property(e => e.CreatedAt)
            .HasPrecision(3)
            .HasDefaultValueSql("(sysutcdatetime())", "DF_Warehouse_CreatedAt");
    }
}

public sealed class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.ToTable("Device");
        builder.HasKey(e => e.DeviceId);

        builder.HasIndex(e => e.WarehouseId, "IX_Device_WarehouseId");
        builder.HasIndex(e => e.Code, "UQ_Device_Code").IsUnique();

        builder.Property(e => e.Code).HasMaxLength(100);
        builder.Property(e => e.Name).HasMaxLength(150);
        builder.Property(e => e.Status)
            .HasDefaultValue(DeviceOperationalStatus.Operational, "DF_Device_Status")
            .HasSentinel((DeviceOperationalStatus)0);
        builder.Property(e => e.ApprovalStatus)
            .HasDefaultValue(DeviceApprovalStatus.Pending, "DF_Device_ApprovalStatus")
            .HasSentinel((DeviceApprovalStatus)0);
        builder.Property(e => e.ActivationStatus)
            .HasDefaultValue(DeviceActivationStatus.Inactive, "DF_Device_ActivationStatus")
            .HasSentinel((DeviceActivationStatus)0);
        builder.Property(e => e.CreatedAt)
            .HasPrecision(3)
            .HasDefaultValueSql("(sysutcdatetime())", "DF_Device_CreatedAt");
        builder.Property(e => e.LastSeenAt).HasPrecision(3);
        builder.Property(e => e.LastSuccessfulSyncAt).HasPrecision(3);

        builder.HasOne(d => d.Warehouse)
            .WithMany(p => p.Devices)
            .HasForeignKey(d => d.WarehouseId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Device_Warehouse");
    }
}

public sealed class UserWarehouseAssignmentConfiguration : IEntityTypeConfiguration<UserWarehouseAssignment>
{
    public void Configure(EntityTypeBuilder<UserWarehouseAssignment> builder)
    {
        builder.ToTable("UserWarehouseAssignment");
        builder.HasKey(e => e.UserWarehouseAssignmentId);

        builder.HasIndex(e => e.WarehouseId, "IX_UserWarehouseAssignment_WarehouseId");
        builder.HasIndex(e => new { e.UserId, e.WarehouseId }, "UX_UserWarehouseAssignment_ActiveUserWarehouse")
            .IsUnique()
            .HasFilter("([UnassignedAt] IS NULL)");

        builder.Property(e => e.AssignedAt)
            .HasPrecision(3)
            .HasDefaultValueSql("(sysutcdatetime())", "DF_UserWarehouseAssignment_AssignedAt");
        builder.Property(e => e.UnassignedAt).HasPrecision(3);

        builder.HasOne(d => d.User)
            .WithMany(p => p.WarehouseAssignments)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_UserWarehouseAssignment_User");

        builder.HasOne(d => d.Warehouse)
            .WithMany(p => p.UserAssignments)
            .HasForeignKey(d => d.WarehouseId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_UserWarehouseAssignment_Warehouse");
    }
}

public sealed class UserDeviceAssignmentConfiguration : IEntityTypeConfiguration<UserDeviceAssignment>
{
    public void Configure(EntityTypeBuilder<UserDeviceAssignment> builder)
    {
        builder.ToTable("UserDeviceAssignment");
        builder.HasKey(e => e.UserDeviceAssignmentId);

        builder.HasIndex(e => e.DeviceId, "IX_UserDeviceAssignment_ActiveByDevice").HasFilter("([UnassignedAt] IS NULL)");
        builder.HasIndex(e => new { e.UserId, e.DeviceId, e.AssignedAt, e.UnassignedAt }, "IX_UserDeviceAssignment_SyncLookup");
        builder.HasIndex(e => e.UserId, "UX_UserDeviceAssignment_ActiveUser")
            .IsUnique()
            .HasFilter("([UnassignedAt] IS NULL)");

        builder.Property(e => e.AssignedAt)
            .HasPrecision(3)
            .HasDefaultValueSql("(sysutcdatetime())", "DF_UserDeviceAssignment_AssignedAt");
        builder.Property(e => e.UnassignedAt).HasPrecision(3);

        builder.HasOne(d => d.Device)
            .WithMany(p => p.UserAssignments)
            .HasForeignKey(d => d.DeviceId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_UserDeviceAssignment_Device");

        // Fixed from scaffold: 1 User can have many historical device assignments
        builder.HasOne(d => d.User)
            .WithMany(p => p.DeviceAssignments)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_UserDeviceAssignment_User");
    }
}
