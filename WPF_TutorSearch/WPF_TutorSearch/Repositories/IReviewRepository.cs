using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.Repositories;

public interface IReviewRepository : IRepository<Review>
{
    List<Review> GetByTutorId(int tutorId);

    Dictionary<int, double> GetAverageRatingsByTutorIds(IReadOnlyCollection<int> tutorIds);
}
