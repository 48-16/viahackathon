
namespace InterestMatch.Api.DTOs.Events;

public sealed class EventResponse
{
    public Guid Id { get; set; }
    public Guid CreatorId { get; set; }
    public string CreatorName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DateUtc { get; set; }
    public string City { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
    public List<string> InterestSlugs { get; set; } = [];
    public int RegistrationsCount { get; set; }
    public bool IsRegisteredByCurrentUser { get; set; }
    public int RelevanceScore { get; set; }
}
