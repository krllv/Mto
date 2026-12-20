namespace Mto.Domain.Model;

public sealed class AssetCategory : Entity
{
    private AssetCategory() { }
    public AssetCategory(string name, string description) => Update(name, description);

    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public ICollection<Asset> Assets { get; private set; } = new List<Asset>();

    public void Update(string name, string description)
    {
        var validName = Guard.Text(name, 200, nameof(name));
        ArgumentNullException.ThrowIfNull(description);
        if (description.Length > 2000) throw new ArgumentOutOfRangeException(nameof(description));
        Name = validName;
        Description = description.Trim();
    }
}
