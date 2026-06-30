using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace SciFiGameUI.MAUI.Models
{
    public enum SlotState { Empty, Filled, Locked }

    public partial class InventorySlot : ObservableObject
    {
        [ObservableProperty] private int _index;
        [ObservableProperty] private SlotState _state = SlotState.Locked;
        [ObservableProperty] private InventoryItem? _item;

        // ── Called whenever State or Item changes ─────────────────────────
        // ✅ public method so InventoryViewModel can trigger it
        public void NotifyStateChanged()
        {
            OnPropertyChanged(nameof(IsFilled));
            OnPropertyChanged(nameof(IsEmpty));
            OnPropertyChanged(nameof(IsLocked));
            OnPropertyChanged(nameof(Item));
        }

        // Auto-notify derived bools when backing properties change
        partial void OnStateChanged(SlotState value) => NotifyStateChanged();
        partial void OnItemChanged(InventoryItem? value) => NotifyStateChanged();
        public bool IsFilled => State == SlotState.Filled && Item is not null;
        public bool IsEmpty => State == SlotState.Empty;
        public bool IsLocked => State == SlotState.Locked;

        // Max unlocked slots for this player (default 10)
        public static InventorySlot CreateEmpty(int index) =>
            new() { Index = index, State = SlotState.Empty };

        public static InventorySlot CreateLocked(int index) =>
            new() { Index = index, State = SlotState.Locked };

        public static InventorySlot FromItem(int index, InventoryItem item) =>
            new() { Index = index, State = SlotState.Filled, Item = item };
    }
}
