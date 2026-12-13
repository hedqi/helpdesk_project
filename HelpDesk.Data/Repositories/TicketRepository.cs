using Project.Models;
using System.Data;
using Microsoft.EntityFrameworkCore;
using Project.Enums;
using TicketStatus = Project.Enums.Status;

namespace Project.Repositories;

public sealed class TicketRepository : ITicketRepository
{
    private readonly TicketsdbContext _context;

    public TicketRepository(TicketsdbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Получает все заявки вместе со связанными данными.
    /// </summary>
    public async Task<IReadOnlyList<Request>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Requests
            .AsNoTracking()
            .Include(r => r.Author)
            .Include(r => r.Equipment)
                .ThenInclude(e => e.Department)
            .Include(r => r.Executor)
            .Include(r => r.Status)
            .Include(r => r.StatusHistories)
                .ThenInclude(h => h.ToStatus)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Получает заявку по идентификатору.
    /// </summary>
    public async Task<Request?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Requests
            .AsNoTracking()
            .Include(r => r.Author)
            .Include(r => r.Equipment)
                .ThenInclude(e => e.Department)
            .Include(r => r.Executor)
            .Include(r => r.Status)
            .Include(r => r.StatusHistories)
                .ThenInclude(h => h.ChangedBy)
            .Include(r => r.StatusHistories)
                .ThenInclude(h => h.FromStatus)
            .Include(r => r.StatusHistories)
                .ThenInclude(h => h.ToStatus)
            .FirstOrDefaultAsync(
                r => r.Id == id,
                cancellationToken);
    }

    /// <summary>
    /// Добавляет новую заявку.
    /// </summary>
    public async Task<int> AddAsync(
        Request request,
        CancellationToken cancellationToken = default)
    {
        await _context.Requests.AddAsync(
            request,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return request.Id;
    }

    /// <summary>
    /// Обновляет редактируемые поля заявки.
    /// Статус и дата создания изменяются отдельными операциями.
    /// </summary>
    public async Task UpdateAsync(
        Request request,
        CancellationToken cancellationToken = default)
    {
        var existingRequest = await _context.Requests
            .FirstOrDefaultAsync(
                r => r.Id == request.Id,
                cancellationToken);

        if (existingRequest is null)
        {
            throw new KeyNotFoundException(
                $"Заявка с идентификатором {request.Id} не найдена.");
        }

        existingRequest.AuthorId = request.AuthorId;
        existingRequest.EquipmentId = request.EquipmentId;
        existingRequest.Title = request.Title;
        existingRequest.Description = request.Description;
        existingRequest.Priority = request.Priority;
        existingRequest.ExecutorId = request.ExecutorId;
        existingRequest.SlaDeadline = request.SlaDeadline;

        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Получает просроченные незавершённые заявки.
    /// </summary>
    public async Task<IReadOnlyList<Request>> GetOverdueAsync(
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken = default)
    {
        var currentUtc = nowUtc.ToUniversalTime();

        return await _context.Requests
            .AsNoTracking()
            .Include(r => r.Author)
            .Include(r => r.Equipment)
            .Include(r => r.Executor)
            .Include(r => r.Status)
            .Where(r =>
                r.SlaDeadline.HasValue &&
                r.SlaDeadline.Value < currentUtc &&
                (r.Status.Name == StatusNames.New ||
                 r.Status.Name == StatusNames.InProgress ||
                 r.Status.Name == StatusNames.Resolved))
            .OrderBy(r => r.SlaDeadline)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Изменяет статус заявки и записывает переход в историю
    /// в рамках одной транзакции.
    /// </summary>
    public async Task<TicketStatusChangedResult> ChangeStatusWithHistoryAsync(
        int requestId,
        int expectedCurrentStatusId,
        int newStatusId,
        int changedById,
        DateTimeOffset changedAtUtc,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        var request = await _context.Requests
            .FirstOrDefaultAsync(
                r => r.Id == requestId,
                cancellationToken);

        if (request is null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return TicketStatusChangedResult.RequestNotFound;
        }

        if (request.StatusId != expectedCurrentStatusId)
        {
            await transaction.RollbackAsync(cancellationToken);
            return TicketStatusChangedResult.StatusChanged;
        }

        var targetStatusExists = await _context.Statuses
            .AnyAsync(
                s => s.Id == newStatusId,
                cancellationToken);

        if (!targetStatusExists)
        {
            await transaction.RollbackAsync(cancellationToken);
            return TicketStatusChangedResult.TargetStatusNotFound;
        }

        var changedByExists = await _context.Employees
            .AnyAsync(
                e => e.Id == changedById && !e.IsDeleted,
                cancellationToken);

        if (!changedByExists)
        {
            await transaction.RollbackAsync(cancellationToken);
            return TicketStatusChangedResult.ChangedByNotFound;
        }

        var previousStatusId = request.StatusId;

        request.StatusId = newStatusId;

        var historyRecord = new StatusHistory
        {
            RequestId = requestId,
            FromStatusId = previousStatusId,
            ToStatusId = newStatusId,
            ChangedById = changedById,
            ChangedAt = changedAtUtc.ToUniversalTime()
        };

        await _context.StatusHistories.AddAsync(
            historyRecord,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return TicketStatusChangedResult.Changed;
    }
    
    public async Task<int?> GetStatusIdAsync(TicketStatus status, CancellationToken cancellationToken = default)
    {
        var statusName = StatusNames.ToDatabaseName(status);

        return await _context.Statuses
            .AsNoTracking()
            .Where(s => s.Name == statusName)
            .Select(s => (int?)s.Id)
            .SingleOrDefaultAsync(cancellationToken);
    }
}