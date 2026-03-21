namespace InterestMatch.Api.Models.Sql;

public sealed class StoredMatch
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SourceUserId { get; set; }
    public Guid MatchedUserId { get; set; }
    public int Rank { get; set; }
    public double? Score { get; set; }
    public string? ReasonsJson { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public AppUser SourceUser { get; set; } = null!;
    public AppUser MatchedUser { get; set; } = null!;
}
