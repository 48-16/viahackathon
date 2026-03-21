using System.ComponentModel.DataAnnotations;

namespace InterestMatch.Api.DTOs.Matches;

public sealed class DispatchMatchesRequest
{
    [Required]
    public Guid SourceUserId { get; set; }

    [Required]
    [Range(1, 5)]
    public int TopK { get; set; }

    public List<Guid> ExcludeUserIds { get; set; } = [];
}
