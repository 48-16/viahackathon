namespace InterestMatch.Api.DTOs.Matches;

public sealed class StoredMatchResponse
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? Age { get; set; }
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public string City { get; set; } = string.Empty;
    public List<string> InterestSlugs { get; set; } = [];
    public int Rank { get; set; }
    public double? Score { get; set; }
    public List<string> Reasons { get; set; } = [];
    public DateTime UpdatedAtUtc { get; set; }
}
