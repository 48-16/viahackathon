using System.ComponentModel.DataAnnotations;

namespace InterestMatch.Api.DTOs.Chat;

public sealed class EditMessageRequest
{
    [Required]
    public string MessageId { get; set; } = string.Empty;

    [Required]
    [MaxLength(1500)]
    public string Text { get; set; } = string.Empty;
}
