using System.Windows;
using WPF_TutorSearch.Converters;
using WPF_TutorSearch.Models;
using WPF_TutorSearch.Repositories;

namespace WPF_TutorSearch.Views;

public partial class EditTutorWindow : Window
{
    private const string Math      = "Математика";
    private const string English   = "Английский";
    private const string Physics   = "Физика";
    private const string Chemistry = "Химия";
    private const string Russian   = "Русский язык";
    private const string German    = "Немецкий";

    private readonly ViewModels.EditTutorViewModel _viewModel = new();
    public Tutor EditedTutor { get; private set; }

    public EditTutorWindow(Tutor tutor)
    {
        InitializeComponent();
        EditedTutor = tutor;

        txtFullName.Text = tutor.FullName;
        txtShortName.Text = tutor.ShortName;
        txtDescription.Text = tutor.Description;
        txtPrice.Text = tutor.PricePerHour.ToString();
        txtCity.Text = tutor.City;
        txtExperience.Text = tutor.Experience.ToString();
        chkOnline.IsChecked = tutor.CanTeachOnline;
        chkOffline.IsChecked = tutor.CanTeachOffline;

        var subjects = TutorRepository.ParseList(tutor.SubjectsJson);
        chkMath.IsChecked      = HasSubject(subjects, Math);
        chkEnglish.IsChecked   = HasSubject(subjects, English);
        chkPhysics.IsChecked   = HasSubject(subjects, Physics);
        chkChemistry.IsChecked = HasSubject(subjects, Chemistry);
        chkRussian.IsChecked   = HasSubject(subjects, Russian);
        chkGerman.IsChecked    = HasSubject(subjects, German);

        var images = TutorRepository.ParseList(tutor.ImagePathsJson);
        if (images.Count > 0)
        {
            txtPhotoPath.Text = images[0];
            ShowPreview(images[0]);
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        var subjects = CollectSelectedSubjects();
        if (!_viewModel.TryApplyChanges(
                EditedTutor,
                txtFullName.Text,
                txtShortName.Text,
                txtDescription.Text,
                txtCity.Text,
                txtPrice.Text,
                txtExperience.Text,
                chkOnline.IsChecked == true,
                chkOffline.IsChecked == true,
                subjects,
                txtPhotoPath.Text,
                out var error))
        {
            MessageBox.Show(error, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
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
            Title = "Выберите фото"
        };

        if (dialog.ShowDialog() == true)
        {
            txtPhotoPath.Text = dialog.FileName;
            ShowPreview(dialog.FileName);
        }
    }

    private void ShowPreview(string path)
    {
        try
        {
            var bitmap = new System.Windows.Media.Imaging.BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(path);
            bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            previewImage.Source = bitmap;
        }
        catch
        {
            previewImage.Source = null;
        }
    }

    private static bool HasSubject(IEnumerable<string> subjects, string canonicalName)
        => subjects.Any(s =>
            string.Equals(SubjectLocalizationConverter.NormalizeKey(s),
                SubjectLocalizationConverter.NormalizeKey(canonicalName),
                StringComparison.OrdinalIgnoreCase));

    private List<string> CollectSelectedSubjects()
    {
        var subjects = new List<string>();
        if (chkMath.IsChecked == true) subjects.Add(Math);
        if (chkEnglish.IsChecked == true) subjects.Add(English);
        if (chkPhysics.IsChecked == true) subjects.Add(Physics);
        if (chkChemistry.IsChecked == true) subjects.Add(Chemistry);
        if (chkRussian.IsChecked == true) subjects.Add(Russian);
        if (chkGerman.IsChecked == true) subjects.Add(German);
        return subjects;
    }
}