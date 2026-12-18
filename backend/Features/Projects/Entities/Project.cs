using System.ComponentModel.DataAnnotations;
using TaskManagement.Features.Tasks.Entities;

namespace TaskManagement.Features.Projects.Entities;

public class Project
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
