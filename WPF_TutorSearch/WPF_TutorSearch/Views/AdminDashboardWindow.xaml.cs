using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using WPF_TutorSearch.Converters;
using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Models;
using WPF_TutorSearch.Repositories;
using WPF_TutorSearch.ViewModels;

namespace WPF_TutorSearch.Views;

public partial class AdminDashboardWindow : Window
{
    private readonly IUnitOfWork _uow = new UnitOfWork();
    private List<Tutor> _requests = [];

    private static string L(string key)
        => Application.Current.Resources[key]?.ToString() ?? key;

    private static string LF(string key, params object[] args)
        => string.Format(L(key), args);

    public AdminDashboardWindow()
    {
        InitializeComponent();
        DataContext ??= new AdminDashboardViewModel();
        LoadApproved();
        LoadRequests();
        LoadStatistics();
    }

    private void LoadApproved()
    {
        var approved = _uow.Tutors.GetAll()
            .Where(t => t.ApprovalStatus == "Approved")
            .OrderBy(t => t.FullName)
            .Select(t => LF("AdminApprovedListItem", t.FullName, t.City, t.PricePerHour))
            .ToList();

        txtApprovedHint.Text = approved.Count == 0
            ? L("AdminNoApprovedYet")
            : LF("AdminApprovedCount", approved.Count);

        lstApproved.ItemsSource = approved;
        txtMeta.Text = LF("AdminMeta", approved.Count, _requests.Count);
    }

    private void LoadRequests()
    {
        _requests = _uow.Tutors.GetAll()
            .Where(t => t.ApprovalStatus == "Pending")
            .ToList();

        var newApp = L("AdminNewApplication");
        lstRequests.ItemsSource = _requests
            .Select(t => LF("AdminModerationListItem", t.FullName, newApp));

        txtMeta.Text = LF("AdminMeta", lstApproved.Items.Count, _requests.Count);
    }

    private void LoadStatistics()
    {
        var approved = _uow.Tutors.GetAll()
            .Where(t => t.ApprovalStatus == "Approved")
            .ToList();
        var bookings = _uow.Bookings.GetAll();

        txtStatsMeta.Text = LF("AdminStatsMeta", approved.Count, bookings.Count);

        var tutorStats = approved
            .Select(t =>
            {
                int     lessons = bookings.Count(b => b.TutorId == t.Id);
                decimal revenue = lessons * t.PricePerHour;
                return new { t.FullName, Lessons = lessons, Revenue = revenue };
            })
            .OrderByDescending(x => x.Lessons)
            .ThenByDescending(x => x.Revenue)
            .Select(x => LF("AdminTutorStatsItem", x.FullName, x.Lessons, x.Revenue))
            .Take(10)
            .ToList();

        lstTutorStats.ItemsSource = tutorStats.Count == 0
            ? new List<string> { L("AdminNoTutorStats") }
            : tutorStats;

        var subjectStats = approved
            .SelectMany(t => TutorRepository.ParseList(t.SubjectsJson).Select(s => (Subject: s, TutorId: t.Id)))
            .GroupBy(x => SubjectLocalizationConverter.NormalizeKey(x.Subject))
            .Select(g =>
            {
                var tutorIds = g.Select(x => x.TutorId).Distinct().ToHashSet();
                int lessons  = bookings.Count(b => tutorIds.Contains(b.TutorId));
                return new
                {
                    Subject = SubjectLocalizationConverter.Localize(g.Key),
                    Tutors = tutorIds.Count,
                    Lessons = lessons
                };
            })
            .OrderByDescending(x => x.Lessons)
            .ThenByDescending(x => x.Tutors)
            .Select(x => LF("AdminSubjectStatsItem", x.Subject, x.Tutors, x.Lessons))
            .Take(10)
            .ToList();

        lstSubjectStats.ItemsSource = subjectStats.Count == 0
            ? new List<string> { L("AdminNoSubjectStats") }
            : subjectStats;
    }

    private Tutor? SelectedTutor =>
        lstRequests.SelectedIndex >= 0 && lstRequests.SelectedIndex < _requests.Count
            ? _requests[lstRequests.SelectedIndex]
            : null;

    private void lstRequests_SelectionChanged(object sender,
        System.Windows.Controls.SelectionChangedEventArgs e)
    {
        var tutor = SelectedTutor;
        if (tutor == null) return;

        txtName.Text  = tutor.FullName;
        txtEmail.Text = LF("AdminTutorEmail", tutor.Email);
        var images = TutorRepository.ParseList(tutor.ImagePathsJson);
        imgProfile.Source = WindowImageHelper.TryLoadImage(images.Count > 0 ? images[0] : null);
        imgDocument.Source = WindowImageHelper.TryLoadImage(tutor.DocumentPhotoPath);
    }

    private void Approve_Click(object sender, RoutedEventArgs e)
    {
        var tutor = SelectedTutor;
        if (tutor == null) return;

        _uow.Tutors.SetApprovalStatus(tutor.Id, "Approved");
        _uow.Commit();
        LoadRequests();
        LoadApproved();
        LoadStatistics();
    }

    private void Reject_Click(object sender, RoutedEventArgs e)
    {
        var tutor = SelectedTutor;
        if (tutor == null) return;

        _uow.Tutors.SetApprovalStatus(tutor.Id, "Rejected");
        _uow.Commit();
        LoadRequests();
        LoadApproved();
        LoadStatistics();
    }

    private void DgAdminTable_OnAutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
    {
        if (e.Column is not DataGridTextColumn column)
            return;

        double width = e.PropertyName switch
        {
            "Description"    => 220,
            "FullName"       => 150,
            "Email"          => 160,
            "ShortName"      => 120,
            "ApprovalStatus" => 110,
            "City"           => 100,
            "PricePerHour"   => 90,
            "Experience"     => 80,
            _                => 100
        };

        column.Width    = new DataGridLength(width);
        column.MinWidth = 70;

        var cellStyle = new Style(typeof(TextBlock));
        cellStyle.Setters.Add(new Setter(TextBlock.TextWrappingProperty, TextWrapping.NoWrap));
        cellStyle.Setters.Add(new Setter(TextBlock.TextTrimmingProperty, TextTrimming.CharacterEllipsis));
        cellStyle.Setters.Add(new Setter(FrameworkElement.ToolTipProperty,
            new Binding(e.PropertyName) { Mode = BindingMode.OneWay }));
        column.ElementStyle = cellStyle;
    }
}

internal static class WindowImageHelper
{
    public static BitmapImage? TryLoadImage(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return null;

        try
        {
            var fullPath = Path.IsPathRooted(path)
                ? path
                : Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path));

            if (!File.Exists(fullPath))
                return null;

            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.UriSource = new Uri(fullPath, UriKind.Absolute);
            image.EndInit();
            image.Freeze();
            return image;
        }
        catch
        {
            return null;
        }
    }
}
