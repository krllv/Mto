using Mto.Domain.Model;
using Mto.Domain.Repositories;

namespace Mto.API.Controllers;

public record AssetData(string InventoryNumber, string Name, Guid CategoryId, AssetCondition Condition, Guid? RoomId, Guid? ResponsibleEmployeeId, Guid Id = default);

public sealed class AssetsController(IRepository<Asset> repo, IUnitOfWork work)
    : CrudController<Asset, AssetData>(repo, work)
{
    protected override AssetData Read(Asset x) => new(x.InventoryNumber, x.Name, x.CategoryId, x.Condition, x.RoomId, x.ResponsibleEmployeeId, x.Id);

    protected override Task<Asset> Create(AssetData d) =>
        Task.FromResult(new Asset(d.InventoryNumber, d.Name, d.Condition, d.CategoryId, d.RoomId, d.ResponsibleEmployeeId));

    protected override void Change(Asset x, AssetData d)
    {
        if (x.RoomId != d.RoomId) throw new InvalidOperationException("Для смены аудитории оформите перемещение.");
        x.UpdateDetails(d.InventoryNumber, d.Name, d.Condition, d.CategoryId);
        x.AssignResponsibleEmployee(d.ResponsibleEmployeeId);
    }
}

