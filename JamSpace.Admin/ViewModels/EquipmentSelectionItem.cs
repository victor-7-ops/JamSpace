using CommunityToolkit.Mvvm.ComponentModel;
using JamSpace.Shared.Models;

namespace JamSpace.Admin.ViewModels;

public partial class EquipmentSelectionItem : ObservableObject
{
    private readonly BookingViewModel _parent;
    public Equipment Equipment { get; }

    [ObservableProperty]
    private int _requestedQuantity;

    public EquipmentSelectionItem(Equipment equipment, BookingViewModel parent)
    {
        Equipment = equipment;
        _parent = parent;
        RequestedQuantity = 0;
    }

    partial void OnRequestedQuantityChanged(int value)
    {
        _parent.OnEquipmentQuantityChanged();
    }
}
