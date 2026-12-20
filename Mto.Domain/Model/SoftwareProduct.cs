namespace Mto.Domain.Model;

public sealed class SoftwareProduct : Entity
{
    private SoftwareProduct() { }
    public SoftwareProduct(string name, string version, string licenseType) => Update(name, version, licenseType);

    public string Name { get; private set; } = string.Empty;
    public string Version { get; private set; } = string.Empty;
    public string LicenseType { get; private set; } = string.Empty;
    public ICollection<SoftwareInstallation> Installations { get; private set; } = new List<SoftwareInstallation>();

    public void Update(string name, string version, string licenseType)
    {
        var validName = Guard.Text(name, 200, nameof(name));
        var validVersion = Guard.Text(version, 100, nameof(version));
        var validLicense = Guard.Text(licenseType, 200, nameof(licenseType));
        Name = validName;
        Version = validVersion;
        LicenseType = validLicense;
    }
}
