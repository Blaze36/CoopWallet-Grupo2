namespace CoopWallet.Infrastructure;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "CoopWallet";
    public string Audience { get; set; } = "CoopWalletClient";
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 7;
}

public sealed class DatabaseOptions
{
    public const string SectionName = "Database";
    public string Path { get; set; } = "coopwallet.db";
}

public sealed class SmtpOptions
{
    public const string SectionName = "Smtp";
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromAddress { get; set; } = string.Empty;
    public string FromName { get; set; } = "CoopWallet";
    public bool UseSsl { get; set; } = true;
    public bool IsConfigured => !string.IsNullOrWhiteSpace(Host) && !string.IsNullOrWhiteSpace(FromAddress);
}

public sealed class FcmOptions
{
    public const string SectionName = "Fcm";
    public bool Enabled { get; set; }
    public string ProjectId { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string Endpoint { get; set; } = "https://fcm.googleapis.com/v1/projects/{projectId}/messages:send";
}

public sealed class SeedOptions
{
    public const string SectionName = "Seed";
    public bool Enabled { get; set; } = true;
}
