namespace InterestMatch.Api.DTOs.Matches;

public sealed class MlMatchPayloadResponse
{
    public Guid SourceUserId { get; set; }
    public int TopK { get; set; }
    public List<Guid> ExcludeUserIds { get; set; } = [];
    public List<MatchEngineUserPayload> Users { get; set; } = [];
}

public sealed class MlCandidateResponse
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? Age { get; set; }
    public string City { get; set; } = string.Empty;
    public List<string> InterestSlugs { get; set; } = [];
}