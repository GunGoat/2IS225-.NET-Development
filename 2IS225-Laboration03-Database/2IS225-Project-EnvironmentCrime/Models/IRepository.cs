using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;

namespace _2IS225_Project_EnvironmentCrime.Models;

public interface IRepository
{
    IQueryable<Department> Departments { get; }
    IQueryable<Errand> Errands { get; }
    IQueryable<Employee> Employees { get; }
    IQueryable<ErrandStatus> ErrandStatuses { get; }

    Task<Errand?> GetErrandByIdAsync(int id);
    Task<Errand?> GetErrandByRefNumberAsync(string refNumber);
    Task<Errand?> CreateErrandAsync(Errand errand);
}