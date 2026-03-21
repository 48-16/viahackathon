namespace InterestMatch.Api.Models.Sql;

public sealed class UserInterest
{
    public Guid UserId { get; set; }
    public int InterestId { get; set; }

    public AppUser User { get; set; } = null!;
    public Interest Interest { get; set; } = null!;
}
