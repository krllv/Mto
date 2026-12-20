namespace Mto.Domain.Model;

public sealed class Employee : Entity
{
    private Employee() { }
    public Employee(string fullName, string position, string email) => Update(fullName, position, email);

    public string FullName { get; private set; } = string.Empty;
    public string Position { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public ICollection<Asset> Assets { get; private set; } = new List<Asset>();

    public void Update(string fullName, string position, string email)
    {
        var validName = Guard.Text(fullName, 200, nameof(fullName));
        var validPosition = Guard.Text(position, 200, nameof(position));
        var validEmail = Guard.Text(email, 254, nameof(email));
        FullName = validName;
        Position = validPosition;
        Email = validEmail;
    }
}
