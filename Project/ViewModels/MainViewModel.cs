using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Project.Enums;
using Project.Models;
using Project.Services;

namespace Project.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private const string AllStatuses = "Все статусы";
    private const string AllPriorities = "Все приоритеты";
    private const string AllExecutors = "Все исполнители";
    private const string UnassignedExecutor = "Не назначен";

    private readonly TicketService _ticketService;

    public ObservableCollection<TicketListItem> Tickets { get; } = new();

    public ICollectionView TicketsView { get; }

    public ObservableCollection<string> StatusFilterOptions { get; } = new()
    {
        AllStatuses,
        StatusNames.New,
        StatusNames.InProgress,
        StatusNames.Resolved,
        StatusNames.Closed,
        StatusNames.Cancelled
    };

    public ObservableCollection<string> PriorityFilterOptions { get; } = new()
    {
        AllPriorities,
        "Критический",
        "Высокий",
        "Обычный",
        "Низкий"
    };

    public ObservableCollection<string> ExecutorFilterOptions { get; } = new()
    {
        AllExecutors,
        UnassignedExecutor
    };

    public ObservableCollection<StatusStatisticItem> StatusStatistics { get; } = new();

    public ObservableCollection<TicketListItem> OverdueTickets { get; } = new();

    public event EventHandler? CreateTicketRequested;
    public event Action<Request>? EditTicketRequested;
    public event Action<Request>? ChangeStatusRequested;
    public event Action<Request>? OpenCommentsRequested;

    [ObservableProperty]
    private TicketListItem? selectedTicket;

    [ObservableProperty]
    private string selectedStatusFilter = AllStatuses;

    [ObservableProperty]
    private string selectedPriorityFilter = AllPriorities;

    [ObservableProperty]
    private string selectedExecutorFilter = AllExecutors;

    [ObservableProperty]
    private DateTime? dateFromFilter;

    [ObservableProperty]
    private DateTime? dateToFilter;

    [ObservableProperty]
    private bool isTicketsSectionVisible = true;

    [ObservableProperty]
    private bool isReportsSectionVisible;

    [ObservableProperty]
    private string averageResolutionTimeText = "Нет данных";

    [ObservableProperty]
    private string reportErrorMessage = string.Empty;

    [ObservableProperty]
    private string lastReportUpdatedText = string.Empty;

    public int OverdueTicketsCount => OverdueTickets.Count;

    public string TicketCountText
    {
        get
        {
            var visibleCount = TicketsView.Cast<object>().Count();
            return $"Показано {visibleCount} из {Tickets.Count} заявок";
        }
    }

    public MainViewModel(TicketService ticketService)
    {
        _ticketService = ticketService;

        TicketsView = CollectionViewSource.GetDefaultView(Tickets);
        TicketsView.Filter = FilterTicket;

        TicketsView.SortDescriptions.Add(
            new SortDescription(
                nameof(TicketListItem.CreatedAt),
                ListSortDirection.Descending));

        Tickets.CollectionChanged += (_, _) =>
            OnPropertyChanged(nameof(TicketCountText));

        OverdueTickets.CollectionChanged += (_, _) =>
            OnPropertyChanged(nameof(OverdueTicketsCount));
    }

    /// <summary>
    /// Загружает заявки из базы данных.
    /// </summary>
    public async Task InitializeAsync(
        CancellationToken cancellationToken = default)
    {
        var requests = await _ticketService.GetAllTicketsAsync(
            cancellationToken);

        Tickets.Clear();

        foreach (var request in requests)
        {
            Tickets.Add(TicketListItem.FromRequest(request));
        }

        UpdateExecutorFilterOptions();
        SelectedTicket = null;
        RefreshTicketsView();
    }

    /// <summary>
    /// Загружает данные отчётов.
    /// </summary>
    public async Task LoadReportsAsync(
        CancellationToken cancellationToken = default)
    {
        ReportErrorMessage = string.Empty;

        try
        {
            var statistics = await _ticketService.GetStatisticsAsync(
                cancellationToken: cancellationToken);

            var overdueRequests = await _ticketService.GetOverdueTicketsAsync(
                cancellationToken: cancellationToken);

            var orderedStatuses = new[]
            {
                StatusNames.New,
                StatusNames.InProgress,
                StatusNames.Resolved,
                StatusNames.Closed,
                StatusNames.Cancelled
            };

            StatusStatistics.Clear();

            foreach (var statusName in orderedStatuses)
            {
                statistics.TicketsByStatus.TryGetValue(
                    statusName,
                    out var count);

                StatusStatistics.Add(new StatusStatisticItem
                {
                    StatusName = statusName,
                    Count = count
                });
            }

            OverdueTickets.Clear();

            foreach (var request in overdueRequests)
            {
                OverdueTickets.Add(TicketListItem.FromRequest(request));
            }

            AverageResolutionTimeText =
                FormatDuration(statistics.AverageResolutionTime);

            LastReportUpdatedText =
                $"Обновлено: {DateTime.Now:dd.MM.yyyy HH:mm}";
        }
        catch
        {
            ReportErrorMessage =
                "Не удалось сформировать отчёт. Проверьте подключение к базе данных.";
        }
    }

    private static string FormatDuration(TimeSpan? duration)
    {
        if (!duration.HasValue)
        {
            return "Нет данных";
        }

        var value = duration.Value;
        var parts = new List<string>();

        if (value.Days > 0)
            parts.Add($"{value.Days} д.");

        if (value.Hours > 0)
            parts.Add($"{value.Hours} ч.");

        if (value.Minutes > 0 || parts.Count == 0)
            parts.Add($"{value.Minutes} мин.");

        return string.Join(" ", parts);
    }

    private bool FilterTicket(object item)
    {
        if (item is not TicketListItem ticket)
        {
            return false;
        }

        if (SelectedStatusFilter != AllStatuses &&
            ticket.StatusLabel != SelectedStatusFilter)
        {
            return false;
        }

        if (SelectedPriorityFilter != AllPriorities &&
            ticket.PriorityLabel != SelectedPriorityFilter)
        {
            return false;
        }

        if (SelectedExecutorFilter != AllExecutors &&
            ticket.ExecutorName != SelectedExecutorFilter)
        {
            return false;
        }

        var createdDate = ticket.CreatedAt.ToLocalTime().Date;

        if (DateFromFilter.HasValue &&
            createdDate < DateFromFilter.Value.Date)
        {
            return false;
        }

        if (DateToFilter.HasValue &&
            createdDate > DateToFilter.Value.Date)
        {
            return false;
        }

        return true;
    }

    private void UpdateExecutorFilterOptions()
    {
        ExecutorFilterOptions.Clear();
        ExecutorFilterOptions.Add(AllExecutors);
        ExecutorFilterOptions.Add(UnassignedExecutor);

        var executorNames = Tickets
            .Select(ticket => ticket.ExecutorName)
            .Where(name => name != UnassignedExecutor)
            .Distinct(StringComparer.CurrentCultureIgnoreCase)
            .OrderBy(name => name);

        foreach (var name in executorNames)
        {
            ExecutorFilterOptions.Add(name);
        }
    }

    private void RefreshTicketsView()
    {
        TicketsView.Refresh();
        OnPropertyChanged(nameof(TicketCountText));
    }

    [RelayCommand]
    private void ResetFilters()
    {
        SelectedStatusFilter = AllStatuses;
        SelectedPriorityFilter = AllPriorities;
        SelectedExecutorFilter = AllExecutors;
        DateFromFilter = null;
        DateToFilter = null;
        RefreshTicketsView();
    }

    [RelayCommand]
    private void OpenTickets()
    {
        IsTicketsSectionVisible = true;
        IsReportsSectionVisible = false;
    }

    [RelayCommand]
    private async Task OpenReportsAsync()
    {
        IsTicketsSectionVisible = false;
        IsReportsSectionVisible = true;
        await LoadReportsAsync();
    }

    [RelayCommand]
    private async Task RefreshReportsAsync()
    {
        await LoadReportsAsync();
    }

    [RelayCommand]
    private void CreateTicket()
    {
        CreateTicketRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand(CanExecute = nameof(CanEditTicket))]
    private void EditTicket()
    {
        if (SelectedTicket is not null)
        {
            EditTicketRequested?.Invoke(SelectedTicket.SourceRequest);
        }
    }

    [RelayCommand(CanExecute = nameof(CanEditTicket))]
    private void ChangeStatus()
    {
        if (SelectedTicket is not null)
        {
            ChangeStatusRequested?.Invoke(SelectedTicket.SourceRequest);
        }
    }

    [RelayCommand(CanExecute = nameof(CanEditTicket))]
    private void OpenComments()
    {
        if (SelectedTicket is not null)
        {
            OpenCommentsRequested?.Invoke(SelectedTicket.SourceRequest);
        }
    }

    private bool CanEditTicket()
    {
        return SelectedTicket is not null;
    }

    partial void OnSelectedTicketChanged(TicketListItem? value)
    {
        EditTicketCommand.NotifyCanExecuteChanged();
        ChangeStatusCommand.NotifyCanExecuteChanged();
        OpenCommentsCommand.NotifyCanExecuteChanged();
    }

    partial void OnSelectedStatusFilterChanged(string value) => RefreshTicketsView();
    partial void OnSelectedPriorityFilterChanged(string value) => RefreshTicketsView();
    partial void OnSelectedExecutorFilterChanged(string value) => RefreshTicketsView();
    partial void OnDateFromFilterChanged(DateTime? value) => RefreshTicketsView();
    partial void OnDateToFilterChanged(DateTime? value) => RefreshTicketsView();
}
