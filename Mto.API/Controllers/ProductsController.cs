using Mto.Domain.Model;
using Mto.Domain.Repositories;

namespace Mto.API.Controllers;

public record SoftwareProductData(string Name, string Version, string LicenseType, Guid Id = default);

public sealed class ProductsController(IRepository<SoftwareProduct> repo, IUnitOfWork work)
    : CrudController<SoftwareProduct, SoftwareProductData>(repo, work)
{
    protected override SoftwareProductData Read(SoftwareProduct x) => new(x.Name, x.Version, x.LicenseType, x.Id);

    protected override Task<SoftwareProduct> Create(SoftwareProductData d) =>
        Task.FromResult(new SoftwareProduct(d.Name, d.Version, d.LicenseType));

    protected override void Change(SoftwareProduct x, SoftwareProductData d)
    {
        x.Update(d.Name, d.Version, d.LicenseType);
    }
}

