using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Mto.Domain.Model;
using Mto.Domain.Repositories;
using Mto.Infrastructure.Data;
using Mto.Infrastructure.Repository;

namespace Mto.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        services.AddDbContext<Context>(options => options.UseSqlServer(connectionString));
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IAssetRepository, AssetRepository>();
        services.AddScoped<IRepository<Asset>>(provider => provider.GetRequiredService<IAssetRepository>());
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<Context>());
        return services;
    }
}
