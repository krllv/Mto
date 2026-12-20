using Microsoft.AspNetCore.Mvc;
using Mto.Domain.Model;
using Mto.Domain.Repositories;

namespace Mto.API.Controllers;

[ApiController, Route("api/[controller]")]
public abstract class CrudController<T,D>(IRepository<T> repo, IUnitOfWork work) : ControllerBase where T : Entity
{
    protected abstract D Read(T item);
    protected abstract Task<T> Create(D input);
    protected abstract void Change(T item, D input);
    protected virtual Task BeforeDelete(T item) => Task.CompletedTask;

    [HttpGet]
    public async Task<IEnumerable<D>> List() => (await repo.GetAllAsync()).Select(Read);

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id) =>
        await repo.GetByIdAsync(id) is T item ? Ok(Read(item)) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Post(D input)
    {
        var item = await Create(input);
        await repo.AddAsync(item);
        await work.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { item.Id }, Read(item));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Put(Guid id, D input)
    {
        if (await repo.GetByIdAsync(id) is not T item) return NotFound();
        Change(item, input);
        await repo.UpdateAsync(item);
        await work.SaveChangesAsync();
        return Ok(Read(item));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (await repo.GetByIdAsync(id) is not T item) return NotFound();
        await BeforeDelete(item);
        await repo.DeleteAsync(id);
        await work.SaveChangesAsync();
        return NoContent();
    }
}
