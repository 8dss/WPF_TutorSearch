using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using WPF_TutorSearch.Commands;
using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.ViewModels;

public class ReviewsViewModel : INotifyPropertyChanged
{
    private readonly IUnitOfWork _uow;
    private readonly HashSet<int> _likedReviewIds = new();
    private readonly HashSet<int> _dislikedReviewIds = new();

    private ObservableCollection<Review> _reviews;
    private int _currentTutorId;
    private readonly string _currentClientName;
    private readonly string _currentClientEmail;

    public ObservableCollection<Review> Reviews
    {
        get => _reviews;
        set { _reviews = value; OnPropertyChanged(); }
    }

    private string _newComment = "";
    public string NewComment
    {
        get => _newComment;
        set { _newComment = value; OnPropertyChanged(); }
    }

    private int _newRating;
    public int NewRating
    {
        get => _newRating;
        set { _newRating = value; OnPropertyChanged(); }
    }

    public RelayCommand AddReviewCommand    { get; set; }
    public RelayCommand LikeCommand        { get; set; }
    public RelayCommand DislikeCommand     { get; set; }
    public RelayCommand DeleteReviewCommand{ get; set; }
    public RelayCommand BlockAuthorCommand { get; set; }

    public bool IsAdmin   { get; }
    public bool IsClient  => !IsAdmin;

    public bool IsCurrentUserBlocked =>
        !string.IsNullOrWhiteSpace(_currentClientEmail) &&
        (_uow.Clients.GetByEmail(_currentClientEmail)?.IsBlocked ?? false);

    public ReviewsViewModel(int tutorId, bool isAdmin,
        string currentClientName = "", string currentClientEmail = "")
    {
        _uow                = new UnitOfWork();
        _currentTutorId     = tutorId;
        IsAdmin             = isAdmin;
        _currentClientName  = currentClientName;
        _currentClientEmail = currentClientEmail;

        _reviews = new ObservableCollection<Review>(_uow.Reviews.GetByTutorId(tutorId));

        DeleteReviewCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (obj is Review review)
                {
                    _uow.Reviews.Delete(review.Id);
                    _uow.Commit();
                    Reviews.Remove(review);
                    RecalculateTutorRating();
                }
            },
            canExecute: (obj) =>
            {
                if (obj is not Review review) return false;
                if (IsAdmin) return true;
                return !string.IsNullOrWhiteSpace(_currentClientEmail) &&
                       string.Equals(review.AuthorEmail, _currentClientEmail,
                           StringComparison.OrdinalIgnoreCase);
            }
        );

        AddReviewCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (!string.IsNullOrWhiteSpace(NewComment) && NewRating > 0)
                {
                    var client = _uow.Clients.GetByEmail(_currentClientEmail);
                    if (client == null) return;

                    var review = new Review
                    {
                        TutorId    = _currentTutorId,
                        ClientId   = client.Id,
                        AuthorName = string.IsNullOrWhiteSpace(_currentClientName)
                                         ? "Клиент" : _currentClientName,
                        AuthorEmail= _currentClientEmail,
                        Comment    = NewComment,
                        Rating     = NewRating,
                        Likes      = 0,
                        Dislikes   = 0
                    };

                    _uow.Reviews.Add(review);
                    _uow.Commit();
                    Reviews.Add(review);
                    RecalculateTutorRating();
                    NewComment = "";
                    NewRating  = 0;
                }
            },
            canExecute: (obj) => !IsCurrentUserBlocked &&
                                  !string.IsNullOrWhiteSpace(NewComment) &&
                                  NewRating > 0
        );

        LikeCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (obj is not Review review || _likedReviewIds.Contains(review.Id))
                    return;

                if (_dislikedReviewIds.Remove(review.Id) && review.Dislikes > 0)
                    review.Dislikes--;

                _likedReviewIds.Add(review.Id);
                review.Likes++;
                _uow.Reviews.Update(review);
                _uow.Commit();
                CommandManager.InvalidateRequerySuggested();
            },
            canExecute: (obj) => obj is Review r && CanLike(r)
        );

        DislikeCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (obj is not Review review || _dislikedReviewIds.Contains(review.Id))
                    return;

                if (_likedReviewIds.Remove(review.Id) && review.Likes > 0)
                    review.Likes--;

                _dislikedReviewIds.Add(review.Id);
                review.Dislikes++;
                _uow.Reviews.Update(review);
                _uow.Commit();
                CommandManager.InvalidateRequerySuggested();
            },
            canExecute: (obj) => obj is Review r && CanDislike(r)
        );

        BlockAuthorCommand = new RelayCommand(
            execute: (obj) =>
            {
                if (obj is not Review review ||
                    string.IsNullOrWhiteSpace(review.AuthorEmail)) return;

                var client = _uow.Clients.GetByEmail(review.AuthorEmail);
                if (client == null) return;

                client.IsBlocked = true;
                _uow.Clients.Update(client);
                _uow.Commit();
                MessageBox.Show($"Пользователь {client.Name} заблокирован.", "Блокировка",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                OnPropertyChanged(nameof(IsCurrentUserBlocked));
            },
            canExecute: (obj) => IsAdmin &&
                                  obj is Review r &&
                                  !string.IsNullOrWhiteSpace(r.AuthorEmail)
        );
    }

    public void RefreshReviews()
    {
        Reviews = new ObservableCollection<Review>(_uow.Reviews.GetByTutorId(_currentTutorId));
        OnPropertyChanged(nameof(Reviews));
        RecalculateTutorRating();
    }

    private bool CanVote(Review review) =>
        !string.IsNullOrWhiteSpace(_currentClientEmail) &&
        !string.Equals(review.AuthorEmail, _currentClientEmail, StringComparison.OrdinalIgnoreCase);

    private bool CanLike(Review review) =>
        CanVote(review) && !_likedReviewIds.Contains(review.Id);

    private bool CanDislike(Review review) =>
        CanVote(review) && !_dislikedReviewIds.Contains(review.Id);

    private void RecalculateTutorRating()
    {
        var tutor = _uow.Tutors.GetById(_currentTutorId);
        if (tutor == null) return;

        var reviews = _uow.Reviews.GetByTutorId(_currentTutorId);
        tutor.Rating = reviews.Count > 0
            ? Math.Round(reviews.Average(r => r.Rating), 1) : 0;

        _uow.Tutors.Update(tutor);
        _uow.Commit();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}