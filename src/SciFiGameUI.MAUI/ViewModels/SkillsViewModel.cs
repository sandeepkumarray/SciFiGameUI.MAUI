using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls.Shapes;
using SciFiGameUI.MAUI.Models;
using SciFiGameUI.MAUI.Services;
using SciFiGameUI.MAUI.Views;
using System.Collections.ObjectModel;
namespace SciFiGameUI.MAUI.ViewModels;

public partial class SkillsViewModel : ViewModelBase
{
    readonly IPopupService popupService;
    readonly IServiceProvider services;
    private readonly IPlayerDataService _pd;

    [ObservableProperty] 
    private ObservableCollection<SkillModel> _skills;
    [ObservableProperty] 
    private SkillModel? _selectedSkill;
    [ObservableProperty] 
    private string _selectedCategory = "All";
    [ObservableProperty] 
    private string _statusMessage = string.Empty;
    
    public bool IsSkillSelected;

    public int AvailableSkillPoints => _pd.GetCurrentPlayer().SkillPoints;
    public string[] Categories => ["All", "Combat", "Tech", "Support", "Passive"];

    public SkillsViewModel(IServiceProvider services, IPlayerDataService pd, IPopupService popupService)
    {
        this.services = services;
        this.popupService = popupService;
        _pd = pd;
        _skills = new ObservableCollection<SkillModel>(pd.GetCurrentPlayer().Skills);
    }

    public IEnumerable<SkillModel> FilteredSkills => SelectedCategory == "All"
        ? Skills : Skills.Where(s => s.Category.ToString() == SelectedCategory);

    [RelayCommand]
    private async void SelectSkill(SkillModel s)
    {
        SelectedSkill = s;
        IsSkillSelected = SelectedSkill != null;

        var skillUpgradePopup = services.GetRequiredService<SkillUpgradePopup>();
        skillUpgradePopup.BindingContext = this;
        var page = Application.Current!.Windows[0].Page!;
        await page.ShowPopupAsync(skillUpgradePopup, new PopupOptions
        {
            PageOverlayColor = (Color)Application.Current!.Resources["BgSurfaceColor"],
            CanBeDismissedByTappingOutsideOfPopup = true,
            Shape = new RoundRectangle
            {
                CornerRadius = new CornerRadius(4),
                Stroke = (Color)Application.Current!.Resources["AccentColor"],
                StrokeThickness = 1
            }
        });
    }

    [RelayCommand]
    private void FilterCategory(string c)
    {
        SelectedCategory = c;
        OnPropertyChanged(nameof(FilteredSkills));
    }

    [RelayCommand]
    private void UpgradeSkill(SkillModel? s)
    {
        if (s == null) 
            return;
        var p = _pd.GetCurrentPlayer();
        if (!s.IsUnlocked) { StatusMessage = "SKILL LOCKED"; return; }
        if (s.Level >= s.MaxLevel) { StatusMessage = "MAX LEVEL REACHED"; return; }
        if (p.SkillPoints < 1) { StatusMessage = "INSUFFICIENT SKILL POINTS"; return; }
        s.Level++;
        p.SkillPoints--;
        OnPropertyChanged(nameof(AvailableSkillPoints));
        StatusMessage = $"{s.Name} UPGRADED TO LV.{s.Level}";
    }

    [RelayCommand]
    private void EquipSkill(SkillModel? skill)
    {
        if (skill is null) return;
        skill.IsActive = !skill.IsActive;
        StatusMessage = skill.IsActive
            ? $"{skill.Name} EQUIPPED"
            : $"{skill.Name} UNEQUIPPED";
    }

    [RelayCommand]
    private void UnEquipSkill(SkillModel? skill)
    {
        if (skill is null) return;
        skill.IsActive = !skill.IsActive;
        StatusMessage = skill.IsActive
            ? $"{skill.Name} EQUIPPED"
            : $"{skill.Name} UNEQUIPPED";
    }
}