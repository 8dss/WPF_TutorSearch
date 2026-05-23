using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.Repositories;

public interface ITutorRepository : IRepository<Tutor>
{
    List<Tutor> GetAll(string? sortOption);

    Tutor? GetByEmail(string email);

    Tutor? GetByAccountName(string accountName);

    bool EmailExists(string email);

    int IndexOf(Tutor tutor);

    void Insert(int index, Tutor tutor);

    void UpdateProfile(Tutor tutor, bool resubmitAfterRejection = false);

    void SetApprovalStatus(int tutorId, string approvalStatus);

    List<Tutor> QueryCatalog(
        string? searchText,
        string? categorySubjectRu,
        decimal minPrice,
        decimal maxPrice,
        bool isClient,
        bool isTutor,
        bool isAdmin,
        string? currentUserEmail,
        string? sortOption,
        bool searchInDescriptionOnly = false);

    Task<List<Tutor>> SearchTutorsAsync(
        string? searchText,
        string? categorySubjectRu,
        decimal minPrice,
        decimal maxPrice,
        bool isClient,
        bool isTutor,
        bool isAdmin,
        string? currentUserEmail,
        string? sortOption,
        CancellationToken cancellationToken = default);

    Task<List<Tutor>> SearchTutorsSingleFieldAsync(
        string? searchText,
        string? categorySubjectRu,
        decimal minPrice,
        decimal maxPrice,
        bool isClient,
        bool isTutor,
        bool isAdmin,
        string? currentUserEmail,
        string? sortOption,
        bool searchInDescriptionOnly,
        CancellationToken cancellationToken = default);
}
