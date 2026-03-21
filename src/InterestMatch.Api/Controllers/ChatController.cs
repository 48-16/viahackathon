using InterestMatch.Api.Data;
using InterestMatch.Api.DTOs.Chat;
using InterestMatch.Api.Extensions;
using InterestMatch.Api.Services;
using InterestMatch.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InterestMatch.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/chat")]
public sealed class ChatController(AppDbContext dbContext, IChatRepository chatRepository) : ControllerBase
{
    [HttpGet("conversations/{otherUserId:guid}/messages")]
    public async Task<ActionResult<List<ChatMessageResponse>>> GetConversation(
        Guid otherUserId,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 50,
        CancellationToken cancellationToken = default)
    {
        var currentUserId = User.GetUserId();

        if (currentUserId == otherUserId)
        {
            return BadRequest("You cannot open a conversation with yourself.");
        }

        var otherUserExists = await dbContext.Users.AnyAsync(x => x.Id == otherUserId, cancellationToken);
        if (!otherUserExists)
        {
            return NotFound("User not found.");
        }

        var conversationId = ChatConversationHelper.BuildConversationId(currentUserId, otherUserId);
        var messages = await chatRepository.GetConversationAsync(conversationId, Math.Max(skip, 0), Math.Clamp(take, 1, 100), cancellationToken);

        var result = messages
            .OrderBy(x => x.CreatedAtUtc)
            .Select(x => new ChatMessageResponse
            {
                Id = x.Id ?? string.Empty,
                ConversationId = x.ConversationId,
                SenderUserId = x.SenderUserId,
                ReceiverUserId = x.ReceiverUserId,
                Text = x.Text,
                IsRead = x.IsRead,
                IsDeleted = x.IsDeleted,
                CreatedAtUtc = x.CreatedAtUtc,
                EditedAtUtc = x.EditedAtUtc
            })
            .ToList();

        return Ok(result);
    }
}
