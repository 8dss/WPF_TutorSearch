using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.ViewModels;

public class LoginViewModel
{
    private const string AdminPassword = "admin123";
    private bool _isRussian = true;

    public bool IsRussian => _isRussian;

    public bool ToggleLanguage()
    {
        _isRussian = !_isRussian;
        return _isRussian;
    }

    public bool ValidateAdminPassword(string password)
    {
        return password == AdminPassword;
    }

    public bool TryLoginClient(Client? loggedClient, out string selectedRole)
    {
        if (loggedClient == null)
        {
            selectedRole = string.Empty;
            return false;
        }

        selectedRole = "Client";
        return true;
    }

    public bool TryLoginTutor(Tutor? loggedTutor, out string selectedRole)
    {
        if (loggedTutor == null)
        {
            selectedRole = string.Empty;
            return false;
        }

        selectedRole = "Tutor";
        return true;
    }
}
