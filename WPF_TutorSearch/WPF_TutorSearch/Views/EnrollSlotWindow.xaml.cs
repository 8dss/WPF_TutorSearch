using System.Windows;
using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.Views;

public partial class EnrollSlotWindow : Window
{
    private readonly IUnitOfWork _uow = new UnitOfWork();
    private readonly int    _tutorId;
    private readonly string _clientName;
    private readonly string _clientEmail;

    public EnrollSlotWindow(int tutorId, string clientName, string clientEmail)
    {
        InitializeComponent();
        _tutorId     = tutorId;
        _clientName  = clientName;
        _clientEmail = clientEmail;
        LoadSlots();
    }

    private void LoadSlots()
    {
        var slots = _uow.Schedule.GetAvailableByTutorId(_tutorId)
            .OrderBy(s => s.StartTime)
            .ToList();
        lstSlots.ItemsSource = slots;
    }

    private async void Book_Click(object sender, RoutedEventArgs e)
    {
        if (lstSlots.SelectedItem is not ScheduleSlot slot)
        {
            MessageBox.Show("Выберите слот для записи.", "Запись",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var tutor = _uow.Tutors.GetById(_tutorId);
        if (tutor == null)
        {
            MessageBox.Show("Анкета репетитора не найдена.", "Запись",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var client = _uow.Clients.GetByEmail(_clientEmail);
        if (client == null)
        {
            MessageBox.Show("Профиль клиента не найден. Пожалуйста, войдите заново.", "Запись",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var booking = new Booking
        {
            TutorId     = _tutorId,
            SlotId      = slot.Id,
            ClientId    = client.Id,
            ClientName  = string.IsNullOrWhiteSpace(_clientName) ? client.Name : _clientName,
            ClientEmail = _clientEmail
        };

        var result = await _uow.Bookings.TryAddWithBalanceAsync(booking, tutor.PricePerHour);
        if (!result.Success)
        {
            var title = result.ErrorMessage.Contains("Недостаточно средств")
                ? "Недостаточно средств" : "Запись";
            var text  = result.ErrorMessage.Contains("Недостаточно средств")
                ? $"{result.ErrorMessage}\n\nПополните баланс и попробуйте снова."
                : result.ErrorMessage;

            MessageBox.Show(text, title, MessageBoxButton.OK, MessageBoxImage.Warning);
            LoadSlots();
            return;
        }

        MessageBox.Show($"Вы записаны на {slot.StartTime:dd.MM.yyyy HH:mm}.", "Успешно",
            MessageBoxButton.OK, MessageBoxImage.Information);
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
