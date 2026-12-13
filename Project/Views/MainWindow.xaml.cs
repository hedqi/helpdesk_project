using Microsoft.Extensions.DependencyInjection;
using Project.Models;
using Project.ViewModels;
using System.Windows;

namespace Project.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly IServiceScopeFactory _scopeFactory;

    public MainWindow(
        MainViewModel viewModel,
        IServiceScopeFactory scopeFactory)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _scopeFactory = scopeFactory;
        DataContext = _viewModel;

        _viewModel.CreateTicketRequested += OnCreateTicketRequested;
        _viewModel.EditTicketRequested += OnEditTicketRequested;
        _viewModel.ChangeStatusRequested += OnChangeStatusRequested;
        _viewModel.OpenCommentsRequested += OnOpenCommentsRequested;

        Closed += (_, _) =>
        {
            _viewModel.CreateTicketRequested -= OnCreateTicketRequested;
            _viewModel.EditTicketRequested -= OnEditTicketRequested;
            _viewModel.ChangeStatusRequested -= OnChangeStatusRequested;
            _viewModel.OpenCommentsRequested -= OnOpenCommentsRequested;
        };
    }

    private async void OnCreateTicketRequested(object? sender, EventArgs e)
    {
        await OpenTicketEditorAsync(null);
    }

    private async void OnEditTicketRequested(Request request)
    {
        await OpenTicketEditorAsync(request);
    }

    private async void OnChangeStatusRequested(Request request)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();

            var viewModel = scope.ServiceProvider
                .GetRequiredService<StatusChangeViewModel>();

            await viewModel.InitializeAsync(request);

            var window = new StatusChangeWindow(viewModel)
            {
                Owner = this
            };

            if (window.ShowDialog() == true)
            {
                await _viewModel.InitializeAsync();
            }
        }
        catch (Exception ex)
        {
            ShowError("Не удалось открыть форму смены статуса.", ex);
        }
    }

    private async void OnOpenCommentsRequested(Request request)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();

            var viewModel = scope.ServiceProvider
                .GetRequiredService<TicketCommentsViewModel>();

            await viewModel.InitializeAsync(request);

            var window = new TicketCommentsWindow(viewModel)
            {
                Owner = this
            };

            window.ShowDialog();
        }
        catch (Exception ex)
        {
            ShowError("Не удалось открыть комментарии к заявке.", ex);
        }
    }

    private async Task OpenTicketEditorAsync(Request? request)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();

            var viewModel = scope.ServiceProvider
                .GetRequiredService<TicketEditorViewModel>();

            await viewModel.InitializeAsync(request);

            var window = new TicketEditorWindow(viewModel)
            {
                Owner = this
            };

            if (window.ShowDialog() == true)
            {
                await _viewModel.InitializeAsync();
            }
        }
        catch (Exception ex)
        {
            ShowError("Не удалось открыть редактор заявки.", ex);
        }
    }

    private static void ShowError(string message, Exception exception)
    {
        MessageBox.Show(
            $"{message}\n{exception.Message}",
            "Ошибка",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
    }
}
