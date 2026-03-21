using System.ComponentModel.DataAnnotations;

namespace InterestMatch.Api.DTOs.Profile;

public sealed class UpdateProfileRequest
{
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

    public List<string> InterestSlugs { get; set; } = [];
    public List<string> Interest { get; set; } = [];
    public List<int> InterestIds { get; set; } = [];
}
