using CommunityToolkit.Mvvm.ComponentModel;

namespace HS.ViewModels;

public partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    protected void SetError(string msg)
    {
        ErrorMessage = msg;
        HasError = true;
    }
}
