using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Project.Enums;
using Project.Exceptions;
using Project.Models;
using Project.Services;
using TicketStatus = Project.Enums.Status;

namespace Project.ViewModels;

public sealed record StatusOption(TicketStatus Value, string Label);

public sealed partial class StatusChangeViewModel : ObservableObject
{
    private readonly TicketService _ticketService;
    private readonly StatusTransitionValidator _transitionValidator;
    private int _requestId;

    public ObservableCollection<StatusOption> AvailableStatuses { get; } = new();

    public ObservableCollection<Employee> Employees { get; } = new();

    [ObservableProperty]
    private string windowTitle = "Изменение статуса";

    [ObservableProperty]
    private string currentStatusLabel = string.Empty;

    [ObservableProperty]
    private StatusOption? selectedStatus;

    [ObservableProperty]
    private int? selectedChangedById;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool isSaving;

    public event Action<bool>? CloseRequested;

    public StatusChangeViewModel(
        TicketService ticketService,
        StatusTransitionValidator transitionValidator)
    {
        _ticketService = ticketService;
        _transitionValidator = transitionValidator;
    }

    public async Task InitializeAsync(
        Request request,
        CancellationToken cancellationToken = default)
    {
        _requestId = request.Id;
        WindowTitle = $"Изменение статуса заявки №{request.Id}";
        CurrentStatusLabel = request.Status.Name;
        ErrorMessage = string.Empty;

        AvailableStatuses.Clear();
        Employees.Clear();
        SelectedStatus = null;
        SelectedChangedById = null;

        var currentStatus = StatusNames.FromDatabaseName(request.Status.Name);

        foreach (var targetStatus in Enum.GetValues<TicketStatus>())
        {
            if (_transitionValidator.IsTransitionAllowed(
                    currentStatus,
                    targetStatus))
            {
                AvailableStatuses.Add(new StatusOption(
                    targetStatus,
                    StatusNames.ToDatabaseName(targetStatus)));
            }
        }

        var employees = await _ticketService.GetActiveEmployeesAsync(
            cancellationToken);

        foreach (var employee in employees)
        {
            Employees.Add(employee);
        }

        if (AvailableStatuses.Count == 0)
        {
            ErrorMessage = "Для текущего статуса нет допустимых переходов.";
        }
        else if (Employees.Count == 0)
        {
            ErrorMessage = "Нет активных сотрудников, которые могут выполнить переход.";
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (IsSaving)
            return;

        ErrorMessage = string.Empty;

        if (SelectedStatus is null)
        {
            ErrorMessage = "Выберите новый статус.";
            return;
        }

        if (!SelectedChangedById.HasValue)
        {
            ErrorMessage = "Выберите сотрудника, который изменяет статус.";
            return;
        }

        try
        {
            IsSaving = true;

            await _ticketService.ChangeStatusAsync(
                _requestId,
                SelectedStatus.Value,
                SelectedChangedById.Value);

            CloseRequested?.Invoke(true);
        }
        catch (DomainException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (NotFoundException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch
        {
            ErrorMessage = "Не удалось изменить статус. Проверьте подключение к базе данных.";
        }
        finally
        {
            IsSaving = false;
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        CloseRequested?.Invoke(false);
    }
}
