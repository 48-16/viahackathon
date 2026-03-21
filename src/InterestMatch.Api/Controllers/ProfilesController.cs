
using InterestMatch.Api.Data;
using InterestMatch.Api.DTOs.Profile;
using InterestMatch.Api.Extensions;
using InterestMatch.Api.Models.Sql;
using InterestMatch.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InterestMatch.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/profile")]
public sealed class ProfilesController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<ProfileResponse>> GetMe(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();

        var user = await dbContext.Users
            .Include(x => x.UserInterests)
                .ThenInclude(x => x.Interest)
            .FirstAsync(x => x.Id == userId, cancellationToken);

        return Ok(Map(user));
    }

    [HttpPut("me")]
    public async Task<ActionResult<ProfileResponse>> UpdateMe(UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();

        var user = await dbContext.Users
            .Include(x => x.UserInterests)
            .FirstAsync(x => x.Id == userId, cancellationToken);

        user.Name = request.Name.Trim();
        user.Age = request.Age;
        user.Bio = request.Bio?.Trim();
        user.AvatarUrl = request.AvatarUrl?.Trim();
        user.City = string.IsNullOrWhiteSpace(request.City) ? "Horsens" : request.City.Trim();

        var validInterestIds = await InterestSelectionHelper.ResolveInterestIdsAsync(
            dbContext,
            request.InterestSlugs,
            request.Interest,
            request.InterestIds,
            cancellationToken);

        dbContext.UserInterests.RemoveRange(user.UserInterests);
        user.UserInterests.Clear();

        foreach (var interestId in validInterestIds.Distinct())
        {
            user.UserInterests.Add(new UserInterest
            {
                UserId = user.Id,
                InterestId = interestId
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var refreshedUser = await dbContext.Users
            .Include(x => x.UserInterests)
                .ThenInclude(x => x.Interest)
            .FirstAsync(x => x.Id == userId, cancellationToken);

        return Ok(Map(refreshedUser));
    }

    [HttpGet("{userId:guid}")]
    public async Task<ActionResult<ProfileResponse>> GetById(Guid userId, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .Include(x => x.UserInterests)
                .ThenInclude(x => x.Interest)
            .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);

        return user is null ? NotFound() : Ok(Map(user));
    }

    private static ProfileResponse Map(AppUser user)
    {
        var interests = user.UserInterests
            .Select(x => new InterestItemResponse
            {
                Id = x.Interest.Id,
                Slug = x.Interest.Slug,
                Label = x.Interest.Label,
                ParentSlug = x.Interest.ParentSlug,
                Level = x.Interest.Level,
                ManualSelectable = x.Interest.ManualSelectable,
                Inferable = x.Interest.Inferable
            })
            .OrderBy(x => x.Label)
            .ToList();

        return new ProfileResponse
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            Age = user.Age,
            Bio = user.Bio,
            AvatarUrl = user.AvatarUrl,
            City = user.City,
            InterestSlugs = interests.Select(x => x.Slug).ToList(),
            Interests = interests
        };
    }
}
