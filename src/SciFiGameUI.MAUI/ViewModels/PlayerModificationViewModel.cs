using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SciFiGameUI.MAUI.Models;
using SciFiGameUI.MAUI.Services;
using System.Runtime.Intrinsics.Arm;
using System.Threading.Tasks;

namespace SciFiGameUI.MAUI.ViewModels;

public partial class PlayerModificationViewModel(ICustomizationService customization, ISaveGameService save) : ViewModelBase
{
    private PlayerCustomization _editableCustomization = new();
    private PlayerCustomization _previewCustomization = new();
    private string _status = string.Empty;

    public PlayerCustomization EditableCustomization
    {
        get => _editableCustomization;
        set
        {
            if (SetProperty(ref _editableCustomization, value))
                PreviewCustomization = customization.CreatePreview(value);
        }
    }

    public PlayerCustomization PreviewCustomization { get => _previewCustomization; set => SetProperty(ref _previewCustomization, value); }
    public string Status { get => _status; set => SetProperty(ref _status, value); }

    [RelayCommand] private void Reset() => EditableCustomization = save.Current.Player.Customization.DeepClone();
    [RelayCommand]
    private async Task Apply()
    {
        customization.Apply(EditableCustomization);
        await save.SaveAsync();
        Status = "Player customization saved.";
    }
}
