using HS.Services;

namespace HS;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
    }

    protected override async void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        var sp = Handler?.MauiContext?.Services;
        if (sp == null) return;

        var auth = sp.GetService<IAuthService>();
        if (auth == null) return;

        if (auth.IsLoggedIn)
        {
            await GoToAsync("//MainTabs");
            return;
        }

        // Auto-login: try saved credentials when "remember me" is enabled
        var email = Preferences.Default.Get("last_login_email", "");
        var password = Preferences.Default.Get("last_login_password", "");
        var rememberMe = Preferences.Default.Get("remember_me", true);

        if (rememberMe && !string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
        {
            var (success, _) = await auth.LoginAsync(email, password);
            if (success)
                await GoToAsync("//MainTabs");
        }
    }
}
