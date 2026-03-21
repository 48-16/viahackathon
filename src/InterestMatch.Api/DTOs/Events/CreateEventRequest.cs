using System.ComponentModel.DataAnnotations;

namespace InterestMatch.Api.DTOs.Events;

public sealed class CreateEventRequest
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(1200)]
    public string Description { get; set; } = string.Empty;

    public DateTime DateUtc { get; set; }

    [MaxLength(120)]
    public string City { get; set; } = "Horsens";

    [MaxLength(300)]
    public string? PhotoUrl { get; set; }

    public List<string> InterestSlugs { get; set; } = [];
    public List<string> Interest { get; set; } = [];
    public List<int> InterestIds { get; set; } = [];
}
