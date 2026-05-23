using System.Windows;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.Views;

public partial class LoginWindow : Window
{
    private readonly ViewModels.LoginViewModel _viewModel = new();
    public string SelectedRole { get; private set; } = "";
    public Client? LoggedClient { get; private set; }
    public Tutor? LoggedTutor { get; private set; }
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void ClientButton_Click(object sender, RoutedEventArgs e)
    {
        var authWindow = new ClientAuthWindow();
        bool? result = authWindow.ShowDialog();

        if (result == true && _viewModel.TryLoginClient(authWindow.LoggedClient, out var role))
        {
            SelectedRole = role;
            LoggedClient = authWindow.LoggedClient;
            DialogResult = true;
            Close();
        }
    }

    private void btnLang_Click(object sender, RoutedEventArgs e)
    {
        var dict = new ResourceDictionary();

        if (!_viewModel.ToggleLanguage())
        {
            dict.Source = new Uri("/Resources/Lang.en.xaml", UriKind.Relative);
        }
        else
        {
            dict.Source = new Uri("/Resources/Lang.ru.xaml", UriKind.Relative);
        }

        var existing = Application.Current.Resources.MergedDictionaries
            .FirstOrDefault(d => d.Source != null &&
            (d.Source.OriginalString.Contains("Lang.ru") ||
             d.Source.OriginalString.Contains("Lang.en")));

        if (existing != null)
            Application.Current.Resources.MergedDictionaries.Remove(existing);

        Application.Current.Resources.MergedDictionaries.Add(dict);
    }
    private void AdminButton_Click(object sender, RoutedEventArgs e)
    {
        if (!_viewModel.ValidateAdminPassword(txtPassword.Password))
        {
            MessageBox.Show("Неверный пароль!", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        SelectedRole = "Admin";
        DialogResult = true;
        Close();
    }

    private void TutorButton_Click(object sender, RoutedEventArgs e)
    {
        var authWindow = new TutorAuthWindow();
        bool? result = authWindow.ShowDialog();

        if (result == true && _viewModel.TryLoginTutor(authWindow.LoggedTutor, out var role))
        {
            SelectedRole = role;
            LoggedTutor = authWindow.LoggedTutor;
            DialogResult = true;
            Close();
        }
    }
}