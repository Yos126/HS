using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HS.Models;
using HS.Services;

namespace HS.ViewModels;

public partial class WeightViewModel : BaseViewModel
{
    private const double KgToLb = 2.20462;

    private readonly IAuthService _authService;
    private readonly IDataService _dataService;

    [ObservableProperty]
    private string _weightDisplayText = "—";

    [ObservableProperty]
    private string _lastUpdatedText = "";

    [ObservableProperty]
    private string _weightInputText = "";

    [ObservableProperty]
    private bool _useKg = true;

    [ObservableProperty]
    private string _goalWeightText = "";

    [ObservableProperty]
    private DateTime _targetDate = DateTime.Today.AddMonths(1);

    [ObservableProperty]
    private string _progressStatusText = "";

    public bool HasLastUpdated => !string.IsNullOrEmpty(LastUpdatedText);
    public bool HasProgressStatus => !string.IsNullOrEmpty(ProgressStatusText);

    private double _currentWeightKg;
    private WeightEntry? _latestEntry;
    private UserProfile? _profile;

    public WeightViewModel(IAuthService authService, IDataService dataService)
    {
        _authService = authService;
        _dataService = dataService;
    }

    partial void OnWeightInputTextChanged(string value)
    {
        UpdateWeightDisplay();
        UpdateGoalAndProgress();
    }

    partial void OnGoalWeightTextChanged(string value) => UpdateGoalAndProgress();

    partial void OnTargetDateChanged(DateTime value) => UpdateGoalAndProgress();

    partial void OnUseKgChanged(bool value)
    {
        UpdateWeightDisplay();
        UpdateGoalAndProgress();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (!_authService.TryGetUserId(out var userId) || userId == null)
            return;

        var entriesTask = _dataService.GetWeightEntriesAsync(userId);
        var profileTask = _dataService.GetProfileAsync(userId);
        await Task.WhenAll(entriesTask, profileTask);
        var entries = await entriesTask;
        var profile = await profileTask;

        _profile = profile;
        _latestEntry = entries.Count > 0 ? entries[0] : null;
        _currentWeightKg = _latestEntry?.WeightKg ?? 0;

        if (_latestEntry != null)
        {
            WeightInputText = _currentWeightKg.ToString("F1");
            LastUpdatedText = $"Last updated: {_latestEntry.RecordedAt:dd MMM}";
        }
        else
        {
            WeightInputText = "";
            LastUpdatedText = "";
        }
        OnPropertyChanged(nameof(HasLastUpdated));

        if (profile?.TargetWeightKg > 0)
            GoalWeightText = profile.TargetWeightKg.Value.ToString("F1");
        else
            GoalWeightText = "";

        if (profile?.TargetDate != null)
            TargetDate = profile.TargetDate.Value.ToDateTime(TimeOnly.MinValue);

        UpdateWeightDisplay();
        UpdateGoalAndProgress();
    }

    [RelayCommand]
    private void IncrementWeight()
    {
        var step = UseKg ? 0.1 : 0.2;
        if (double.TryParse(WeightInputText.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var w))
        {
            WeightInputText = (w + step).ToString("F1");
        }
        else if (string.IsNullOrWhiteSpace(WeightInputText))
        {
            WeightInputText = UseKg ? "70.0" : "154.0";
        }
    }

    [RelayCommand]
    private void DecrementWeight()
    {
        var step = UseKg ? 0.1 : 0.2;
        if (double.TryParse(WeightInputText.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var w) && w > step)
        {
            var next = w - step;
            WeightInputText = next.ToString("F1");
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!_authService.TryGetUserId(out var userId) || userId == null)
            return;

        if (!double.TryParse(WeightInputText.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var inputValue) || inputValue <= 0)
        {
            SetError("Please enter a valid weight");
            return;
        }

        var weightKg = UseKg ? inputValue : inputValue / KgToLb;
        if (weightKg <= 0 || weightKg > 300)
        {
            SetError("Weight must be between 0.1 and 300 kg");
            return;
        }

        HasError = false;
        IsBusy = true;
        try
        {
            var entry = new WeightEntry
            {
                UserId = userId,
                WeightKg = weightKg,
                RecordedAt = DateTime.UtcNow
            };
            await _dataService.AddWeightEntryAsync(entry);
            _currentWeightKg = weightKg;
            _latestEntry = entry;

            var profile = _profile ?? (await _dataService.GetProfileAsync(userId)) ?? new UserProfile { UserId = userId };
            profile.UserId = userId;
            profile.CurrentWeightKg = weightKg;

            if (!string.IsNullOrWhiteSpace(GoalWeightText) && double.TryParse(GoalWeightText.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var goal) && goal > 0)
            {
                var goalKg = UseKg ? goal : goal / KgToLb;
                profile.TargetWeightKg = goalKg;
                profile.TargetDate = DateOnly.FromDateTime(TargetDate);
            }

            await _dataService.SaveProfileAsync(profile);

            LastUpdatedText = $"Last updated: {DateTime.Today:dd MMM}";
            OnPropertyChanged(nameof(HasLastUpdated));
            UpdateGoalAndProgress();
            await LoadAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void UpdateWeightDisplay()
    {
        if (double.TryParse(WeightInputText.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var w) && w > 0)
        {
            WeightDisplayText = UseKg ? $"{w:F1} kg" : $"{w:F1} lb";
        }
        else
        {
            WeightDisplayText = "—";
        }
    }

    private void UpdateGoalAndProgress()
    {
        if (string.IsNullOrWhiteSpace(GoalWeightText) ||
            !double.TryParse(GoalWeightText.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var goalInput) ||
            goalInput <= 0)
        {
            ProgressStatusText = "";
            OnPropertyChanged(nameof(HasProgressStatus));
            return;
        }

        var targetKg = UseKg ? goalInput : goalInput / KgToLb;

        var currentKg = _currentWeightKg;
        if (currentKg <= 0 && double.TryParse(WeightInputText.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var inputVal))
            currentKg = UseKg ? inputVal : inputVal / KgToLb;

        if (currentKg <= 0)
        {
            ProgressStatusText = "";
            OnPropertyChanged(nameof(HasProgressStatus));
            return;
        }

        var remaining = Math.Abs(currentKg - targetKg);
        var unit = UseKg ? "kg" : "lb";
        var remainingDisplay = UseKg ? remaining : remaining * KgToLb;
        ProgressStatusText = $"Remaining: {remainingDisplay:F1} {unit}";
        OnPropertyChanged(nameof(HasProgressStatus));
    }

    [RelayCommand]
    private void SetKg()
    {
        if (UseKg) return;
        if (double.TryParse(WeightInputText.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var lb))
            WeightInputText = (lb / KgToLb).ToString("F1");
        UseKg = true;
    }

    [RelayCommand]
    private void SetLb()
    {
        if (!UseKg) return;
        if (double.TryParse(WeightInputText.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var kg))
            WeightInputText = (kg * KgToLb).ToString("F1");
        UseKg = false;
    }
}
