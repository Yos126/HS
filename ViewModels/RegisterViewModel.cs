using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HS.Services;

namespace HS.ViewModels;

public partial class RegisterViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LengthRequirementMet))]
    [NotifyPropertyChangedFor(nameof(HasUpperCaseRequirementMet))]
    [NotifyPropertyChangedFor(nameof(HasLowerCaseRequirementMet))]
    private string _email = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LengthRequirementMet))]
    [NotifyPropertyChangedFor(nameof(HasUpperCaseRequirementMet))]
    [NotifyPropertyChangedFor(nameof(HasLowerCaseRequirementMet))]
    private string _password = "";

    [ObservableProperty]
    private string _confirmPassword = "";

    [ObservableProperty]
    private string _nickname = "";

    public bool LengthRequirementMet => Password.Length >= 8;
    public bool HasUpperCaseRequirementMet => !string.IsNullOrEmpty(Password) && Regex.IsMatch(Password, @"[A-Z]");
    public bool HasLowerCaseRequirementMet => !string.IsNullOrEmpty(Password) && Regex.IsMatch(Password, @"[a-z]");

    public RegisterViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        if (IsBusy) return;

        if (string.IsNullOrWhiteSpace(Nickname))
        {
            SetError("Please enter a nickname");
            return;
        }

        if (string.IsNullOrWhiteSpace(Email) ||
            !Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            SetError("Please enter a valid email address");
            return;
        }

        if (!LengthRequirementMet || !HasUpperCaseRequirementMet || !HasLowerCaseRequirementMet)
        {
            SetError("Please meet all password requirements");
            return;
        }

        if (Password != ConfirmPassword)
        {
            SetError("Passwords do not match");
            return;
        }

        HasError = false;
        IsBusy = true;
        try
        {
            var (success, error) = await _authService.RegisterAsync(Email, Password, Nickname.Trim());
            if (success)
            {
                Microsoft.Maui.Storage.Preferences.Default.Set("last_login_email", Email);
                Microsoft.Maui.Storage.Preferences.Default.Set("last_login_password", Password);
                await Shell.Current.GoToAsync("//ProfileSetup");
            }
            else
            {
                var msg = error ?? "Registration failed";
                if (error?.Contains("email") == true)
                {
                    msg = "This email is already in use, please use another one";
                    SetError(msg);
                    var page = Application.Current?.Windows?.FirstOrDefault()?.Page;
                    if (page != null)
                        await page.DisplayAlertAsync("Email Already Used", msg, "OK");
                }
                else
                {
                    SetError(msg);
                }
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("//Login");
    }
}
