using System.Windows;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.Views;

public partial class TutorAuthWindow : Window
{
    private readonly ViewModels.TutorAuthViewModel _viewModel = new();
    public Tutor? LoggedTutor { get; private set; }

    public TutorAuthWindow()
    {
        InitializeComponent();
    }

    private void btnLoginTab_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.ShowLoginTab();
        panelLogin.Visibility = Visibility.Visible;
        panelRegister.Visibility = Visibility.Collapsed;
        btnLoginTab.Background = (System.Windows.Media.Brush)Application.Current.Resources["AccentBlue"];
        btnLoginTab.Foreground = System.Windows.Media.Brushes.White;
        btnRegisterTab.Background = System.Windows.Media.Brushes.Transparent;
        btnRegisterTab.Foreground = (System.Windows.Media.Brush)Application.Current.Resources["TextSecondary"];
    }

    private void btnRegisterTab_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.ShowRegisterTab();
        panelLogin.Visibility = Visibility.Collapsed;
        panelRegister.Visibility = Visibility.Visible;
        btnRegisterTab.Background = (System.Windows.Media.Brush)Application.Current.Resources["AccentBlue"];
        btnRegisterTab.Foreground = System.Windows.Media.Brushes.White;
        btnLoginTab.Background = System.Windows.Media.Brushes.Transparent;
        btnLoginTab.Foreground = (System.Windows.Media.Brush)Application.Current.Resources["TextSecondary"];
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        lblLoginError.Visibility = Visibility.Collapsed;
        if (!_viewModel.TryLogin(
                txtLoginName.Text,
                txtLoginPassword.Password,
                out var tutor,
                out var error))
        {
            lblLoginError.Text = error;
            lblLoginError.Visibility = Visibility.Visible;
            return;
        }

        LoggedTutor = tutor;
        DialogResult = true;
        Close();
    }

    private void Register_Click(object sender, RoutedEventArgs e)
    {
        lblRegError.Visibility = Visibility.Collapsed;
        if (!_viewModel.TryRegister(
                txtRegName.Text,
                txtRegEmail.Text,
                txtRegPassword.Password,
                txtDocumentPath.Text,
                out var tutor,
                out var error))
        {
            lblRegError.Text = error;
            lblRegError.Visibility = Visibility.Visible;
            return;
        }

        LoggedTutor = tutor;
        DialogResult = true;
        Close();
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void ChooseDocument_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp",
            Title = "Выберите фото документа"
        };

        if (dialog.ShowDialog() == true)
        {
            txtDocumentPath.Text = dialog.FileName;
            try
            {
                var bitmap = new System.Windows.Media.Imaging.BitmapImage(new Uri(dialog.FileName));
                documentPreview.Source = bitmap;
            }
            catch
            {
                documentPreview.Source = null;
            }
        }
    }
}
