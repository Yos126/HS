using CommunityToolkit.Mvvm.ComponentModel;

namespace HS.Models;

public partial class PeriodPickItem : ObservableObject
{
    [ObservableProperty]
    private bool _isSelected;

    public string PrimaryLabel { get; init; } = "";
    public string SecondaryLabel { get; init; } = "";
    public DateTime AnchorDate { get; init; }
}
