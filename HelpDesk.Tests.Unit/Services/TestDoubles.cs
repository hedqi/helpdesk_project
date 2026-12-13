using Project.Enums;
using Project.Models;
using Project.Repositories;
using Project.Services;
using TicketStatus = Project.Enums.Status;

namespace HelpDesk.Tests.Unit.Services;

internal sealed class FakeTicketRepository : ITicketRepository
{
    public Request? RequestToReturn { get; set; }
    public Request? AddedRequest { get; private set; }
    public Request? UpdatedRequest { get; private set; }
    public IReadOnlyList<Request> AllRequests { get; set; } = Array.Empty<Request>();
    public IReadOnlyList<Request> OverdueRequests { get; set; } = Array.Empty<Request>();
    public int? StatusId { get; set; } = 1;
    public bool ChangeStatusCalled { get; private set; }
    public DateTimeOffset? ChangedAtUtc { get; private set; }
    public TicketStatusChangedResult ChangeStatusResult { get; set; } = TicketStatusChangedResult.Changed;

    public Task<IReadOnlyList<Request>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(AllRequests);

    public Task<Request?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(RequestToReturn);

    public Task<int> AddAsync(Request request, CancellationToken cancellationToken = default)
    {
        AddedRequest = request;
        request.Id = 100;
        return Task.FromResult(request.Id);
    }

    public Task UpdateAsync(Request request, CancellationToken cancellationToken = default)
    {
        UpdatedRequest = request;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Request>> GetOverdueAsync(
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(OverdueRequests);

    public Task<int?> GetStatusIdAsync(TicketStatus status, CancellationToken cancellationToken = default) =>
        Task.FromResult(StatusId);

    public Task<TicketStatusChangedResult> ChangeStatusWithHistoryAsync(
        int requestId,
        int expectedCurrentStatusId,
        int newStatusId,
        int changedById,
        DateTimeOffset changedAtUtc,
        CancellationToken cancellationToken = default)
    {
        ChangeStatusCalled = true;
        ChangedAtUtc = changedAtUtc;
        return Task.FromResult(ChangeStatusResult);
    }
}

internal sealed class FakeEmployeeRepository : IEmployeeRepository
{
    public Employee? EmployeeToReturn { get; set; } = new()
    {
        Id = 1,
        FullName = "Тестовый сотрудник",
        IsDeleted = false
    };

    public IReadOnlyList<Employee> ActiveEmployees { get; set; } =
    [
        new Employee { Id = 1, FullName = "Тестовый сотрудник", IsDeleted = false }
    ];

    public EmployeeSoftDeleteResult SoftDeleteResult { get; set; } =
        EmployeeSoftDeleteResult.Deleted;

    public bool TrySoftDeleteCalled { get; private set; }

    public Task<IReadOnlyList<Employee>> GetActiveAsync(
        CancellationToken cancellationToken = default) =>
        Task.FromResult(ActiveEmployees);

    public Task<Employee?> GetActiveByIdAsync(
        int id,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(EmployeeToReturn);

    public Task<EmployeeSoftDeleteResult> TrySoftDeleteAsync(
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        TrySoftDeleteCalled = true;
        return Task.FromResult(SoftDeleteResult);
    }
}

internal sealed class FakeEquipmentRepository : IEquipmentRepository
{
    public Equipment? EquipmentToReturn { get; set; } = new()
    {
        Id = 1,
        InventoryNumber = "TEST-001",
        Name = "Тестовое оборудование",
        IsDeleted = false
    };

    public EquipmentSoftDeleteResult SoftDeleteResult { get; set; } =
        EquipmentSoftDeleteResult.Deleted;

    public bool TrySoftDeleteCalled { get; private set; }

    public Task<IReadOnlyList<Equipment>> GetActiveAsync(
        CancellationToken cancellationToken = default)
    {
        var equipment = EquipmentToReturn;

        IReadOnlyList<Equipment> result = equipment is null
            ? Array.Empty<Equipment>()
            : new[] { equipment };

        return Task.FromResult(result);
    }

    public Task<Equipment?> GetActiveByIdAsync(
        int id,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(EquipmentToReturn);

    public Task<EquipmentSoftDeleteResult> TrySoftDeleteAsync(
        int equipmentId,
        CancellationToken cancellationToken = default)
    {
        TrySoftDeleteCalled = true;
        return Task.FromResult(SoftDeleteResult);
    }
}

internal sealed class FakeCommentRepository : ICommentRepository
{
    public List<Comment> Storage { get; } = new();

    public Task<IReadOnlyList<Comment>> GetByRequestIdAsync(
        int requestId,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Comment>>(
            Storage.Where(comment => comment.RequestId == requestId).ToList());

    public Task AddAsync(Comment comment, CancellationToken cancellationToken = default)
    {
        comment.Id = Storage.Count + 1;
        Storage.Add(comment);
        return Task.CompletedTask;
    }
}


internal sealed class FakeClock : IClock
{
    public FakeClock(DateTimeOffset utcNow)
    {
        UtcNow = utcNow;
    }

    public DateTimeOffset UtcNow { get; }
}
