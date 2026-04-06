using CommunityToolkit.Mvvm.Input;

namespace HS.Pages;

public partial class WeightPage : ContentPage
{
    public WeightPage()
    {
        InitializeComponent();
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        if (BindingContext == null && Handler?.MauiContext?.Services is { } sp)
            BindingContext = sp.GetRequiredService<ViewModels.WeightViewModel>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ViewModels.WeightViewModel vm && vm.LoadCommand is IAsyncRelayCommand cmd)
            await cmd.ExecuteAsync(null);
    }
}
