using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace WPF_TutorSearch.Converters;

public class IntToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int count)
        {
            int intensity = Math.Min(count * 30, 255); 
            return new SolidColorBrush(Color.FromRgb((byte)intensity, (byte)intensity, 0)); 
        }
        return new SolidColorBrush(Colors.Gray); 
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}