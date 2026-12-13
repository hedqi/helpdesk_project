using Project.ViewModels;
using System.Windows;

namespace Project.Views;

public partial class TicketCommentsWindow : Window
{
    public TicketCommentsWindow(TicketCommentsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
