namespace InterestMatch.Api.DTOs.Matches;

public sealed class MlDispatchResultResponse
{
    public string Message { get; set; } = string.Empty;
    public Guid SourceUserId { get; set; }
    public int TopK { get; set; }
    public int UsersSentCount { get; set; }
    public int SavedCount { get; set; }
    public string MlEndpoint { get; set; } = string.Empty;
    public List<StoredMatchResponse> Matches { get; set; } = [];
}
