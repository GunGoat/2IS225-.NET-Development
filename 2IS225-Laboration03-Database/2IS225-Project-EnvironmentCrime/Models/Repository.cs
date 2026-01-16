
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
    public IQueryable<Errand> Errands => _context.Errands;
    public IQueryable<Employee> Employees => _context.Employees;
    public IQueryable<ErrandStatus> ErrandStatuses => _context.ErrandStatuses;


    #region Errand Methods
    public async Task<Errand?> GetErrandByIdAsync(int id) =>
        await _context.Errands.FirstOrDefaultAsync(errand => errand.ErrandId == id);

    public async Task<Errand?> GetErrandByRefNumberAsync(string refNumber) =>
        await _context.Errands.FirstOrDefaultAsync(errand => errand.RefNumber == refNumber);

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
    #endregion
}