using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WPF_TutorSearch.Models;
using WPF_TutorSearch.ViewModels;

namespace WPF_TutorSearch
{
    public partial class MainWindow : Window
    {
        public MainWindow(string role, string? userEmail = null, Client? client = null)
        {
            InitializeComponent();


            this.AddHandler(
                Controls.NumericUpDown.PreviewValueChangedEvent,
                new RoutedPropertyChangedEventHandler<decimal>(OnNumericPreviewValueChanged));
            this.AddHandler(
                Controls.NumericUpDown.ValueChangedEvent,
                new RoutedPropertyChangedEventHandler<decimal>(OnNumericValueChanged));

            MinPriceControl.AddHandler(Controls.NumericUpDown.StepButtonClickedEvent, new RoutedEventHandler(OnRoutingEventFired));
            MaxPriceControl.AddHandler(Controls.NumericUpDown.StepButtonClickedEvent, new RoutedEventHandler(OnRoutingEventFired));

            var vm = new MainViewModel();
            vm.BeginInit();
            vm.Role = role;
            vm.CurrentUserEmail = userEmail ?? "";
            vm.EndInit();
            DataContext = vm;

            if (client != null)
            {
                _userName = client.Name;
                _userEmail = client.Email;
                _userPhoto = client.PhotoPath;
                vm.CurrentClientName = client.Name;
            }
            vm.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(vm.Tutors))
                {
                    if (vm.Tutors.Count == 0)
                    {
                        LogToFile("ВНИМАНИЕ: список репетиторов пуст");
                    }
                    else
                    {
                        LogToFile($"Список обновлён — репетиторов: {vm.Tutors.Count}");
                    }
                    Dispatcher.BeginInvoke(UpdateCatalogColumns);
                }
            };

            Loaded += (_, _) =>
            {
                SyncThemeIndexFromApplication();
                UpdateCatalogColumns();
                if (DataContext is MainViewModel viewModel)
                    viewModel.LoadInitialCatalog();
            };
            SizeChanged += (_, _) => UpdateCatalogColumns();
            tutorCatalogScroll.SizeChanged += (_, _) => UpdateCatalogColumns();
        }

        private void UpdateCatalogColumns()
        {
            if (DataContext is not MainViewModel vm)
                return;

            double width = tutorCatalogScroll.ViewportWidth;
            if (width <= 0)
                width = tutorCatalogScroll.ActualWidth;
            if (width <= 0)
                return;

            const double gap = 16;
            const double scrollPadding = 40;

            int columns = width >= 1280 ? 4 : 3;
            double contentWidth = width - scrollPadding;
            double cardWidth = (contentWidth - gap * (columns - 1)) / columns;
            vm.CatalogCardWidth = Math.Floor(Math.Max(260, Math.Min(430, cardWidth)));
        }

        private void TutorListBackground_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            DependencyObject? current = e.OriginalSource as DependencyObject;
            while (current != null)
            {
                if (current is Border border && border.DataContext is Tutor)
                    return;
                current = VisualTreeHelper.GetParent(current);
            }
            if (DataContext is MainViewModel vm)
                vm.ClearSelectionCommand.Execute(null);
        }
        private int _currentTheme;
        private readonly string[] _themes =
        {
            "/Resources/Theme.Optimistic.xaml",
            "/Resources/Theme.Pink.xaml",
            "/Resources/Theme.Dark.xaml"
        };

        private void SyncThemeIndexFromApplication()
        {
            var active = Application.Current.Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source?.OriginalString.Contains("Theme.", StringComparison.OrdinalIgnoreCase) == true);
            var activePath = active?.Source?.OriginalString ?? "";

            for (int i = 0; i < _themes.Length; i++)
            {
                if (activePath.Contains(_themes[i], StringComparison.OrdinalIgnoreCase))
                {
                    _currentTheme = i;
                    return;
                }
            }

            _currentTheme = 0;
        }

        private void btnTheme_Click(object sender, RoutedEventArgs e)
        {
            _currentTheme = (_currentTheme + 1) % _themes.Length;
            ChangeTheme(_themes[_currentTheme]);
        }

        private void ChangeTheme(string themePath)
        {
            var dict = new ResourceDictionary
            {
                Source = new Uri(themePath, UriKind.Relative)
            };

            var existing = Application.Current.Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source != null &&
                    d.Source.OriginalString.Contains("Theme."));

            if (existing != null)
                Application.Current.Resources.MergedDictionaries.Remove(existing);

            Application.Current.Resources.MergedDictionaries.Add(dict);
        }
        private string _userName = "Пользователь";
        private string _userEmail = "user@email.com";
        private string _userPhoto = "";

        private void btnProfile_Click(object sender, RoutedEventArgs e)
        {
            var profile = new Views.ProfileWindow(_userName, _userEmail, _userPhoto);
            if (profile.ShowDialog() == true)
            {
                _userName = profile.UserName;
                _userEmail = profile.UserEmail;
                _userPhoto = profile.PhotoPath;
            }
        }
        private void LogToFile(string message)
        {
            string logPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "app.log");
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} — {message}";
            File.AppendAllText(logPath, line + Environment.NewLine);
        }

        private void OnRoutingEventFired(object sender, RoutedEventArgs e)
        {
            string handlerOwner = (sender is FrameworkElement fe && !string.IsNullOrEmpty(fe.Name))
                ? fe.Name
                : sender.GetType().Name;

            string origin = (e.OriginalSource is FrameworkElement oe && !string.IsNullOrEmpty(oe.Name))
                ? oe.Name
                : e.OriginalSource?.GetType().Name ?? "null";

            LogToFile(
                $"RoutedEvent [{e.RoutedEvent.Name}] ({e.RoutedEvent.RoutingStrategy}) | handler on: {handlerOwner} | original source: {origin}");
        }

        private void OnNumericPreviewValueChanged(object sender, RoutedPropertyChangedEventArgs<decimal> e)
        {
            LogNumericRouted("PreviewValueChanged", sender, e);
        }

        private void OnNumericValueChanged(object sender, RoutedPropertyChangedEventArgs<decimal> e)
        {
            LogNumericRouted("ValueChanged", sender, e);
        }

        private void LogNumericRouted(string name, object sender, RoutedPropertyChangedEventArgs<decimal> e)
        {
            string handlerOwner = (sender is FrameworkElement fe && !string.IsNullOrEmpty(fe.Name))
                ? fe.Name
                : sender.GetType().Name;

            string origin = (e.OriginalSource is FrameworkElement oe && !string.IsNullOrEmpty(oe.Name))
                ? oe.Name
                : e.OriginalSource?.GetType().Name ?? "null";

            LogToFile(
                $"RoutedEvent [{name}] ({e.RoutedEvent.RoutingStrategy}) | {e.OldValue} -> {e.NewValue} | handler on: {handlerOwner} | original source: {origin}");
        }

        private bool _isRussian = true;

        private void btnLang_Click(object sender, RoutedEventArgs e)
        {
            var dict = new ResourceDictionary();

            if (_isRussian)
            {
                dict.Source = new Uri("/Resources/Lang.en.xaml", UriKind.Relative);
                _isRussian = false;
            }
            else
            {
                dict.Source = new Uri("/Resources/Lang.ru.xaml", UriKind.Relative);
                _isRussian = true;
            }

            var existing = Application.Current.Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source != null &&
                (d.Source.OriginalString.Contains("Lang.ru") ||
                 d.Source.OriginalString.Contains("Lang.en")));

            if (existing != null)
                Application.Current.Resources.MergedDictionaries.Remove(existing);

            Application.Current.Resources.MergedDictionaries.Add(dict);

            if (DataContext is MainViewModel vm)
                vm.ReloadCategories();
        }
    }
}