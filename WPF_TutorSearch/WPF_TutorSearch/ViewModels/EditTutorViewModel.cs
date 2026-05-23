using WPF_TutorSearch.Models;
using WPF_TutorSearch.Repositories;

namespace WPF_TutorSearch.ViewModels;

public class EditTutorViewModel
{
    public bool TryApplyChanges(
        Tutor tutor,
        string fullName,
        string shortName,
        string description,
        string city,
        string priceText,
        string experienceText,
        bool canTeachOnline,
        bool canTeachOffline,
        IEnumerable<string> selectedSubjects,
        string photoPath,
        out string error)
    {
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(fullName))
        {
            error = "Заполните имя!";
            return false;
        }

        if (string.IsNullOrWhiteSpace(city))
        {
            error = "Укажите город!";
            return false;
        }

        if (!decimal.TryParse(priceText, out decimal price) || price < 0)
        {
            error = "Введите корректную цену!";
            return false;
        }

        if (!int.TryParse(experienceText, out int exp) || exp < 0)
        {
            error = "Опыт должен быть целым числом!";
            return false;
        }

        if (!canTeachOnline && !canTeachOffline)
        {
            error = "Выберите хотя бы один формат занятий: онлайн или офлайн.";
            return false;
        }

        tutor.FullName = fullName;
        tutor.ShortName = shortName;
        tutor.Description = description;
        tutor.City = city;
        tutor.CanTeachOnline = canTeachOnline;
        tutor.CanTeachOffline = canTeachOffline;
        tutor.PricePerHour = price;
        tutor.Experience = exp;
        tutor.SubjectsJson = TutorRepository.SerializeList(selectedSubjects);

        if (!string.IsNullOrWhiteSpace(photoPath))
            tutor.ImagePathsJson = TutorRepository.SerializeList(new[] { photoPath });

        return true;
    }
}
