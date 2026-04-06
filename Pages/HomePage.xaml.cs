using CommunityToolkit.Mvvm.Input;

namespace HS.Pages;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        if (BindingContext == null && Handler?.MauiContext?.Services is { } sp)
            BindingContext = sp.GetRequiredService<ViewModels.HomeViewModel>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ViewModels.HomeViewModel vm && vm.LoadCommand is IAsyncRelayCommand cmd)
            await cmd.ExecuteAsync(null);
    }
}
