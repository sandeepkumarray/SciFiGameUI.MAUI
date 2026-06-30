using CommunityToolkit.Mvvm.ComponentModel;
using SciFiGameUI.MAUI.Models;
using SciFiGameUI.MAUI.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace SciFiGameUI.MAUI.ViewModels
{

    public partial class DashboardViewModel(IPlayerDataService pd) : ViewModelBase
    {
        [ObservableProperty] 
        private PlayerModel _player = pd.GetCurrentPlayer();
        public IEnumerable<InventoryItem> EquippedItems => Player.Inventory.Where(i => i.IsEquipped);
        public IEnumerable<SkillModel> ActiveSkills => Player.Skills.Where(s => s.IsActive).Take(6);
    }
}
