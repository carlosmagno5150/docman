namespace DocmanApi.Features.Authentication;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Key { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 60;
    public string Issuer { get; set; } = "Docman";
    public string Audience { get; set; } = "DocmanApi";
}

public sealed class AdministratorSeedOptions
{
    public const string SectionName = "AdministratorSeed";
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
