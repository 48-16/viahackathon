using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace InterestMatch.Api.Models.Mongo;

public sealed class ChatMessage
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string ConversationId { get; set; } = string.Empty;
    public Guid SenderUserId { get; set; }
    public Guid ReceiverUserId { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? EditedAtUtc { get; set; }
}
