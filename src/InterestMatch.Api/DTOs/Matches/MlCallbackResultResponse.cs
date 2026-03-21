namespace InterestMatch.Api.DTOs.Matches;

public sealed class MlCallbackResultResponse
{
    public string Message { get; set; } = string.Empty;
    public Guid SourceUserId { get; set; }
    public int SavedCount { get; set; }
}
