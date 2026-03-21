using System.ComponentModel.DataAnnotations;

namespace InterestMatch.Api.DTOs.Chat;

public sealed class SendMessageRequest
{
    [Required]
    public Guid ReceiverUserId { get; set; }

    [Required]
    [MaxLength(1500)]
    public string Text { get; set; } = string.Empty;
}
