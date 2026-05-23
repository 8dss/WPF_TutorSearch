using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using WPF_TutorSearch.Commands;
using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Models;
using WPF_TutorSearch.Repositories;
using WPF_TutorSearch.Views;

namespace WPF_TutorSearch.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    public class SortOptionItem
    {
        public string Key { get; set; } = "";
        public string Label { get; set; } = "";
        public override string ToString() => Label;
    }

    private readonly IUnitOfWork _uow;

    private ObservableCollection<CatalogTutor> _tutors;

    private string _role = "Client";
    public bool IsClient => Role == "Client";
    public bool IsAdmin  => Role == "Admin";
    public bool IsTutor  => Role == "Tutor";

    public string Role
    {
        get => _role;
        set
        {
            _role = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsAdmin));
            OnPropertyChanged(nameof(IsClient));
            OnPropertyChanged(nameof(IsTutor));
            CommandManager.InvalidateRequerySuggested();
            RequestSearch();
        }
    }

    private string _currentUserEmail = "";
    public string CurrentUserEmail
    {
        get => _currentUserEmail;
        set { _currentUserEmail = value; OnPropertyChanged(); RequestSearch(); }
    }

    public void BeginInit() => _suppressSearch = true;

    public void EndInit() => _suppressSearch = false;

    public string CurrentClientName { get; set; } = "";
    public int    CurrentClientId   { get; set; }

    public RelayCommand EnrollCommand             { get; set; }
    public RelayCommand ShowReviewsCommand        { get; set; }
    public RelayCommand ApproveTutorCommand       { get; set; }
    public RelayCommand RejectTutorCommand        { get; set; }
    public RelayCommand OpenAdminDashboardCommand { get; set; }
    public RelayCommand ManageScheduleCommand     { get; set; }
    public RelayCommand ShowTutorBookingsCommand  { get; set; }
    public RelayCommand AddToFavoritesCommand     { get; set; }
    public RelayCommand ClearSelectionCommand     { get; set; }
    public RelayCommand OpenChatCommand           { get; set; }
    public const decimal CatalogPriceMax = 100;

    private bool _suppressSearch;

    public ObservableCollection<CatalogTutor> Tutors
    {
        get => _tutors;
        set { _tutors = value; OnPropertyChanged(); }
    }

    private CatalogTutor? _selectedTutor;
    public CatalogTutor? SelectedTutor
    {
        get => _selectedTutor;
        set
        {
            _selectedTutor = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(SelectedTutorStatus));
            CommandManager.InvalidateRequerySuggested();
        }
    }

    private string _searchText = "";
    public string SearchText
    {
        get => _searchText;
        set { _searchText = value; OnPropertyChanged(); RequestSearch(); }
    }

    private string _selectedCategory = "";
    public string SelectedCategory
    {
        get => _selectedCategory;
        set { _selectedCategory = value; OnPropertyChanged(); RequestSearch(); }
    }

    public ObservableCollection<string>         Categories  { get; set; } = new();
    public ObservableCollection<SortOptionItem> SortOptions { get; set; } = new();

    private string _selectedSortKey = "none";
    public string SelectedSortKey
    {
        get => _selectedSortKey;
        set { _selectedSortKey = value; OnPropertyChanged(); RequestSearch(); }
    }

    public RelayCommand DeleteCommand        { get; set; }
    public RelayCommand AddCommand           { get; set; }
    public RelayCommand EditCommand          { get; set; }
    public RelayCommand SelectTutorCommand   { get; set; }
    public RelayCommand UndoCommand          { get; set; }
    public RelayCommand RedoCommand          { get; set; }

    private Stack<IUndoableAction> _undoStack = new();
    private Stack<IUndoableAction> _redoStack = new();

    public string SelectedTutorStatus =>
        SelectedTutor == null
            ? ""
            : LocalizeApprovalStatus(SelectedTutor.ApprovalStatus);

    public bool HasAdminDecisionNeeded =>
        IsAdmin && SelectedTutor != null && SelectedTutor.ApprovalStatus == "Pending";

    private void PushUndo(IUndoableAction action)
    {
        _undoStack.Push(action);
        _redoStack.Clear();
        System.Windows.Input.CommandManager.InvalidateRequerySuggested();
    }

    private decimal _minPrice = 0;
    public decimal MinPrice
    {
        get => _minPrice;
        set { _minPrice = value; OnPropertyChanged(); RequestSearch(); }
    }

    private decimal _maxPrice = CatalogPriceMax;
    public decimal MaxPrice
    {
        get => _maxPrice;
        set { _maxPrice = value; OnPropertyChanged(); RequestSearch(); }
    }

    private double _catalogCardWidth = 340;
    public double CatalogCardWidth
    {
        get => _catalogCardWidth;
        set { _catalogCardWidth = value; OnPropertyChanged(); }
    }

    private string GetResource(string key)
        => Application.Current.Resources[key]?.ToString() ?? key;

    private void LoadCategories(bool selectDefault = true)
    {
        Categories = new ObservableCollection<string>
        {
            GetResource("All"),
            GetResource("Math"),
            GetResource("English"),
            GetResource("Physics"),
            GetResource("Chemistry"),
            GetResource("Russian"),
            GetResource("German")
        };
        OnPropertyChanged(nameof(Categories));
        if (!selectDefault || Categories.Count == 0)
            return;

        _selectedCategory = Categories[0];
        OnPropertyChanged(nameof(SelectedCategory));
    }

    private void LoadSortOptions()
    {
        SortOptions = new ObservableCollection<SortOptionItem>
        {
            new() { Key = "none",        Label = GetResource("SortNone") },
            new() { Key = "price_asc",   Label = GetResource("SortPriceAsc") },
            new() { Key = "price_desc",  Label = GetResource("SortPriceDesc") },
            new() { Key = "rating_desc", Label = GetResource("SortRatingDesc") },
            new() { Key = "rating_asc",  Label = GetResource("SortRatingAsc") },
            new() { Key = "exp_desc",    Label = GetResource("SortExpDesc") },
            new() { Key = "exp_asc",     Label = GetResource("SortExpAsc") }
        };
        OnPropertyChanged(nameof(SortOptions));
        if (SortOptions.All(x => x.Key != SelectedSortKey))
            SelectedSortKey = "none";
    }

    public void ReloadCategories()
    {
        LoadCategories();
        LoadSortOptions();
        SelectedCategory = Categories[0];
        Search();
    }

    public MainViewModel()
    {
        _uow    = new UnitOfWork();
        _tutors = new ObservableCollection<CatalogTutor>();

        _suppressSearch = true;
        LoadCategories(selectDefault: false);
        LoadSortOptions();

        SelectTutorCommand = new RelayCommand(
            execute: (obj) => { if (obj is CatalogTutor t) SelectedTutor = t; }
        );

        ShowReviewsCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (SelectedTutor != null)
                {
                    var w = new Views.ReviewsWindow();
                    w.DataContext = new ViewModels.ReviewsViewModel(
                        SelectedTutor.Id, IsAdmin, CurrentClientName, CurrentUserEmail);
                    w.ShowDialog();
                    Search();
                }
            },
            canExecute: (obj) => SelectedTutor != null
        );

        UndoCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (_undoStack.Count == 0) return;
                try
                {
                    var action = _undoStack.Pop();
                    action.Undo();
                    _uow.Commit();
                    _redoStack.Push(action);
                    SelectedTutor = null;
                    Search();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            },
            canExecute: (obj) => _undoStack.Count > 0
        );

        RedoCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (_redoStack.Count == 0) return;
                try
                {
                    var action = _redoStack.Pop();
                    action.Execute();
                    _uow.Commit();
                    _undoStack.Push(action);
                    Search();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            },
            canExecute: (obj) => _redoStack.Count > 0
        );

        DeleteCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (SelectedTutor == null) return;

                var result = MessageBox.Show(
                    $"Удалить анкету «{SelectedTutor.FullName}»?",
                    "Удаление",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                if (result != MessageBoxResult.Yes) return;

                try
                {
                    int index = Tutors.ToList().FindIndex(t => t.Id == SelectedTutor.Id);
                    if (index < 0)
                        index = _uow.Tutors.IndexOf(SelectedTutor.Tutor);

                    var action = new DeleteTutorAction(_uow.Tutors, SelectedTutor.Tutor, index);
                    action.Execute();
                    _uow.Commit();
                    SelectedTutor = null;
                    PushUndo(action);
                    Search();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            },
            canExecute: (obj) => SelectedTutor != null && IsAdmin
        );

        AddCommand = new RelayCommand(
            execute: (obj) =>
            {
                var account = _uow.Tutors.GetByEmail(CurrentUserEmail);
                if (account == null) return;

                var addWindow = new Views.AddTutorWindow();
                if (addWindow.ShowDialog() != true || addWindow.NewTutor == null) return;

                account.ShortName       = addWindow.NewTutor.ShortName;
                account.FullName        = addWindow.NewTutor.FullName;
                account.Description     = addWindow.NewTutor.Description;
                account.ImagePathsJson = addWindow.NewTutor.ImagePathsJson;
                account.SubjectsJson = addWindow.NewTutor.SubjectsJson;
                account.PricePerHour    = addWindow.NewTutor.PricePerHour;
                account.CanTeachOnline  = addWindow.NewTutor.CanTeachOnline;
                account.CanTeachOffline = addWindow.NewTutor.CanTeachOffline;
                account.City            = addWindow.NewTutor.City;
                account.Experience      = addWindow.NewTutor.Experience;
                account.Rating          = addWindow.NewTutor.Rating;
                account.ApprovalStatus  = "Pending";
                _uow.Tutors.Update(account);
                _uow.Commit();
                Search();
                SelectedTutor = Tutors.FirstOrDefault(t => t.Id == account.Id);
                MessageBox.Show("Анкета отправлена на модерацию администратору.",
                    "Отправлено", MessageBoxButton.OK, MessageBoxImage.Information);
            },
            canExecute: (obj) => IsTutor && !string.IsNullOrWhiteSpace(CurrentUserEmail)
                                 && string.IsNullOrWhiteSpace(_uow.Tutors.GetByEmail(CurrentUserEmail)?.FullName)
        );

        EditCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (SelectedTutor == null || SelectedTutor.Email != CurrentUserEmail) return;

                var before     = TutorRepository.Duplicate(SelectedTutor.Tutor);
                var editWindow = new Views.EditTutorWindow(before);
                if (editWindow.ShowDialog() != true) return;

                var after   = editWindow.EditedTutor;
                var current = TutorRepository.Duplicate(SelectedTutor.Tutor);
                current.ShortName       = after.ShortName;
                current.FullName        = after.FullName;
                current.Description     = after.Description;
                current.ImagePathsJson  = after.ImagePathsJson;
                current.SubjectsJson    = after.SubjectsJson;
                current.PricePerHour    = after.PricePerHour;
                current.CanTeachOnline  = after.CanTeachOnline;
                current.CanTeachOffline = after.CanTeachOffline;
                current.City            = after.City;
                current.Experience      = after.Experience;
                try
                {
                    _uow.Tutors.UpdateProfile(current, resubmitAfterRejection: true);
                    _uow.Commit();
                    Search();
                    SelectedTutor = Tutors.FirstOrDefault(t => t.Id == current.Id);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            },
            canExecute: (obj) => SelectedTutor != null && IsTutor && SelectedTutor.Email == CurrentUserEmail
        );

        ApproveTutorCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (SelectedTutor == null) return;
                int tutorId = SelectedTutor.Id;
                _uow.Tutors.SetApprovalStatus(tutorId, "Approved");
                _uow.Commit();
                Search();
                SelectedTutor = Tutors.FirstOrDefault(t => t.Id == tutorId);
            },
            canExecute: (obj) => HasAdminDecisionNeeded
        );

        RejectTutorCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (SelectedTutor == null) return;
                int tutorId = SelectedTutor.Id;
                _uow.Tutors.SetApprovalStatus(tutorId, "Rejected");
                _uow.Commit();
                Search();
                SelectedTutor = Tutors.FirstOrDefault(t => t.Id == tutorId);
            },
            canExecute: (obj) => HasAdminDecisionNeeded
        );

        EnrollCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (obj is not CatalogTutor card) return;
                var enrollWindow = new EnrollSlotWindow(card.Id, CurrentClientName, CurrentUserEmail);
                if (enrollWindow.ShowDialog() == true) Search();
            },
            canExecute: (obj) => IsClient && obj is CatalogTutor
        );

        ManageScheduleCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (SelectedTutor == null) return;
                var scheduleWindow = new TutorScheduleWindow(SelectedTutor.Id);
                scheduleWindow.ShowDialog();
                Search();
            },
            canExecute: (obj) => IsTutor && SelectedTutor != null && SelectedTutor.Email == CurrentUserEmail
        );

        ShowTutorBookingsCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (SelectedTutor == null) return;
                var bookingsWindow = new TutorBookingsWindow(SelectedTutor.Id);
                bookingsWindow.ShowDialog();
            },
            canExecute: (obj) => IsTutor && SelectedTutor != null && SelectedTutor.Email == CurrentUserEmail
        );

        OpenAdminDashboardCommand = new RelayCommand(
            execute: (obj) =>
            {
                var dashboard = new AdminDashboardWindow();
                dashboard.ShowDialog();
                Search();
            },
            canExecute: (obj) => IsAdmin
        );

        AddToFavoritesCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (obj is not CatalogTutor card || string.IsNullOrWhiteSpace(CurrentUserEmail)) return;
                using var uow    = new UnitOfWork();
                var client       = uow.Clients.GetByEmail(CurrentUserEmail);
                if (client == null) return;

                if (client.FavoriteTutorIds.Contains(card.Id))
                {
                    client.FavoriteTutorIds.Remove(card.Id);
                    uow.Clients.Update(client);
                    uow.Commit();
                    Search();
                    MessageBox.Show($"Репетитор {card.FullName} удалён из избранного.", "Избранное",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                client.FavoriteTutorIds.Add(card.Id);
                uow.Clients.Update(client);
                uow.Commit();
                Search();
                MessageBox.Show($"Репетитор {card.FullName} добавлен в избранное.", "Избранное",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            },
            canExecute: (obj) => IsClient && obj is CatalogTutor
        );

        ClearSelectionCommand = new RelayCommand(execute: (obj) => SelectedTutor = null);

        OpenChatCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (SelectedTutor == null || string.IsNullOrWhiteSpace(CurrentUserEmail)) return;
                var chatWindow = new ChatWindow(CurrentUserEmail, SelectedTutor.Email, SelectedTutor.FullName);
                chatWindow.ShowDialog();
            },
            canExecute: (obj) => IsClient && SelectedTutor != null && !string.IsNullOrWhiteSpace(CurrentUserEmail)
        );

        _suppressSearch = false;
    }

    public void RefreshCatalog() => Search();

    public void LoadInitialCatalog()
    {
        try
        {
            if (Categories.Count > 0 && string.IsNullOrWhiteSpace(SelectedCategory))
            {
                _selectedCategory = Categories[0];
                OnPropertyChanged(nameof(SelectedCategory));
            }

            Tutors = new ObservableCollection<CatalogTutor>(BuildCatalogList(QueryCatalogSync()));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    private void RequestSearch()
    {
        if (!_suppressSearch)
            Search();
    }

    public void ResetFilters()
    {
        _suppressSearch = true;
        _searchText = "";
        OnPropertyChanged(nameof(SearchText));
        _minPrice = 0;
        OnPropertyChanged(nameof(MinPrice));
        _maxPrice = CatalogPriceMax;
        OnPropertyChanged(nameof(MaxPrice));
        _selectedSortKey = "none";
        OnPropertyChanged(nameof(SelectedSortKey));

        string allWord = GetResource("All");
        if (Categories.Count > 0)
        {
            _selectedCategory = Categories.Contains(allWord) ? allWord : Categories[0];
            OnPropertyChanged(nameof(SelectedCategory));
        }

        _suppressSearch = false;
        Search();
    }

    private void Search()
    {
        var requestId = ++_searchRequestId;
        _ = SearchInternalAsync(requestId);
    }

    private int _searchRequestId;

    private List<Tutor> QueryCatalogSync()
    {
        string? categoryKey = GetSelectedCategoryKey();
        var list = IsAdmin
            ? _uow.Tutors.QueryCatalog(
                searchText: SearchText,
                categorySubjectRu: null,
                minPrice: MinPrice,
                maxPrice: MaxPrice,
                isClient: IsClient,
                isTutor: IsTutor,
                isAdmin: IsAdmin,
                currentUserEmail: CurrentUserEmail,
                sortOption: SelectedSortKey,
                searchInDescriptionOnly: true)
            : _uow.Tutors.QueryCatalog(
                searchText: SearchText,
                categorySubjectRu: null,
                minPrice: MinPrice,
                maxPrice: MaxPrice,
                isClient: IsClient,
                isTutor: IsTutor,
                isAdmin: IsAdmin,
                currentUserEmail: CurrentUserEmail,
                sortOption: SelectedSortKey);

        return ApplyCategoryFilter(list, categoryKey);
    }

    private string? GetSelectedCategoryKey()
    {
        string allWord = GetResource("All");
        return SelectedCategory != allWord && !string.IsNullOrWhiteSpace(SelectedCategory)
            ? GetSubjectCategoryKey(SelectedCategory)
            : null;
    }

    private List<Tutor> ApplyCategoryFilter(List<Tutor> tutors, string? categoryKey)
    {
        if (string.IsNullOrWhiteSpace(categoryKey))
            return tutors;

        return tutors
            .Where(t => TutorRepository.ParseList(t.SubjectsJson).Any(s =>
                string.Equals(Converters.SubjectLocalizationConverter.NormalizeKey(s), categoryKey, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    private List<CatalogTutor> BuildCatalogList(List<Tutor> tutors)
    {
        var favIds = new HashSet<int>();
        if (IsClient && !string.IsNullOrWhiteSpace(CurrentUserEmail))
        {
            var client = _uow.Clients.GetByEmail(CurrentUserEmail);
            if (client != null)
                favIds = new HashSet<int>(client.FavoriteTutorIds);
        }

        var tutorIds = tutors.Select(t => t.Id).ToList();
        var ratings  = _uow.Reviews.GetAverageRatingsByTutorIds(tutorIds);
        var lessons  = _uow.Bookings.GetLessonCountsByTutorIds(tutorIds);

        return tutors.Select(tutor =>
        {
            tutor.Rating = ratings.TryGetValue(tutor.Id, out var rating) ? rating : 0;
            int lessonsCount = lessons.TryGetValue(tutor.Id, out var count) ? count : 0;
            return CatalogTutor.From(
                tutor,
                favIds.Contains(tutor.Id),
                lessonsCount,
                LessonFormatForCard(tutor));
        }).ToList();
    }

    private string LessonFormatForCard(Tutor tutor)
        => tutor.CanTeachOnline && tutor.CanTeachOffline
            ? GetResource("LessonFormatBoth")
            : tutor.CanTeachOnline
                ? GetResource("LessonFormatOnline")
                : tutor.CanTeachOffline
                    ? GetResource("LessonFormatOffline")
                    : GetResource("LessonFormatUnknown");

    private async Task SearchInternalAsync(int requestId)
    {
        try
        {
            var all = await Task.Run(QueryCatalogSync);

            if (requestId != _searchRequestId)
                return;

            var cards = BuildCatalogList(all);
            Tutors = new ObservableCollection<CatalogTutor>(cards);
            if (SelectedTutor != null)
            {
                int selectedId = SelectedTutor.Id;
                SelectedTutor = cards.FirstOrDefault(c => c.Id == selectedId);
            }

            OnPropertyChanged(nameof(SelectedTutorStatus));
            OnPropertyChanged(nameof(HasAdminDecisionNeeded));
            CommandManager.InvalidateRequerySuggested();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private string? GetSubjectCategoryKey(string? value)
        => string.IsNullOrWhiteSpace(value)
            ? null
            : Converters.SubjectLocalizationConverter.NormalizeKey(value);

    private string LocalizeApprovalStatus(string? status)
        => status switch
        {
            "Pending"   => GetResource("StatusPending"),
            "Approved"  => GetResource("StatusApproved"),
            "Rejected"  => GetResource("StatusRejected"),
            "NoProfile" => GetResource("StatusNoProfile"),
            _           => status ?? ""
        };
}

public class CatalogTutor
{
    public required Tutor Tutor { get; init; }

    public int Id => Tutor.Id;
    public string FullName => Tutor.FullName;
    public string ShortName => Tutor.ShortName;
    public string City => Tutor.City;
    public int Experience => Tutor.Experience;
    public decimal PricePerHour => Tutor.PricePerHour;
    public double Rating => Tutor.Rating;
    public string Description => Tutor.Description;
    public string Email => Tutor.Email;
    public string ApprovalStatus => Tutor.ApprovalStatus;

    public bool IsFavorite { get; set; }
    public int LessonsCount { get; set; }
    public List<string> Subjects { get; init; } = [];
    public string PrimaryImagePath { get; init; } = "";
    public string LessonFormatText { get; init; } = "";

    public static CatalogTutor From(Tutor tutor, bool isFavorite, int lessonsCount, string lessonFormatText)
    {
        var images = TutorRepository.ParseList(tutor.ImagePathsJson);
        return new CatalogTutor
        {
            Tutor = tutor,
            IsFavorite = isFavorite,
            LessonsCount = lessonsCount,
            Subjects = TutorRepository.ParseList(tutor.SubjectsJson),
            PrimaryImagePath = images.Count > 0 ? images[0] : "",
            LessonFormatText = lessonFormatText
        };
    }
}