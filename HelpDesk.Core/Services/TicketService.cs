using Project.Enums;
using Project.Exceptions;
using Project.Models;
using Project.Repositories;

using TicketPriority = Project.Enums.Priority;
using TicketStatus = Project.Enums.Status;

namespace Project.Services;

public sealed class TicketService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEquipmentRepository _equipmentRepository;
    private readonly ICommentRepository _commentRepository;
    private readonly SlaCalculator _slaCalculator;
    private readonly StatusTransitionValidator _statusTransitionValidator;
    private readonly IClock _clock;

    public TicketService(
        ITicketRepository ticketRepository,
        IEmployeeRepository employeeRepository,
        IEquipmentRepository equipmentRepository,
        ICommentRepository commentRepository,
        SlaCalculator slaCalculator,
        StatusTransitionValidator statusTransitionValidator,
        IClock clock)
    {
        _ticketRepository = ticketRepository;
        _employeeRepository = employeeRepository;
        _equipmentRepository = equipmentRepository;
        _commentRepository = commentRepository;
        _slaCalculator = slaCalculator;
        _statusTransitionValidator = statusTransitionValidator;
        _clock = clock;
    }

    /// <summary>
    /// Создаёт новую заявку.
    /// </summary>
    public async Task<int> CreateTicketAsync(
        int authorId,
        int equipmentId,
        string? title,
        string? description,
        TicketPriority priority,
        int? executorId = null,
        CancellationToken cancellationToken = default)
    {
        // Проверка заголовка.
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException(
                "Заголовок заявки не может быть пустым.");
        }

        title = title.Trim();

        if (title.Length > 200)
        {
            throw new DomainException(
                "Заголовок заявки не должен превышать 200 символов.");
        }

        // Проверка описания.
        description ??= string.Empty;

        if (description.Length > 2000)
        {
            throw new DomainException(
                "Описание заявки не должно превышать 2000 символов.");
        }

        // Проверка приоритета.
        if (!Enum.IsDefined(priority))
        {
            throw new DomainException(
                "Указан неизвестный приоритет заявки.");
        }

        // Проверка автора.
        var author = await _employeeRepository.GetActiveByIdAsync(
            authorId,
            cancellationToken);

        if (author is null)
        {
            throw new NotFoundException(
                $"Активный сотрудник с ID {authorId} не найден.");
        }

        // Проверка оборудования.
        var equipment = await _equipmentRepository.GetActiveByIdAsync(
            equipmentId,
            cancellationToken);

        if (equipment is null)
        {
            throw new NotFoundException(
                $"Активное оборудование с ID {equipmentId} не найдено.");
        }

        // Проверка исполнителя, если он указан.
        if (executorId.HasValue)
        {
            var executor = await _employeeRepository.GetActiveByIdAsync(
                executorId.Value,
                cancellationToken);

            if (executor is null)
            {
                throw new NotFoundException(
                    $"Активный исполнитель с ID {executorId.Value} не найден.");
            }
        }

        // Получение реального ID статуса New из БД.
        var newStatusId = await _ticketRepository.GetStatusIdAsync(
            TicketStatus.New,
            cancellationToken);

        if (!newStatusId.HasValue)
        {
            throw new NotFoundException(
                "Статус «Новая» отсутствует в справочнике.");
        }

        // Создание заявки и расчёт SLA.
        var createdAt = _clock.UtcNow;

        var request = new Request
        {
            AuthorId = authorId,
            EquipmentId = equipmentId,
            Title = title,
            Description = description,
            Priority = priority,
            StatusId = newStatusId.Value,
            CreatedAt = createdAt,
            ExecutorId = executorId,
            SlaDeadline = _slaCalculator.CalculateSlaDeadline(
                createdAt,
                priority)
        };

        return await _ticketRepository.AddAsync(
            request,
            cancellationToken);
    }
    
    /// <summary>
    /// Обновляет данные существующей заявки.
    /// Статус и дата создания не изменяются.
    /// </summary>
    public async Task UpdateTicketAsync(
        int requestId,
        int authorId,
        int equipmentId,
        string? title,
        string? description,
        TicketPriority priority,
        int? executorId = null,
        CancellationToken cancellationToken = default)
    {
        var request = await _ticketRepository.GetByIdAsync(
            requestId,
            cancellationToken);

        if (request is null)
        {
            throw new NotFoundException(
                $"Заявка с ID {requestId} не найдена.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException(
                "Заголовок заявки не может быть пустым.");
        }

        title = title.Trim();

        if (title.Length > 200)
        {
            throw new DomainException(
                "Заголовок заявки не должен превышать 200 символов.");
        }

        description ??= string.Empty;

        if (description.Length > 2000)
        {
            throw new DomainException(
                "Описание заявки не должно превышать 2000 символов.");
        }

        if (!Enum.IsDefined(priority))
        {
            throw new DomainException(
                "Указан неизвестный приоритет заявки.");
        }

        var author = await _employeeRepository.GetActiveByIdAsync(
            authorId,
            cancellationToken);

        if (author is null)
        {
            throw new NotFoundException(
                $"Активный сотрудник с ID {authorId} не найден.");
        }

        var equipment = await _equipmentRepository.GetActiveByIdAsync(
            equipmentId,
            cancellationToken);

        if (equipment is null)
        {
            throw new NotFoundException(
                $"Активное оборудование с ID {equipmentId} не найдено.");
        }

        if (executorId.HasValue)
        {
            var executor = await _employeeRepository.GetActiveByIdAsync(
                executorId.Value,
                cancellationToken);

            if (executor is null)
            {
                throw new NotFoundException(
                    $"Активный исполнитель с ID {executorId.Value} не найден.");
            }
        }

        request.AuthorId = authorId;
        request.EquipmentId = equipmentId;
        request.Title = title;
        request.Description = description;
        request.Priority = priority;
        request.ExecutorId = executorId;

        // SLA пересчитывается от первоначальной даты создания.
        request.SlaDeadline = _slaCalculator.CalculateSlaDeadline(
            request.CreatedAt,
            priority);

        await _ticketRepository.UpdateAsync(
            request,
            cancellationToken);
    }

    /// <summary>
    /// Назначает или снимает исполнителя заявки.
    /// </summary>
    public async Task AssignExecutorAsync(
        int requestId,
        int? executorId,
        CancellationToken cancellationToken = default)
    {
        var request = await _ticketRepository.GetByIdAsync(
            requestId,
            cancellationToken);

        if (request is null)
        {
            throw new NotFoundException(
                $"Заявка с ID {requestId} не найдена.");
        }

        if (executorId.HasValue)
        {
            var executor = await _employeeRepository.GetActiveByIdAsync(
                executorId.Value,
                cancellationToken);

            if (executor is null)
            {
                throw new NotFoundException(
                    $"Активный сотрудник с ID {executorId.Value} не найден.");
            }
        }

        request.ExecutorId = executorId;

        await _ticketRepository.UpdateAsync(
            request,
            cancellationToken);
    }

    /// <summary>
    /// Изменяет статус заявки с проверкой допустимости перехода.
    /// История перехода сохраняется в транзакции репозитория.
    /// </summary>
    public async Task ChangeStatusAsync(
        int requestId,
        TicketStatus newStatus,
        int changedById,
        CancellationToken cancellationToken = default)
    {
        var request = await _ticketRepository.GetByIdAsync(
            requestId,
            cancellationToken);

        if (request is null)
        {
            throw new NotFoundException(
                $"Заявка с ID {requestId} не найдена.");
        }

        if (!Enum.IsDefined(newStatus))
        {
            throw new DomainException(
                "Указан неизвестный статус заявки.");
        }

        TicketStatus currentStatus;

        try
        {
            currentStatus = StatusNames.FromDatabaseName(
                request.Status.Name);
        }
        catch (ArgumentException ex)
        {
            throw new DomainException(
                "У заявки установлен неизвестный статус.",
                ex);
        }

        if (!_statusTransitionValidator.IsTransitionAllowed(
                currentStatus,
                newStatus))
        {
            throw new DomainException(
                $"Недопустимый переход статуса: " +
                $"{request.Status.Name} → " +
                $"{StatusNames.ToDatabaseName(newStatus)}.");
        }

        var targetStatusId = await _ticketRepository.GetStatusIdAsync(
            newStatus,
            cancellationToken);

        if (!targetStatusId.HasValue)
        {
            throw new NotFoundException(
                $"Статус «{StatusNames.ToDatabaseName(newStatus)}» " +
                "не найден в справочнике.");
        }

        var result = await _ticketRepository.ChangeStatusWithHistoryAsync(
            requestId,
            request.StatusId,
            targetStatusId.Value,
            changedById,
            _clock.UtcNow,
            cancellationToken);

        switch (result)
        {
            case TicketStatusChangedResult.Changed:
                return;

            case TicketStatusChangedResult.RequestNotFound:
                throw new NotFoundException(
                    $"Заявка с ID {requestId} не найдена.");

            case TicketStatusChangedResult.StatusChanged:
                throw new DomainException(
                    "Статус заявки уже был изменён другим пользователем. " +
                    "Обновите данные и повторите операцию.");

            case TicketStatusChangedResult.TargetStatusNotFound:
                throw new NotFoundException(
                    "Целевой статус не найден.");

            case TicketStatusChangedResult.ChangedByNotFound:
                throw new NotFoundException(
                    $"Сотрудник с ID {changedById} не найден.");

            default:
                throw new DomainException(
                    "Не удалось изменить статус заявки.");
        }
    }

    /// <summary>
    /// Возвращает просроченные незакрытые заявки.
    /// </summary>
    public Task<IReadOnlyList<Request>> GetOverdueTicketsAsync(DateTimeOffset? nowUtc = null, CancellationToken cancellationToken = default)
    {
        return _ticketRepository.GetOverdueAsync(
            nowUtc ?? _clock.UtcNow,
            cancellationToken);
    }

    /// <summary>
    /// Формирует статистику по заявкам.
    /// </summary>
    public async Task<TicketStatistics> GetStatisticsAsync(
        DateTimeOffset? nowUtc = null,
        CancellationToken cancellationToken = default)
    {
        var currentTime = nowUtc ?? _clock.UtcNow;

        var tickets = await _ticketRepository.GetAllAsync(
            cancellationToken);

        var overdueTickets = await _ticketRepository.GetOverdueAsync(
            currentTime,
            cancellationToken);

        // Количество заявок по каждому статусу.
        var ticketsByStatus = tickets
            .GroupBy(ticket => ticket.Status.Name)
            .ToDictionary(
                group => group.Key,
                group => group.Count());

        // Время от создания заявки до её окончательного выполнения.
        var completionTimes = new List<TimeSpan>();

        foreach (var ticket in tickets)
        {
            var completedAt = ticket.StatusHistories
                .Where(history =>
                    history.ToStatus.Name == StatusNames.Closed)
                .OrderBy(history => history.ChangedAt)
                .Select(history => (DateTimeOffset?)history.ChangedAt)
                .FirstOrDefault();

            if (completedAt.HasValue &&
                completedAt.Value >= ticket.CreatedAt)
            {
                completionTimes.Add(
                    completedAt.Value - ticket.CreatedAt);
            }
        }

        // Среднее время выполнения заявок.
        TimeSpan? averageResolutionTime = completionTimes.Count > 0
            ? TimeSpan.FromTicks(
                (long)completionTimes.Average(duration => duration.Ticks))
            : null;

        return new TicketStatistics
        {
            TicketsByStatus = ticketsByStatus,
            AverageResolutionTime = averageResolutionTime,
            OverdueTicketsCount = overdueTickets.Count
        };
    }

    /// <summary>
    /// Выполняет мягкое удаление сотрудника.
    /// </summary>
    public async Task SoftDeleteEmployeeAsync(
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        var result = await _employeeRepository.TrySoftDeleteAsync(
            employeeId,
            cancellationToken);

        switch (result)
        {
            case EmployeeSoftDeleteResult.Deleted:
                return;

            case EmployeeSoftDeleteResult.NotFound:
                throw new NotFoundException(
                    $"Активный сотрудник с ID {employeeId} не найден.");

            case EmployeeSoftDeleteResult.HasOpenRequests:
                throw new DomainException(
                    "Нельзя удалить сотрудника: на него назначены " +
                    "незакрытые заявки.");

            default:
                throw new DomainException(
                    "Не удалось удалить сотрудника.");
        }
    }


    /// <summary>
    /// Выполняет мягкое удаление оборудования.
    /// </summary>
    public async Task SoftDeleteEquipmentAsync(
        int equipmentId,
        CancellationToken cancellationToken = default)
    {
        var result = await _equipmentRepository.TrySoftDeleteAsync(
            equipmentId,
            cancellationToken);

        switch (result)
        {
            case EquipmentSoftDeleteResult.Deleted:
                return;

            case EquipmentSoftDeleteResult.NotFound:
                throw new NotFoundException(
                    $"Активное оборудование с ID {equipmentId} не найдено.");

            default:
                throw new DomainException(
                    "Не удалось удалить оборудование.");
        }
    }

    /// <summary>
    /// Получает комментарии к заявке.
    /// </summary>
    public async Task<IReadOnlyList<Comment>> GetCommentsAsync(
        int requestId,
        CancellationToken cancellationToken = default)
    {
        var request = await _ticketRepository.GetByIdAsync(
            requestId,
            cancellationToken);

        if (request is null)
        {
            throw new NotFoundException(
                $"Заявка с ID {requestId} не найдена.");
        }

        return await _commentRepository.GetByRequestIdAsync(
            requestId,
            cancellationToken);
    }

    /// <summary>
    /// Добавляет комментарий к существующей заявке.
    /// </summary>
    public async Task AddCommentAsync(
        int requestId,
        int authorId,
        string? commentText,
        CancellationToken cancellationToken = default)
    {
        var request = await _ticketRepository.GetByIdAsync(
            requestId,
            cancellationToken);

        if (request is null)
        {
            throw new NotFoundException(
                $"Заявка с ID {requestId} не найдена.");
        }

        if (string.IsNullOrWhiteSpace(commentText))
        {
            throw new DomainException(
                "Текст комментария не может быть пустым.");
        }

        commentText = commentText.Trim();

        if (commentText.Length > 2000)
        {
            throw new DomainException(
                "Комментарий не должен превышать 2000 символов.");
        }

        var author = await _employeeRepository.GetActiveByIdAsync(
            authorId,
            cancellationToken);

        if (author is null)
        {
            throw new NotFoundException(
                $"Активный сотрудник с ID {authorId} не найден.");
        }

        var comment = new Comment
        {
            RequestId = requestId,
            AuthorId = authorId,
            CommentText = commentText,
            CreatedAt = _clock.UtcNow
        };

        await _commentRepository.AddAsync(comment, cancellationToken);
    }

    /// <summary>
    /// Получает все заявки для отображения в интерфейсе.
    /// </summary>
    public Task<IReadOnlyList<Request>> GetAllTicketsAsync(CancellationToken cancellationToken = default)
    {
        return _ticketRepository.GetAllAsync(cancellationToken);
    }
    
    /// <summary>
    /// Получает список активных сотрудников.
    /// </summary>
    public Task<IReadOnlyList<Employee>> GetActiveEmployeesAsync(CancellationToken cancellationToken = default)
    {
        return _employeeRepository.GetActiveAsync(cancellationToken);
    }
    
    /// <summary>
    /// Получает список активного оборудования.
    /// </summary>
    public Task<IReadOnlyList<Equipment>> GetActiveEquipmentAsync(CancellationToken cancellationToken = default)
    {
        return _equipmentRepository.GetActiveAsync(cancellationToken);
    }
}