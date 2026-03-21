using InterestMatch.Api.DTOs.Discovery;
using InterestMatch.Api.Extensions;
using InterestMatch.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InterestMatch.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/suggestions")]
public sealed class DiscoveryController(IDiscoveryService discoveryService) : ControllerBase
{
    [HttpGet("profiles")]
    public async Task<ActionResult<List<CandidateProfileResponse>>> GetProfiles([FromQuery] int take = 20, CancellationToken cancellationToken = default)
    {
        var currentUserId = User.GetUserId();
        var items = await discoveryService.GetSuggestedProfilesAsync(currentUserId, take, cancellationToken);
        return Ok(items);
    }
}
