using System.ComponentModel.DataAnnotations;

namespace ToDoApp.DTOs;

public class UpdateTaskDto
{
    [Required]
    [MaxLength(150)]
    [MinLength(3)]
    public string Title { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
    
    public bool IsCompleted { get; set; }

    [Range(1, 3)]
    public int Priority { get; set; }

    public DateTime? DueDate { get; set; }
}