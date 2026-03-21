using InterestMatch.Api.Models.Mongo;
using InterestMatch.Api.Options;
using InterestMatch.Api.Services.Interfaces;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace InterestMatch.Api.Services;

public sealed class MongoChatRepository : IChatRepository
{
    private readonly IMongoCollection<ChatMessage> _messages;

    public MongoChatRepository(IMongoDatabase database, IOptions<MongoOptions> mongoOptions)
    {
        _messages = database.GetCollection<ChatMessage>(mongoOptions.Value.MessagesCollectionName);
        EnsureIndexes();
    }

    private void EnsureIndexes()
    {
        var keys = Builders<ChatMessage>.IndexKeys
            .Ascending(x => x.ConversationId)
            .Descending(x => x.CreatedAtUtc);

        var model = new CreateIndexModel<ChatMessage>(keys);
        _messages.Indexes.CreateOne(model);
    }

    public async Task<ChatMessage> AddMessageAsync(ChatMessage message, CancellationToken cancellationToken = default)
    {
        await _messages.InsertOneAsync(message, cancellationToken: cancellationToken);
        return message;
    }

    public async Task<List<ChatMessage>> GetConversationAsync(string conversationId, int skip, int take, CancellationToken cancellationToken = default)
    {
        return await _messages.Find(x => x.ConversationId == conversationId)
            .SortByDescending(x => x.CreatedAtUtc)
            .Skip(skip)
            .Limit(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<ChatMessage?> GetByIdAsync(string messageId, CancellationToken cancellationToken = default)
    {
        return await _messages.Find(x => x.Id == messageId).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> EditMessageAsync(string messageId, Guid editorId, string newText, CancellationToken cancellationToken = default)
    {
        var filter = Builders<ChatMessage>.Filter.Where(x => x.Id == messageId && x.SenderUserId == editorId && !x.IsDeleted);
        var update = Builders<ChatMessage>.Update
            .Set(x => x.Text, newText)
            .Set(x => x.EditedAtUtc, DateTime.UtcNow);

        var result = await _messages.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        return result.ModifiedCount > 0;
    }

    public async Task<bool> DeleteMessageAsync(string messageId, Guid senderId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<ChatMessage>.Filter.Where(x => x.Id == messageId && x.SenderUserId == senderId && !x.IsDeleted);
        var update = Builders<ChatMessage>.Update
            .Set(x => x.IsDeleted, true)
            .Set(x => x.Text, string.Empty)
            .Set(x => x.EditedAtUtc, DateTime.UtcNow);

        var result = await _messages.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        return result.ModifiedCount > 0;
    }

    public async Task<long> MarkConversationAsReadAsync(Guid currentUserId, Guid otherUserId, CancellationToken cancellationToken = default)
    {
        var conversationId = ChatConversationHelper.BuildConversationId(currentUserId, otherUserId);
        var filter = Builders<ChatMessage>.Filter.Where(x =>
            x.ConversationId == conversationId &&
            x.ReceiverUserId == currentUserId &&
            !x.IsRead);

        var update = Builders<ChatMessage>.Update.Set(x => x.IsRead, true);

        var result = await _messages.UpdateManyAsync(filter, update, cancellationToken: cancellationToken);
        return result.ModifiedCount;
    }
}
