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
    Task<Errand?> GetErrandByIdAsync(int id);
    Task<Errand?> CreateErrandAsync(Errand errand);
    Task<Errand?> UpdateErrandAsync(Errand errand);

    // Department methods
    Task<Department?> GetDepartmentByIdAsync(string id);

    // Employee methods
    Task<Employee?> GetEmployeeByIdAsync(string id);

    // Sample Methods
    Task<Sample?> CreateSampleAsync(Sample sample);

    // Picture Methods
    Task<Picture?> CreatePictureAsync(Picture picture);
}