using System.Windows;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.Views;

public partial class TutorScheduleWindow : Window
{
    private readonly ViewModels.TutorScheduleViewModel _viewModel;

    public TutorScheduleWindow(int tutorId)
    {
        InitializeComponent();
        _viewModel = new ViewModels.TutorScheduleViewModel(tutorId);
        calDate.DisplayDateStart = DateTime.Today;
        calDate.SelectedDate = DateTime.Today;
        txtHour.Text = "10";
        txtMinute.Text = "00";
        LoadSlots();
    }

    private void LoadSlots()
    {
        lstSlots.ItemsSource = _viewModel.LoadSlots();
    }

    private void AddSlot_Click(object sender, RoutedEventArgs e)
    {
        if (!_viewModel.TryAddSlot(calDate.SelectedDate, txtHour.Text, txtMinute.Text, out var error))
        {
            MessageBox.Show(error, "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        LoadSlots();
    }

    private void DeleteSlot_Click(object sender, RoutedEventArgs e)
    {
        if (!_viewModel.TryDeleteSlot(lstSlots.SelectedItem as ScheduleSlot, out var error))
        {
            if (!string.IsNullOrWhiteSpace(error))
                MessageBox.Show(error, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        LoadSlots();
    }
}
