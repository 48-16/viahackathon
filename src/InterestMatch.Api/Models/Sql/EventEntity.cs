namespace InterestMatch.Api.Models.Sql;

public sealed class EventEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CreatorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DateUtc { get; set; }
    public string City { get; set; } = "Horsens";
    public string? PhotoUrl { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public AppUser Creator { get; set; } = null!;
    public ICollection<EventInterest> EventInterests { get; set; } = new List<EventInterest>();
    public ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
}
