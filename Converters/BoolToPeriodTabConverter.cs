using System.Globalization;

namespace HS.Converters;

public class BoolToPeriodTabConverter : IValueConverter
{
    private static readonly Color Primary = Color.FromArgb("#007AFF");
    private static readonly Color White = Colors.White;
    private static readonly Color Gray200 = Color.FromArgb("#C8C8C8");
    private static readonly Color Gray900 = Color.FromArgb("#212121");

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var selected = value is bool b && b;
        var p = parameter?.ToString() ?? "";

        var fill = selected ? Primary : White;
        var stroke = selected ? Primary : Gray200;
        var text = selected ? White : Gray900;

        var color = p.ToLowerInvariant() switch
        {
            "bg" or "background" => fill,
            "border" or "stroke" => stroke,
            "text" => text,
            _ => fill
        };

        if (targetType == typeof(Color))
            return color;
        return new SolidColorBrush(color);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
