using System.ComponentModel.DataAnnotations;

namespace ToDoApp.DTOs;

public class UpdateTaskStatusDto
{
    public bool IsCompleted { get; set; }
}