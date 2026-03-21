namespace InterestMatch.Api.DTOs.Chat;

public sealed class ChatMessageResponse
{
    public string Id { get; set; } = string.Empty;
    public string ConversationId { get; set; } = string.Empty;
    public Guid SenderUserId { get; set; }
    public Guid ReceiverUserId { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? EditedAtUtc { get; set; }
}
