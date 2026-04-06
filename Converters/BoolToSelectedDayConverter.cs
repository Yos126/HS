using System.Globalization;

namespace HS.Converters;

public class BoolToSelectedDayConverter : IValueConverter
{
    private static readonly Color Primary = Color.FromArgb("#007AFF");
    private static readonly Color Gray200 = Color.FromArgb("#C8C8C8");
    private static readonly Color Gray600 = Color.FromArgb("#404040");

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var param = parameter?.ToString() ?? "";
        var selected = value is bool b && b;
        var color = param switch
        {
            "border" => selected ? Primary : Gray200,
            "bg" => Colors.White,
            "text" => selected ? Primary : Gray600,
            _ => Gray200
        };
        if (targetType == typeof(Color))
            return color;
        return new SolidColorBrush(color);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
