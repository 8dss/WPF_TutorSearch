using Microsoft.EntityFrameworkCore;
using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Repositories;

namespace WPF_TutorSearch.Models;


public class BookingRepository : IBookingRepository
{
    private readonly TutorSearchDbContext _db;

    public BookingRepository(TutorSearchDbContext db)
    {
        _db = db;
    }


    public List<Booking> GetAll()
        => _db.Bookings.AsNoTracking().ToList();

    public Booking? GetById(int id)
        => _db.Bookings.AsNoTracking().FirstOrDefault(b => b.Id == id);

    public void Add(Booking booking)
        => _db.Bookings.Add(booking);

    public void Update(Booking booking)
        => _db.Bookings.Update(booking);

    public void Delete(int id)
    {
        var booking = _db.Bookings.FirstOrDefault(b => b.Id == id);
        if (booking != null)
            _db.Bookings.Remove(booking);
    }


    public List<Booking> GetByTutorId(int tutorId)
        => _db.Bookings.AsNoTracking().Where(b => b.TutorId == tutorId).ToList();

    public int CountByTutorId(int tutorId)
        => _db.Bookings.Count(b => b.TutorId == tutorId);

    public Dictionary<int, int> GetLessonCountsByTutorIds(IReadOnlyCollection<int> tutorIds)
    {
        if (tutorIds.Count == 0)
            return new Dictionary<int, int>();

        return _db.Bookings.AsNoTracking()
            .Where(b => tutorIds.Contains(b.TutorId))
            .GroupBy(b => b.TutorId)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionary(x => x.Key, x => x.Count);
    }

    public bool TryAddWithBalance(Booking booking, decimal lessonPrice, out string errorMessage)
    {
        var res = TryAddWithBalanceAsync(booking, lessonPrice).GetAwaiter().GetResult();
        errorMessage = res.ErrorMessage;
        return res.Success;
    }

    public async Task<(bool Success, string ErrorMessage)> TryAddWithBalanceAsync(
        Booking booking,
        decimal lessonPrice,
        CancellationToken cancellationToken = default)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var client = booking.ClientId > 0
                ? await _db.Clients.FirstOrDefaultAsync(c => c.Id == booking.ClientId, cancellationToken)
                : await _db.Clients.FirstOrDefaultAsync(c => c.Email == booking.ClientEmail, cancellationToken);
            if (client == null)
                return (false, "Профиль клиента не найден. Пожалуйста, войдите заново.");
            booking.ClientId = client.Id;

            if (client.Balance < lessonPrice)
                return (false, $"Недостаточно средств на балансе. Нужно {lessonPrice:0.##} BYN.");

            var slot = await _db.ScheduleSlots.FirstOrDefaultAsync(
                s => s.Id == booking.SlotId && s.TutorId == booking.TutorId && !s.IsBooked,
                cancellationToken);
            if (slot == null)
                return (false, "Этот слот уже недоступен. Обновите список и выберите другое время.");

            slot.IsBooked = true;
            client.Balance -= lessonPrice;
            booking.BookedAt = booking.BookedAt == default ? DateTime.UtcNow : booking.BookedAt;
            _db.Bookings.Add(booking);

            await _db.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);
            return (true, string.Empty);
        }
        catch
        {
            await tx.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public bool TryCancelWithRefund(int bookingId, string clientEmail, out string errorMessage)
    {
        var res = TryCancelWithRefundAsync(bookingId, clientEmail).GetAwaiter().GetResult();
        errorMessage = res.ErrorMessage;
        return res.Success;
    }

    public async Task<(bool Success, string ErrorMessage)> TryCancelWithRefundAsync(
        int bookingId,
        string clientEmail,
        CancellationToken cancellationToken = default)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var booking = await _db.Bookings.FirstOrDefaultAsync(
                b => b.Id == bookingId && b.ClientEmail == clientEmail,
                cancellationToken);
            if (booking == null)
                return (false, "Запись не найдена или недоступна для отмены.");

            var tutor = await _db.Tutors.FirstOrDefaultAsync(
                t => t.Id == booking.TutorId,
                cancellationToken);
            if (tutor == null)
                return (false, "Репетитор не найден для возврата средств.");

            var client = await _db.Clients.FirstOrDefaultAsync(
                c => c.Email == clientEmail,
                cancellationToken);
            if (client == null)
                return (false, "Профиль клиента не найден. Пожалуйста, войдите заново.");

            _db.Bookings.Remove(booking);

            var slot = await _db.ScheduleSlots.FirstOrDefaultAsync(
                s => s.Id == booking.SlotId,
                cancellationToken);
            if (slot != null)
                slot.IsBooked = false;

            client.Balance += tutor.PricePerHour;

            await _db.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);
            return (true, string.Empty);
        }
        catch
        {
            await tx.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
