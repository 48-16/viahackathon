using InterestMatch.Api.Models.Mongo;

namespace InterestMatch.Api.Services.Interfaces;

public interface IChatRepository
{
    Task<ChatMessage> AddMessageAsync(ChatMessage message, CancellationToken cancellationToken = default);
    Task<List<ChatMessage>> GetConversationAsync(string conversationId, int skip, int take, CancellationToken cancellationToken = default);
    Task<ChatMessage?> GetByIdAsync(string messageId, CancellationToken cancellationToken = default);
    Task<bool> EditMessageAsync(string messageId, Guid editorId, string newText, CancellationToken cancellationToken = default);
    Task<bool> DeleteMessageAsync(string messageId, Guid senderId, CancellationToken cancellationToken = default);
    Task<long> MarkConversationAsReadAsync(Guid currentUserId, Guid otherUserId, CancellationToken cancellationToken = default);
}
