using Microsoft.EntityFrameworkCore;
using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.Repositories;

public class ChatRepository : IChatRepository
{
    private readonly TutorSearchDbContext _db;

    public ChatRepository(TutorSearchDbContext db)
    {
        _db = db;
    }

    public List<ChatMessage> GetConversation(string studentEmail, string tutorEmail)
    {
        var clientId = ResolveClientId(studentEmail);
        var tutorId = ResolveTutorId(tutorEmail);
        if (clientId == 0 || tutorId == 0)
            return [];

        return GetConversation(clientId, tutorId);
    }

    public List<ChatMessage> GetConversation(int clientId, int tutorId)
    {
        return _db.ChatMessages.AsNoTracking()
            .Where(m => m.ClientId == clientId && m.TutorId == tutorId)
            .OrderBy(m => m.SentAt)
            .ToList();
    }

    public void Add(ChatMessage message)
    {
        if (message.SentAt == default)
            message.SentAt = DateTime.UtcNow;

        _db.ChatMessages.Add(message);
        _db.SaveChanges();
    }

    private int ResolveClientId(string studentEmail)
    {
        if (string.IsNullOrWhiteSpace(studentEmail))
            return 0;

        return _db.Clients.AsNoTracking()
            .Where(c => c.Email.ToLower() == studentEmail.ToLower())
            .Select(c => c.Id)
            .FirstOrDefault();
    }

    private int ResolveTutorId(string tutorEmail)
    {
        if (string.IsNullOrWhiteSpace(tutorEmail))
            return 0;

        return _db.Tutors.AsNoTracking()
            .Where(t => t.Email.ToLower() == tutorEmail.ToLower())
            .Select(t => t.Id)
            .FirstOrDefault();
    }
}
