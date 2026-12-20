namespace Mto.Domain.Model;

public sealed class Transfer : Entity
{
    private Transfer() { }
    internal Transfer(Asset asset, Room destination, DateTime date, string reason)
    {
        AssetId = asset.Id;
        Asset = asset;
        FromRoomId = asset.RoomId;
        FromRoom = asset.Room;
        ToRoomId = destination.Id;
        ToRoom = destination;
        TransferDate = Guard.Date(date, nameof(date));
        Reason = Guard.Text(reason, 2000, nameof(reason));
    }

    public void CorrectReason(string reason) => Reason = Guard.Text(reason, 2000, nameof(reason));

    public Guid AssetId { get; private set; }
    public Guid? FromRoomId { get; private set; }
    public Guid ToRoomId { get; private set; }
    public DateTime TransferDate { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public Asset Asset { get; private set; } = null!;
    public Room? FromRoom { get; private set; }
    public Room ToRoom { get; private set; } = null!;
}

