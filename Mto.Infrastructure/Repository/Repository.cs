using Microsoft.EntityFrameworkCore;
using Mto.Domain.Model;
using Mto.Domain.Repositories;
using Mto.Infrastructure.Data;

namespace Mto.Infrastructure.Repository;

public class Repository<TEntity>(Context context) : IRepository<TEntity> where TEntity : Entity
{
    protected Context Context { get; } = context ?? throw new ArgumentNullException(nameof(context));
    protected DbSet<TEntity> Entities => Context.Set<TEntity>();

    public virtual async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await Entities.FindAsync([id], cancellationToken);

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
        => await Entities.OrderBy(x => x.Id).ToListAsync(cancellationToken);

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        await Entities.AddAsync(entity, cancellationToken);
    }

    // Обновляем только скаляры существующей записи; граф связей не заменяем вслепую.
    public async Task<bool> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        var existing = await Entities.FindAsync([entity.Id], cancellationToken);
        if (existing is null) return false;
        Context.Entry(existing).CurrentValues.SetValues(entity);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await Entities.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        Entities.Remove(entity);
        return true;
    }
}
