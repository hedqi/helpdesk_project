using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Project.Exceptions;
using Project.Models;
using Project.Services;

namespace Project.ViewModels;

public sealed partial class TicketCommentsViewModel : ObservableObject
{
    private readonly TicketService _ticketService;
    private int _requestId;

    public ObservableCollection<Comment> Comments { get; } = new();

    public ObservableCollection<Employee> Employees { get; } = new();

    [ObservableProperty]
    private string windowTitle = "Комментарии к заявке";

    [ObservableProperty]
    private int? selectedAuthorId;

    [ObservableProperty]
    private string commentText = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool isSaving;

    public TicketCommentsViewModel(TicketService ticketService)
    {
        _ticketService = ticketService;
    }

    public async Task InitializeAsync(
        Request request,
        CancellationToken cancellationToken = default)
    {
        _requestId = request.Id;
        WindowTitle = $"Комментарии к заявке №{request.Id}";
        ErrorMessage = string.Empty;

        var employees = await _ticketService.GetActiveEmployeesAsync(
            cancellationToken);

        Employees.Clear();

        foreach (var employee in employees)
        {
            Employees.Add(employee);
        }

        if (Employees.Count > 0)
        {
            SelectedAuthorId = Employees[0].Id;
        }

        await LoadCommentsAsync(cancellationToken);
    }

    private async Task LoadCommentsAsync(CancellationToken cancellationToken)
    {
        var comments = await _ticketService.GetCommentsAsync(
            _requestId,
            cancellationToken);

        Comments.Clear();

        foreach (var comment in comments)
        {
            Comments.Add(comment);
        }
    }

    [RelayCommand]
    private async Task AddCommentAsync()
    {
        if (IsSaving)
            return;

        ErrorMessage = string.Empty;

        if (!SelectedAuthorId.HasValue)
        {
            ErrorMessage = "Выберите автора комментария.";
            return;
        }

        if (string.IsNullOrWhiteSpace(CommentText))
        {
            ErrorMessage = "Введите текст комментария.";
            return;
        }

        try
        {
            IsSaving = true;

            await _ticketService.AddCommentAsync(
                _requestId,
                SelectedAuthorId.Value,
                CommentText);

            CommentText = string.Empty;
            await LoadCommentsAsync(CancellationToken.None);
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
            ErrorMessage = "Не удалось добавить комментарий. Проверьте подключение к базе данных.";
        }
        finally
        {
            IsSaving = false;
        }
    }
}
