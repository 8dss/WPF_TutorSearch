using WPF_TutorSearch.Models;
using WPF_TutorSearch.Repositories;

namespace WPF_TutorSearch.DataAccess;

public class UnitOfWork : IUnitOfWork
{
    private readonly TutorSearchDbContext _db;
    private bool _disposed;

    private ITutorRepository? _tutors;
    private IClientRepository? _clients;
    private IBookingRepository? _bookings;
    private IReviewRepository? _reviews;
    private IScheduleRepository? _schedule;
    private ITutorWithdrawalRepository? _tutorWithdrawals;
    private IChatRepository? _chats;

    public UnitOfWork() : this(new TutorSearchDbContext()) { }

    public UnitOfWork(TutorSearchDbContext db)
    {
        _db = db;
    }

    public ITutorRepository Tutors
        => _tutors ??= new TutorRepository(_db);

    public IClientRepository Clients
        => _clients ??= new ClientRepository(_db);

    public IBookingRepository Bookings
        => _bookings ??= new BookingRepository(_db);

    public IReviewRepository Reviews
        => _reviews ??= new ReviewRepository(_db);

    public IScheduleRepository Schedule
        => _schedule ??= new ScheduleRepository(_db);

    public ITutorWithdrawalRepository TutorWithdrawals
        => _tutorWithdrawals ??= new TutorWithdrawalRepository(_db);

    public IChatRepository Chats
        => _chats ??= new ChatRepository(_db);

    public void Commit()
        => _db.SaveChanges();

    public async Task CommitAsync(CancellationToken cancellationToken = default)
        => await _db.SaveChangesAsync(cancellationToken);

    public void Dispose()
    {
        if (!_disposed)
        {
            _db.Dispose();
            _disposed = true;
        }
    }
}
