using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HS.Models;
using HS.Services;

namespace HS.ViewModels;

public partial class ProfileViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly IDataService _dataService;

    [ObservableProperty]
    private string _displayName = "";

    [ObservableProperty]
    private string _userEmail = "";

    [ObservableProperty]
    private string _currentWeightText = "—";

    [ObservableProperty]
    private string _dailyTargetText = "—";

    [ObservableProperty]
    private string _remainingWeightText = "—";

    [ObservableProperty]
    private string _goalDisplayText = "Goal: —";

    [ObservableProperty]
    private string _unitsDisplayText = "Units: kg / kcal";

    [ObservableProperty]
    private string _notificationsDisplayText = "Daily weight reminder: On";

    [ObservableProperty]
    private string _goalType = "Lose Weight";

    [ObservableProperty]
    private bool _useMetricUnits = true;

    [ObservableProperty]
    private bool _notificationsEnabled = true;

    private UserProfile? _profile;

    public ProfileViewModel(IAuthService authService, IDataService dataService)
    {
        _authService = authService;
        _dataService = dataService;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (!_authService.TryGetUserId(out var userId) || userId == null)
            return;

        UserEmail = _authService.CurrentUserEmail ?? "";

        var profileTask = _dataService.GetProfileAsync(userId);
        var weightsTask = _dataService.GetWeightEntriesAsync(userId);
        await Task.WhenAll(profileTask, weightsTask);

        var profile = await profileTask;
        var weights = await weightsTask;
        _profile = profile;

        DisplayName = !string.IsNullOrWhiteSpace(profile?.Nickname)
            ? profile.Nickname
            : (string.IsNullOrEmpty(UserEmail) ? "User" : UserEmail.Split('@')[0]);

        var latest = weights.Count > 0 ? weights[0] : null;
        var weightKg = latest?.WeightKg ?? profile?.CurrentWeightKg ?? 0;

        CurrentWeightText = weightKg > 0 ? $"{weightKg:F1} kg" : "—";

        if (profile?.HeightCm > 0 && weightKg > 0)
        {
            var age = profile.BirthDate.HasValue
                ? (int)((DateTime.Today - profile.BirthDate.Value.ToDateTime(TimeOnly.MinValue)).TotalDays / 365.25)
                : 30;
            var isMale = (profile.Gender ?? "").Contains("Male");
            var cal = CalorieService.EstimateDailyCalories(
                weightKg, profile.HeightCm.Value, age, isMale,
                profile.ExerciseFrequency ?? "");
            DailyTargetText = $"{cal} kcal";
        }
        else
        {
            DailyTargetText = "—";
        }

        if (profile?.TargetWeightKg > 0 && latest != null)
        {
            var target = profile.TargetWeightKg.Value;
            var remaining = Math.Abs(latest.WeightKg - target);
            RemainingWeightText = $"Remaining: {remaining:F1} kg";
        }
        else
            RemainingWeightText = "—";

        GoalType = profile?.GoalType ?? "Lose Weight";
        UseMetricUnits = string.IsNullOrEmpty(profile?.UnitsPreference) || profile.UnitsPreference.Contains("kg");
        NotificationsEnabled = profile?.NotificationsEnabled ?? true;

        GoalDisplayText = $"Goal: {GoalType}";
        UnitsDisplayText = UseMetricUnits ? "Units: kg / kcal" : "Units: lb / kcal";
        NotificationsDisplayText = NotificationsEnabled ? "Daily weight reminder: On" : "Daily weight reminder: Off";
    }

    [RelayCommand]
    private async Task EditProfileAsync()
    {
        await Shell.Current.GoToAsync("ProfileEdit");
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        _authService.Logout();
        await Shell.Current.GoToAsync("//Login");
    }

    [RelayCommand]
    private async Task EditGoalAsync()
    {
        var choices = new[] { "Lose Weight", "Gain Weight", "Maintain Weight" };
        var page = Application.Current?.Windows?.FirstOrDefault()?.Page;
        var result = await (page?.DisplayActionSheetAsync("Select goal", "Cancel", null, choices) ?? Task.FromResult("Cancel"));
        if (result != "Cancel" && choices.Contains(result))
        {
            GoalType = result;
            GoalDisplayText = $"Goal: {GoalType}";
            await SavePreferencesAsync();
        }
    }

    [RelayCommand]
    private async Task EditUnitsAsync()
    {
        var choices = new[] { "kg / kcal", "lb / kcal" };
        var page = Application.Current?.Windows?.FirstOrDefault()?.Page;
        var result = await (page?.DisplayActionSheetAsync("Select units", "Cancel", null, choices) ?? Task.FromResult("Cancel"));
        if (result != "Cancel")
        {
            UseMetricUnits = result.StartsWith("kg");
            UnitsDisplayText = UseMetricUnits ? "Units: kg / kcal" : "Units: lb / kcal";
            await SavePreferencesAsync();
        }
    }

    [RelayCommand]
    private async Task EditNotificationsAsync()
    {
        NotificationsEnabled = !NotificationsEnabled;
        NotificationsDisplayText = NotificationsEnabled ? "Daily weight reminder: On" : "Daily weight reminder: Off";
        await SavePreferencesAsync();
    }

    private async Task SavePreferencesAsync()
    {
        if (!_authService.TryGetUserId(out var userId) || userId == null)
            return;

        var profile = _profile ?? (await _dataService.GetProfileAsync(userId)) ?? new UserProfile { UserId = userId };
        profile.UserId = userId;
        profile.GoalType = GoalType;
        profile.UnitsPreference = UseMetricUnits ? "kg" : "lb";
        profile.NotificationsEnabled = NotificationsEnabled;
        await _dataService.SaveProfileAsync(profile);
        _profile = profile;
    }
}
