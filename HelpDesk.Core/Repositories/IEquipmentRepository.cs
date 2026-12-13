using Project.Models;

namespace Project.Repositories
{
    public interface IEquipmentRepository
    {
        Task<IReadOnlyList<Equipment>> GetActiveAsync(CancellationToken cancellationToken = default);
        Task<Equipment?> GetActiveByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<EquipmentSoftDeleteResult> TrySoftDeleteAsync(
            int equipmentId,
            CancellationToken cancellationToken = default);
    }
}
