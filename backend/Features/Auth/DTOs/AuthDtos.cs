using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Features.Auth.DTOs;

public class RegisterRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    [MaxLength(100)]
    public string Password { get; set; } = string.Empty;
}

public class LoginRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Password { get; set; } = string.Empty;
}

public record AuthResponse(DateTime ExpiresAtUtc, string Email);

public record IssuedAuthToken(string Token, DateTime ExpiresAtUtc, string Email);
