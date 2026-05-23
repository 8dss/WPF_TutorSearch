using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.Repositories;

public class TutorRepository : ITutorRepository
{
    private readonly TutorSearchDbContext _db;

    public TutorRepository(TutorSearchDbContext db)
    {
        _db = db;
    }

    public List<Tutor> GetAll() => GetAll(sortOption: null);

    public List<Tutor> GetAll(string? sortOption)
    {
        IQueryable<Tutor> query = _db.Tutors.AsNoTracking();
        query = ApplySort(_db, query, sortOption);
        return query.ToList();
    }

    public Tutor? GetById(int id)
        => _db.Tutors.AsNoTracking().FirstOrDefault(t => t.Id == id);

    public void Add(Tutor tutor)
        => _db.Tutors.Add(tutor);

    public void Update(Tutor tutor)
    {
        var entity = _db.Tutors.Find(tutor.Id)
            ?? throw new InvalidOperationException($"Репетитор с Id={tutor.Id} не найден.");
        _db.Entry(entity).CurrentValues.SetValues(tutor);
    }

    public void UpdateProfile(Tutor tutor, bool resubmitAfterRejection = false)
    {
        var entity = _db.Tutors.Find(tutor.Id)
            ?? throw new InvalidOperationException($"Репетитор с Id={tutor.Id} не найден.");

        entity.ShortName       = tutor.ShortName;
        entity.FullName        = tutor.FullName;
        entity.Description     = tutor.Description;
        entity.ImagePathsJson  = tutor.ImagePathsJson;
        entity.SubjectsJson    = tutor.SubjectsJson;
        entity.PricePerHour    = tutor.PricePerHour;
        entity.CanTeachOnline  = tutor.CanTeachOnline;
        entity.CanTeachOffline = tutor.CanTeachOffline;
        entity.City            = tutor.City;
        entity.Experience      = tutor.Experience;

        if (resubmitAfterRejection && entity.ApprovalStatus == "Rejected")
            entity.ApprovalStatus = "Pending";
    }

    public void SetApprovalStatus(int tutorId, string approvalStatus)
    {
        var entity = _db.Tutors.Find(tutorId)
            ?? throw new InvalidOperationException($"Репетитор с Id={tutorId} не найден.");
        entity.ApprovalStatus = approvalStatus;
    }

    public void Delete(int id)
    {
        _db.Favorites.Where(f => f.TutorId == id).ExecuteDelete();
        _db.Reviews.Where(r => r.TutorId == id).ExecuteDelete();
        _db.Bookings.Where(b => b.TutorId == id).ExecuteDelete();
        _db.ScheduleSlots.Where(s => s.TutorId == id).ExecuteDelete();
        _db.TutorWithdrawals.Where(w => w.TutorId == id).ExecuteDelete();
        _db.Tutors.Where(t => t.Id == id).ExecuteDelete();
    }

    public Tutor? GetByEmail(string email)
        => _db.Tutors.AsNoTracking()
            .FirstOrDefault(t => t.Email == email);

    public Tutor? GetByAccountName(string accountName)
        => _db.Tutors.AsNoTracking()
            .FirstOrDefault(t => t.AccountName == accountName);

    public bool EmailExists(string email)
        => _db.Tutors.Any(t => t.Email == email);

    public int IndexOf(Tutor tutor)
    {
        var all = GetAll();
        return all.FindIndex(t => t.Id == tutor.Id);
    }

    public void Insert(int index, Tutor tutor)
    {
        var restoredTutor = Duplicate(tutor);
        restoredTutor.Id = 0;
        Add(restoredTutor);
    }

    public List<Tutor> QueryCatalog(
        string? searchText,
        string? categorySubjectRu,
        decimal minPrice,
        decimal maxPrice,
        bool isClient,
        bool isTutor,
        bool isAdmin,
        string? currentUserEmail,
        string? sortOption,
        bool searchInDescriptionOnly = false)
    {
        IQueryable<Tutor> query = BuildCatalogQuery(
            searchText,
            categorySubjectRu,
            minPrice,
            maxPrice,
            isClient,
            isTutor,
            isAdmin,
            currentUserEmail,
            sortOption,
            searchInDescriptionOnly);

        return query.AsNoTracking().ToList();
    }

    public async Task<List<Tutor>> SearchTutorsAsync(
        string? searchText,
        string? categorySubjectRu,
        decimal minPrice,
        decimal maxPrice,
        bool isClient,
        bool isTutor,
        bool isAdmin,
        string? currentUserEmail,
        string? sortOption,
        CancellationToken cancellationToken = default)
    {
        var query = BuildCatalogQuery(
            searchText,
            categorySubjectRu,
            minPrice,
            maxPrice,
            isClient,
            isTutor,
            isAdmin,
            currentUserEmail,
            sortOption,
            searchInDescriptionOnly: false);

        return await query.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<List<Tutor>> SearchTutorsSingleFieldAsync(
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
        CancellationToken cancellationToken = default)
    {
        var query = BuildCatalogQuery(
            searchText,
            categorySubjectRu,
            minPrice,
            maxPrice,
            isClient,
            isTutor,
            isAdmin,
            currentUserEmail,
            sortOption,
            searchInDescriptionOnly);

        return await query.AsNoTracking().ToListAsync(cancellationToken);
    }

    private IQueryable<Tutor> BuildCatalogQuery(
        string? searchText,
        string? categorySubjectRu,
        decimal minPrice,
        decimal maxPrice,
        bool isClient,
        bool isTutor,
        bool isAdmin,
        string? currentUserEmail,
        string? sortOption,
        bool searchInDescriptionOnly)
    {
        IQueryable<Tutor> query = ApplyCatalogScope(_db.Tutors, isClient, isTutor, isAdmin, currentUserEmail);

        if (!string.IsNullOrWhiteSpace(categorySubjectRu))
            query = query.Where(t => t.SubjectsJson.Contains(categorySubjectRu));

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            query = searchInDescriptionOnly
                ? query.Where(t => t.Description.Contains(searchText))
                : query.Where(t =>
                    t.FullName.Contains(searchText) ||
                    t.Description.Contains(searchText));
        }

        query = query.Where(t => t.PricePerHour >= minPrice && t.PricePerHour <= maxPrice);
        return ApplySort(_db, query, sortOption);
    }

    private static IQueryable<Tutor> ApplyCatalogScope(
        IQueryable<Tutor> query,
        bool isClient,
        bool isTutor,
        bool isAdmin,
        string? currentUserEmail)
    {
        if (isTutor && !string.IsNullOrWhiteSpace(currentUserEmail))
            return query.Where(t => t.Email == currentUserEmail);

        return query.Where(t => t.ApprovalStatus == "Approved" && t.FullName != "");
    }

    private static IQueryable<Tutor> ApplySort(TutorSearchDbContext db, IQueryable<Tutor> query, string? sortOption)
    {
        return sortOption switch
        {
            "price_asc"   => query.OrderBy(t => t.PricePerHour).ThenBy(t => t.Id),
            "price_desc"  => query.OrderByDescending(t => t.PricePerHour).ThenBy(t => t.Id),
            "exp_desc"    => query.OrderByDescending(t => t.Experience).ThenBy(t => t.Id),
            "exp_asc"     => query.OrderBy(t => t.Experience).ThenBy(t => t.Id),
            "rating_desc" => query
                .OrderByDescending(t =>
                    db.Reviews
                        .Where(r => r.TutorId == t.Id)
                        .Average(r => (double?)r.Rating) ?? 0)
                .ThenBy(t => t.Id),
            "rating_asc"  => query
                .OrderBy(t =>
                    db.Reviews
                        .Where(r => r.TutorId == t.Id)
                        .Average(r => (double?)r.Rating) ?? 0)
                .ThenBy(t => t.Id),
            _ => query.OrderBy(t => t.Id)
        };
    }

    public static List<string> ParseList(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? [];
        }
        catch
        {
            return [];
        }
    }

    public static string SerializeList(IEnumerable<string>? items)
        => JsonSerializer.Serialize(items ?? []);

    public static Tutor Duplicate(Tutor source)
        => new()
        {
            Id = source.Id,
            AccountName = source.AccountName,
            Email = source.Email,
            Password = source.Password,
            DocumentPhotoPath = source.DocumentPhotoPath,
            ShortName = source.ShortName,
            FullName = source.FullName,
            Description = source.Description,
            ImagePathsJson = source.ImagePathsJson,
            SubjectsJson = source.SubjectsJson,
            Rating = source.Rating,
            PricePerHour = source.PricePerHour,
            CanTeachOnline = source.CanTeachOnline,
            CanTeachOffline = source.CanTeachOffline,
            City = source.City,
            Experience = source.Experience,
            ApprovalStatus = source.ApprovalStatus
        };
}
