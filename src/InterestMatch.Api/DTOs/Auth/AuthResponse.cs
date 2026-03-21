
namespace InterestMatch.Api.DTOs.Auth;

public sealed class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public ProfileSummaryResponse User { get; set; } = null!;
}

public sealed class ProfileSummaryResponse
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int? Age { get; set; }
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public string City { get; set; } = string.Empty;
    public List<string> InterestSlugs { get; set; } = [];
}
