using Mto.Domain.Model;
using Mto.Domain.Repositories;

namespace Mto.API.Controllers;

public record AssetCategoryData(string Name, string Description, Guid Id = default);

public sealed class CategoriesController(IRepository<AssetCategory> repo, IUnitOfWork work)
    : CrudController<AssetCategory, AssetCategoryData>(repo, work)
{
    protected override AssetCategoryData Read(AssetCategory x) => new(x.Name, x.Description, x.Id);

    protected override Task<AssetCategory> Create(AssetCategoryData d) =>
        Task.FromResult(new AssetCategory(d.Name, d.Description));

    protected override void Change(AssetCategory x, AssetCategoryData d)
    {
        x.Update(d.Name, d.Description);
    }
}

