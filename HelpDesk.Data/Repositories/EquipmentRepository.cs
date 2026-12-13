using Microsoft.EntityFrameworkCore;
using Project.Models;

namespace Project.Repositories;

public sealed class EquipmentRepository : IEquipmentRepository
{
    private readonly TicketsdbContext _context;

    public EquipmentRepository(TicketsdbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Получает всё активное оборудование.
    /// </summary>
    public async Task<IReadOnlyList<Equipment>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Equipment
            .AsNoTracking()
            .Where(e => !e.IsDeleted)
            .Include(e => e.Department)
            .OrderBy(e => e.InventoryNumber)
            .ThenBy(e => e.Name)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Получает активное оборудование по идентификатору.
    /// </summary>
    public async Task<Equipment?> GetActiveByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Equipment
            .AsNoTracking()
            .Where(e => !e.IsDeleted)
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }


    /// <summary>
    /// Выполняет мягкое удаление оборудования.
    /// Запись остаётся в БД, но больше не попадает в активные справочники.
    /// </summary>
    public async Task<EquipmentSoftDeleteResult> TrySoftDeleteAsync(
        int equipmentId,
        CancellationToken cancellationToken = default)
    {
        var equipment = await _context.Equipment
            .FirstOrDefaultAsync(
                e => e.Id == equipmentId && !e.IsDeleted,
                cancellationToken);

        if (equipment is null)
        {
            return EquipmentSoftDeleteResult.NotFound;
        }

        equipment.IsDeleted = true;

        await _context.SaveChangesAsync(cancellationToken);

        return EquipmentSoftDeleteResult.Deleted;
    }
}