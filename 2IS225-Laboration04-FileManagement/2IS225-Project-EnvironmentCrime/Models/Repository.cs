
using Microsoft.EntityFrameworkCore;

namespace _2IS225_Project_EnvironmentCrime.Models;

public class Repository : IRepository
{
    private readonly ApplicationDbContext _context;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
    }

    public IQueryable<Department> Departments => _context.Departments;

    public IQueryable<Errand> Errands => _context.Errands
        .Include(errand => errand.Pictures)
        .Include(errand => errand.Samples);

    public IQueryable<Employee> Employees => _context.Employees;

    public IQueryable<ErrandStatus> ErrandStatuses => _context.ErrandStatuses;

    #region Errand Methods
    public async Task<Errand?> GetErrandByIdAsync(int id) =>
        await Errands.FirstOrDefaultAsync(errand => errand.ErrandId == id);


    public async Task<Errand?> CreateErrandAsync(Errand errand)
    {
        if (errand == null || errand.ErrandId != 0)
            return null;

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

            // Commit transaction if the above operations succeed
            await transaction.CommitAsync();
            return errand;
        }
        catch (Exception)
        {
            // Rollback transaction if any operation fails
            await transaction.RollbackAsync();
            return null;
        }
    }

    public async Task<Errand?> UpdateErrandAsync(Errand errand)
    {
        if (errand == null || errand.ErrandId == 0)
            return null;

        var existingErrand = await GetErrandByIdAsync(errand.ErrandId);

        if (existingErrand == null)
            return null;

        _context.Entry(existingErrand).CurrentValues.SetValues(errand);

        try
        {
            await _context.SaveChangesAsync();
            return existingErrand;
        }
        catch (Exception)
        {
            return null;
        }
    }
    #endregion

    #region Department Methods
    public async Task<Department?> GetDepartmentByIdAsync(string id) =>
        await Departments.FirstOrDefaultAsync(department => department.DepartmentId == id);
    #endregion

    #region Employee Methods
    public async Task<Employee?> GetEmployeeByIdAsync(string id) =>
        Employees.FirstOrDefault(employee => employee.EmployeeId == id);
    #endregion

    #region Sample Methods
    public async Task<Sample?> CreateSampleAsync(Sample sample)
    {
        if(!Errands.Any(errand => errand.ErrandId == sample.ErrandId) || 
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