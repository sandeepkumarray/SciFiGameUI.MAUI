using System.Collections.Generic;
using System.Threading.Tasks;
using SciFiGameUI.MAUI.Models;

namespace SciFiGameUI.MAUI.Repositories;

public interface IItemRepository
{
    Task<List<ItemDefinition>> LoadAllAsync();
    Task SaveAllAsync(List<ItemDefinition> items);
    ItemDefinition? GetDefinition(string id);
}
