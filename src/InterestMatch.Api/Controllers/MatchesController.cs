using System.Text.Json;
using InterestMatch.Api.Data;
using InterestMatch.Api.DTOs.Matches;
using InterestMatch.Api.Extensions;
using InterestMatch.Api.Models.Sql;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InterestMatch.Api.Controllers;

[ApiController]
[Route("api/matches")]
public sealed class MatchesController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet("payload/{sourceUserId:guid}")]
    public async Task<ActionResult<MlMatchPayloadResponse>> GetPayload(Guid sourceUserId, [FromQuery] int topK = 5, CancellationToken cancellationToken = default)
    {
        topK = NormalizeTopK(topK);

        var users = await dbContext.Users
            .AsNoTracking()
            .Include(x => x.UserInterests)
                .ThenInclude(x => x.Interest)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        var sourceUser = users.FirstOrDefault(x => x.Id == sourceUserId);
        if (sourceUser is null)
        {
            return NotFound(new { message = "Source user not found." });
        }

        var payload = new MlMatchPayloadResponse
        {
            SourceUserId = sourceUser.Id,
            TopK = topK,
            ExcludeUserIds = [],
            Users = users.Select(x => new MatchEngineUserPayload
            {
                UserId = x.Id,
                Name = x.Name,
                Age = x.Age,
                City = x.City,
                InterestSlugs = x.UserInterests.Select(ui => ui.Interest.Slug).Distinct().OrderBy(s => s).ToList()
            }).ToList()
        };

        return Ok(payload);
    }

    [HttpPost("store")]
    public async Task<IActionResult> StoreMatches(StoreMatchesRequest request, CancellationToken cancellationToken)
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
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<List<StoredMatchResponse>>> GetMyMatches([FromQuery] int take = 5, CancellationToken cancellationToken = default)
    {
        var currentUserId = User.GetUserId();
        take = NormalizeTopK(take);

        var matches = await dbContext.StoredMatches
            .Include(x => x.MatchedUser)
                .ThenInclude(x => x.UserInterests)
                    .ThenInclude(x => x.Interest)
            .Where(x => x.SourceUserId == currentUserId)
            .OrderBy(x => x.Rank)
            .ThenByDescending(x => x.Score)
            .Take(take)
            .ToListAsync(cancellationToken);

        var response = matches.Select(x => new StoredMatchResponse
        {
            UserId = x.MatchedUserId,
            Name = x.MatchedUser.Name,
            Age = x.MatchedUser.Age,
            Bio = x.MatchedUser.Bio,
            AvatarUrl = x.MatchedUser.AvatarUrl,
            City = x.MatchedUser.City,
            InterestSlugs = x.MatchedUser.UserInterests.Select(ui => ui.Interest.Slug).Distinct().OrderBy(s => s).ToList(),
            Rank = x.Rank,
            Score = x.Score,
            Reasons = ParseReasons(x.ReasonsJson),
            UpdatedAtUtc = x.UpdatedAtUtc
        }).ToList();

        return Ok(response);
    }

    private static List<string> ParseReasons(string? reasonsJson)
    {
        if (string.IsNullOrWhiteSpace(reasonsJson))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(reasonsJson) ?? [];
        }
        catch
        {
            return [];
        }
    }

    private static int NormalizeTopK(int topK)
    {
        if (topK <= 1)
        {
            return 1;
        }

        return 5;
    }
}
