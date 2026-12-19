using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models;

public class TodoRequest
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsCompleted { get; set; }

    [RegularExpression("Low|Medium|High", ErrorMessage = "Priority must be Low, Medium or High")]
    public string Priority { get; set; } = "Medium";

    public DateTime? DueDate { get; set; }
}