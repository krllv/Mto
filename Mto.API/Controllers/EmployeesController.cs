using Mto.Domain.Model;
using Mto.Domain.Repositories;

namespace Mto.API.Controllers;

public record EmployeeData(string FullName, string Position, string Email, Guid Id = default);

public sealed class EmployeesController(IRepository<Employee> repo, IUnitOfWork work)
    : CrudController<Employee, EmployeeData>(repo, work)
{
    protected override EmployeeData Read(Employee x) => new(x.FullName, x.Position, x.Email, x.Id);

    protected override Task<Employee> Create(EmployeeData d) =>
        Task.FromResult(new Employee(d.FullName, d.Position, d.Email));

    protected override void Change(Employee x, EmployeeData d)
    {
        x.Update(d.FullName, d.Position, d.Email);
    }
}

