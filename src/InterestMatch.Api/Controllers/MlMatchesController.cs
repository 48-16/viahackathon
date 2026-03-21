using System.Text.Json;
using InterestMatch.Api.Data;
using InterestMatch.Api.DTOs.Matches;
using InterestMatch.Api.Models.Sql;
using InterestMatch.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InterestMatch.Api.Controllers;

[ApiController]
[Route("api/ml/matches")]
public sealed class MlMatchesController(AppDbContext dbContext, MatchingEngineService matchingEngineService) : ControllerBase
{
    [HttpPost("dispatch")]
    public async Task<ActionResult<MlDispatchResultResponse>> Dispatch(DispatchMatchesRequest request, CancellationToken cancellationToken)
    {
        var topK = NormalizeTopK(request.TopK);

        MatchEngineResponse engineResponse;
        try
        {
            engineResponse = await matchingEngineService.GetMatchesAsync(
                request.SourceUserId,
                topK,
                request.ExcludeUserIds,
                cancellationToken);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new
            {
                message = "Failed to reach matching engine /match endpoint.",
                details = ex.Message,
                mlEndpoint = matchingEngineService.GetMatchEndpoint()
            });
        }

        var users = await dbContext.Users
            .AsNoTracking()
            .Include(x => x.UserInterests)
                .ThenInclude(x => x.Interest)
            .Where(x => x.Id == request.SourceUserId || engineResponse.Matches.Select(m => m.UserId).Contains(x.Id))
            .ToListAsync(cancellationToken);

        var sourceUser = users.FirstOrDefault(x => x.Id == request.SourceUserId);
        if (sourceUser is null)
        {
            return NotFound(new { message = "Source user not found." });
        }

        var existing = await dbContext.StoredMatches
            .Where(x => x.SourceUserId == request.SourceUserId)
            .ToListAsync(cancellationToken);
        dbContext.StoredMatches.RemoveRange(existing);

        var matchedUsers = users
            .Where(x => x.Id != request.SourceUserId)
            .ToDictionary(x => x.Id);

        var orderedMatches = engineResponse.Matches
            .Where(x => matchedUsers.ContainsKey(x.UserId))
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.UserId)
            .Take(topK)
            .ToList();

        for (var index = 0; index < orderedMatches.Count; index++)
        {
            var item = orderedMatches[index];
            dbContext.StoredMatches.Add(new StoredMatch
            {
                SourceUserId = request.SourceUserId,
                MatchedUserId = item.UserId,
                Rank = index + 1,
                Score = item.Score,
                ReasonsJson = item.Reasons.Count == 0 ? null : JsonSerializer.Serialize(item.Reasons),
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var responseMatches = orderedMatches.Select((item, index) =>
        {
            var user = matchedUsers[item.UserId];
            return new StoredMatchResponse
            {
                UserId = user.Id,
                Name = user.Name,
                Age = user.Age,
                Bio = user.Bio,
                AvatarUrl = user.AvatarUrl,
                City = user.City,
                InterestSlugs = user.UserInterests.Select(ui => ui.Interest.Slug).Distinct().OrderBy(s => s).ToList(),
                Rank = index + 1,
                Score = item.Score,
                Reasons = item.Reasons,
                UpdatedAtUtc = DateTime.UtcNow
            };
        }).ToList();

        var usersSentCount = await dbContext.Users.CountAsync(cancellationToken);

        return Ok(new MlDispatchResultResponse
        {
            Message = "Users payload sent to matching engine /match endpoint and results saved.",
            SourceUserId = request.SourceUserId,
            TopK = topK,
            UsersSentCount = usersSentCount,
            SavedCount = responseMatches.Count,
            MlEndpoint = matchingEngineService.GetMatchEndpoint(),
            Matches = responseMatches
        });
    }

    [HttpPost("feedback")]
    public async Task<ActionResult<MatchEngineFeedbackResponse>> Feedback(ForwardFeedbackRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await matchingEngineService.SendFeedbackAsync(
                request.SourceUserId,
                request.CandidateUserId,
                request.Feedback,
                cancellationToken);

            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new
            {
                message = "Failed to reach matching engine /feedback endpoint.",
                details = ex.Message,
                mlEndpoint = matchingEngineService.GetFeedbackEndpoint()
            });
        }
    }

    [HttpPost("callback")]
    public async Task<ActionResult<MlCallbackResultResponse>> Callback(MlCallbackRequest request, CancellationToken cancellationToken)
    {
        if (request.Matches.Count == 0)
        {
            return BadRequest(new { message = "Matches list cannot be empty." });
        }

        var sourceExists = await dbContext.Users.AnyAsync(x => x.Id == request.SourceUserId, cancellationToken);
        if (!sourceExists)
        {
            return NotFound(new { message = "Source user not found." });
        }

        var distinctUserIds = request.Matches.Select(x => x.UserId).Distinct().ToList();
        var validUserIds = await dbContext.Users
            .Where(x => distinctUserIds.Contains(x.Id))
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var existing = await dbContext.StoredMatches
            .Where(x => x.SourceUserId == request.SourceUserId)
            .ToListAsync(cancellationToken);

        dbContext.StoredMatches.RemoveRange(existing);

        var orderedMatches = request.Matches
            .Where(x => x.UserId != request.SourceUserId && validUserIds.Contains(x.UserId))
            .OrderBy(x => x.Rank <= 0 ? int.MaxValue : x.Rank)
            .ThenByDescending(x => x.Score ?? double.MinValue)
            .Take(5)
            .ToList();

        for (var index = 0; index < orderedMatches.Count; index++)
        {
            var item = orderedMatches[index];
            dbContext.StoredMatches.Add(new StoredMatch
            {
                SourceUserId = request.SourceUserId,
                MatchedUserId = item.UserId,
                Rank = item.Rank > 0 ? item.Rank : index + 1,
                Score = item.Score,
                ReasonsJson = item.Reasons.Count == 0 ? null : JsonSerializer.Serialize(item.Reasons),
                CreatedAtUtc = DateTime.UtcNow,
                UpdatedAtUtc = DateTime.UtcNow
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new MlCallbackResultResponse
        {
            Message = "Matches saved successfully.",
            SourceUserId = request.SourceUserId,
            SavedCount = orderedMatches.Count
        });
    }

    private static int NormalizeTopK(int topK) => topK <= 1 ? 1 : 5;
}
