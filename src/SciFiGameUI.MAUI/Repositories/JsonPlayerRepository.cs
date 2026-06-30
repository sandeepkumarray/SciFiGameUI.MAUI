using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using SciFiGameUI.MAUI.Models;

namespace SciFiGameUI.MAUI.Repositories;

public sealed class JsonPlayerRepository : IPlayerRepository
{
    private readonly string _path;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public JsonPlayerRepository(string path) => _path = path;

    public async Task<SaveGameData> LoadAsync()
    {
        if (!File.Exists(_path)) return new SaveGameData();
        var json = await File.ReadAllTextAsync(_path);
        return JsonSerializer.Deserialize<SaveGameData>(json, Options) ?? new SaveGameData();
    }

    public async Task SaveAsync(SaveGameData data)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        var json = JsonSerializer.Serialize(data, Options);
        await File.WriteAllTextAsync(_path, json);
    }
}
