using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.Views;

public partial class ProfileWindow : Window
{
    private sealed class BookingListItem
    {
        public int    BookingId { get; init; }
        public string Display   { get; init; } = "";
    }

    public string UserName  { get; private set; } = "";
    public string UserEmail { get; private set; } = "";
    public string PhotoPath { get; private set; } = "";

    private readonly IUnitOfWork _uow = new UnitOfWork();
    private Client? _client;

    private void NavProfile_Click(object sender, RoutedEventArgs e)   => ShowPage("profile");
    private void NavFavorites_Click(object sender, RoutedEventArgs e) => ShowPage("favorites");
    private void NavBookings_Click(object sender, RoutedEventArgs e)  => ShowPage("bookings");
    private void NavBalance_Click(object sender, RoutedEventArgs e)   => ShowPage("balance");

    private void ShowPage(string page)
    {
        pageProfile.Visibility   = page == "profile"   ? Visibility.Visible : Visibility.Collapsed;
        pageFavorites.Visibility = page == "favorites" ? Visibility.Visible : Visibility.Collapsed;
        pageBookings.Visibility  = page == "bookings"  ? Visibility.Visible : Visibility.Collapsed;
        pageBalance.Visibility   = page == "balance"   ? Visibility.Visible : Visibility.Collapsed;

        var blue      = FindResource("AccentBlue") as Brush;
        var transp    = new SolidColorBrush(Colors.Transparent);
        var white     = new SolidColorBrush(Colors.White);
        var secondary = FindResource("TextSecondary") as Brush;

        navProfile.Background   = page == "profile"   ? blue : transp;
        navFavorites.Background = page == "favorites" ? blue : transp;
        navBookings.Background  = page == "bookings"  ? blue : transp;
        navBalance.Background   = page == "balance"   ? blue : transp;

        navProfile.Foreground   = page == "profile"   ? white : secondary;
        navFavorites.Foreground = page == "favorites" ? white : secondary;
        navBookings.Foreground  = page == "bookings"  ? white : secondary;
        navBalance.Foreground   = page == "balance"   ? white : secondary;
    }

    public ProfileWindow(string name, string email, string photoPath = "")
    {
        InitializeComponent();
        txtName.Text  = name;
        txtEmail.Text = email;
        UserName      = name;
        UserEmail     = email;

        if (!string.IsNullOrEmpty(photoPath))
        {
            PhotoPath = photoPath;
            ShowAvatar(photoPath);
        }
        lblSidebarName.Text  = name;
        lblSidebarEmail.Text = email;
        LoadClientPanels(email);
    }

    private void LoadClientPanels(string email)
    {
        _client = _uow.Clients.GetByEmail(email);
        if (_client == null)
        {
            txtFavoritesHint.Text      = "Избранное доступно только для клиента.";
            txtBookingsHint.Text       = "Записи доступны только для клиента.";
            txtBalance.Text            = "—";
            btnCancelBooking.IsEnabled = false;
            lstFavorites.ItemsSource   = null;
            lstBookings.ItemsSource    = null;
            UpdateListEmptyPlaceholders();
            return;
        }

        txtFavoritesHint.Text = _client.FavoriteTutorIds.Count == 0
            ? "Пока нет избранных репетиторов."
            : "Ваши избранные репетиторы:";

        var fav = _uow.Tutors.GetAll()
            .Where(t => _client.FavoriteTutorIds.Contains(t.Id))
            .OrderBy(t => t.FullName)
            .Select(t => $"{t.FullName} — {t.PricePerHour} BYN/ч")
            .ToList();
        lstFavorites.ItemsSource = fav;

        var tutorsById = _uow.Tutors.GetAll().ToDictionary(t => t.Id, t => t.FullName);
        var bookings   = _uow.Bookings.GetAll()
            .Where(b => string.Equals(b.ClientEmail, email, StringComparison.OrdinalIgnoreCase))
            .Select(b =>
            {
                var slot      = _uow.Schedule.GetById(b.SlotId);
                var time      = slot?.StartTime.ToString("dd.MM.yyyy HH:mm") ?? "—";
                var tutorName = tutorsById.TryGetValue(b.TutorId, out var n)
                    ? n : $"Tutor #{b.TutorId}";
                return new BookingListItem
                {
                    BookingId = b.Id,
                    Display   = $"{time} — {tutorName}"
                };
            })
            .ToList();

        txtBookingsHint.Text          = bookings.Count == 0 ? "Пока нет записей." : "Ваши записи:";
        lstBookings.DisplayMemberPath = nameof(BookingListItem.Display);
        lstBookings.ItemsSource       = bookings;
        btnCancelBooking.IsEnabled    = bookings.Count > 0;

        txtBalance.Text = $"{_client.Balance:0.##} BYN";
        UpdateListEmptyPlaceholders();
    }

    private void UpdateListEmptyPlaceholders()
    {
        int favCount = lstFavorites.Items?.Count ?? 0;
        int bookCount = lstBookings.Items?.Count ?? 0;

        lblFavoritesEmpty.Visibility = favCount == 0 ? Visibility.Visible : Visibility.Collapsed;
        lblBookingsEmpty.Visibility  = bookCount == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        lblNameError.Visibility  = Visibility.Collapsed;
        lblEmailError.Visibility = Visibility.Collapsed;

        bool isValid = true;

        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            lblNameError.Text       = "Имя не может быть пустым";
            lblNameError.Visibility = Visibility.Visible;
            isValid = false;
        }
        else if (txtName.Text.Any(char.IsDigit))
        {
            lblNameError.Text       = "Имя должно содержать только буквы";
            lblNameError.Visibility = Visibility.Visible;
            isValid = false;
        }

        if (string.IsNullOrWhiteSpace(txtEmail.Text))
        {
            lblEmailError.Text       = "Email не может быть пустым";
            lblEmailError.Visibility = Visibility.Visible;
            isValid = false;
        }
        else if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            lblEmailError.Text       = "Введите корректный email (пример: name@mail.com)";
            lblEmailError.Visibility = Visibility.Visible;
            isValid = false;
        }

        if (!isValid) return;

        UserName  = txtName.Text;
        UserEmail = txtEmail.Text;

        if (_client != null)
        {
            _client.Name      = UserName;
            _client.Email     = UserEmail;
            _client.PhotoPath = PhotoPath;
            _uow.Clients.Update(_client);
            _uow.Commit();
        }

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void ChoosePhoto_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp",
            Title  = "Выберите фото профиля"
        };

        if (dialog.ShowDialog() == true)
        {
            PhotoPath = dialog.FileName;
            ShowAvatar(PhotoPath);
            if (_client != null)
            {
                _client.PhotoPath = PhotoPath;
                _uow.Clients.Update(_client);
                _uow.Commit();
            }
        }
    }

    private void ShowAvatar(string path)
    {
        try
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource  = new Uri(path);
            bitmap.CacheOption= BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            imgAvatar.Source = bitmap;
        }
        catch { imgAvatar.Source = null; }
    }

    private void btnRu_Click(object sender, RoutedEventArgs e)         => ChangeLanguage("/Resources/Lang.ru.xaml");
    private void btnEn_Click(object sender, RoutedEventArgs e)         => ChangeLanguage("/Resources/Lang.en.xaml");
    private void btnDark_Click(object sender, RoutedEventArgs e)       => ChangeTheme("/Resources/Theme.Dark.xaml");
    private void btnOptimistic_Click(object sender, RoutedEventArgs e) => ChangeTheme("/Resources/Theme.Optimistic.xaml");
    private void btnPink_Click(object sender, RoutedEventArgs e)       => ChangeTheme("/Resources/Theme.Pink.xaml");

    private void ChangeLanguage(string path)
    {
        var dict = new ResourceDictionary { Source = new Uri(path, UriKind.Relative) };
        var existing = Application.Current.Resources.MergedDictionaries
            .FirstOrDefault(d => d.Source != null &&
                (d.Source.OriginalString.Contains("Lang.ru") ||
                 d.Source.OriginalString.Contains("Lang.en")));
        if (existing != null)
            Application.Current.Resources.MergedDictionaries.Remove(existing);
        Application.Current.Resources.MergedDictionaries.Add(dict);
    }

    private void ChangeTheme(string path)
    {
        var dict = new ResourceDictionary { Source = new Uri(path, UriKind.Relative) };
        var existing = Application.Current.Resources.MergedDictionaries
            .FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Theme."));
        if (existing != null)
            Application.Current.Resources.MergedDictionaries.Remove(existing);
        Application.Current.Resources.MergedDictionaries.Add(dict);
    }

    private void TopUp_Click(object sender, RoutedEventArgs e)
    {
        if (_client == null) return;
        if (!decimal.TryParse(txtTopUp.Text.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var amount))
        {
            MessageBox.Show("Введите корректную сумму пополнения.", "Баланс",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (amount <= 0)
        {
            MessageBox.Show("Сумма должна быть больше нуля.", "Баланс",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _client.Balance += amount;
        _uow.Clients.Update(_client);
        _uow.Commit();
        txtTopUp.Text   = "";
        txtBalance.Text = $"{_client.Balance:0.##} BYN";
    }

    private async void CancelBooking_Click(object sender, RoutedEventArgs e)
    {
        if (_client == null) return;
        if (lstBookings.SelectedItem is not BookingListItem selected)
        {
            MessageBox.Show("Выберите запись для отмены.", "Записи",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var confirm = MessageBox.Show(
            "Отменить выбранное занятие и вернуть деньги на баланс?",
            "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (confirm != MessageBoxResult.Yes) return;

        var result = await _uow.Bookings.TryCancelWithRefundAsync(
            selected.BookingId, _client.Email);
        if (!result.Success)
        {
            MessageBox.Show(result.ErrorMessage, "Отмена записи",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        MessageBox.Show("Запись отменена. Средства возвращены на баланс.", "Успешно",
            MessageBoxButton.OK, MessageBoxImage.Information);
        LoadClientPanels(_client.Email);
    }
}
