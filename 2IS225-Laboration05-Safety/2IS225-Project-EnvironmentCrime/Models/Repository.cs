
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;

namespace _2IS225_Project_EnvironmentCrime.Models;

public class Repository : IRepository
{
    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;

    private const string ErrandIdsCacheKey = "Errand_Ids";
    private const string DepartmentIdsCacheKey = "Department_Ids";
    private const string EmployeeIdsCacheKey = "Employee_Ids";
    private const string ErrandStatusIdsCacheKey = "ErrandStatus_Ids";

    public Repository(ApplicationDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public IQueryable<Department> Departments => _context.Departments;

    public IQueryable<Errand> Errands => _context.Errands;

    public IQueryable<Employee> Employees => _context.Employees;

    public IQueryable<ErrandStatus> ErrandStatuses => _context.ErrandStatuses;

    #region Errand Methods
    public async Task<bool> ErrandExistsAsync(int id)
    {
        if (!_cache.TryGetValue(ErrandIdsCacheKey, out HashSet<int> errandIds))
        {
            errandIds = await _context.Errands
                .AsNoTracking()
                .Select(e => e.ErrandId)
                .ToHashSetAsync();

            _cache.Set(ErrandIdsCacheKey, errandIds, TimeSpan.FromHours(6));
        }

        return errandIds.Contains(id);
    }

    public async Task<Errand?> GetErrandByIdAsync(int id)
    {
        return await Errands
            .Include(errand => errand.Pictures)
            .Include(errand => errand.Samples)
            .FirstOrDefaultAsync(errand => errand.ErrandId == id);
    }

    public async Task<bool> CreateErrandAsync(Errand errand)
    {
        if (errand == null || errand.ErrandId != 0)
            return false;

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // Generate reference number
            var sequence = await _context.Sequences.SingleAsync();
            string refNumber = $"{DateTime.Now.Year}-45-{sequence.CurrentValue}";
            errand.RefNumber = refNumber;

            // Set default status to "Reported" (S_A)
            string StatusIdForReportedErrand = "S_A";
            errand.StatusId = StatusIdForReportedErrand;

            // Add the errand
            await _context.Errands.AddAsync(errand);
            await _context.SaveChangesAsync();

            // Increment sequence for next reference number
            sequence.CurrentValue++;
            await _context.SaveChangesAsync();

            // Commit transaction if the above operations succeed and update cache
            await transaction.CommitAsync();
            if (_cache.TryGetValue(ErrandIdsCacheKey, out HashSet<int> errandIds))
            {
                errandIds.Add(errand.ErrandId);
                _cache.Set(ErrandIdsCacheKey, errandIds, TimeSpan.FromHours(6));
            }
            return true;
        }
        catch (Exception)
        {
            // Rollback transaction if any operation fails
            await transaction.RollbackAsync();
            return false;
        }
    }

    public async Task<bool> UpdateErrandAsync(Errand errand)
    {
        if (errand == null || errand.ErrandId == 0)
            return false;

        try
        {
            _context.Update(errand);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<bool> IsErrandAssignedToEmployeeAsync(int errandId, string employeeId)
    {
        return await _context.Errands
            .AsNoTracking()
            .AnyAsync(e => e.ErrandId == errandId && e.EmployeeId == employeeId);
    }

    public async Task<bool> IsErrandAssignedToDepartmentAsync(int errandId, string departmentId)
    {
        return await _context.Errands
            .AsNoTracking()
            .AnyAsync(e => e.ErrandId == errandId && e.DepartmentId == departmentId);
    }
    #endregion

    #region Department Methods
    public async Task<bool> DepartmentExistsAsync(string id)
    {
        if (!_cache.TryGetValue(DepartmentIdsCacheKey, out HashSet<string> departmentIds))
        {
            departmentIds = await _context.Departments
                .AsNoTracking()
                .Select(d => d.DepartmentId)
                .ToHashSetAsync();

            _cache.Set(DepartmentIdsCacheKey, departmentIds, TimeSpan.FromHours(6));
        }

        return departmentIds.Contains(id);
    }

    public async Task<Department?> GetDepartmentByIdAsync(string id)
    {
        string cacheKey = $"Department_{id}";
        if (_cache.TryGetValue(cacheKey, out Department? cachedDepartment))
        {
            return cachedDepartment;
        }

        var department = await _context.Departments.FirstOrDefaultAsync(d => d.DepartmentId == id);
        if (department != null)
        {
            _cache.Set(cacheKey, department, TimeSpan.FromMinutes(5));
        }

        return department;
    }
    #endregion

    #region Employee Methods
    public async Task<bool> EmployeeExistsAsync(string id)
    {
        if (!_cache.TryGetValue(EmployeeIdsCacheKey, out HashSet<string> employeeIds))
        {
            employeeIds = await _context.Employees
                .AsNoTracking()
                .Select(e => e.EmployeeId)
                .ToHashSetAsync();

            _cache.Set(EmployeeIdsCacheKey, employeeIds, TimeSpan.FromHours(6));
        }

        return employeeIds.Contains(id);
    }

    public async Task<Employee?> GetEmployeeByIdAsync(string id)
    {
        string cacheKey = $"Employee_{id}";
        if (_cache.TryGetValue(cacheKey, out Employee? cachedEmployee))
        {
            return cachedEmployee;
        }

        var employee = await _context.Employees.FirstOrDefaultAsync(e => e.EmployeeId == id);
        if (employee != null)
        {
            _cache.Set(cacheKey, employee, TimeSpan.FromMinutes(5));
        }

        return employee;
    }
    #endregion

    #region ErrandStatus Methods
    public async Task<bool> ErrandStatusExistsAsync(string id)
    {
        if (!_cache.TryGetValue(ErrandStatusIdsCacheKey, out HashSet<string> statusIds))
        {
            statusIds = await _context.ErrandStatuses
                .AsNoTracking()
                .Select(s => s.StatusId)
                .ToHashSetAsync();

            _cache.Set(ErrandStatusIdsCacheKey, statusIds, TimeSpan.FromHours(6));
        }

        return statusIds.Contains(id);
    }

    public async Task<ErrandStatus?> GetErrandStatusByIdAsync(string id)
    {
        string cacheKey = $"Status_{id}";
        if (_cache.TryGetValue(cacheKey, out ErrandStatus? cachedErrandStatus))
        {
            return cachedErrandStatus;
        }

        var errandStatus = await _context.ErrandStatuses.FirstOrDefaultAsync(s => s.StatusId == id);
        if (errandStatus != null)
        {
            _cache.Set(cacheKey, errandStatus, TimeSpan.FromMinutes(5));
        }

        return errandStatus;
    }
    #endregion

    #region Sample Methods
    public async Task<Sample?> CreateSampleAsync(Sample sample)
    {
        if (!Errands.Any(errand => errand.ErrandId == sample.ErrandId) ||
            string.IsNullOrEmpty(sample.SampleName))
        {
            return null;
        }
        await _context.Samples.AddAsync(sample);
        return sample;
    }
    #endregion

    #region Picture Methods
    public async Task<Picture?> CreatePictureAsync(Picture picture)
    {
        if (!Errands.Any(errand => errand.ErrandId == picture.ErrandId) ||
            string.IsNullOrEmpty(picture.PictureName))
        {
            return null;
        }
        await _context.Pictures.AddAsync(picture);
        return picture;
    }
    #endregion
}