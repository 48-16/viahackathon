
using InterestMatch.Api.Data;
using InterestMatch.Api.DTOs.Events;
using InterestMatch.Api.Extensions;
using InterestMatch.Api.Models.Sql;
using InterestMatch.Api.Services;
using InterestMatch.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InterestMatch.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/events")]
public sealed class EventsController(AppDbContext dbContext, IDiscoveryService discoveryService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<EventResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var currentUserId = User.GetUserId();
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

        return Ok(events.Select(x => Map(x, currentUserId, userInterestIds, currentUser.City, discoveryService)).ToList());
    }

    [HttpGet("relevant")]
    public async Task<ActionResult<List<EventResponse>>> GetRelevant([FromQuery] int take = 20, CancellationToken cancellationToken = default)
    {
        var currentUserId = User.GetUserId();
        var items = await discoveryService.GetRelevantEventsAsync(currentUserId, take, cancellationToken);
        return Ok(items);
    }

    [HttpGet("{eventId:guid}")]
    public async Task<ActionResult<EventResponse>> GetById(Guid eventId, CancellationToken cancellationToken)
    {
        var currentUserId = User.GetUserId();
        var currentUser = await dbContext.Users
            .Include(x => x.UserInterests)
            .FirstAsync(x => x.Id == currentUserId, cancellationToken);

        var eventEntity = await dbContext.Events
            .Include(x => x.Creator)
            .Include(x => x.EventInterests)
                .ThenInclude(x => x.Interest)
            .Include(x => x.Registrations)
            .FirstOrDefaultAsync(x => x.Id == eventId, cancellationToken);

        if (eventEntity is null)
        {
            return NotFound();
        }

        var userInterestIds = currentUser.UserInterests.Select(x => x.InterestId).ToHashSet();
        return Ok(Map(eventEntity, currentUserId, userInterestIds, currentUser.City, discoveryService));
    }

    [HttpPost]
    public async Task<ActionResult<EventResponse>> Create(CreateEventRequest request, CancellationToken cancellationToken)
    {
        if (request.DateUtc <= DateTime.UtcNow)
        {
            return BadRequest(new { message = "Event date must be in the future." });
        }

        var currentUserId = User.GetUserId();

        var validInterestIds = await InterestSelectionHelper.ResolveInterestIdsAsync(
            dbContext,
            request.InterestSlugs,
            request.Interest,
            request.InterestIds,
            cancellationToken);

        var eventEntity = new EventEntity
        {
            CreatorId = currentUserId,
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            DateUtc = request.DateUtc,
            City = string.IsNullOrWhiteSpace(request.City) ? "Horsens" : request.City.Trim(),
            PhotoUrl = request.PhotoUrl?.Trim()
        };

        foreach (var interestId in validInterestIds.Distinct())
        {
            eventEntity.EventInterests.Add(new EventInterest
            {
                EventId = eventEntity.Id,
                InterestId = interestId
            });
        }

        dbContext.Events.Add(eventEntity);
        await dbContext.SaveChangesAsync(cancellationToken);

        var savedEvent = await dbContext.Events
            .Include(x => x.Creator)
            .Include(x => x.EventInterests)
                .ThenInclude(x => x.Interest)
            .Include(x => x.Registrations)
            .FirstAsync(x => x.Id == eventEntity.Id, cancellationToken);

        var currentUser = await dbContext.Users.Include(x => x.UserInterests).FirstAsync(x => x.Id == currentUserId, cancellationToken);
        var userInterestIds = currentUser.UserInterests.Select(x => x.InterestId).ToHashSet();

        return CreatedAtAction(nameof(GetById), new { eventId = savedEvent.Id }, Map(savedEvent, currentUserId, userInterestIds, currentUser.City, discoveryService));
    }

    [HttpPut("{eventId:guid}")]
    public async Task<ActionResult<EventResponse>> Update(Guid eventId, UpdateEventRequest request, CancellationToken cancellationToken)
    {
        var currentUserId = User.GetUserId();

        var eventEntity = await dbContext.Events
            .Include(x => x.EventInterests)
            .Include(x => x.Registrations)
            .Include(x => x.Creator)
            .ThenInclude(x => x.UserInterests)
            .FirstOrDefaultAsync(x => x.Id == eventId, cancellationToken);

        if (eventEntity is null)
        {
            return NotFound();
        }

        if (eventEntity.CreatorId != currentUserId)
        {
            return Forbid();
        }

        if (request.DateUtc <= DateTime.UtcNow)
        {
            return BadRequest(new { message = "Event date must be in the future." });
        }

        eventEntity.Name = request.Name.Trim();
        eventEntity.Description = request.Description.Trim();
        eventEntity.DateUtc = request.DateUtc;
        eventEntity.City = string.IsNullOrWhiteSpace(request.City) ? "Horsens" : request.City.Trim();
        eventEntity.PhotoUrl = request.PhotoUrl?.Trim();

        var validInterestIds = await InterestSelectionHelper.ResolveInterestIdsAsync(
            dbContext,
            request.InterestSlugs,
            request.Interest,
            request.InterestIds,
            cancellationToken);

        dbContext.EventInterests.RemoveRange(eventEntity.EventInterests);
        eventEntity.EventInterests.Clear();

        foreach (var interestId in validInterestIds.Distinct())
        {
            eventEntity.EventInterests.Add(new EventInterest
            {
                EventId = eventEntity.Id,
                InterestId = interestId
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var refreshedEvent = await dbContext.Events
            .Include(x => x.Creator)
            .Include(x => x.EventInterests)
                .ThenInclude(x => x.Interest)
            .Include(x => x.Registrations)
            .FirstAsync(x => x.Id == eventEntity.Id, cancellationToken);

        var currentUser = await dbContext.Users.Include(x => x.UserInterests).FirstAsync(x => x.Id == currentUserId, cancellationToken);
        var userInterestIds = currentUser.UserInterests.Select(x => x.InterestId).ToHashSet();

        return Ok(Map(refreshedEvent, currentUserId, userInterestIds, currentUser.City, discoveryService));
    }

    [HttpDelete("{eventId:guid}")]
    public async Task<IActionResult> Delete(Guid eventId, CancellationToken cancellationToken)
    {
        var currentUserId = User.GetUserId();

        var eventEntity = await dbContext.Events.FirstOrDefaultAsync(x => x.Id == eventId, cancellationToken);
        if (eventEntity is null)
        {
            return NotFound();
        }

        if (eventEntity.CreatorId != currentUserId)
        {
            return Forbid();
        }

        dbContext.Events.Remove(eventEntity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost("{eventId:guid}/register")]
    public async Task<IActionResult> Register(Guid eventId, CancellationToken cancellationToken)
    {
        var currentUserId = User.GetUserId();

        var eventExists = await dbContext.Events.AnyAsync(x => x.Id == eventId, cancellationToken);
        if (!eventExists)
        {
            return NotFound();
        }

        var alreadyRegistered = await dbContext.EventRegistrations.AnyAsync(
            x => x.EventId == eventId && x.UserId == currentUserId,
            cancellationToken);

        if (alreadyRegistered)
        {
            return Conflict(new { message = "Already registered." });
        }

        dbContext.EventRegistrations.Add(new EventRegistration
        {
            EventId = eventId,
            UserId = currentUserId
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{eventId:guid}/register")]
    public async Task<IActionResult> Unregister(Guid eventId, CancellationToken cancellationToken)
    {
        var currentUserId = User.GetUserId();

        var registration = await dbContext.EventRegistrations
            .FirstOrDefaultAsync(x => x.EventId == eventId && x.UserId == currentUserId, cancellationToken);

        if (registration is null)
        {
            return NotFound();
        }

        dbContext.EventRegistrations.Remove(registration);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static EventResponse Map(
        EventEntity eventEntity,
        Guid currentUserId,
        HashSet<int> userInterestIds,
        string currentCity,
        IDiscoveryService discoveryService)
    {
        return new EventResponse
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
            RelevanceScore = discoveryService.BuildEventRelevanceScore(userInterestIds, eventEntity, currentCity)
        };
    }
}
