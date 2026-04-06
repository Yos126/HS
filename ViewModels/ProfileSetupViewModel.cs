using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HS.Models;
using HS.Services;

namespace HS.ViewModels;

public partial class ProfileSetupViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly IDataService _dataService;

    [ObservableProperty]
    private string _heightText = "";

    [ObservableProperty]
    private string _currentWeightText = "";

    [ObservableProperty]
    private string _targetWeightText = "";

    [ObservableProperty]
    private string _exerciseFrequency = "Sometimes (2-3 days/week)";

    public ProfileSetupViewModel(IAuthService authService, IDataService dataService)
    {
        _authService = authService;
        _dataService = dataService;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!_authService.TryGetUserId(out var userId) || userId == null) return;

        if (string.IsNullOrWhiteSpace(HeightText) || !double.TryParse(HeightText, out var h) || h <= 50 || h > 250)
        {
            SetError("Please enter valid height (50-250 cm)");
            return;
        }
        if (string.IsNullOrWhiteSpace(CurrentWeightText) || !double.TryParse(CurrentWeightText, out var cw) || cw <= 0 || cw > 300)
        {
            SetError("Please enter valid current weight");
            return;
        }

        HasError = false;
        IsBusy = true;
        try
        {
            var profile = await _dataService.GetProfileAsync(userId) ?? new UserProfile { UserId = userId };
            profile.HeightCm = h;
            profile.CurrentWeightKg = cw;
            profile.TargetWeightKg = double.TryParse(TargetWeightText, out var tw) && tw > 0 ? tw : null;
            profile.ExerciseFrequency = string.IsNullOrEmpty(ExerciseFrequency) ? "Sometimes (2-3 days/week)" : ExerciseFrequency;
            await _dataService.SaveProfileAsync(profile);

            if (cw > 0)
            {
                var entry = new WeightEntry { UserId = userId, WeightKg = cw, RecordedAt = DateTime.UtcNow };
                await _dataService.AddWeightEntryAsync(entry);
            }

            await Shell.Current.GoToAsync("//MainTabs");
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task SkipAsync()
    {
        await Shell.Current.GoToAsync("//MainTabs");
    }
}
