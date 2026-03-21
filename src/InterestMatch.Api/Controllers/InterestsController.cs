
using InterestMatch.Api.Data;
using InterestMatch.Api.DTOs.Interests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InterestMatch.Api.Controllers;

[ApiController]
[Route("api/interests")]
public sealed class InterestsController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet("tree")]
    public async Task<ActionResult<List<InterestTreeResponse>>> GetTree(CancellationToken cancellationToken)
    {
        var interests = await dbContext.Interests
            .AsNoTracking()
            .OrderBy(x => x.Level)
            .ThenBy(x => x.Label)
            .ToListAsync(cancellationToken);

        var lookup = interests.ToLookup(x => x.ParentId);

        List<InterestTreeResponse> Build(int? parentId)
        {
            return lookup[parentId]
                .OrderBy(x => x.Label)
                .Select(x => new InterestTreeResponse
                {
                    Id = x.Id,
                    Slug = x.Slug,
                    Label = x.Label,
                    ParentSlug = x.ParentSlug,
                    Level = x.Level,
                    ManualSelectable = x.ManualSelectable,
                    Inferable = x.Inferable,
                    Children = Build(x.Id)
                })
                .ToList();
        }

        return Ok(Build(null));
    }
}
