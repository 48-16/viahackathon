using System.ComponentModel.DataAnnotations;

namespace InterestMatch.Api.DTOs.Matches;

public sealed class MlCallbackRequest
{
    [Required]
    public Guid SourceUserId { get; set; }

    [Required]
    [MinLength(1)]
    public List<MlCallbackMatchItem> Matches { get; set; } = [];
}

public sealed class MlCallbackMatchItem
{
    [Required]
    public Guid UserId { get; set; }

    public int Rank { get; set; }
    public double? Score { get; set; }
    public List<string> Reasons { get; set; } = [];
}
