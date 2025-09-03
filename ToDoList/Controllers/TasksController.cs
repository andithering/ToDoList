using Microsoft.AspNetCore.Mvc;
using TodoListApp.Entities;
using TodoListApp.Services;

namespace TodoListApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly TaskService _taskService;

    public TasksController(TaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_taskService.GetAll());

    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var task = _taskService.GetById(id);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpPost]
    public IActionResult Create([FromBody] TaskEntity task)
    {
        _taskService.Add(task);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpPut("{id}")]
    public IActionResult Update(Guid id, [FromBody] TaskEntity task)
    {
        var existing = _taskService.GetById(id);
        if (existing is null) return NotFound();

        task.Id = id;
        _taskService.Update(task);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        _taskService.Delete(id);
        return NoContent();
    }
}
