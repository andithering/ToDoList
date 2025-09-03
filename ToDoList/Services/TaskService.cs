using TodoListApp.Entities;
using TodoListApp.Persistence;

namespace TodoListApp.Services;

public class TaskService
{
    private readonly JsonFileService _fileService;
    private List<TaskEntity> _tasks;

    public TaskService(JsonFileService fileService)
    {
        _fileService = fileService;
        _tasks = _fileService.LoadTasks();
    }

    public IEnumerable<TaskEntity> GetAll() => _tasks;

    public TaskEntity? GetById(Guid id) => _tasks.FirstOrDefault(t => t.Id == id);

    public void Add(TaskEntity task)
    {
        _tasks.Add(task);
        _fileService.SaveTasks(_tasks);
    }

    public void Update(TaskEntity task)
    {
        var index = _tasks.FindIndex(t => t.Id == task.Id);
        if (index >= 0)
        {
            _tasks[index] = task;
            _fileService.SaveTasks(_tasks);
        }
    }

    public void Delete(Guid id)
    {
        _tasks.RemoveAll(t => t.Id == id);
        _fileService.SaveTasks(_tasks);
    }
}
