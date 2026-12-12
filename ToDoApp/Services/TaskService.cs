using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ToDoApp.Data;
using ToDoApp.Models;

namespace ToDoApp.Services;

public class TaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }
    
    //Methods:

    public async Task<List<TaskItem>> GetAllTasksAsync(
        bool? isCompleted, 
        int? priority, 
        string? search, 
        string? sortBy, 
        int pageNumber,
        int pageSize,
        bool descending = false)
    {
        var query = _context.Tasks.AsQueryable();
        if (isCompleted.HasValue)
        {
            query = query.Where(t => t.IsCompleted == isCompleted.Value);
        }

        if (priority.HasValue)
        {
            query = query.Where(t => t.Priority == priority.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(t => t.Title.Contains(search));
        }
        
        sortBy = sortBy?.ToLowerInvariant();
        switch (sortBy)
        {
            case "priority":
                if (descending == false)
                {
                    query = query.OrderBy(t => t.Priority);
                    break;
                }
                else
                {
                    query = query.OrderByDescending(t => t.Priority);
                    break;
                }
                
            case "title":
                if (descending == false)
                {
                    query = query.OrderBy(t => t.Title);
                    break;
                }
                else
                {
                    query = query.OrderByDescending(t => t.Title);
                    break;
                }
                
            case "createdat":
                if (descending == false)
                {
                    query = query.OrderBy(t => t.CreatedAt);
                    break;
                }
                else
                {
                    query = query.OrderByDescending(t => t.CreatedAt);
                    break;
                }
                
            case "dueDate":
                if (descending == false)
                {
                    query = query.OrderBy(t => t.DueDate);
                    break;
                }
                else
                {
                    query = query.OrderByDescending(t => t.DueDate);
                    break;
                }
                
            default:
                query = query
                    .OrderBy(t => t.CreatedAt)
                    .ThenBy(t => t.Id);
                break;
        }

        
        //pagination:
        int skip = (pageNumber - 1) * pageSize;
        query = query.Skip(skip).Take(pageSize);
        
        return await query.ToListAsync();
    }

    public async Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        return await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
    }
    
    public async Task<TaskItem> CreateTaskAsync(TaskItem task)
    {
        task.CreatedAt = DateTime.UtcNow;
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<bool> UpdateTaskAsync(int id, TaskItem updatedTask)
    {
        var task = await GetTaskByIdAsync(id);
        if (task == null)
        {
            return false;
        }
        
        task.Title = updatedTask.Title;
        task.Description = updatedTask.Description;
        task.IsCompleted = updatedTask.IsCompleted;
        task.Priority = updatedTask.Priority;
        task.DueDate = updatedTask.DueDate;

        await _context.SaveChangesAsync();
        return true;
        
    }

    public async Task<bool> UpdateTaskStatusAsync(int id, bool isCompleted)
    {
        var task = await GetTaskByIdAsync(id);
        if (task == null)
        {
            return false;
        }
        task.IsCompleted = isCompleted;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var task = await GetTaskByIdAsync(id);
        if (task == null)
        {
            return false;
        }
        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }
}