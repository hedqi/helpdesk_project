using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Project.Enums;
using Project.Exceptions;
using Project.Models;
using Project.Services;

namespace Project.ViewModels;

public sealed record PriorityOption(Priority Value, string Label);

public sealed record ExecutorOption(int? Value, string Label);

public partial class TicketEditorViewModel : ObservableObject
{
    private readonly TicketService _ticketService;
    private Request? _editingRequest;

    public string WindowTitle => _editingRequest is null
        ? "Создание заявки"
        : $"Редактирование заявки №{_editingRequest.Id}";

    public ObservableCollection<Equipment> EquipmentOptions { get; } = new();
    public ObservableCollection<Employee> AuthorOptions { get; } = new();

    public ObservableCollection<ExecutorOption> ExecutorOptions { get; } = new()
    {
        new ExecutorOption(null, "Не назначен")
    };

    public ObservableCollection<PriorityOption> PriorityOptions { get; } = new()
    {
        new(Priority.Critical, "Критический"),
        new(Priority.High, "Высокий"),
        new(Priority.Normal, "Обычный"),
        new(Priority.Low, "Низкий")
    };

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private int? selectedEquipmentId;

    [ObservableProperty]
    private Priority? selectedPriority = Priority.Normal;

    [ObservableProperty]
    private int? selectedAuthorId;

    [ObservableProperty]
    private int? selectedExecutorId;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isSaving;

    public event Action<bool>? CloseRequested;

    public TicketEditorViewModel(TicketService ticketService)
    {
        _ticketService = ticketService;
    }

    public async Task InitializeAsync(
        Request? request = null,
        CancellationToken cancellationToken = default)
    {
        _editingRequest = request;
        OnPropertyChanged(nameof(WindowTitle));
        ErrorMessage = null;

        var equipment = await _ticketService.GetActiveEquipmentAsync(
            cancellationToken);

        var employees = await _ticketService.GetActiveEmployeesAsync(
            cancellationToken);

        EquipmentOptions.Clear();

        foreach (var item in equipment)
        {
            EquipmentOptions.Add(item);
        }

        AuthorOptions.Clear();
        ExecutorOptions.Clear();
        ExecutorOptions.Add(new ExecutorOption(null, "Не назначен"));

        foreach (var employee in employees)
        {
            AuthorOptions.Add(employee);
            ExecutorOptions.Add(new ExecutorOption(employee.Id, employee.FullName));
        }

        if (EquipmentOptions.Count == 0)
        {
            ErrorMessage = "В справочнике нет активного оборудования.";
        }
        else if (AuthorOptions.Count == 0)
        {
            ErrorMessage = "В справочнике нет активных сотрудников.";
        }

        if (request is not null)
        {
            Title = request.Title;
            Description = request.Description;
            SelectedEquipmentId = request.EquipmentId;
            SelectedAuthorId = request.AuthorId;
            SelectedPriority = request.Priority;
            SelectedExecutorId = request.ExecutorId;
        }
        else
        {
            Title = string.Empty;
            Description = string.Empty;
            SelectedEquipmentId = null;
            SelectedAuthorId = null;
            SelectedExecutorId = null;
            SelectedPriority = Priority.Normal;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (IsSaving)
            return;

        ErrorMessage = null;

        if (string.IsNullOrWhiteSpace(Title))
        {
            ErrorMessage = "Введите заголовок заявки.";
            return;
        }

        if (Title.Trim().Length > 200)
        {
            ErrorMessage = "Заголовок заявки не должен превышать 200 символов.";
            return;
        }

        if (Description?.Length > 2000)
        {
            ErrorMessage = "Описание заявки не должно превышать 2000 символов.";
            return;
        }

        if (!SelectedEquipmentId.HasValue)
        {
            ErrorMessage = "Выберите оборудование.";
            return;
        }

        if (!SelectedAuthorId.HasValue)
        {
            ErrorMessage = "Выберите автора заявки.";
            return;
        }

        if (!SelectedPriority.HasValue ||
            !Enum.IsDefined(SelectedPriority.Value))
        {
            ErrorMessage = "Выберите корректный приоритет.";
            return;
        }

        try
        {
            IsSaving = true;

            if (_editingRequest is null)
            {
                await _ticketService.CreateTicketAsync(
                    authorId: SelectedAuthorId.Value,
                    equipmentId: SelectedEquipmentId.Value,
                    title: Title,
                    description: Description,
                    priority: SelectedPriority.Value,
                    executorId: SelectedExecutorId,
                    cancellationToken: CancellationToken.None);
            }
            else
            {
                await _ticketService.UpdateTicketAsync(
                    requestId: _editingRequest.Id,
                    authorId: SelectedAuthorId.Value,
                    equipmentId: SelectedEquipmentId.Value,
                    title: Title,
                    description: Description,
                    priority: SelectedPriority.Value,
                    executorId: SelectedExecutorId,
                    cancellationToken: CancellationToken.None);
            }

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
            ErrorMessage = "Не удалось сохранить заявку. Проверьте данные и подключение к базе данных.";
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
