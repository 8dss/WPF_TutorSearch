using System.Windows;
namespace WPF_TutorSearch.Views;

public partial class TutorBookingsWindow : Window
{
    private readonly ViewModels.TutorBookingsViewModel _viewModel;

    public TutorBookingsWindow(int tutorId)
    {
        InitializeComponent();
        _viewModel = new ViewModels.TutorBookingsViewModel(tutorId);
        LoadBookings();
    }

    private void LoadBookings()
    {
        gridBookings.ItemsSource = _viewModel.LoadBookings();
    }
}
