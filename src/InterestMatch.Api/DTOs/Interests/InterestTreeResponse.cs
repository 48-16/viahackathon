
namespace InterestMatch.Api.DTOs.Interests;

public sealed class InterestTreeResponse
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string? ParentSlug { get; set; }
    public int Level { get; set; }
    public bool ManualSelectable { get; set; }
    public bool Inferable { get; set; }
    public List<InterestTreeResponse> Children { get; set; } = [];
}
