using System.Windows;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.Views;

public partial class AddTutorWindow : Window
{
    private readonly ViewModels.AddTutorViewModel _viewModel = new();
    public Tutor? NewTutor { get; private set; }

    public AddTutorWindow()
    {
        InitializeComponent();
    }
    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        var subjects = CollectSelectedSubjects();

        if (!_viewModel.TryBuildTutor(
                txtShortName.Text,
                txtFullName.Text,
                txtDescription.Text,
                txtCity.Text,
                txtPrice.Text,
                txtExperience.Text,
                chkOnline.IsChecked == true,
                chkOffline.IsChecked == true,
                subjects,
                txtPhotoPath.Text,
                out var tutor,
                out var error))
        {
            MessageBox.Show(error, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        NewTutor = tutor;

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
            Title = "Выберите фото"
        };

        if (dialog.ShowDialog() == true)
        {
            txtPhotoPath.Text = dialog.FileName;
            try
            {
                var bitmap = new System.Windows.Media.Imaging.BitmapImage(
                    new Uri(dialog.FileName));
                previewImage.Source = bitmap;
            }
            catch { }
        }
    }

    private List<string> CollectSelectedSubjects()
    {
        var subjects = new List<string>();
        if (chkMath.IsChecked == true) subjects.Add("Математика");
        if (chkEnglish.IsChecked == true) subjects.Add("Английский");
        if (chkPhysics.IsChecked == true) subjects.Add("Физика");
        if (chkChemistry.IsChecked == true) subjects.Add("Химия");
        if (chkRussian.IsChecked == true) subjects.Add("Русский язык");
        if (chkGerman.IsChecked == true) subjects.Add("Немецкий");
        return subjects;
    }
}
