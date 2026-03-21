
namespace InterestMatch.Api.DTOs.Profile;

public sealed class ProfileResponse
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int? Age { get; set; }
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public string City { get; set; } = string.Empty;
    public List<InterestItemResponse> Interests { get; set; } = [];
    public List<string> InterestSlugs { get; set; } = [];
}

public sealed class InterestItemResponse
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string? ParentSlug { get; set; }
    public int Level { get; set; }
    public bool ManualSelectable { get; set; }
    public bool Inferable { get; set; }
}
