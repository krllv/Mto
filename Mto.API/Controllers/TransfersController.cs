using Mto.Domain.Model;
using Mto.Domain.Repositories;

namespace Mto.API.Controllers;

public record TransferData(Guid AssetId, Guid? FromRoomId, Guid ToRoomId, DateTime TransferDate, string Reason, Guid Id = default);

public sealed class TransfersController(IRepository<Transfer> repo, IUnitOfWork work, IRepository<Asset> assets, IRepository<Room> rooms)
    : CrudController<Transfer, TransferData>(repo, work)
{
    protected override TransferData Read(Transfer x) => new(x.AssetId, x.FromRoomId, x.ToRoomId, x.TransferDate, x.Reason, x.Id);

    protected override async Task<Transfer> Create(TransferData d)
    {
        var asset = await assets.GetByIdAsync(d.AssetId) ?? throw new ArgumentException();
        var room = await rooms.GetByIdAsync(d.ToRoomId) ?? throw new ArgumentException();
        return asset.MoveTo(room, d.TransferDate, d.Reason);
    }

    protected override void Change(Transfer x, TransferData d)
    {
        x.CorrectReason(d.Reason);
    }

    protected override async Task BeforeDelete(Transfer item)
    {
        var asset = await assets.GetByIdAsync(item.AssetId) ?? throw new ArgumentException();
        asset.UndoLast(item);
    }}

