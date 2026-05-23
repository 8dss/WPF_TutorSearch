using System.Text.RegularExpressions;
using WPF_TutorSearch.DataAccess;
using WPF_TutorSearch.Models;

namespace WPF_TutorSearch.ViewModels;

public class TutorAuthViewModel
{
    private readonly IUnitOfWork _uow = new UnitOfWork();

    public bool IsLoginTabActive { get; private set; } = true;

    public void ShowLoginTab()    => IsLoginTabActive = true;
    public void ShowRegisterTab() => IsLoginTabActive = false;

    public bool TryLogin(string name, string password,
        out Tutor? tutor, out string error)
    {
        tutor = null;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(password))
        {
            error = "Заполните все поля";
            return false;
        }

        tutor = _uow.Tutors.GetByAccountName(name);
        if (tutor == null || tutor.Password != password)
        {
            error = "Неверное имя или пароль";
            return false;
        }

        return true;
    }

    public bool TryRegister(string name, string email, string password,
        string documentPath, out Tutor? tutor, out string error)
    {
        tutor = null;
        error = string.Empty;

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

        if (_uow.Tutors.EmailExists(email))
        {
            error = "Этот email уже зарегистрирован";
            return false;
        }

        if (password.Length < 4)
        {
            error = "Пароль должен быть не менее 4 символов";
            return false;
        }

        if (string.IsNullOrWhiteSpace(documentPath))
        {
            error = "Добавьте фото документа специалиста";
            return false;
        }

        tutor = new Tutor
        {
            AccountName         = name,
            Email               = email,
            Password            = password,
            DocumentPhotoPath   = documentPath,
            ApprovalStatus      = "NoProfile"
        };

        _uow.Tutors.Add(tutor);
        _uow.Commit();
        return true;
    }
}
