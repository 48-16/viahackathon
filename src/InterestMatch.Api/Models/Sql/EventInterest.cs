namespace InterestMatch.Api.Models.Sql;

public sealed class EventInterest
{
    public Guid EventId { get; set; }
    public int InterestId { get; set; }

    public EventEntity Event { get; set; } = null!;
    public Interest Interest { get; set; } = null!;
}
