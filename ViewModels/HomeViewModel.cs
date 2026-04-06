using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HS.Models;
using HS.Services;
using Microsoft.Maui.Storage;

namespace HS.ViewModels;

public partial class HomeViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly IDataService _dataService;
    private readonly IStepService _stepService;

    [ObservableProperty]
    private string _stepsText = "—";

    [ObservableProperty]
    private string _caloriesBurnedText = "—";

    [ObservableProperty]
    private string _goalText = "";

    [ObservableProperty]
    private string _remainingText = "";

    [ObservableProperty]
    private bool _hasGoalProgress;

    [ObservableProperty]
    private string _trendHint = "Add weight entries to see trend";

    [ObservableProperty]
    private bool _hasTrendData;

    [ObservableProperty]
    private List<double> _trendData = new();

    [ObservableProperty]
    private string _trendSectionTitle = "Weight trend";

    [ObservableProperty]
    private string _summaryWeightText = "—";

    [ObservableProperty]
    private string _summaryGoalText = "—";

    [ObservableProperty]
    private string _summaryBmiText = "—";

    [ObservableProperty]
    private string _periodSummaryTitle = "Period summary";

    [ObservableProperty]
    private string _periodStepsLabel = "Steps (week)";

    [ObservableProperty]
    private string _periodStepsTotalText = "—";

    [ObservableProperty]
    private string _periodCaloriesTotalText = "—";

    [ObservableProperty]
    private string _periodCaloriesLabel = "Calories (period)";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsWeekPeriodSelected))]
    [NotifyPropertyChangedFor(nameof(IsMonthPeriodSelected))]
    [NotifyPropertyChangedFor(nameof(IsYearPeriodSelected))]
    private SummaryPeriodKind _summaryPeriod = SummaryPeriodKind.Week;

    public bool IsWeekPeriodSelected => SummaryPeriod == SummaryPeriodKind.Week;
    public bool IsMonthPeriodSelected => SummaryPeriod == SummaryPeriodKind.Month;
    public bool IsYearPeriodSelected => SummaryPeriod == SummaryPeriodKind.Year;

    public ObservableCollection<PeriodPickItem> PeriodSlots { get; } = new();

    private DateTime _selectedAnchor = DateTime.Today;
    private List<WeightEntry> _allWeights = new();
    private UserProfile? _profile;

    public HomeViewModel(IAuthService authService, IDataService dataService, IStepService stepService)
    {
        _authService = authService;
        _dataService = dataService;
        _stepService = stepService;
        _stepService.StepsUpdated += (_, _) =>
        {
            UpdateStepsDisplay();
            UpdatePeriodActivityDisplay();
        };
    }

    partial void OnSummaryPeriodChanged(SummaryPeriodKind value)
    {
        var today = DateTime.Today;
        _selectedAnchor = value == SummaryPeriodKind.Year
            ? new DateTime(today.Year, today.Month, 1)
            : today;
        BuildPeriodSlots();
        UpdateSummaryForSelection();
        RebuildTrendSeries();
        UpdatePeriodChrome();
        UpdatePeriodActivityDisplay();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (!_authService.TryGetUserId(out var userId) || userId == null)
            return;

        var profileTask = _dataService.GetProfileAsync(userId);
        var weightsTask = _dataService.GetWeightEntriesAsync(userId);
        await Task.WhenAll(profileTask, weightsTask);

        _profile = profileTask.Result;
        _allWeights = weightsTask.Result;
        var latest = _allWeights.Count > 0 ? _allWeights[0] : null;

        UpdateStepsDisplay();

        if (_profile?.TargetWeightKg > 0 && latest != null)
        {
            var target = _profile.TargetWeightKg.Value;
            GoalText = $"Goal: {target:F1} kg";
            RemainingText = $"Remaining: {Math.Abs(latest.WeightKg - target):F1} kg";
            HasGoalProgress = true;
        }
        else
        {
            HasGoalProgress = false;
            GoalText = "";
            RemainingText = "";
        }

        BuildPeriodSlots();
        UpdateSummaryForSelection();
        RebuildTrendSeries();
        UpdatePeriodChrome();
        UpdatePeriodActivityDisplay();

        _stepService.Start();

        await PromptDailyWeightReminderIfNeededAsync(userId);
    }

    private async Task PromptDailyWeightReminderIfNeededAsync(string userId)
    {
        var profile = _profile ?? await _dataService.GetProfileAsync(userId);
        if (profile == null || !profile.NotificationsEnabled)
            return;

        var todayKey = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var prefKey = $"weight_reminder_shown_{userId}_{todayKey}";
        if (Preferences.Default.Get(prefKey, false))
            return;

        if (await _dataService.HasWeightEntryOnDateAsync(userId, DateTime.Today))
            return;

        Preferences.Default.Set(prefKey, true);

        var page = Application.Current?.Windows?.FirstOrDefault()?.Page;
        if (page == null)
            return;

        var go = await page.DisplayAlertAsync(
            "Log today's weight",
            "You haven't recorded your weight today. Would you like to add an entry?",
            "Go to Weight",
            "Not now");

        if (go)
            await Shell.Current.GoToAsync("//MainTabs/Weight");
    }

    private void BuildPeriodSlots()
    {
        PeriodSlots.Clear();
        var today = DateTime.Today;
        switch (SummaryPeriod)
        {
            case SummaryPeriodKind.Week:
            {
                var daysFromMonday = ((int)today.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
                var startOfWeek = today.AddDays(-daysFromMonday);
                var dayNames = new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
                for (var i = 0; i < 7; i++)
                {
                    var d = startOfWeek.AddDays(i);
                    PeriodSlots.Add(new PeriodPickItem
                    {
                        PrimaryLabel = dayNames[i],
                        SecondaryLabel = d.Day.ToString(),
                        AnchorDate = d,
                        IsSelected = d.Date == _selectedAnchor.Date
                    });
                }
                break;
            }
            case SummaryPeriodKind.Month:
            {
                var y = today.Year;
                var m = today.Month;
                var days = DateTime.DaysInMonth(y, m);
                for (var day = 1; day <= days; day++)
                {
                    var d = new DateTime(y, m, day);
                    PeriodSlots.Add(new PeriodPickItem
                    {
                        PrimaryLabel = day.ToString(),
                        SecondaryLabel = d.ToString("ddd"),
                        AnchorDate = d,
                        IsSelected = d.Date == _selectedAnchor.Date
                    });
                }
                break;
            }
            case SummaryPeriodKind.Year:
            {
                var y = today.Year;
                for (var m = 1; m <= 12; m++)
                {
                    var d = new DateTime(y, m, 1);
                    PeriodSlots.Add(new PeriodPickItem
                    {
                        PrimaryLabel = d.ToString("MMM"),
                        SecondaryLabel = "",
                        AnchorDate = d,
                        IsSelected = d.Month == _selectedAnchor.Month && d.Year == _selectedAnchor.Year
                    });
                }
                break;
            }
        }
    }

    [RelayCommand]
    private void SelectSummaryPeriod(string? period)
    {
        if (!Enum.TryParse<SummaryPeriodKind>(period, true, out var p))
            return;
        SummaryPeriod = p;
    }

    [RelayCommand]
    private void SelectPeriodSlot(PeriodPickItem? item)
    {
        if (item == null) return;
        _selectedAnchor = item.AnchorDate;
        foreach (var s in PeriodSlots)
        {
            s.IsSelected = SummaryPeriod == SummaryPeriodKind.Year
                ? s.AnchorDate.Month == item.AnchorDate.Month && s.AnchorDate.Year == item.AnchorDate.Year
                : s.AnchorDate.Date == item.AnchorDate.Date;
        }
        UpdateSummaryForSelection();
    }

    private void UpdateSummaryForSelection()
    {
        WeightEntry? weightEntry = null;
        switch (SummaryPeriod)
        {
            case SummaryPeriodKind.Week:
            case SummaryPeriodKind.Month:
                weightEntry = _allWeights
                    .Where(w => w.RecordedAt.Date == _selectedAnchor.Date)
                    .OrderByDescending(w => w.RecordedAt)
                    .FirstOrDefault();
                break;
            case SummaryPeriodKind.Year:
                var y = _selectedAnchor.Year;
                var mo = _selectedAnchor.Month;
                var endOfMonth = new DateTime(y, mo, DateTime.DaysInMonth(y, mo));
                weightEntry = _allWeights
                    .Where(w => w.RecordedAt.Year == y && w.RecordedAt.Month == mo && w.RecordedAt.Date <= endOfMonth.Date)
                    .OrderByDescending(w => w.RecordedAt)
                    .FirstOrDefault();
                break;
        }

        if (weightEntry != null)
        {
            SummaryWeightText = $"{weightEntry.WeightKg:F1} kg";
            if (_profile?.HeightCm > 0)
            {
                var bmi = BmiService.CalculateBmi(weightEntry.WeightKg, _profile.HeightCm.Value);
                SummaryBmiText = bmi.HasValue ? bmi.Value.ToString("F1") : "—";
            }
            else
                SummaryBmiText = "—";
        }
        else
        {
            SummaryWeightText = "—";
            SummaryBmiText = "—";
        }

        SummaryGoalText = _profile?.TargetWeightKg > 0 ? $"{_profile.TargetWeightKg:F1} kg" : "—";
    }

    private void RebuildTrendSeries()
    {
        var today = DateTime.Today;
        List<double> series;
        switch (SummaryPeriod)
        {
            case SummaryPeriodKind.Week:
            {
                var daysFromMonday = ((int)today.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
                var start = today.AddDays(-daysFromMonday);
                series = BuildDailySeries(start, start.AddDays(6));
                break;
            }
            case SummaryPeriodKind.Month:
            {
                var start = new DateTime(today.Year, today.Month, 1);
                var end = new DateTime(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month));
                series = BuildDailySeries(start, end);
                break;
            }
            case SummaryPeriodKind.Year:
                series = BuildYearlySeries(today.Year);
                break;
            default:
                series = new List<double>();
                break;
        }

        TrendData = new List<double>(series);
        HasTrendData = TrendData.Count >= 2;
        TrendHint = SummaryPeriod switch
        {
            SummaryPeriodKind.Week => "Add weight entries this week to see trend",
            SummaryPeriodKind.Month => "Add weight entries this month to see trend",
            SummaryPeriodKind.Year => "Add weight entries this year to see trend",
            _ => TrendHint
        };
    }

    private List<double> BuildDailySeries(DateTime start, DateTime end)
    {
        var list = new List<double>();
        double? carry = null;
        for (var d = start.Date; d <= end.Date; d = d.AddDays(1))
        {
            var dayWeight = _allWeights
                .Where(w => w.RecordedAt.Date == d)
                .OrderByDescending(w => w.RecordedAt)
                .FirstOrDefault();
            if (dayWeight != null)
                carry = dayWeight.WeightKg;
            if (carry.HasValue)
                list.Add(carry.Value);
        }
        return list;
    }

    private List<double> BuildYearlySeries(int year)
    {
        var list = new List<double>();
        double? carry = null;
        for (var m = 1; m <= 12; m++)
        {
            var w = _allWeights
                .Where(e => e.RecordedAt.Year == year && e.RecordedAt.Month == m)
                .OrderByDescending(e => e.RecordedAt)
                .FirstOrDefault();
            if (w != null)
                carry = w.WeightKg;
            if (carry.HasValue)
                list.Add(carry.Value);
        }
        return list;
    }

    private void UpdatePeriodChrome()
    {
        PeriodSummaryTitle = SummaryPeriod switch
        {
            SummaryPeriodKind.Week => "Period summary · This week",
            SummaryPeriodKind.Month => "Period summary · This month",
            SummaryPeriodKind.Year => "Period summary · This year",
            _ => "Period summary"
        };
        TrendSectionTitle = SummaryPeriod switch
        {
            SummaryPeriodKind.Week => "Weight trend (week)",
            SummaryPeriodKind.Month => "Weight trend (month)",
            SummaryPeriodKind.Year => "Weight trend (year)",
            _ => "Weight trend"
        };
        PeriodStepsLabel = SummaryPeriod switch
        {
            SummaryPeriodKind.Week => "Steps (week)",
            SummaryPeriodKind.Month => "Steps (month)",
            SummaryPeriodKind.Year => "Steps (year)",
            _ => "Steps"
        };
        PeriodCaloriesLabel = SummaryPeriod switch
        {
            SummaryPeriodKind.Week => "Calories (week)",
            SummaryPeriodKind.Month => "Calories (month)",
            SummaryPeriodKind.Year => "Calories (year)",
            _ => "Calories"
        };
    }

    private void UpdatePeriodActivityDisplay()
    {
        if (!_stepService.IsSupported)
        {
            PeriodStepsTotalText = "—";
            PeriodCaloriesTotalText = "—";
            return;
        }

        var (start, end) = GetCurrentPeriodRange();
        var steps = _stepService.GetTotalStepsInRange(start, end);
        var kcal = _stepService.GetTotalCaloriesBurnedInRange(start, end);
        PeriodStepsTotalText = steps.ToString("N0");
        PeriodCaloriesTotalText = $"{kcal:F0} kcal";
    }

    private (DateTime start, DateTime end) GetCurrentPeriodRange()
    {
        var today = DateTime.Today;
        return SummaryPeriod switch
        {
            SummaryPeriodKind.Week =>
            (
                today.AddDays(-((int)today.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7),
                today.AddDays(-((int)today.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7).AddDays(6)
            ),
            SummaryPeriodKind.Month =>
            (
                new DateTime(today.Year, today.Month, 1),
                new DateTime(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month))
            ),
            SummaryPeriodKind.Year =>
            (
                new DateTime(today.Year, 1, 1),
                new DateTime(today.Year, 12, 31)
            ),
            _ => (today, today)
        };
    }

    private void UpdateStepsDisplay()
    {
        if (_stepService.IsSupported)
        {
            StepsText = _stepService.TodaySteps.ToString("N0");
            CaloriesBurnedText = _stepService.TodayCaloriesBurned.ToString("F0") + " kcal";
        }
        else
        {
            StepsText = "—";
            CaloriesBurnedText = "—";
        }
    }
}
