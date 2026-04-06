using System.Globalization;

namespace HS.Converters;

public class BoolToPillStyleConverter : IValueConverter
{
    private static readonly Color Primary = Color.FromArgb("#007AFF");
    private static readonly Color Gray200 = Color.FromArgb("#C8C8C8");
    private static readonly Color Gray100 = Color.FromArgb("#E1E1E1");

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var param = parameter?.ToString() ?? "";
        var inverted = param.StartsWith("lb", StringComparison.OrdinalIgnoreCase);
        var isBg = param.Contains("_bg") || param.EndsWith("bg");
        var selected = value is bool b && (inverted ? !b : b);
        var color = selected ? Primary : (isBg ? Gray100 : Gray200);
        if (targetType == typeof(Color))
            return color;
        return new SolidColorBrush(color);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
