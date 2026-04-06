using System.Collections.ObjectModel;

namespace HS.Views;

public class WeightTrendChartView : GraphicsView
{
    public static readonly BindableProperty TrendDataProperty = BindableProperty.Create(
        nameof(TrendData),
        typeof(IList<double>),
        typeof(WeightTrendChartView),
        null,
        propertyChanged: OnTrendDataChanged);

    public IList<double>? TrendData
    {
        get => (IList<double>?)GetValue(TrendDataProperty);
        set => SetValue(TrendDataProperty, value);
    }

    private readonly WeightTrendDrawable _drawable = new();

    public WeightTrendChartView()
    {
        Drawable = _drawable;
    }

    private static void OnTrendDataChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is WeightTrendChartView view && view._drawable != null)
        {
            view._drawable.Data = (IList<double>?)newValue ?? Array.Empty<double>();
            view.Invalidate();
        }
    }
}

public class WeightTrendDrawable : IDrawable
{
    private static readonly Color LineColor = Color.FromArgb("#1a6b6b");
    private static readonly Color BackgroundColor = Color.FromArgb("#E1E1E1");

    public IList<double> Data { get; set; } = Array.Empty<double>();

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var data = Data;
        if (data == null || data.Count < 2)
            return;

        var padding = 12f;
        var w = dirtyRect.Width - padding * 2;
        var h = dirtyRect.Height - padding * 2;
        if (w <= 0 || h <= 0) return;

        var min = data.Min();
        var max = data.Max();
        var range = max - min;
        if (range < 0.1) range = 0.1;

        var points = new List<PointF>();
        for (var i = 0; i < data.Count; i++)
        {
            var x = padding + (float)i / Math.Max(1, data.Count - 1) * w;
            var y = padding + h - (float)((data[i] - min) / range) * h;
            points.Add(new PointF(x, y));
        }

        canvas.StrokeColor = LineColor;
        canvas.StrokeSize = 2.5f;
        canvas.StrokeLineCap = LineCap.Round;
        canvas.StrokeLineJoin = LineJoin.Round;

        for (var i = 0; i < points.Count - 1; i++)
            canvas.DrawLine(points[i], points[i + 1]);
    }
}
