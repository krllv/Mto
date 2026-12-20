namespace Mto.Domain.Model;

public sealed class Room : Entity
{
    private Room() { }
    public Room(string number, string building, int capacity) => Update(number, building, capacity);

    public string Number { get; private set; } = string.Empty;
    public string Building { get; private set; } = string.Empty;
    public int Capacity { get; private set; }
    public ICollection<Asset> Assets { get; private set; } = new List<Asset>();

    public void Update(string number, string building, int capacity)
    {
        var validNumber = Guard.Text(number, 50, nameof(number));
        var validBuilding = Guard.Text(building, 100, nameof(building));
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);
        Number = validNumber;
        Building = validBuilding;
        Capacity = capacity;
    }
}
