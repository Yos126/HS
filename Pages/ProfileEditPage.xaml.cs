using CommunityToolkit.Mvvm.Input;

namespace HS.Pages;

public partial class ProfileEditPage : ContentPage
{
    public ProfileEditPage()
    {
        InitializeComponent();
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        if (BindingContext == null && Handler?.MauiContext?.Services is { } sp)
            BindingContext = sp.GetRequiredService<ViewModels.ProfileEditViewModel>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ViewModels.ProfileEditViewModel vm && vm.LoadCommand is IAsyncRelayCommand cmd)
            await cmd.ExecuteAsync(null);
    }
}
