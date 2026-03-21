
using InterestMatch.Api.Data;
using InterestMatch.Api.DTOs.Discovery;
using InterestMatch.Api.DTOs.Events;
using InterestMatch.Api.Models.Sql;
using InterestMatch.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InterestMatch.Api.Services;

public sealed class DiscoveryService(AppDbContext dbContext) : IDiscoveryService
{
    public async Task<List<CandidateProfileResponse>> GetSuggestedProfilesAsync(Guid currentUserId, int take, CancellationToken cancellationToken = default)
    {
        var currentUser = await dbContext.Users
            .Include(x => x.UserInterests)
                .ThenInclude(x => x.Interest)
            .FirstAsync(x => x.Id == currentUserId, cancellationToken);

        var currentInterestSet = currentUser.UserInterests
            .Select(x => x.Interest.Slug)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var users = await dbContext.Users
            .Include(x => x.UserInterests)
                .ThenInclude(x => x.Interest)
            .Where(x => x.Id != currentUserId)
            .ToListAsync(cancellationToken);

        return users
            .Select(user =>
            {
                var userInterestSlugs = user.UserInterests.Select(x => x.Interest.Slug).Distinct().OrderBy(x => x).ToList();
                var commonInterestCount = userInterestSlugs.Count(currentInterestSet.Contains);

                return new CandidateProfileResponse
                {
                    Id = user.Id,
                    Name = user.Name,
                    Age = user.Age,
                    Bio = user.Bio,
                    AvatarUrl = user.AvatarUrl,
                    City = user.City,
                    InterestSlugs = userInterestSlugs,
                    CommonInterestCount = commonInterestCount,
                    RecommendationScore = BuildProfileRecommendationScore(commonInterestCount, currentUser.City, user.City)
                };
            })
            .OrderByDescending(x => x.RecommendationScore)
            .ThenByDescending(x => x.CommonInterestCount)
            .ThenBy(x => x.Name)
            .Take(Math.Clamp(take, 1, 50))
            .ToList();
    }

    public async Task<List<EventResponse>> GetRelevantEventsAsync(Guid currentUserId, int take, CancellationToken cancellationToken = default)
    {
        var currentUser = await dbContext.Users
            .Include(x => x.UserInterests)
            .FirstAsync(x => x.Id == currentUserId, cancellationToken);

        var userInterestIds = currentUser.UserInterests.Select(x => x.InterestId).ToHashSet();

        var events = await dbContext.Events
            .Include(x => x.Creator)
            .Include(x => x.EventInterests)
                .ThenInclude(x => x.Interest)
            .Include(x => x.Registrations)
            .Where(x => x.DateUtc >= DateTime.UtcNow)
            .OrderBy(x => x.DateUtc)
            .ToListAsync(cancellationToken);

        return events
            .Select(eventEntity => new EventResponse
            {
                Id = eventEntity.Id,
                CreatorId = eventEntity.CreatorId,
                CreatorName = eventEntity.Creator.Name,
                Name = eventEntity.Name,
                Description = eventEntity.Description,
                DateUtc = eventEntity.DateUtc,
                City = eventEntity.City,
                PhotoUrl = eventEntity.PhotoUrl,
                InterestSlugs = eventEntity.EventInterests.Select(x => x.Interest.Slug).Distinct().OrderBy(x => x).ToList(),
                RegistrationsCount = eventEntity.Registrations.Count,
                IsRegisteredByCurrentUser = eventEntity.Registrations.Any(x => x.UserId == currentUserId),
                RelevanceScore = BuildEventRelevanceScore(userInterestIds, eventEntity, currentUser.City)
            })
            .OrderByDescending(x => x.RelevanceScore)
            .ThenBy(x => x.DateUtc)
            .Take(Math.Clamp(take, 1, 50))
            .ToList();
    }

    public int BuildEventRelevanceScore(HashSet<int> userInterestIds, EventEntity eventEntity, string currentCity)
    {
        var overlap = eventEntity.EventInterests.Count(x => userInterestIds.Contains(x.InterestId)) * 10;
        var cityBonus = string.Equals(eventEntity.City, currentCity, StringComparison.OrdinalIgnoreCase) ? 20 : 0;
        var upcomingBonus = eventEntity.DateUtc <= DateTime.UtcNow.AddDays(7) ? 5 : 0;

        return overlap + cityBonus + upcomingBonus;
    }

    private static int BuildProfileRecommendationScore(int commonInterestCount, string currentUserCity, string candidateCity)
    {
        var sameCityBonus = string.Equals(currentUserCity, candidateCity, StringComparison.OrdinalIgnoreCase) ? 10 : 0;
        return commonInterestCount * 10 + sameCityBonus;
    }
}
