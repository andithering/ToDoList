using System.Text.Json;
using TodoListApp.Entities;

namespace TodoListApp.Persistence;

public class JsonFileService
{
    private readonly string _filePath = "tasks.json";

    public List<TaskEntity> LoadTasks()
    {
        if (!File.Exists(_filePath)) return new List<TaskEntity>();
        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<TaskEntity>>(json) ?? new List<TaskEntity>();
    }

    public void SaveTasks(List<TaskEntity> tasks)
    {
        var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }
}
