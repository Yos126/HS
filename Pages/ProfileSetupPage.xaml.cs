namespace HS.Pages;

public partial class ProfileSetupPage : ContentPage
{
    public ProfileSetupPage()
    {
        InitializeComponent();
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        if (BindingContext == null && Handler?.MauiContext?.Services is { } sp)
            BindingContext = sp.GetRequiredService<ViewModels.ProfileSetupViewModel>();
    }
}
