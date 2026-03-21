namespace InterestMatch.Api.Models.Sql;

public sealed class AppUser
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int? Age { get; set; }
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public string City { get; set; } = "Horsens";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<UserInterest> UserInterests { get; set; } = new List<UserInterest>();
}
