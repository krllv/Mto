using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mto.Domain.Model;

namespace Mto.Infrastructure.Data.Configurations;

internal static class EntityConfiguration
{
    public static void Configure<TEntity>(EntityTypeBuilder<TEntity> builder, string table) where TEntity : Entity
    {
        builder.ToTable(table);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
    }
}

public sealed class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        EntityConfiguration.Configure(builder, "Rooms");
        builder.Property(x => x.Number).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Building).HasMaxLength(100).IsRequired();
        builder.ToTable(t => t.HasCheckConstraint("CK_Rooms_Capacity", "[Capacity] >= 0"));
    }
}

public sealed class AssetCategoryConfiguration : IEntityTypeConfiguration<AssetCategory>
{
    public void Configure(EntityTypeBuilder<AssetCategory> builder)
    {
        EntityConfiguration.Configure(builder, "AssetCategories");
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(2000).IsRequired();
    }
}

public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        EntityConfiguration.Configure(builder, "Employees");
        builder.Property(x => x.FullName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Position).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(254).IsRequired();
    }
}

public sealed class AssetConfiguration : IEntityTypeConfiguration<Asset>
{
    public void Configure(EntityTypeBuilder<Asset> builder)
    {
        EntityConfiguration.Configure(builder, "Assets");
        builder.Property(x => x.InventoryNumber).HasMaxLength(100).IsRequired();
        builder.HasIndex(x => x.InventoryNumber).IsUnique();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Condition).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.ToTable(t => t.HasCheckConstraint("CK_Assets_Condition",
            "[Condition] IN ('Available', 'InUse', 'UnderRepair', 'WrittenOff')"));
        builder.HasOne(x => x.Category).WithMany(x => x.Assets)
            .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Room).WithMany(x => x.Assets)
            .HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ResponsibleEmployee).WithMany(x => x.Assets)
            .HasForeignKey(x => x.ResponsibleEmployeeId).OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(x => x.Transfers).HasField("_transfers").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(x => x.Installations).HasField("_installations").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class TransferConfiguration : IEntityTypeConfiguration<Transfer>
{
    public void Configure(EntityTypeBuilder<Transfer> builder)
    {
        EntityConfiguration.Configure(builder, "Transfers");
        builder.Property(x => x.Reason).HasMaxLength(2000).IsRequired();
        builder.Property(x => x.TransferDate).HasColumnType("datetime2");
        builder.HasOne(x => x.Asset).WithMany(x => x.Transfers)
            .HasForeignKey(x => x.AssetId).OnDelete(DeleteBehavior.Restrict);
        // Две независимые связи с Room: отправление необязательно, назначение обязательно.
        builder.HasOne(x => x.FromRoom).WithMany()
            .HasForeignKey(x => x.FromRoomId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ToRoom).WithMany()
            .HasForeignKey(x => x.ToRoomId).OnDelete(DeleteBehavior.Restrict);
        builder.ToTable(t => t.HasCheckConstraint("CK_Transfers_DifferentRooms",
            "[FromRoomId] IS NULL OR [FromRoomId] <> [ToRoomId]"));
        builder.HasIndex(x => new { x.AssetId, x.TransferDate });
    }
}

public sealed class SoftwareProductConfiguration : IEntityTypeConfiguration<SoftwareProduct>
{
    public void Configure(EntityTypeBuilder<SoftwareProduct> builder)
    {
        EntityConfiguration.Configure(builder, "SoftwareProducts");
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Version).HasMaxLength(100).IsRequired();
        builder.Property(x => x.LicenseType).HasMaxLength(200).IsRequired();
    }
}

public sealed class SoftwareInstallationConfiguration : IEntityTypeConfiguration<SoftwareInstallation>
{
    public void Configure(EntityTypeBuilder<SoftwareInstallation> builder)
    {
        EntityConfiguration.Configure(builder, "SoftwareInstallations");
        builder.Property(x => x.Status).HasMaxLength(100).IsRequired();
        builder.Property(x => x.InstalledAt).HasColumnType("datetime2");
        builder.HasOne(x => x.Asset).WithMany(x => x.Installations)
            .HasForeignKey(x => x.AssetId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.SoftwareProduct).WithMany(x => x.Installations)
            .HasForeignKey(x => x.SoftwareProductId).OnDelete(DeleteBehavior.Restrict);
    }
}
