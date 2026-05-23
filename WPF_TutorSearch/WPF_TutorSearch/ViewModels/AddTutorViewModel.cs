using WPF_TutorSearch.Models;
using WPF_TutorSearch.Repositories;

namespace WPF_TutorSearch.ViewModels;

public class AddTutorViewModel
{
    public bool TryBuildTutor(
        string shortName,
        string fullName,
        string description,
        string city,
        string priceText,
        string experienceText,
        bool canTeachOnline,
        bool canTeachOffline,
        IEnumerable<string> selectedSubjects,
        string photoPath,
        out Tutor? tutor,
        out string error)
    {
        tutor = null;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(fullName))
        {
            error = "Введите имя репетитора!";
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

        tutor = new Tutor
        {
            ShortName = shortName,
            FullName = fullName,
            Description = description,
            City = city,
            CanTeachOnline = canTeachOnline,
            CanTeachOffline = canTeachOffline,
            PricePerHour = price,
            Rating = 0,
            Experience = exp,
        };
        tutor.SubjectsJson = TutorRepository.SerializeList(selectedSubjects);
        tutor.ImagePathsJson = TutorRepository.SerializeList(
            string.IsNullOrWhiteSpace(photoPath) ? [] : new[] { photoPath });

        return true;
    }
}
