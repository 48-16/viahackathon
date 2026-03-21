namespace InterestMatch.Api.Options;

public sealed class MlOptions
{
    public const string SectionName = "Ml";

    public string BaseUrl { get; set; } = "http://localhost:8000";
    public string MatchPath { get; set; } = "/match";
    public string FeedbackPath { get; set; } = "/feedback";
}
