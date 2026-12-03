using System.Text.Json;
using Microsoft.Maui.Storage;
using ToDo2.Core.Models;
using ToDo2.Core.Services;

namespace ToDo2.Services;

/// <summary>
/// Persiste as tarefas no armazenamento local do dispositivo, sem backend.
/// </summary>
public sealed class PreferencesTaskStore : ITaskStore
{
    private const string StorageKey = "todo2.tasks.v1";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public IReadOnlyList<TaskItem> Load()
    {
        var json = Preferences.Default.Get(StorageKey, string.Empty);
        if (string.IsNullOrWhiteSpace(json))
        {
            return Array.Empty<TaskItem>();
        }

        try
        {
            return JsonSerializer.Deserialize<List<TaskItem>>(json, JsonOptions)
                ?? new List<TaskItem>();
        }
        catch (JsonException)
        {
            // Um registro corrompido não deve impedir o aplicativo de abrir.
            return Array.Empty<TaskItem>();
        }
    }

    public void Save(IEnumerable<TaskItem> tasks) =>
        Preferences.Default.Set(StorageKey, JsonSerializer.Serialize(tasks, JsonOptions));
}
