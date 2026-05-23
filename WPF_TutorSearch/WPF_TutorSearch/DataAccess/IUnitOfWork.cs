using WPF_TutorSearch.Repositories;

namespace WPF_TutorSearch.DataAccess;

public interface IUnitOfWork : IDisposable
{
    ITutorRepository Tutors { get; }

    IClientRepository Clients { get; }

    IBookingRepository Bookings { get; }

    IReviewRepository Reviews { get; }

    IScheduleRepository Schedule { get; }

    ITutorWithdrawalRepository TutorWithdrawals { get; }

    IChatRepository Chats { get; }

    void Commit();

    Task CommitAsync(CancellationToken cancellationToken = default);
}
