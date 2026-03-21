using System.ComponentModel.DataAnnotations;

namespace InterestMatch.Api.DTOs.Auth;

public sealed class LoginRequest
{
    [EmailAddress]
    [Required]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
