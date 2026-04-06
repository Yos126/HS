using System.Globalization;

namespace HS.Converters;

public class BoolToRequirementColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not bool met)
            return Colors.Gray;
        return met ? Color.FromArgb("#6E6E6E") : Colors.Red;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
