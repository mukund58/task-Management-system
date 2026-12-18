using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Features.Tasks.DTOs;

public class CreateTaskDto
{
    [Range(1, int.MaxValue)]
    public int ProjectId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string AssignedTo { get; set; } = string.Empty;

    [RegularExpression("^(Low|Medium|High)$")]
    public string Priority { get; set; } = "Medium";

    [RegularExpression("^(To Do|In Progress|Done)$")]
    public string Status { get; set; } = "To Do";
}

public class UpdateTaskDto
{
    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string AssignedTo { get; set; } = string.Empty;

    [RegularExpression("^(Low|Medium|High)$")]
    public string Priority { get; set; } = "Medium";

    [RegularExpression("^(To Do|In Progress|Done)$")]
    public string Status { get; set; } = "To Do";
}

public record TaskResponseDto(
    int Id,
    int ProjectId,
    string Title,
    string AssignedTo,
    string Priority,
    string Status,
    DateTime CreatedAt);

public record PagedTasksDto(
    IReadOnlyList<TaskResponseDto> Items,
    int Page,
    int PageSize,
    int TotalCount);
