using Microsoft.EntityFrameworkCore;
using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Repositories;

namespace WPF_TutorSearch.Models;

public class ClientRepository : IClientRepository
{
    private readonly TutorSearchDbContext _db;

    public ClientRepository(TutorSearchDbContext db)
    {
        _db = db;
    }


    public List<Client> GetAll()
    {
        var list = _db.Clients.AsNoTracking().ToList();
        foreach (var c in list)
        {
            c.FavoriteTutorIds = _db.Favorites
                .AsNoTracking()
                .Where(f => f.ClientId == c.Id)
                .Select(f => f.TutorId)
                .ToList();
        }
        return list;
    }

    public Client? GetById(int id)
        => _db.Clients.AsNoTracking().FirstOrDefault(c => c.Id == id);

    public void Add(Client client)
    {
        _db.Clients.Add(client);
        _db.SaveChanges();
        SaveFavorites(_db, client.Id, client.FavoriteTutorIds);
    }

    public void Update(Client client)
    {
        _db.Clients.Update(client);
        SaveFavorites(_db, client.Id, client.FavoriteTutorIds);
    }

    public void Delete(int id)
    {
        var client = _db.Clients.FirstOrDefault(c => c.Id == id);
        if (client != null)
            _db.Clients.Remove(client);
    }


    public Client? GetByEmail(string email)
    {
        var client = _db.Clients.AsNoTracking().FirstOrDefault(c => c.Email == email);
        if (client == null) return null;

        client.FavoriteTutorIds = _db.Favorites
            .AsNoTracking()
            .Where(f => f.ClientId == client.Id)
            .Select(f => f.TutorId)
            .ToList();

        return client;
    }

    public Client? GetByName(string name)
    {
        var client = _db.Clients.AsNoTracking().FirstOrDefault(c => c.Name == name);
        if (client == null) return null;

        client.FavoriteTutorIds = _db.Favorites
            .AsNoTracking()
            .Where(f => f.ClientId == client.Id)
            .Select(f => f.TutorId)
            .ToList();

        return client;
    }

    public bool EmailExists(string email)
        => _db.Clients.Any(c => c.Email == email);


    private static void SaveFavorites(TutorSearchDbContext db, int clientId, List<int> tutorIds)
    {
        var distinct = tutorIds.Distinct().ToList();

        var existing = db.Favorites.Where(f => f.ClientId == clientId);
        db.Favorites.RemoveRange(existing);

        foreach (int tutorId in distinct)
        {
            db.Favorites.Add(new Favorite
            {
                ClientId = clientId,
                TutorId = tutorId,
                CreatedAt = DateTime.UtcNow
            });
        }
    }
}
