using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace WPF_TutorSearch.Converters;

public class SubjectLocalizationConverter : IValueConverter
{
    private static readonly Dictionary<string, string> ResourceKeyBySubjectKey = new(StringComparer.OrdinalIgnoreCase)
    {
        ["math"]      = "Math",
        ["english"]   = "English",
        ["physics"]   = "Physics",
        ["chemistry"] = "Chemistry",
        ["russian"]   = "Russian",
        ["german"]    = "German"
    };

    private static readonly Dictionary<string, string> LegacyToKey = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Математика"]   = "math",
        ["Английский"]   = "english",
        ["Физика"]       = "physics",
        ["Химия"]        = "chemistry",
        ["Русский язык"] = "russian",
        ["Немецкий"]     = "german"
    };

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => Localize(value?.ToString());

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();

    public static string Localize(string? storedValue)
    {
        var key = NormalizeKey(storedValue);
        if (string.IsNullOrWhiteSpace(key))
            return storedValue ?? "";

        if (!ResourceKeyBySubjectKey.TryGetValue(key, out var resourceKey))
            return storedValue ?? key;

        return Application.Current.Resources[resourceKey]?.ToString() ?? storedValue ?? key;
    }

    public static string NormalizeKey(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "";

        var trimmed = value.Trim();
        if (ResourceKeyBySubjectKey.ContainsKey(trimmed))
            return trimmed.ToLowerInvariant();

        if (LegacyToKey.TryGetValue(trimmed, out var key))
            return key;

        var n = trimmed.ToLowerInvariant();
        if (n.Contains("матем") || n.Contains("math"))     return "math";
        if (n.Contains("англ")  || n.Contains("english"))  return "english";
        if (n.Contains("физ")   || n.Contains("phys"))     return "physics";
        if (n.Contains("хим")   || n.Contains("chem"))     return "chemistry";
        if (n.Contains("рус")   || n.Contains("russian"))  return "russian";
        if (n.Contains("нем")   || n.Contains("german"))   return "german";

        return trimmed.ToLowerInvariant();
    }
}
