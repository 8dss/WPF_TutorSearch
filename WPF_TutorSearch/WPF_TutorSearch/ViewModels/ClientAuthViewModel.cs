using System.Text.RegularExpressions;
using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.ViewModels;

public class ClientAuthViewModel
{
    private readonly IUnitOfWork _uow = new UnitOfWork();

    public bool IsLoginTabActive { get; private set; } = true;

    public void ShowLoginTab()    => IsLoginTabActive = true;
    public void ShowRegisterTab() => IsLoginTabActive = false;

    public bool TryLogin(string name, string password,
        out Client? client, out string error)
    {
        client = null;
        error  = string.Empty;

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(password))
        {
            error = "Заполните все поля";
            return false;
        }

        client = _uow.Clients.GetByName(name);
        if (client == null || client.Password != password)
        {
            error = "Неверный никнейм или пароль";
            return false;
        }

        if (client.IsBlocked)
        {
            error = "Ваш аккаунт заблокирован администратором";
            return false;
        }

        return true;
    }

    public bool TryRegister(string name, string email, string password,
        out Client? client, out string error)
    {
        client = null;
        error  = string.Empty;

        if (string.IsNullOrWhiteSpace(name) || name.Any(char.IsDigit))
        {
            error = "Введите корректное имя";
            return false;
        }

        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            error = "Введите корректный email";
            return false;
        }

        if (_uow.Clients.EmailExists(email))
        {
            error = "Этот email уже зарегистрирован";
            return false;
        }

        if (password.Length < 4)
        {
            error = "Пароль должен быть не менее 4 символов";
            return false;
        }

        client = new Client
        {
            Name     = name,
            Email    = email,
            Password = password
        };

        _uow.Clients.Add(client);
        _uow.Commit();
        return true;
    }
}
