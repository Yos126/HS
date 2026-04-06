using System.Text.Json;
using Plugin.Maui.Pedometer;

namespace HS.Services;

public class StepService : IStepService
{
    private const string StepsKey = "steps_today";
    private const string StepsDateKey = "steps_date";
    private const string StepsHistoryKey = "steps_history_json";
    private const double KcalPerStep = 0.04;

    private readonly Plugin.Maui.Pedometer.IPedometer _pedometer;
    private int _persistedSteps;
    private DateTime _persistedDate = DateTime.MinValue;
    private int _sessionSteps;
    private bool _initialized;

    public StepService(Plugin.Maui.Pedometer.IPedometer pedometer)
    {
        _pedometer = pedometer;
        _pedometer.ReadingChanged += OnReadingChanged;
    }

    public bool IsSupported => _pedometer.IsSupported;
    public bool IsMonitoring => _pedometer.IsMonitoring;

    public int TodaySteps
    {
        get
        {
            if (!_initialized) LoadPersisted();
            if (_persistedDate.Date != DateTime.Today)
                return _sessionSteps;
            return _persistedSteps + _sessionSteps;
        }
    }

    public double TodayCaloriesBurned => TodaySteps * KcalPerStep;

    public int GetTotalStepsInRange(DateTime startDate, DateTime endDate)
    {
        if (!_initialized) LoadPersisted();
        var history = LoadHistory();
        var start = startDate.Date;
        var end = endDate.Date;
        if (end < start) return 0;
        var sum = 0;
        for (var d = start; d <= end; d = d.AddDays(1))
        {
            if (d == DateTime.Today)
                sum += TodaySteps;
            else if (history.TryGetValue(d.ToString("yyyy-MM-dd"), out var s))
                sum += s;
        }
        return sum;
    }

    public double GetTotalCaloriesBurnedInRange(DateTime startDate, DateTime endDate)
        => GetTotalStepsInRange(startDate, endDate) * KcalPerStep;

    public void Start()
    {
        if (!IsSupported) return;
        if (IsMonitoring) return;

        LoadPersisted();
        var today = DateTime.Today;
        if (_persistedDate != DateTime.MinValue && _persistedDate.Date < today)
            MergeHistory(_persistedDate.Date, _persistedSteps);

        if (_persistedDate.Date != today)
        {
            _persistedSteps = 0;
            _persistedDate = today;
        }
        _sessionSteps = 0;

        _pedometer.Start();
    }

    public void Stop()
    {
        if (IsMonitoring)
        {
            PersistSteps();
            _pedometer.Stop();
        }
    }

    private void OnReadingChanged(object? sender, PedometerData e)
    {
        _sessionSteps = e.NumberOfSteps;
        PersistSteps();
        MainThread.BeginInvokeOnMainThread(() => StepsUpdated?.Invoke(this, EventArgs.Empty));
    }

    private void LoadPersisted()
    {
        _persistedSteps = Preferences.Default.Get(StepsKey, 0);
        var dateStr = Preferences.Default.Get(StepsDateKey, "");
        _persistedDate = string.IsNullOrEmpty(dateStr) || !DateTime.TryParse(dateStr, out var d) ? DateTime.MinValue : d;
        _initialized = true;
    }

    private void PersistSteps()
    {
        var today = DateTime.Today;
        var dateStr = Preferences.Default.Get(StepsDateKey, "");
        if (!string.IsNullOrEmpty(dateStr) && DateTime.TryParse(dateStr, out var savedDate) && savedDate.Date < today)
            MergeHistory(savedDate.Date, Preferences.Default.Get(StepsKey, 0));

        var total = _persistedDate.Date == today ? _persistedSteps + _sessionSteps : _sessionSteps;
        if (_persistedDate.Date != today)
        {
            _persistedSteps = 0;
            _persistedDate = today;
        }
        Preferences.Default.Set(StepsKey, total);
        Preferences.Default.Set(StepsDateKey, today.ToString("yyyy-MM-dd"));
    }

    private static Dictionary<string, int> LoadHistory()
    {
        var json = Preferences.Default.Get(StepsHistoryKey, "{}");
        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, int>>(json) ?? new Dictionary<string, int>();
        }
        catch
        {
            return new Dictionary<string, int>();
        }
    }

    private static void SaveHistory(Dictionary<string, int> map)
    {
        Preferences.Default.Set(StepsHistoryKey, JsonSerializer.Serialize(map));
    }

    private static void MergeHistory(DateTime day, int steps)
    {
        if (steps < 0) return;
        var key = day.ToString("yyyy-MM-dd");
        var map = LoadHistory();
        map[key] = steps;
        SaveHistory(map);
    }

    public event EventHandler? StepsUpdated;
}
