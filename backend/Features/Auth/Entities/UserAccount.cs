using System.ComponentModel.DataAnnotations;
using TaskManagement.Features.Projects.Entities;

namespace TaskManagement.Features.Auth.Entities;

public class UserAccount
{
    public int Id { get; set; }

    [Required]
    [MaxLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
