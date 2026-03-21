
using InterestMatch.Api.DTOs.Discovery;
using InterestMatch.Api.DTOs.Events;
using InterestMatch.Api.Models.Sql;

namespace InterestMatch.Api.Services.Interfaces;

public interface IDiscoveryService
{
    Task<List<CandidateProfileResponse>> GetSuggestedProfilesAsync(Guid currentUserId, int take, CancellationToken cancellationToken = default);
    Task<List<EventResponse>> GetRelevantEventsAsync(Guid currentUserId, int take, CancellationToken cancellationToken = default);
    int BuildEventRelevanceScore(HashSet<int> userInterestIds, EventEntity eventEntity, string currentCity);
}
