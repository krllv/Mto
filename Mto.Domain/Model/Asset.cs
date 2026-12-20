namespace Mto.Domain.Model;

public sealed class Asset : Entity
{
    private readonly List<Transfer> _transfers = [];
    private readonly List<SoftwareInstallation> _installations = [];

    private Asset() { }
    public Asset(string inventoryNumber, string name, AssetCondition condition, Guid categoryId,
        Guid? roomId = null, Guid? responsibleEmployeeId = null)
    {
        UpdateDetails(inventoryNumber, name, condition, categoryId);
        RoomId = Guard.OptionalId(roomId, nameof(roomId));
        ResponsibleEmployeeId = Guard.OptionalId(responsibleEmployeeId, nameof(responsibleEmployeeId));
    }

    public string InventoryNumber { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public AssetCondition Condition { get; private set; }
    public Guid? RoomId { get; private set; }
    public Guid CategoryId { get; private set; }
    public Guid? ResponsibleEmployeeId { get; private set; }
    public Room? Room { get; private set; }
    public AssetCategory Category { get; private set; } = null!;
    public Employee? ResponsibleEmployee { get; private set; }
    public IReadOnlyCollection<Transfer> Transfers => _transfers.AsReadOnly();
    public IReadOnlyCollection<SoftwareInstallation> Installations => _installations.AsReadOnly();

    public void UpdateDetails(string inventoryNumber, string name, AssetCondition condition, Guid categoryId)
    {
        var validNumber = Guard.Text(inventoryNumber, 100, nameof(inventoryNumber));
        var validName = Guard.Text(name, 200, nameof(name));
        if (!Enum.IsDefined(condition)) throw new ArgumentOutOfRangeException(nameof(condition));
        Guard.Id(categoryId, nameof(categoryId));
        InventoryNumber = validNumber;
        Name = validName;
        Condition = condition;
        CategoryId = categoryId;
    }

    public void AssignResponsibleEmployee(Guid? employeeId)
    {
        ResponsibleEmployeeId = Guard.OptionalId(employeeId, nameof(employeeId));
        ResponsibleEmployee = null;
    }

    public void UndoLast(Transfer transfer)
    {
        if (transfer.AssetId != Id || RoomId != transfer.ToRoomId ||
            Transfers.Any(t => t.TransferDate > transfer.TransferDate))
            throw new InvalidOperationException("Можно отменить только последнее перемещение.");
        RoomId = transfer.FromRoomId;
        Room = transfer.FromRoom;
    }

    // Изменение размещения и создание истории составляют одну доменную операцию.
    public Transfer MoveTo(Room destination, DateTime date, string reason)
    {
        ArgumentNullException.ThrowIfNull(destination);
        if (RoomId == destination.Id) throw new InvalidOperationException("Объект уже находится в этой аудитории.");
        if (Transfers.Any(t => t.TransferDate >= date)) throw new InvalidOperationException("Укажите дату позже предыдущего перемещения.");
        var transfer = new Transfer(this, destination, date, reason);
        _transfers.Add(transfer);
        RoomId = destination.Id;
        Room = destination;
        return transfer;
    }
}

