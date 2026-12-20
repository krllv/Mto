using Mto.Domain.Model;

namespace Mto.Domain.Repositories;

public interface IAssetRepository : IRepository<Asset>
{
    Task<Asset?> GetByInventoryNumberAsync(string inventoryNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Asset>> FindAsync(Guid? roomId = null, Guid? categoryId = null,
        Guid? responsibleEmployeeId = null, CancellationToken cancellationToken = default);
}
