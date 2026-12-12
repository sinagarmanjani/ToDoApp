namespace ToDoApp.DTOs;
using System.ComponentModel.DataAnnotations;
public class CreateTaskDto
{
    [Required]
    [MaxLength(150)]
    [MinLength(3)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(1, 3)]
    public int Priority { get; set; }
}