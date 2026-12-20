using Mto.Domain.Model;
using Mto.Domain.Repositories;

namespace Mto.API.Controllers;

public record RoomData(string Number, string Building, int Capacity, Guid Id = default);

public sealed class RoomsController(IRepository<Room> repo, IUnitOfWork work)
    : CrudController<Room, RoomData>(repo, work)
{
    protected override RoomData Read(Room x) => new(x.Number, x.Building, x.Capacity, x.Id);

    protected override Task<Room> Create(RoomData d) =>
        Task.FromResult(new Room(d.Number, d.Building, d.Capacity));

    protected override void Change(Room x, RoomData d)
    {
        x.Update(d.Number, d.Building, d.Capacity);
    }
}

