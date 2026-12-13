using Project.ViewModels;
using System.Windows;

namespace Project.Views;

public partial class StatusChangeWindow : Window
{
    private readonly StatusChangeViewModel _viewModel;

    public StatusChangeWindow(StatusChangeViewModel viewModel)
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
