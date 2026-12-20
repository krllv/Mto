using Microsoft.EntityFrameworkCore;
using Mto.Domain.Model;
using Mto.Domain.Repositories;

namespace Mto.Infrastructure.Data;

public sealed class Context(DbContextOptions<Context> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<AssetCategory> AssetCategories => Set<AssetCategory>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<Transfer> Transfers => Set<Transfer>();
    public DbSet<SoftwareProduct> SoftwareProducts => Set<SoftwareProduct>();
    public DbSet<SoftwareInstallation> SoftwareInstallations => Set<SoftwareInstallation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(Context).Assembly);
    }
}
