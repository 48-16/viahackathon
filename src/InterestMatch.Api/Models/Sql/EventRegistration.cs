namespace InterestMatch.Api.Models.Sql;

public sealed class EventRegistration
{
    public Guid EventId { get; set; }
    public Guid UserId { get; set; }
    public DateTime RegisteredAtUtc { get; set; } = DateTime.UtcNow;

    public EventEntity Event { get; set; } = null!;
    public AppUser User { get; set; } = null!;
}
