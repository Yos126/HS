using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HS.Models;
using HS.Services;

namespace HS.ViewModels;

public partial class ProfileEditViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly IDataService _dataService;

    [ObservableProperty]
    private string _nickname = "";

    [ObservableProperty]
    private string _heightText = "";

    [ObservableProperty]
    private DateTime _birthDate = new DateTime(2000, 1, 1);

    [ObservableProperty]
    private DateTime _birthDateMinimum = new DateTime(1920, 1, 1);

    [ObservableProperty]
    private DateTime _birthDateMaximum = DateTime.Today;

    [ObservableProperty]
    private string _gender = "";

    public ProfileEditViewModel(IAuthService authService, IDataService dataService)
    {
        _authService = authService;
        _dataService = dataService;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (!_authService.TryGetUserId(out var userId) || userId == null)
            return;

        var profile = await _dataService.GetProfileAsync(userId);
        if (profile == null)
            return;

        Nickname = profile.Nickname;
        HeightText = profile.HeightCm is { } h ? h.ToString("F0", CultureInfo.InvariantCulture) : "";

        BirthDateMaximum = DateTime.Today;
        BirthDate = profile.BirthDate?.ToDateTime(TimeOnly.MinValue)
            ?? DateTime.Today.AddYears(-25);
        if (BirthDate.Date > BirthDateMaximum.Date)
            BirthDate = BirthDateMaximum;

        Gender = profile.Gender switch
        {
            "男" => "Male",
            "女" => "Female",
            "其他" => "Other",
            _ => string.IsNullOrEmpty(profile.Gender) ? "Male" : profile.Gender
        };
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!string.IsNullOrWhiteSpace(HeightText) &&
            (!double.TryParse(HeightText.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var h) || h <= 50 || h > 250))
        {
            SetError("Please enter a valid height (cm)");
            return;
        }

        if (!_authService.TryGetUserId(out var userId) || userId == null)
            return;

        HasError = false;
        IsBusy = true;
        try
        {
            var profile = await _dataService.GetProfileAsync(userId) ?? new UserProfile { UserId = userId };
            profile.UserId = userId;
            profile.Nickname = Nickname.Trim();
            profile.HeightCm = string.IsNullOrWhiteSpace(HeightText)
                ? null
                : (double.TryParse(HeightText.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var hv) ? hv : null);
            profile.BirthDate = DateOnly.FromDateTime(BirthDate.Date);
            profile.Gender = Gender ?? "";
            await _dataService.SaveProfileAsync(profile);
            await Shell.Current.GoToAsync("..");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
