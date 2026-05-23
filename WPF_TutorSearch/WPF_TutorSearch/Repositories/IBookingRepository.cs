using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.Repositories;

public interface IBookingRepository : IRepository<Booking>
{
    List<Booking> GetByTutorId(int tutorId);

    int CountByTutorId(int tutorId);

    Dictionary<int, int> GetLessonCountsByTutorIds(IReadOnlyCollection<int> tutorIds);

    bool TryAddWithBalance(Booking booking, decimal lessonPrice, out string errorMessage);

    Task<(bool Success, string ErrorMessage)> TryAddWithBalanceAsync(
        Booking booking,
        decimal lessonPrice,
        CancellationToken cancellationToken = default);

    bool TryCancelWithRefund(int bookingId, string clientEmail, out string errorMessage);

    Task<(bool Success, string ErrorMessage)> TryCancelWithRefundAsync(
        int bookingId,
        string clientEmail,
        CancellationToken cancellationToken = default);
}
