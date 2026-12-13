using System.Data;
using Microsoft.EntityFrameworkCore;
using Project.Enums;
using Project.Models;

namespace Project.Repositories;

public sealed class EmployeeRepository : IEmployeeRepository
{
    private readonly TicketsdbContext _context;

    public EmployeeRepository(TicketsdbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Получает всех активных сотрудников.
    /// </summary>
    public async Task<IReadOnlyList<Employee>> GetActiveAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .AsNoTracking()
            .Where(e => !e.IsDeleted)
            .Include(e => e.Department)
            .Include(e => e.Role)
            .OrderBy(e => e.FullName)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Получает активного сотрудника по идентификатору.
    /// </summary>
    public async Task<Employee?> GetActiveByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .AsNoTracking()
            .Where(e => !e.IsDeleted)
            .Include(e => e.Department)
            .Include(e => e.Role)
            .FirstOrDefaultAsync(
                e => e.Id == id,
                cancellationToken);
    }

    /// <summary>
    /// Выполняет мягкое удаление сотрудника.
    /// Удаление запрещено при наличии незакрытых заявок.
    /// </summary>
    public async Task<EmployeeSoftDeleteResult> TrySoftDeleteAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        var employee = await _context.Employees
            .FirstOrDefaultAsync(
                e => e.Id == employeeId && !e.IsDeleted,
                cancellationToken);

        if (employee is null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return EmployeeSoftDeleteResult.NotFound;
        }

        // Closed и Cancelled — терминальные статусы.
        // Остальные статусы означают, что заявка ещё не завершена.
        var hasOpenRequests = await _context.Requests
            .AnyAsync(
                r => r.ExecutorId == employeeId &&
                     r.Status.Name != StatusNames.Closed &&
                     r.Status.Name != StatusNames.Cancelled,
                cancellationToken);

        if (hasOpenRequests)
        {
            await transaction.RollbackAsync(cancellationToken);
            return EmployeeSoftDeleteResult.HasOpenRequests;
        }

        employee.IsDeleted = true;

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return EmployeeSoftDeleteResult.Deleted;
    }
}