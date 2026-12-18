using System.ComponentModel.DataAnnotations;
using TaskManagement.Features.Tasks.DTOs;

namespace TaskManagement.Features.Projects.DTOs;

public class CreateProjectDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateOnly? StartDate { get; set; }
}

public record ProjectSummaryDto(
    int Id,
    string Name,
    string Description,
    DateOnly StartDate,
    int TaskCount);

public record ProjectDetailsDto(
    int Id,
    string Name,
    string Description,
    DateOnly StartDate,
    IReadOnlyList<TaskResponseDto> Tasks);
