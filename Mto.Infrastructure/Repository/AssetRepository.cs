using Microsoft.EntityFrameworkCore;
using Mto.Domain.Model;
using Mto.Domain.Repositories;
using Mto.Infrastructure.Data;

namespace Mto.Infrastructure.Repository;

public sealed class AssetRepository(Context context) : Repository<Asset>(context), IAssetRepository
{
    private IQueryable<Asset> Details => Entities
        .Include(x => x.Category).Include(x => x.Room).Include(x => x.ResponsibleEmployee)
        .Include(x => x.Transfers).Include(x => x.Installations).ThenInclude(x => x.SoftwareProduct)
        .AsSplitQuery();

    public override Task<Asset?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Details.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<Asset?> GetByInventoryNumberAsync(string inventoryNumber, CancellationToken cancellationToken = default)
        => Details.SingleOrDefaultAsync(x => x.InventoryNumber == inventoryNumber, cancellationToken);

    public async Task<IReadOnlyList<Asset>> FindAsync(Guid? roomId = null, Guid? categoryId = null,
        Guid? responsibleEmployeeId = null, CancellationToken cancellationToken = default)
    {
        IQueryable<Asset> query = Entities.Include(x => x.Category).Include(x => x.Room)
            .Include(x => x.ResponsibleEmployee);
        if (roomId.HasValue) query = query.Where(x => x.RoomId == roomId);
        if (categoryId.HasValue) query = query.Where(x => x.CategoryId == categoryId);
        if (responsibleEmployeeId.HasValue) query = query.Where(x => x.ResponsibleEmployeeId == responsibleEmployeeId);
        return await query.OrderBy(x => x.InventoryNumber).ToListAsync(cancellationToken);
    }
}
