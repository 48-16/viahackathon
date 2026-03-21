using InterestMatch.Api.Models.Sql;

namespace InterestMatch.Api.Services.Interfaces;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAtUtc) GenerateToken(AppUser user);
}
