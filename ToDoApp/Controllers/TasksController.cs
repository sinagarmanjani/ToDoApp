using ToDoApp.Models;
using ToDoApp.Services;
using Microsoft.AspNetCore.Mvc;
using ToDoApp.DTOs;

namespace ToDoApp.Controllers;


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
    public async Task<IActionResult> GetTasks(
        bool? isCompleted, 
        int? priority, 
        string? search, 
        string? sortBy,
        int pageNumber = 1,
        int pageSize = 10,
        bool descending = false)
    {
        if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
        {
            return BadRequest("Invalid page number or page size");
        }
        var tasks = await _taskService.GetAllTasksAsync(
            isCompleted, 
            priority,  
            search, 
            sortBy,
            pageNumber,
            pageSize,
            descending);
        return Ok(tasks);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetTaskById(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);

        if (task == null)
        {
            return NotFound();
        }
        return Ok(task);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask(CreateTaskDto dto)
    {
        var newTask = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            IsCompleted = false,
            Priority = dto.Priority,
        };
        var createdTask = await _taskService.CreateTaskAsync(newTask);
        return CreatedAtAction(nameof(GetTaskById), new { id = createdTask.Id }, createdTask);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(int id, UpdateTaskDto dto)
    {
        var updatedTask = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            IsCompleted = dto.IsCompleted,
            Priority = dto.Priority,
            DueDate = dto.DueDate
        };
        
        var result = await _taskService.UpdateTaskAsync(id, updatedTask);

        if (!result)
        {
            return NotFound();
        }
        
        return NoContent();
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateTaskStatus(int id, UpdateTaskStatusDto dto)
    {
        var result = await _taskService.UpdateTaskStatusAsync(id, dto.IsCompleted);
        
        if (!result)
        {
            return NotFound();
        }
        
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var result = await _taskService.DeleteTaskAsync(id);
        if (!result)
        {
            return NotFound();
        }
        
        return NoContent();
    }
}
