using InterestMatch.Api.DTOs.Matches;

namespace InterestMatch.Api.Services.Interfaces;

public interface IMlClient
{
    Task<MatchEngineResponse> PredictMatchesAsync(MatchEngineRequestPayload payload, CancellationToken cancellationToken = default);
    Task<MatchEngineFeedbackResponse> SendFeedbackAsync(MatchEngineFeedbackRequest payload, CancellationToken cancellationToken = default);
    string GetMatchEndpoint();
    string GetFeedbackEndpoint();
}
