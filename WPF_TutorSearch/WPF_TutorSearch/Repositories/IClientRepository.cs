using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.Repositories;

public interface IClientRepository : IRepository<Client>
{
    Client? GetByEmail(string email);

    Client? GetByName(string name);

    bool EmailExists(string email);
}
