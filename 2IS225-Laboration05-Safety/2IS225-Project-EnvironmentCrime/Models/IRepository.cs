using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;

namespace _2IS225_Project_EnvironmentCrime.Models;

public interface IRepository
{
    IQueryable<Department> Departments { get; }
    IQueryable<Errand> Errands { get; }
    IQueryable<Employee> Employees { get; }
    IQueryable<ErrandStatus> ErrandStatuses { get; }

    // Errand methods
    Task<bool> ErrandExistsAsync(int id);
    Task<Errand?> GetErrandByIdAsync(int id);
    Task<bool> CreateErrandAsync(Errand errand);
    Task<bool> UpdateErrandAsync(Errand errand);
    Task<bool> IsErrandAssignedToEmployeeAsync(int errandId, string employeeId);
    Task<bool> IsErrandAssignedToDepartmentAsync(int errandId, string departmentId);

    // Department Methods
    Task<bool> DepartmentExistsAsync(string id);
    Task<Department?> GetDepartmentByIdAsync(string id);

    // Employee Methods
    Task<bool> EmployeeExistsAsync(string id);
    Task<Employee?> GetEmployeeByIdAsync(string id);

    // Errand Status Methods
    Task<bool> ErrandStatusExistsAsync(string id);
    Task<ErrandStatus?> GetErrandStatusByIdAsync(string id);

    // Sample Methods
    Task<Sample?> CreateSampleAsync(Sample sample);

    // Picture Methods
    Task<Picture?> CreatePictureAsync(Picture picture);
}