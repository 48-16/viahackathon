
namespace InterestMatch.Api.DTOs.Discovery;

public sealed class CandidateProfileResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? Age { get; set; }
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public string City { get; set; } = string.Empty;
    public List<string> InterestSlugs { get; set; } = [];
    public int CommonInterestCount { get; set; }
    public int RecommendationScore { get; set; }
}
