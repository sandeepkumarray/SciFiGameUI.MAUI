using System.Collections.Generic;
using System.Threading.Tasks;
using SciFiGameUI.MAUI.Models;

namespace SciFiGameUI.MAUI.Services;

public interface IAdminItemService
{
    Task<List<ItemDefinition>> LoadAllAsync();
    Task SaveAllAsync(List<ItemDefinition> items);
    ItemDefinition CreateNewDefinition();
}
