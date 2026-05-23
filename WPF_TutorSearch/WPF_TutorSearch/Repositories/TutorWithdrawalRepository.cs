using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Repositories;

namespace WPF_TutorSearch.Models;

public class TutorWithdrawalRepository : ITutorWithdrawalRepository
{
    private readonly TutorSearchDbContext _db;

    public TutorWithdrawalRepository(TutorSearchDbContext db)
    {
        _db = db;
    }

    public List<TutorWithdrawal> GetAll()
        => _db.TutorWithdrawals.ToList();

    public TutorWithdrawal? GetById(int id)
        => _db.TutorWithdrawals.FirstOrDefault(w => w.Id == id);

    public void Add(TutorWithdrawal entity)
        => _db.TutorWithdrawals.Add(entity);

    public void Update(TutorWithdrawal entity)
        => _db.TutorWithdrawals.Update(entity);

    public void Delete(int id)
    {
        var w = _db.TutorWithdrawals.FirstOrDefault(x => x.Id == id);
        if (w != null)
            _db.TutorWithdrawals.Remove(w);
    }

    public decimal GetTotalWithdrawnByTutorId(int tutorId)
    {
        var total = _db.TutorWithdrawals
            .Where(w => w.TutorId == tutorId)
            .Select(w => (decimal?)w.Amount)
            .Sum();
        return total ?? 0m;
    }

    public void AddWithdrawal(int tutorId, decimal amount)
    {
        _db.TutorWithdrawals.Add(new TutorWithdrawal
        {
            TutorId = tutorId,
            Amount = amount,
            CreatedAt = DateTime.UtcNow
        });
    }
}
