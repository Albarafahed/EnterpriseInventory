using EnterpriseInventory.Domain.Entities.Identity;
using EnterpriseInventory.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnterpriseInventory.Infrastructure.Persistence.Configurations;

public sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("Permission");
        builder.HasKey(e => e.PermissionId);

        builder.HasIndex(e => e.BitValue, "UQ_Permission_BitValue").IsUnique();
        builder.HasIndex(e => e.Name, "UQ_Permission_Name").IsUnique();

        builder.Property(e => e.Name).HasMaxLength(150);
        builder.Property(e => e.Description).HasMaxLength(300);
    }
}

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Role");
        builder.HasKey(e => e.RoleId);

        builder.HasIndex(e => e.Name, "UQ_Role_Name").IsUnique();

        builder.Property(e => e.Name).HasMaxLength(100);
        builder.Property(e => e.Description).HasMaxLength(300);

        builder.Navigation(e => e.Users).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("User");
        builder.HasKey(e => e.UserId);

        builder.HasIndex(e => e.RoleId, "IX_User_RoleId");
        builder.HasIndex(e => e.Status, "IX_User_Status");
        builder.HasIndex(e => e.Username, "UQ_User_Username").IsUnique();

        builder.Property(e => e.Username).HasMaxLength(50);
        builder.Property(e => e.PasswordHash).HasMaxLength(255);
        builder.Property(e => e.FullName).HasMaxLength(150);
        builder.Property(e => e.Status)
            .HasDefaultValue(UserStatus.Active, "DF_User_Status")
            .HasSentinel((UserStatus)0);
        builder.Property(e => e.DisabledAt).HasPrecision(3);

        builder.HasOne(d => d.Role)
            .WithMany(p => p.Users)
            .HasForeignKey(d => d.RoleId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_User_Role");
    }
}
