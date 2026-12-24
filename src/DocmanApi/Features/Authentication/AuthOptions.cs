namespace DocmanApi.Features.Authentication;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Key { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 60;
    public string Issuer { get; set; } = "Docman";
    public string Audience { get; set; } = "DocmanApi";
}
