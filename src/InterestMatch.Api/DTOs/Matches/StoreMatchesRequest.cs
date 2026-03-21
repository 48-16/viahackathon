using System.ComponentModel.DataAnnotations;

namespace InterestMatch.Api.DTOs.Matches;

public sealed class StoreMatchesRequest
{
    [Required]
    public Guid SourceUserId { get; set; }

    [Required]
    [MinLength(1)]
    public List<StoreMatchItemRequest> Matches { get; set; } = [];
}

public sealed class StoreMatchItemRequest
{
    [Required]
    public Guid UserId { get; set; }

    public int Rank { get; set; }
    public double? Score { get; set; }
    public List<string> Reasons { get; set; } = [];
}
