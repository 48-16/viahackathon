
using InterestMatch.Api.Data;
using InterestMatch.Api.DTOs.Auth;
using InterestMatch.Api.Models.Sql;
using InterestMatch.Api.Services;
using InterestMatch.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InterestMatch.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    AppDbContext dbContext,
    IPasswordHasher<AppUser> passwordHasher,
    IJwtTokenService jwtTokenService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var emailExists = await dbContext.Users.AnyAsync(x => x.Email == normalizedEmail, cancellationToken);
        if (emailExists)
        {
            return Conflict(new { message = "Email is already registered." });
        }

        var user = new AppUser
        {
            Email = normalizedEmail,
            Name = request.Name.Trim(),
            Age = request.Age,
            Bio = request.Bio?.Trim(),
            AvatarUrl = request.AvatarUrl?.Trim(),
            City = string.IsNullOrWhiteSpace(request.City) ? "Horsens" : request.City.Trim()
        };

        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        var validInterestIds = await InterestSelectionHelper.ResolveInterestIdsAsync(
            dbContext,
            request.InterestSlugs,
            request.Interest,
            request.InterestIds,
            cancellationToken);

        foreach (var interestId in validInterestIds.Distinct())
        {
            user.UserInterests.Add(new UserInterest
            {
                UserId = user.Id,
                InterestId = interestId
            });
        }

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);

        var interestSlugs = await dbContext.Interests
            .Where(x => validInterestIds.Contains(x.Id))
            .Select(x => x.Slug)
            .OrderBy(x => x)
            .ToListAsync(cancellationToken);

        var (token, expiresAtUtc) = jwtTokenService.GenerateToken(user);

        return Ok(new AuthResponse
        {
            Token = token,
            ExpiresAtUtc = expiresAtUtc,
            User = new ProfileSummaryResponse
            {
                Id = user.Id,
                Email = user.Email,
                Name = user.Name,
                Age = user.Age,
                Bio = user.Bio,
                AvatarUrl = user.AvatarUrl,
                City = user.City,
                InterestSlugs = interestSlugs
            }
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var user = await dbContext.Users
            .Include(x => x.UserInterests)
                .ThenInclude(x => x.Interest)
            .FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);

        if (user is null)
        {
            return Unauthorized(new { message = "Invalid credentials." });
        }

        var verificationResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verificationResult == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { message = "Invalid credentials." });
        }

        var (token, expiresAtUtc) = jwtTokenService.GenerateToken(user);

        return Ok(new AuthResponse
        {
            Token = token,
            ExpiresAtUtc = expiresAtUtc,
            User = new ProfileSummaryResponse
            {
                Id = user.Id,
                Email = user.Email,
                Name = user.Name,
                Age = user.Age,
                Bio = user.Bio,
                AvatarUrl = user.AvatarUrl,
                City = user.City,
                InterestSlugs = user.UserInterests.Select(x => x.Interest.Slug).OrderBy(x => x).ToList()
            }
        });
    }
}
