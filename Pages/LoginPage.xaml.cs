namespace HS.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        if (BindingContext == null && Handler?.MauiContext?.Services is { } sp)
            BindingContext = sp.GetRequiredService<ViewModels.LoginViewModel>();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ViewModels.LoginViewModel vm)
            vm.LoadAndTryAutoLoginCommand.Execute(null);
    }

    private async void OnForgotPasswordTapped(object? sender, TappedEventArgs e)
    {
        var page = Application.Current?.Windows?.FirstOrDefault()?.Page;
        if (page != null)
            await page.DisplayAlertAsync("Forgot password", "Password reset is coming soon. Please contact support.", "OK");
    }
}
