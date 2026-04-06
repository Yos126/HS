using CommunityToolkit.Mvvm.Input;

namespace HS.Pages;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        if (BindingContext == null && Handler?.MauiContext?.Services is { } sp)
            BindingContext = sp.GetRequiredService<ViewModels.ProfileViewModel>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ViewModels.ProfileViewModel vm && vm.LoadCommand is IAsyncRelayCommand cmd)
            await cmd.ExecuteAsync(null);
    }
}
