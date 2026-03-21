namespace InterestMatch.Api.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "InterestMatch.Api";
    public string Audience { get; set; } = "InterestMatch.Mobile";
    public string SecretKey { get; set; } = "CHANGE_THIS_TO_A_LONG_RANDOM_SECRET_AT_LEAST_32_CHARS";
}
