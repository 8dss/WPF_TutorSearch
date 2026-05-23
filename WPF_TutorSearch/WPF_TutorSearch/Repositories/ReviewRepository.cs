using Microsoft.EntityFrameworkCore;
using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Repositories;

namespace WPF_TutorSearch.Models;

public class ReviewRepository : IReviewRepository
{
    private readonly TutorSearchDbContext _db;

    public ReviewRepository(TutorSearchDbContext db)
    {
        _db = db;
    }


    public List<Review> GetAll()
        => _db.Reviews.AsNoTracking().ToList();

    public Review? GetById(int id)
        => _db.Reviews.AsNoTracking().FirstOrDefault(r => r.Id == id);

    public void Add(Review review)
    {
        if (review.CreatedAt == default)
            review.CreatedAt = DateTime.UtcNow;

        _db.Reviews.Add(review);
    }

    public void Update(Review review)
        => _db.Reviews.Update(review);

    public void Delete(int id)
    {
        var review = _db.Reviews.FirstOrDefault(r => r.Id == id);
        if (review != null)
            _db.Reviews.Remove(review);
    }


    public List<Review> GetByTutorId(int tutorId)
        => _db.Reviews.AsNoTracking().Where(r => r.TutorId == tutorId).ToList();

    public Dictionary<int, double> GetAverageRatingsByTutorIds(IReadOnlyCollection<int> tutorIds)
    {
        if (tutorIds.Count == 0)
            return new Dictionary<int, double>();

        return _db.Reviews.AsNoTracking()
            .Where(r => tutorIds.Contains(r.TutorId))
            .GroupBy(r => r.TutorId)
            .Select(g => new { g.Key, Avg = g.Average(r => r.Rating) })
            .ToDictionary(x => x.Key, x => Math.Round(x.Avg, 1));
    }
}
