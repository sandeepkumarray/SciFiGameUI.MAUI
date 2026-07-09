using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SciFiGameUI.MAUI.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SciFiGameUI.MAUI.ViewModels
{
    /// Holds the currently-targeted skill for the context menu / overlay.
    public partial class SkillContextMenuViewModel : ObservableObject
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsVisible))]
        private SkillModel? _targetSkill;

        [ObservableProperty]
        private bool _isVisible;

        // ── Commands passed in from the parent SkillsViewModel ────────────
        public IRelayCommand<SkillModel?>? EquipSkillCommand { get; set; }
        public IRelayCommand<SkillModel?>? UpgradeSkillCommand { get; set; }
        public IRelayCommand<SkillModel?>? SkillInfoCommand { get; set; }

        [RelayCommand]
        private void Dismiss() => TargetSkill = null;

        [RelayCommand]
        private void Equip()
        {
            EquipSkillCommand?.Execute(TargetSkill);
            Dismiss();
        }

        [RelayCommand]
        private void Upgrade()
        {
            UpgradeSkillCommand?.Execute(TargetSkill);
            Dismiss();
        }

        [RelayCommand]
        private void Info()
        {
            SkillInfoCommand?.Execute(TargetSkill);
            Dismiss();
        }
    }
}
