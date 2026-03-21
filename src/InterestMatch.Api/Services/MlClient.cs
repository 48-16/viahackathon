using System.Net.Http.Json;
using InterestMatch.Api.DTOs.Matches;
using InterestMatch.Api.Options;
using InterestMatch.Api.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace InterestMatch.Api.Services;

public sealed class MlClient(HttpClient httpClient, IOptions<MlOptions> options) : IMlClient
{
    private readonly MlOptions _options = options.Value;

    public async Task<MatchEngineResponse> PredictMatchesAsync(MatchEngineRequestPayload payload, CancellationToken cancellationToken = default)
    {
        var path = NormalizePath(_options.MatchPath, "/match");
        var response = await httpClient.PostAsJsonAsync(path, payload, cancellationToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<MatchEngineResponse>(cancellationToken: cancellationToken))!;
    }

    public async Task<MatchEngineFeedbackResponse> SendFeedbackAsync(MatchEngineFeedbackRequest payload, CancellationToken cancellationToken = default)
    {
        var path = NormalizePath(_options.FeedbackPath, "/feedback");
        var response = await httpClient.PostAsJsonAsync(path, payload, cancellationToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<MatchEngineFeedbackResponse>(cancellationToken: cancellationToken))!;
    }

    public string GetMatchEndpoint() => BuildAbsolute(_options.MatchPath, "/match");
    public string GetFeedbackEndpoint() => BuildAbsolute(_options.FeedbackPath, "/feedback");

    private string BuildAbsolute(string? path, string fallback)
    {
        var baseUrl = (_options.BaseUrl ?? string.Empty).TrimEnd('/');
        return baseUrl + NormalizePath(path, fallback);
    }

    private static string NormalizePath(string? path, string fallback)
    {
        var value = string.IsNullOrWhiteSpace(path) ? fallback : path!;
        return value.StartsWith('/') ? value : "/" + value;
    }
}
