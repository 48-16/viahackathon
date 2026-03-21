using InterestMatch.Api.Data;
using InterestMatch.Api.DTOs.Chat;
using InterestMatch.Api.Extensions;
using InterestMatch.Api.Models.Mongo;
using InterestMatch.Api.Services;
using InterestMatch.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace InterestMatch.Api.Hubs;

[Authorize]
public sealed class ChatHub(AppDbContext dbContext, IChatRepository chatRepository) : Hub
{
    public override async Task OnConnectedAsync()
    {
        var currentUserId = Context.User!.GetUserId();
        await Groups.AddToGroupAsync(Context.ConnectionId, GetUserGroup(currentUserId));
        await base.OnConnectedAsync();
    }

    public async Task SendMessage(SendMessageRequest request)
    {
        var currentUserId = Context.User!.GetUserId();

        if (currentUserId == request.ReceiverUserId)
        {
            throw new HubException("You cannot send messages to yourself.");
        }

        var receiverExists = await dbContext.Users.AnyAsync(x => x.Id == request.ReceiverUserId);
        if (!receiverExists)
        {
            throw new HubException("Receiver not found.");
        }

        var text = request.Text?.Trim();
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new HubException("Message text is required.");
        }

        var message = new ChatMessage
        {
            ConversationId = ChatConversationHelper.BuildConversationId(currentUserId, request.ReceiverUserId),
            SenderUserId = currentUserId,
            ReceiverUserId = request.ReceiverUserId,
            Text = text,
            IsRead = false,
            IsDeleted = false
        };

        await chatRepository.AddMessageAsync(message);

        var payload = ToResponse(message);

        await Clients.Groups(new[] { GetUserGroup(currentUserId), GetUserGroup(request.ReceiverUserId) })
            .SendAsync("MessageReceived", payload);
    }

    public async Task EditMessage(EditMessageRequest request)
    {
        var currentUserId = Context.User!.GetUserId();
        var text = request.Text?.Trim();

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new HubException("Message text is required.");
        }

        var edited = await chatRepository.EditMessageAsync(request.MessageId, currentUserId, text);
        if (!edited)
        {
            throw new HubException("Message not found or cannot be edited.");
        }

        var message = await chatRepository.GetByIdAsync(request.MessageId);
        if (message is null)
        {
            throw new HubException("Message not found.");
        }

        await Clients.Groups(new[] { GetUserGroup(message.SenderUserId), GetUserGroup(message.ReceiverUserId) })
            .SendAsync("MessageEdited", ToResponse(message));
    }

    public async Task DeleteMessage(string messageId)
    {
        var currentUserId = Context.User!.GetUserId();

        var existing = await chatRepository.GetByIdAsync(messageId);
        if (existing is null)
        {
            throw new HubException("Message not found.");
        }

        var deleted = await chatRepository.DeleteMessageAsync(messageId, currentUserId);
        if (!deleted)
        {
            throw new HubException("Message not found or cannot be deleted.");
        }

        var updated = await chatRepository.GetByIdAsync(messageId);
        if (updated is null)
        {
            throw new HubException("Message not found.");
        }

        await Clients.Groups(new[] { GetUserGroup(existing.SenderUserId), GetUserGroup(existing.ReceiverUserId) })
            .SendAsync("MessageDeleted", ToResponse(updated));
    }

    public async Task MarkConversationAsRead(Guid otherUserId)
    {
        var currentUserId = Context.User!.GetUserId();

        if (currentUserId == otherUserId)
        {
            throw new HubException("Invalid conversation.");
        }

        await chatRepository.MarkConversationAsReadAsync(currentUserId, otherUserId);

        await Clients.Group(GetUserGroup(otherUserId))
            .SendAsync("ConversationRead", new
            {
                ReaderUserId = currentUserId,
                OtherUserId = otherUserId
            });
    }

    private static string GetUserGroup(Guid userId) => $"user:{userId:N}";

    private static ChatMessageResponse ToResponse(ChatMessage x)
    {
        return new ChatMessageResponse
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
        };
    }
}
