namespace Mto.Domain.Model;

public sealed class SoftwareInstallation : Entity
{
    private SoftwareInstallation() { }
    public SoftwareInstallation(Guid assetId, Guid softwareProductId, DateTime installedAt, string status)
    {
        AssetId = Guard.Id(assetId, nameof(assetId));
        SoftwareProductId = Guard.Id(softwareProductId, nameof(softwareProductId));
        InstalledAt = Guard.Date(installedAt, nameof(installedAt));
        ChangeStatus(status);
    }

    public Guid AssetId { get; private set; }
    public Guid SoftwareProductId { get; private set; }
    public DateTime InstalledAt { get; private set; }
    public string Status { get; private set; } = string.Empty;
    public Asset Asset { get; private set; } = null!;
    public SoftwareProduct SoftwareProduct { get; private set; } = null!;

    public void ChangeStatus(string status) => Status = Guard.Text(status, 100, nameof(status));
}
