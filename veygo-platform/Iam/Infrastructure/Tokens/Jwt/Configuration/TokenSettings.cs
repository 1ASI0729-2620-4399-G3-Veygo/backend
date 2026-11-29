namespace Veygo.Platform.Iam.Infrastructure.Tokens.Jwt.Configuration;

/// <summary>
///     Settings of the JWT access tokens (section <c>TokenSettings</c> of the configuration).
/// </summary>
/// <remarks>
///     In production the secret is set with the environment variable <c>TokenSettings__Secret</c> and is never
///     committed to the repository.
/// </remarks>
public class TokenSettings
{
    /// <summary>Minimum length of the secret (256 bits for HMAC-SHA256).</summary>
    public const int MinSecretLength = 32;

    /// <summary>Gets or sets the secret used to sign the tokens.</summary>
    public string Secret { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of days a token is valid.</summary>
    public int ExpirationDays { get; set; } = 7;
}
