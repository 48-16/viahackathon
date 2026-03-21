
namespace InterestMatch.Api.Models.Sql;

public sealed class Interest
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string? ParentSlug { get; set; }
    public int? ParentId { get; set; }
    public int Level { get; set; }
    public bool ManualSelectable { get; set; }
    public bool Inferable { get; set; }

    public Interest? Parent { get; set; }
    public ICollection<Interest> Children { get; set; } = new List<Interest>();
    public ICollection<UserInterest> UserInterests { get; set; } = new List<UserInterest>();
    public ICollection<EventInterest> EventInterests { get; set; } = new List<EventInterest>();
}
