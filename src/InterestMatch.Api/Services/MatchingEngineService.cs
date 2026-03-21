using System.Net.Http.Json;
using InterestMatch.Api.Data;
using InterestMatch.Api.DTOs.Matches;
using InterestMatch.Api.Models.Sql;
using Microsoft.EntityFrameworkCore;

namespace InterestMatch.Api.Services;

public sealed class MatchingEngineService
{
    private readonly AppDbContext _db;
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public MatchingEngineService(
        AppDbContext db,
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _db = db;
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<MatchEngineResponse> GetMatchesAsync(
        Guid sourceUserId,
        int topK,
        List<Guid>? excludeUserIds = null,
        CancellationToken cancellationToken = default)
    {
        if (topK is not (1 or 5))
        {
            throw new InvalidOperationException("topK must be 1 or 5.");
        }

        excludeUserIds ??= new List<Guid>();

        var users = await _db.Users
            .AsNoTracking()
            .Include(u => u.UserInterests)
                .ThenInclude(ui => ui.Interest)
            .OrderBy(u => u.Name)
            .ToListAsync(cancellationToken);

        var payloadUsers = users
            .Select(MapToEngineUser)
            .Where(u => u.InterestSlugs.Count > 0)
            .ToList();

        var sourceExists = payloadUsers.Any(u => u.UserId == sourceUserId);
        if (!sourceExists)
        {
            throw new InvalidOperationException($"Source user '{sourceUserId}' not found or has no interests.");
        }

        var request = new MatchEngineRequestPayload
        {
            SourceUserId = sourceUserId,
            TopK = topK,
            ExcludeUserIds = excludeUserIds
                .Where(x => x != Guid.Empty && x != sourceUserId)
                .Distinct()
                .ToList(),
            Users = payloadUsers
        };

        var response = await _httpClient.PostAsJsonAsync(
            GetMatchPath(),
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<MatchEngineResponse>(cancellationToken: cancellationToken);
        return result ?? throw new InvalidOperationException("Matching engine returned empty response.");
    }

    public async Task<MatchEngineFeedbackResponse> SendFeedbackAsync(
        Guid sourceUserId,
        Guid candidateUserId,
        string feedback,
        CancellationToken cancellationToken = default)
    {
        var normalizedFeedback = (feedback ?? string.Empty).Trim().ToUpperInvariant();
        var allowed = new[] { "GOOD", "BAD", "LIKE", "DISLIKE", "MATCH", "SKIP" };
        if (!allowed.Contains(normalizedFeedback))
        {
            throw new InvalidOperationException("feedback must be one of GOOD, BAD, LIKE, DISLIKE, MATCH, SKIP.");
        }

        var sourceUser = await _db.Users
            .AsNoTracking()
            .Include(u => u.UserInterests)
                .ThenInclude(ui => ui.Interest)
            .FirstOrDefaultAsync(u => u.Id == sourceUserId, cancellationToken);

        if (sourceUser is null)
        {
            throw new InvalidOperationException($"Source user '{sourceUserId}' not found.");
        }

        var candidateUser = await _db.Users
            .AsNoTracking()
            .Include(u => u.UserInterests)
                .ThenInclude(ui => ui.Interest)
            .FirstOrDefaultAsync(u => u.Id == candidateUserId, cancellationToken);

        if (candidateUser is null)
        {
            throw new InvalidOperationException($"Candidate user '{candidateUserId}' not found.");
        }

        var request = new MatchEngineFeedbackRequest
        {
            SourceUser = MapToEngineUser(sourceUser),
            CandidateUser = MapToEngineUser(candidateUser),
            Feedback = normalizedFeedback
        };

        var response = await _httpClient.PostAsJsonAsync(
            GetFeedbackPath(),
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<MatchEngineFeedbackResponse>(cancellationToken: cancellationToken);
        return result ?? throw new InvalidOperationException("Matching engine returned empty feedback response.");
    }

    public string GetMatchEndpoint() => BuildEndpointPreview(GetMatchPath());
    public string GetFeedbackEndpoint() => BuildEndpointPreview(GetFeedbackPath());

    private string GetBaseUrl()
    {
        var baseUrl = _configuration["MatchingEngine:BaseUrl"]
                      ?? _configuration["Ml:BaseUrl"]
                      ?? "http://localhost:8000";

        return baseUrl.TrimEnd('/');
    }

    private string GetMatchPath()
    {
        var configured = _configuration["MatchingEngine:MatchPath"]
                         ?? _configuration["Ml:MatchPath"]
                         ?? "/match";

        return NormalizePath(configured, "/match");
    }

    private string GetFeedbackPath()
    {
        var configured = _configuration["MatchingEngine:FeedbackPath"]
                         ?? _configuration["Ml:FeedbackPath"]
                         ?? "/feedback";

        return NormalizePath(configured, "/feedback");
    }

    private string BuildEndpointPreview(string path) => $"{GetBaseUrl()}{path}";

    private static string NormalizePath(string? path, string fallback)
    {
        var value = string.IsNullOrWhiteSpace(path) ? fallback : path.Trim();
        return value.StartsWith('/') ? value : $"/{value}";
    }

    private static MatchEngineUserPayload MapToEngineUser(AppUser user)
    {
        return new MatchEngineUserPayload
        {
            UserId = user.Id,
            Name = user.Name,
            Age = user.Age,
            City = user.City,
            InterestSlugs = user.UserInterests
                .Where(ui => ui.Interest is not null && !string.IsNullOrWhiteSpace(ui.Interest.Slug))
                .Select(ui => ui.Interest.Slug)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(x => x)
                .ToList()
        };
    }
}
