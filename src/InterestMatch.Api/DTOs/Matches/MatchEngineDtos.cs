using System.ComponentModel.DataAnnotations;

namespace InterestMatch.Api.DTOs.Matches;

public sealed class MatchEngineRequestPayload
{
    public Guid SourceUserId { get; set; }
    public int TopK { get; set; }
    public List<Guid> ExcludeUserIds { get; set; } = [];
    public List<MatchEngineUserPayload> Users { get; set; } = [];
}

public sealed class MatchEngineUserPayload
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? Age { get; set; }
    public string City { get; set; } = string.Empty;
    public List<string> InterestSlugs { get; set; } = [];
}

public sealed class MatchEngineResponse
{
    public Guid SourceUserId { get; set; }
    public List<MatchEngineResultItem> Matches { get; set; } = [];
}

public sealed class MatchEngineResultItem
{
    public Guid UserId { get; set; }
    public double Score { get; set; }
    public List<string> Reasons { get; set; } = [];
}

public sealed class ForwardFeedbackRequest
{
    [Required]
    public Guid SourceUserId { get; set; }

    [Required]
    public Guid CandidateUserId { get; set; }

    [Required]
    [RegularExpression("GOOD|BAD|LIKE|DISLIKE|MATCH|SKIP", ErrorMessage = "feedback must be one of GOOD, BAD, LIKE, DISLIKE, MATCH, SKIP")]
    public string Feedback { get; set; } = string.Empty;
}

public sealed class MatchEngineFeedbackRequest
{
    public MatchEngineUserPayload SourceUser { get; set; } = null!;
    public MatchEngineUserPayload CandidateUser { get; set; } = null!;
    public string Feedback { get; set; } = string.Empty;
}

public sealed class MatchEngineFeedbackResponse
{
    public Guid SourceUserId { get; set; }
    public Guid CandidateUserId { get; set; }
    public string Feedback { get; set; } = string.Empty;
    public double ScoreBefore { get; set; }
    public double ScoreAfter { get; set; }
    public int TrainedExamples { get; set; }
}
