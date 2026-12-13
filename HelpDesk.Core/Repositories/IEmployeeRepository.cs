using Project.Models;

namespace Project.Repositories
{
    public interface IEmployeeRepository
    {
        Task<IReadOnlyList<Employee>> GetActiveAsync(CancellationToken cancellationToken = default);
        Task<Employee?> GetActiveByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<EmployeeSoftDeleteResult> TrySoftDeleteAsync(int employeeId, CancellationToken cancellationToken = default);
    }
}
