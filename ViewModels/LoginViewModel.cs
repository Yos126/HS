using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HS.Services;
using Microsoft.Maui.Storage;

namespace HS.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private const string LastLoginEmailKey = "last_login_email";
    private const string LastLoginPasswordKey = "last_login_password";

    private readonly IAuthService _authService;

    [ObservableProperty]
    private string _email = "";

    [ObservableProperty]
    private string _password = "";

    [ObservableProperty]
    private bool _rememberMe = true;

    public LoginViewModel(IAuthService authService)
    {
        _authService = authService;
    }

    [RelayCommand]
    private async Task LoadAndTryAutoLoginAsync()
    {
        Email = Preferences.Default.Get(LastLoginEmailKey, "");
        Password = Preferences.Default.Get(LastLoginPasswordKey, "");
        RememberMe = Preferences.Default.Get("remember_me", true);

        if (!string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password))
        {
            await LoginAsync();
        }
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (IsBusy) return;
        HasError = false;
        IsBusy = true;
        try
        {
            var (success, error) = await _authService.LoginAsync(Email, Password);
            if (success)
            {
                if (RememberMe)
                {
                    Preferences.Default.Set(LastLoginEmailKey, Email);
                    Preferences.Default.Set(LastLoginPasswordKey, Password);
                    Preferences.Default.Set("remember_me", true);
                }
                else
                {
                    Preferences.Default.Remove(LastLoginEmailKey);
                    Preferences.Default.Remove(LastLoginPasswordKey);
                    Preferences.Default.Set("remember_me", false);
                }
                await Shell.Current.GoToAsync("//MainTabs");
            }
            else
            {
                SetError(error ?? "Login failed");
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task GoToRegisterAsync()
    {
        await Shell.Current.GoToAsync("//Register");
    }
}
