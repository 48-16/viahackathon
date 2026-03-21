using System.ComponentModel.DataAnnotations;

namespace InterestMatch.Api.DTOs.Auth;

public sealed class RegisterRequest
{
    [EmailAddress]
    [Required]
    public string Email { get; set; } = string.Empty;

    [MinLength(6)]
    [Required]
    public string Password { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Range(13, 120)]
    public int? Age { get; set; }

    [MaxLength(600)]
    public string? Bio { get; set; }

    [MaxLength(300)]
    public string? AvatarUrl { get; set; }

    [MaxLength(120)]
    public string City { get; set; } = "Horsens";

    // Primary field for slug-based interests.
    public List<string> InterestSlugs { get; set; } = [];

    // Frontend compatibility field: accepts the same slug strings under `interest`.
    public List<string> Interest { get; set; } = [];

    // Legacy numeric fallback.
    public List<int> InterestIds { get; set; } = [];
}
