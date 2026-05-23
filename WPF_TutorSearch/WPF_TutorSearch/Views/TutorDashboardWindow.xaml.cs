using System.Windows;
using System.Windows.Controls;
using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Models;
using WPF_TutorSearch.Repositories;

namespace WPF_TutorSearch.Views;

public partial class TutorDashboardWindow : Window
{
    private readonly string _ownerEmail;
    private readonly IUnitOfWork _uow = new UnitOfWork();
    private Tutor? _tutor;

    public TutorDashboardWindow(string ownerEmail)
    {
        InitializeComponent();
        _ownerEmail = ownerEmail;
        LoadTutor();
    }

    private void LoadTutor()
    {
        _tutor = _uow.Tutors.GetByEmail(_ownerEmail);
        if (_tutor == null)
        {
            txtTutorName.Text = "Аккаунт не найден";
            return;
        }

        if (string.IsNullOrWhiteSpace(_tutor?.FullName))
        {
            txtTutorName.Text        = "Анкета еще не создана";
            txtShortName.Text        = "";
            txtDescription.Text      = "Создайте анкету и отправьте ее администратору.";
            txtCity.Text             = "—";
            txtExperience.Text       = "—";
            txtPrice.Text            = "—";
            txtRating.Text           = "—";
            imgAvatar.Source         = null;
            lstSubjects.ItemsSource  = null;
            txtHeaderStatus.Text     = "Статус: нет анкеты";
            txtLessonFormatBadge.Text= "Формат: не указан";
            txtLessonFormat.Text     = "не указан";
            txtLessonsCount.Text     = "Проведено занятий: 0";
            txtPayout.Text           = "Выплаты: 0 BYN";
            txtPayoutOnHold.Text     = "";
            txtPayoutAvailable.Text  = "";
            txtWithdrawStatus.Text   = "";
            txtWithdrawAmount.Text   = "";
            btnWithdraw.IsEnabled    = false;
            lstNextSlots.ItemsSource    = null;
            lstRecentBookings.ItemsSource = null;
            lstHoldByClient.ItemsSource = null;
            cmbChatStudents.ItemsSource = null;
            lstChatMessages.ItemsSource = null;
            btnSendChatMessage.IsEnabled = false;
            return;
        }

        txtLessonFormatBadge.Text = string.Format(
            Res("LessonFormatLabel"),
            _tutor.CanTeachOnline && _tutor.CanTeachOffline
                ? Res("LessonFormatBoth")
                : _tutor.CanTeachOnline
                    ? Res("LessonFormatOnline")
                    : _tutor.CanTeachOffline
                        ? Res("LessonFormatOffline")
                        : Res("LessonFormatUnknown"));
        txtTutorName.Text         = _tutor.FullName;
        txtShortName.Text         = string.IsNullOrWhiteSpace(_tutor.ShortName) ? "" : _tutor.ShortName;
        txtDescription.Text       = string.IsNullOrWhiteSpace(_tutor.Description) ? "—" : _tutor.Description;
        txtCity.Text              = string.IsNullOrWhiteSpace(_tutor.City) ? "—" : _tutor.City;
        txtExperience.Text        = string.Format(Res("YearsExperience"), _tutor.Experience);
        txtPrice.Text             = string.Format(Res("PricePerHour"), _tutor.PricePerHour);
        txtLessonFormat.Text      = _tutor.CanTeachOnline && _tutor.CanTeachOffline
            ? Res("LessonFormatBoth")
            : _tutor.CanTeachOnline
                ? Res("LessonFormatOnline")
                : _tutor.CanTeachOffline
                    ? Res("LessonFormatOffline")
                    : Res("LessonFormatUnknown");
        txtHeaderStatus.Text      = $"{Res("TutorTabProfile")}: {LocalizeApprovalStatus(_tutor.ApprovalStatus)}";
        var images = TutorRepository.ParseList(_tutor.ImagePathsJson);
        imgAvatar.Source          = WindowImageHelper.TryLoadImage(images.Count > 0 ? images[0] : null);
        lstSubjects.ItemsSource   = TutorRepository.ParseList(_tutor.SubjectsJson);

        double avgRating = _uow.Reviews.GetAverageRatingsByTutorIds([_tutor.Id]).TryGetValue(_tutor.Id, out var r) ? r : 0;
        txtRating.Text = $"{avgRating:F1} ★";

        int     lessons           = _uow.Bookings.CountByTutorId(_tutor.Id);
        decimal completedEarnings = GetCompletedEarnings(_tutor.Id, _tutor.PricePerHour);
        var     holdByClient      = GetHoldByClient(_tutor.Id, _tutor.PricePerHour);
        decimal onHoldTotal       = holdByClient.Sum(x => x.Amount);
        decimal withdrawnTotal    = _uow.TutorWithdrawals.GetTotalWithdrawnByTutorId(_tutor.Id);
        decimal available         = Math.Max(0, completedEarnings - withdrawnTotal);

        txtLessonsCount.Text    = $"Проведено занятий: {lessons}";
        txtPayout.Text          = $"Начислено за завершённые занятия: {completedEarnings:0.##} BYN";
        txtPayoutOnHold.Text    = $"На удержании (будущие занятия): {onHoldTotal:0.##} BYN";
        txtPayoutAvailable.Text = $"Доступно к выводу: {available:0.##} BYN";
        btnWithdraw.IsEnabled   = available > 0;
        lstHoldByClient.ItemsSource = holdByClient.Count == 0
            ? new List<string> { "Нет удержаний: будущих оплаченных занятий пока нет." }
            : holdByClient.Select(x => $"{x.ClientName}: {x.Amount:0.##} BYN");

        LoadNextSlots();
        LoadRecentBookings();
        LoadChatStudents();
    }

    private void LoadNextSlots()
    {
        if (_tutor == null) { lstNextSlots.ItemsSource = null; return; }

        var slots = _uow.Schedule.GetByTutorId(_tutor.Id)
            .Where(s => s.StartTime >= DateTime.Now)
            .OrderBy(s => s.StartTime)
            .Take(8)
            .Select(s => $"{s.StartTime:dd.MM.yyyy HH:mm} • {(s.IsBooked ? "занято" : "свободно")}")
            .ToList();

        lstNextSlots.ItemsSource = slots.Count == 0
            ? new List<string> { "Ближайших слотов нет. Добавьте их в управлении расписанием." }
            : slots;
    }

    private void LoadRecentBookings()
    {
        if (_tutor == null) { lstRecentBookings.ItemsSource = null; return; }

        var bookings = _uow.Bookings.GetByTutorId(_tutor.Id)
            .OrderByDescending(b => b.BookedAt)
            .Select(b =>
            {
                var slot = _uow.Schedule.GetById(b.SlotId);
                string time = slot?.StartTime.ToString("dd.MM.yyyy HH:mm") ?? "—";
                return $"{time} • {b.ClientName} ({b.ClientEmail})";
            })
            .ToList();

        lstRecentBookings.ItemsSource = bookings.Count == 0
            ? new List<string> { "Пока нет записей учеников." }
            : bookings;
    }

    private void CreateProfile_Click(object sender, RoutedEventArgs e)
    {
        if (_tutor != null && !string.IsNullOrWhiteSpace(_tutor.FullName))
        {
            MessageBox.Show("Анкета уже существует. Используйте редактирование.", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var account = _uow.Tutors.GetByEmail(_ownerEmail);
        if (account == null) return;

        var add = new AddTutorWindow();
        if (add.ShowDialog() != true || add.NewTutor == null) return;

        account.ShortName       = add.NewTutor.ShortName;
        account.FullName        = add.NewTutor.FullName;
        account.Description     = add.NewTutor.Description;
        account.ImagePathsJson = add.NewTutor.ImagePathsJson;
        account.SubjectsJson = add.NewTutor.SubjectsJson;
        account.PricePerHour    = add.NewTutor.PricePerHour;
        account.CanTeachOnline  = add.NewTutor.CanTeachOnline;
        account.CanTeachOffline = add.NewTutor.CanTeachOffline;
        account.City            = add.NewTutor.City;
        account.Experience      = add.NewTutor.Experience;
        account.Rating          = add.NewTutor.Rating;
        account.ApprovalStatus  = "Pending";
        try
        {
            _uow.Tutors.Update(account);
            _uow.Commit();
            LoadTutor();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void EditProfile_Click(object sender, RoutedEventArgs e)
    {
        if (_tutor == null)
        {
            MessageBox.Show("Сначала создайте анкету.", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var before = TutorRepository.Duplicate(_tutor);
        var edit   = new EditTutorWindow(before);
        if (edit.ShowDialog() != true) return;
        var after = edit.EditedTutor;
        _tutor.ShortName       = after.ShortName;
        _tutor.FullName        = after.FullName;
        _tutor.Description     = after.Description;
        _tutor.ImagePathsJson = after.ImagePathsJson;
        _tutor.SubjectsJson = after.SubjectsJson;
        _tutor.PricePerHour    = after.PricePerHour;
        _tutor.CanTeachOnline  = after.CanTeachOnline;
        _tutor.CanTeachOffline = after.CanTeachOffline;
        _tutor.City            = after.City;
        _tutor.Experience      = after.Experience;

        try
        {
            _uow.Tutors.UpdateProfile(_tutor, resubmitAfterRejection: true);
            _uow.Commit();
            LoadTutor();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void OpenSchedule_Click(object sender, RoutedEventArgs e)
    {
        if (_tutor == null)
        {
            MessageBox.Show("Сначала создайте анкету.", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        new TutorScheduleWindow(_tutor.Id).ShowDialog();
        LoadTutor();
    }

    private void OpenStudents_Click(object sender, RoutedEventArgs e)
    {
        if (_tutor == null)
        {
            MessageBox.Show("Сначала создайте анкету.", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        new TutorBookingsWindow(_tutor.Id).ShowDialog();
        LoadTutor();
    }

    private void Withdraw_Click(object sender, RoutedEventArgs e)
    {
        if (_tutor == null) return;

        decimal completedEarnings = GetCompletedEarnings(_tutor.Id, _tutor.PricePerHour);
        decimal withdrawnTotal    = _uow.TutorWithdrawals.GetTotalWithdrawnByTutorId(_tutor.Id);
        decimal available         = Math.Max(0, completedEarnings - withdrawnTotal);

        if (!decimal.TryParse((txtWithdrawAmount.Text ?? "").Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out var amount))
        {
            txtWithdrawStatus.Text = "Введите корректную сумму для вывода.";
            return;
        }

        if (amount <= 0) { txtWithdrawStatus.Text = "Сумма должна быть больше нуля."; return; }

        if (amount > available)
        {
            txtWithdrawStatus.Text = $"Недостаточно доступных средств. Доступно: {available:0.##} BYN.";
            return;
        }

        _uow.TutorWithdrawals.AddWithdrawal(_tutor.Id, amount);
        _uow.Commit();
        txtWithdrawAmount.Text = "";
        txtWithdrawStatus.Text = $"Выведено: {amount:0.##} BYN.";
        LoadTutor();
    }

    private decimal GetCompletedEarnings(int tutorId, decimal pricePerHour)
    {
        var now = DateTime.Now;
        int completedCount = _uow.Bookings.GetByTutorId(tutorId)
            .Count(b =>
            {
                var slot = _uow.Schedule.GetById(b.SlotId);
                return slot != null && slot.StartTime.AddMinutes(slot.DurationMinutes) <= now;
            });
        return completedCount * pricePerHour;
    }

    private List<(string ClientName, decimal Amount)> GetHoldByClient(int tutorId, decimal pricePerHour)
    {
        var now = DateTime.Now;
        var futureBookings = _uow.Bookings.GetByTutorId(tutorId)
            .Where(b =>
            {
                var slot = _uow.Schedule.GetById(b.SlotId);
                return slot != null && slot.StartTime > now;
            })
            .ToList();

        return futureBookings
            .GroupBy(b => string.IsNullOrWhiteSpace(b.ClientName) ? "Клиент" : b.ClientName)
            .Select(g => (ClientName: g.Key, Amount: g.Count() * pricePerHour))
            .OrderByDescending(x => x.Amount)
            .ToList();
    }

    private void LoadChatStudents()
    {
        if (_tutor == null) return;

        var students = _uow.Bookings.GetByTutorId(_tutor.Id)
            .Where(b => !string.IsNullOrWhiteSpace(b.ClientEmail))
            .GroupBy(b => b.ClientEmail.Trim())
            .Select(g =>
            {
                var first = g.First();
                var displayName = string.IsNullOrWhiteSpace(first.ClientName)
                    ? first.ClientEmail : first.ClientName;
                return $"{displayName} | {first.ClientEmail}";
            })
            .OrderBy(x => x)
            .ToList();

        cmbChatStudents.ItemsSource  = students;
        cmbChatStudents.SelectedIndex= students.Count > 0 ? 0 : -1;
        btnSendChatMessage.IsEnabled = students.Count > 0;
        LoadCurrentChat();
    }

    private string? SelectedStudentEmail()
    {
        var selected = cmbChatStudents.SelectedItem as string;
        if (string.IsNullOrWhiteSpace(selected)) return null;
        var parts = selected.Split('|');
        return parts.Length > 1 ? parts[1].Trim() : selected.Trim();
    }

    private void LoadCurrentChat()
    {
        if (_tutor == null) return;

        var studentEmail = SelectedStudentEmail();
        if (string.IsNullOrWhiteSpace(studentEmail))
        {
            lstChatMessages.ItemsSource = new List<string> { "Нет учеников для чата." };
            return;
        }

        var lines = ChatWindow.BuildChatLines(
            _uow.Chats.GetConversation(studentEmail, _tutor.Email),
            _tutor.Email);

        lstChatMessages.ItemsSource = lines.Count == 0
            ? new[] { new { Text = Res("ChatNoMessages"), TimeText = "", IsMine = false } }
            : lines;
    }

    private static string Res(string key)
        => Application.Current.Resources[key]?.ToString() ?? key;

    private static string LocalizeApprovalStatus(string? status)
        => status switch
        {
            "Pending"   => Res("StatusPending"),
            "Approved"  => Res("StatusApproved"),
            "Rejected"  => Res("StatusRejected"),
            "NoProfile" => Res("StatusNoProfile"),
            _           => status ?? ""
        };

    private void cmbChatStudents_SelectionChanged(object sender,
        System.Windows.Controls.SelectionChangedEventArgs e) => LoadCurrentChat();

    private void SendChatMessage_Click(object sender, RoutedEventArgs e)
    {
        if (_tutor == null) return;
        var studentEmail = SelectedStudentEmail();
        if (string.IsNullOrWhiteSpace(studentEmail)) return;
        var text = (txtChatMessage.Text ?? "").Trim();
        if (string.IsNullOrWhiteSpace(text)) return;

        var client = _uow.Clients.GetByEmail(studentEmail);
        if (client == null)
            return;

        _uow.Chats.Add(new ChatMessage
        {
            ClientId = client.Id,
            TutorId = _tutor.Id,
            SenderEmail = _tutor.Email,
            Text = text
        });
        txtChatMessage.Text = "";
        LoadCurrentChat();
    }
}
