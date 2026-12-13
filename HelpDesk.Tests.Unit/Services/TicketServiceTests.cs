using Project.Enums;
using Project.Exceptions;
using Project.Models;
using Project.Repositories;
using Project.Services;
using Xunit;
using TicketStatus = Project.Enums.Status;

namespace HelpDesk.Tests.Unit.Services;

public sealed class TicketServiceTests
{
    [Fact]
    public async Task CreateTicketAsync_EmptyTitle_ThrowsDomainException()
    {
        // Arrange
        var service = CreateService();

        // Act
        var exception = await Assert.ThrowsAsync<DomainException>(() =>
            service.CreateTicketAsync(1, 1, " ", "описание", Priority.Normal));

        // Assert
        Assert.Equal(
            (typeof(DomainException), "Заголовок заявки не может быть пустым."),
            (exception.GetType(), exception.Message));
    }

    [Fact]
    public async Task CreateTicketAsync_TitleLongerThan200_ThrowsDomainException()
    {
        // Arrange
        var service = CreateService();

        // Act / Assert
        await Assert.ThrowsAsync<DomainException>(() =>
            service.CreateTicketAsync(1, 1, new string('A', 201), "", Priority.Normal));
    }

    [Fact]
    public async Task CreateTicketAsync_DescriptionLongerThan2000_ThrowsDomainException()
    {
        // Arrange
        var service = CreateService();

        // Act
        var exception = await Assert.ThrowsAsync<DomainException>(() =>
            service.CreateTicketAsync(1, 1, "Заявка", new string('A', 2001), Priority.Normal));

        // Assert
        Assert.Equal(
            (typeof(DomainException), "Описание заявки не должно превышать 2000 символов."),
            (exception.GetType(), exception.Message));
    }

    [Fact]
    public async Task CreateTicketAsync_UnknownPriority_ThrowsDomainException()
    {
        // Arrange
        var service = CreateService();

        // Act / Assert
        await Assert.ThrowsAsync<DomainException>(() =>
            service.CreateTicketAsync(1, 1, "Заявка", "", (Priority)999));
    }

    [Fact]
    public async Task CreateTicketAsync_ValidInput_PersistsNewRequest()
    {
        // Arrange
        var ticketRepository = new FakeTicketRepository();
        var service = CreateService(ticketRepository: ticketRepository);

        // Act
        var id = await service.CreateTicketAsync(
            1, 1, "Проверка оборудования", "Описание", Priority.High);

        // Assert
        Assert.Equal(100, id);
        Assert.NotNull(ticketRepository.AddedRequest);
        Assert.Equal(
            (1, Priority.High, FixedNow, (DateTimeOffset?)FixedNow.AddHours(8)),
            (ticketRepository.AddedRequest!.StatusId,
             ticketRepository.AddedRequest.Priority,
             ticketRepository.AddedRequest.CreatedAt,
             ticketRepository.AddedRequest.SlaDeadline));
    }

    [Fact]
    public async Task CreateTicketAsync_UnknownAuthor_ThrowsNotFoundException()
    {
        // Arrange
        var employees = new FakeEmployeeRepository { EmployeeToReturn = null };
        var service = CreateService(employeeRepository: employees);

        // Act / Assert
        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.CreateTicketAsync(1, 1, "Заявка", "", Priority.Normal));
    }

    [Fact]
    public async Task AssignExecutorAsync_MissingRequest_ThrowsNotFoundException()
    {
        // Arrange
        var service = CreateService();

        // Act / Assert
        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.AssignExecutorAsync(999, 1));
    }

    [Fact]
    public async Task AssignExecutorAsync_ValidRequest_UpdatesExecutor()
    {
        // Arrange
        var request = NewRequest(TicketStatus.New, StatusNames.New);
        var tickets = new FakeTicketRepository { RequestToReturn = request };
        var service = CreateService(ticketRepository: tickets);

        // Act
        await service.AssignExecutorAsync(10, 1);

        // Assert
        Assert.NotNull(tickets.UpdatedRequest);
        Assert.Equal((int?)1, tickets.UpdatedRequest!.ExecutorId);
    }

    [Fact]
    public async Task UpdateTicketAsync_ValidRequest_ChangesEditableFieldsButPreservesStatusAndCreatedAt()
    {
        // Arrange
        var createdAt = new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero);
        var request = NewRequest(TicketStatus.InProgress, StatusNames.InProgress);
        request.CreatedAt = createdAt;
        request.StatusId = 2;

        var tickets = new FakeTicketRepository { RequestToReturn = request };
        var service = CreateService(ticketRepository: tickets);

        // Act
        await service.UpdateTicketAsync(
            request.Id, 1, 1, "Изменённый заголовок", "Новое описание",
            Priority.Critical, 1);

        // Assert
        Assert.NotNull(tickets.UpdatedRequest);
        Assert.Equal("Изменённый заголовок", tickets.UpdatedRequest!.Title);
        Assert.Equal(2, tickets.UpdatedRequest.StatusId);
        Assert.Equal(createdAt, tickets.UpdatedRequest.CreatedAt);
        Assert.Equal<DateTimeOffset?>(createdAt.AddHours(4), tickets.UpdatedRequest.SlaDeadline);
    }

    [Fact]
    public async Task ChangeStatusAsync_ClosedToNew_ThrowsDomainException()
    {
        // Arrange
        var request = NewRequest(TicketStatus.Closed, StatusNames.Closed);
        var tickets = new FakeTicketRepository { RequestToReturn = request };
        var service = CreateService(ticketRepository: tickets);

        // Act
        await Assert.ThrowsAsync<DomainException>(() =>
            service.ChangeStatusAsync(request.Id, TicketStatus.New, 1));

        // Assert
        Assert.False(tickets.ChangeStatusCalled);
    }

    [Fact]
    public async Task ChangeStatusAsync_AllowedTransition_StoresStatusHistory()
    {
        // Arrange
        var request = NewRequest(TicketStatus.New, StatusNames.New);
        var tickets = new FakeTicketRepository { RequestToReturn = request, StatusId = 2 };
        var service = CreateService(ticketRepository: tickets);

        // Act
        await service.ChangeStatusAsync(request.Id, TicketStatus.InProgress, 1);

        // Assert
        Assert.Equal((true, (DateTimeOffset?)FixedNow),
            (tickets.ChangeStatusCalled, tickets.ChangedAtUtc));
    }

    [Fact]
    public async Task SoftDeleteEmployeeAsync_WithOpenRequests_ThrowsDomainException()
    {
        // Arrange
        var employees = new FakeEmployeeRepository
        {
            SoftDeleteResult = EmployeeSoftDeleteResult.HasOpenRequests
        };
        var service = CreateService(employeeRepository: employees);

        // Act / Assert
        await Assert.ThrowsAsync<DomainException>(() =>
            service.SoftDeleteEmployeeAsync(1));
    }

    [Fact]
    public async Task SoftDeleteEmployeeAsync_DeletedEmployee_CompletesSuccessfully()
    {
        // Arrange
        var employees = new FakeEmployeeRepository
        {
            SoftDeleteResult = EmployeeSoftDeleteResult.Deleted
        };
        var service = CreateService(employeeRepository: employees);

        // Act
        await service.SoftDeleteEmployeeAsync(1);

        // Assert
        Assert.True(employees.TrySoftDeleteCalled);
    }


    [Fact]
    public async Task SoftDeleteEquipmentAsync_ExistingEquipment_SetsSoftDeleteResult()
    {
        // Arrange
        var equipment = new FakeEquipmentRepository();
        var service = CreateService(equipmentRepository: equipment);

        // Act
        await service.SoftDeleteEquipmentAsync(1);

        // Assert
        Assert.True(equipment.TrySoftDeleteCalled);
    }

    [Fact]
    public async Task SoftDeleteEquipmentAsync_EquipmentNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var equipment = new FakeEquipmentRepository
        {
            SoftDeleteResult = EquipmentSoftDeleteResult.NotFound
        };
        var service = CreateService(equipmentRepository: equipment);

        // Act
        var action = () => service.SoftDeleteEquipmentAsync(999);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(action);
    }

    [Fact]
    public async Task AddCommentAsync_EmptyText_ThrowsDomainException()
    {
        // Arrange
        var request = NewRequest(TicketStatus.New, StatusNames.New);
        var tickets = new FakeTicketRepository { RequestToReturn = request };
        var service = CreateService(ticketRepository: tickets);

        // Act / Assert
        await Assert.ThrowsAsync<DomainException>(() =>
            service.AddCommentAsync(request.Id, 1, "  "));
    }

    [Fact]
    public async Task AddCommentAsync_ValidText_SavesComment()
    {
        // Arrange
        var request = NewRequest(TicketStatus.New, StatusNames.New);
        var tickets = new FakeTicketRepository { RequestToReturn = request };
        var comments = new FakeCommentRepository();
        var service = CreateService(
            ticketRepository: tickets,
            commentRepository: comments);

        // Act
        await service.AddCommentAsync(request.Id, 1, "Проверка выполнена");

        // Assert
        var saved = Assert.Single(comments.Storage);
        Assert.Equal(request.Id, saved.RequestId);
        Assert.Equal("Проверка выполнена", saved.CommentText);
    }

    [Fact]
    public async Task GetOverdueTicketsAsync_DelegatesToRepository()
    {
        // Arrange
        var overdue = NewRequest(TicketStatus.New, StatusNames.New);
        var tickets = new FakeTicketRepository { OverdueRequests = [overdue] };
        var service = CreateService(ticketRepository: tickets);

        // Act
        var result = await service.GetOverdueTicketsAsync();

        // Assert
        Assert.Single(result);
        Assert.Equal(overdue.Id, result[0].Id);
    }

    [Fact]
    public async Task GetStatisticsAsync_EmptyRepository_ReturnsEmptyStatistics()
    {
        // Arrange
        var service = CreateService();

        // Act
        var statistics = await service.GetStatisticsAsync();

        // Assert
        Assert.Empty(statistics.TicketsByStatus);
        Assert.Null(statistics.AverageResolutionTime);
        Assert.Equal(0, statistics.OverdueTicketsCount);
    }


    [Fact]
    public async Task AssignExecutorAsync_InactiveExecutor_ThrowsNotFoundException()
    {
        // Arrange
        var request = NewRequest(TicketStatus.New, StatusNames.New);
        var tickets = new FakeTicketRepository { RequestToReturn = request };
        var employees = new FakeEmployeeRepository { EmployeeToReturn = null };
        var service = CreateService(ticketRepository: tickets, employeeRepository: employees);

        // Act
        var action = () => service.AssignExecutorAsync(request.Id, 99);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(action);
    }

    [Fact]
    public async Task UpdateTicketAsync_MissingRequest_ThrowsNotFoundException()
    {
        // Arrange
        var service = CreateService();

        // Act
        var action = () => service.UpdateTicketAsync(
            999, 1, 1, "Заголовок", "Описание", Priority.Normal);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(action);
    }

    [Fact]
    public async Task ChangeStatusAsync_ChangedByNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var request = NewRequest(TicketStatus.New, StatusNames.New);
        var tickets = new FakeTicketRepository
        {
            RequestToReturn = request,
            StatusId = 2,
            ChangeStatusResult = TicketStatusChangedResult.ChangedByNotFound
        };
        var service = CreateService(ticketRepository: tickets);

        // Act
        var action = () => service.ChangeStatusAsync(
            request.Id, TicketStatus.InProgress, 999);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(action);
    }

    [Fact]
    public async Task SoftDeleteEmployeeAsync_EmployeeNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var employees = new FakeEmployeeRepository
        {
            SoftDeleteResult = EmployeeSoftDeleteResult.NotFound
        };
        var service = CreateService(employeeRepository: employees);

        // Act
        var action = () => service.SoftDeleteEmployeeAsync(999);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(action);
    }

    [Fact]
    public async Task GetOverdueTicketsAsync_NoOverdueRequests_ReturnsEmptyList()
    {
        // Arrange
        var service = CreateService();

        // Act
        var result = await service.GetOverdueTicketsAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetStatisticsAsync_CompletedRequest_ReturnsAverageCompletionTime()
    {
        // Arrange
        var completed = NewRequest(TicketStatus.Closed, StatusNames.Closed);
        completed.StatusHistories.Add(new StatusHistory
        {
            ToStatus = new Project.Models.Status
            {
                Id = (int)TicketStatus.Closed + 1,
                Name = StatusNames.Closed
            },
            ChangedAt = FixedNow.AddDays(1)
        });

        var tickets = new FakeTicketRepository
        {
            AllRequests = [completed],
            OverdueRequests = []
        };
        var service = CreateService(ticketRepository: tickets);

        // Act
        var statistics = await service.GetStatisticsAsync();

        // Assert
        Assert.Equal(
            (1, (TimeSpan?)TimeSpan.FromDays(1), 0),
            (statistics.TicketsByStatus[StatusNames.Closed],
             statistics.AverageResolutionTime,
             statistics.OverdueTicketsCount));
    }

    [Fact]
    public async Task GetCommentsAsync_MissingRequest_ThrowsNotFoundException()
    {
        // Arrange
        var service = CreateService();

        // Act
        var action = () => service.GetCommentsAsync(999);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(action);
    }

    [Fact]
    public async Task GetCommentsAsync_ExistingRequest_ReturnsStoredComments()
    {
        // Arrange
        var request = NewRequest(TicketStatus.New, StatusNames.New);
        var tickets = new FakeTicketRepository { RequestToReturn = request };
        var comments = new FakeCommentRepository();
        comments.Storage.Add(new Comment
        {
            Id = 1,
            RequestId = request.Id,
            AuthorId = 1,
            CommentText = "Проверка комментария",
            CreatedAt = FixedNow
        });
        var service = CreateService(
            ticketRepository: tickets,
            commentRepository: comments);

        // Act
        var result = await service.GetCommentsAsync(request.Id);

        // Assert
        var comment = Assert.Single(result);
        Assert.Equal("Проверка комментария", comment.CommentText);
    }


    [Fact]
    public async Task GetAllTicketsAsync_ExistingRequests_ReturnsRepositoryResults()
    {
        // Arrange
        var request = NewRequest(TicketStatus.New, StatusNames.New);
        var tickets = new FakeTicketRepository { AllRequests = [request] };
        var service = CreateService(ticketRepository: tickets);

        // Act
        var result = await service.GetAllTicketsAsync();

        // Assert
        var returned = Assert.Single(result);
        Assert.Equal(request.Id, returned.Id);
    }


    [Fact]
    public async Task GetAllTicketsAsync_EmptyRepository_ReturnsEmptyList()
    {
        // Arrange
        var service = CreateService();

        // Act
        var result = await service.GetAllTicketsAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetActiveEmployeesAsync_ActiveEmployees_ReturnsRepositoryResults()
    {
        // Arrange
        var employees = new FakeEmployeeRepository();
        var service = CreateService(employeeRepository: employees);

        // Act
        var result = await service.GetActiveEmployeesAsync();

        // Assert
        Assert.Single(result);
    }

    [Fact]
    public async Task GetActiveEmployeesAsync_NoActiveEmployees_ReturnsEmptyList()
    {
        // Arrange
        var employees = new FakeEmployeeRepository { ActiveEmployees = [] };
        var service = CreateService(employeeRepository: employees);

        // Act
        var result = await service.GetActiveEmployeesAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetActiveEquipmentAsync_ActiveEquipment_ReturnsRepositoryResults()
    {
        // Arrange
        var equipment = new FakeEquipmentRepository();
        var service = CreateService(equipmentRepository: equipment);

        // Act
        var result = await service.GetActiveEquipmentAsync();

        // Assert
        Assert.Single(result);
    }

    [Fact]
    public async Task GetActiveEquipmentAsync_NoActiveEquipment_ReturnsEmptyList()
    {
        // Arrange
        var equipment = new FakeEquipmentRepository { EquipmentToReturn = null };
        var service = CreateService(equipmentRepository: equipment);

        // Act
        var result = await service.GetActiveEquipmentAsync();

        // Assert
        Assert.Empty(result);
    }

    private static readonly DateTimeOffset FixedNow =
        new(2026, 10, 20, 10, 0, 0, TimeSpan.Zero);

    private static TicketService CreateService(
        FakeTicketRepository? ticketRepository = null,
        FakeEmployeeRepository? employeeRepository = null,
        FakeEquipmentRepository? equipmentRepository = null,
        FakeCommentRepository? commentRepository = null)
    {
        return new TicketService(
            ticketRepository ?? new FakeTicketRepository(),
            employeeRepository ?? new FakeEmployeeRepository(),
            equipmentRepository ?? new FakeEquipmentRepository(),
            commentRepository ?? new FakeCommentRepository(),
            new SlaCalculator(),
            new StatusTransitionValidator(),
            new FakeClock(FixedNow));
    }

    private static Request NewRequest(TicketStatus status, string statusName)
    {
        return new Request
        {
            Id = 10,
            AuthorId = 1,
            EquipmentId = 1,
            Title = "Тестовая заявка",
            Description = "",
            Priority = Priority.Normal,
            StatusId = (int)status + 1,
            Status = new Project.Models.Status { Id = (int)status + 1, Name = statusName },
            CreatedAt = new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero)
        };
    }
}
