using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.Repositories;

public interface ITutorWithdrawalRepository : IRepository<TutorWithdrawal>
{
    decimal GetTotalWithdrawnByTutorId(int tutorId);

    void AddWithdrawal(int tutorId, decimal amount);
}
