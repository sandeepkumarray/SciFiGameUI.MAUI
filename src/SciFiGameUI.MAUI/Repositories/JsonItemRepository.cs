using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using SciFiGameUI.MAUI.Models;

namespace SciFiGameUI.MAUI.Repositories;

public sealed class JsonItemRepository : IItemRepository
{
    private readonly string _path;
    private readonly List<ItemDefinition> _cache = new();
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public JsonItemRepository(string path) => _path = path;

    public async Task<List<ItemDefinition>> LoadAllAsync()
    {
        if (!File.Exists(_path)) return new List<ItemDefinition>();
        var json = await File.ReadAllTextAsync(_path);
        var items = JsonSerializer.Deserialize<List<ItemDefinition>>(json, Options) ?? new List<ItemDefinition>();
        _cache.Clear();
        _cache.AddRange(items);
        return items;
    }

    public async Task SaveAllAsync(List<ItemDefinition> items)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        var json = JsonSerializer.Serialize(items, Options);
        await File.WriteAllTextAsync(_path, json);
        _cache.Clear();
        _cache.AddRange(items);
    }

    public ItemDefinition? GetDefinition(string id) => _cache.FirstOrDefault(x => x.Id == id);
}
