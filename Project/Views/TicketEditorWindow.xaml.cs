using Project.ViewModels;
using System.Windows;

namespace Project.Views;

public partial class TicketEditorWindow : Window
{
    private readonly TicketEditorViewModel _viewModel;

    public TicketEditorWindow(TicketEditorViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        DataContext = _viewModel;

        _viewModel.CloseRequested += OnCloseRequested;

        Closed += (_, _) => _viewModel.CloseRequested -= OnCloseRequested;
    }

    private void OnCloseRequested(bool dialogResult)
    {
        DialogResult = dialogResult;
    }
}