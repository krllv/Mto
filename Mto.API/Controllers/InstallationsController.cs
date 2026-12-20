using Mto.Domain.Model;
using Mto.Domain.Repositories;

namespace Mto.API.Controllers;

public record SoftwareInstallationData(Guid AssetId, Guid SoftwareProductId, DateTime InstalledAt, string Status, Guid Id = default);

public sealed class InstallationsController(IRepository<SoftwareInstallation> repo, IUnitOfWork work, IRepository<Asset> assets)
    : CrudController<SoftwareInstallation, SoftwareInstallationData>(repo, work)
{
    protected override SoftwareInstallationData Read(SoftwareInstallation x) => new(x.AssetId, x.SoftwareProductId, x.InstalledAt, x.Status, x.Id);

    protected override async Task<SoftwareInstallation> Create(SoftwareInstallationData d)
    {
        var asset = await assets.GetByIdAsync(d.AssetId) ?? throw new ArgumentException();
        if (!asset.Category.Name.Contains("компьютер", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Выберите имущество категории «Компьютерное оборудование».");
        return new SoftwareInstallation(d.AssetId, d.SoftwareProductId, d.InstalledAt, d.Status);
    }

    protected override void Change(SoftwareInstallation x, SoftwareInstallationData d)
    {
        x.ChangeStatus(d.Status);
    }
}

