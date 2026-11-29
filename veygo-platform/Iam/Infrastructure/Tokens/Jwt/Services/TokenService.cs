using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Veygo.Platform.Iam.Application.Internal.OutboundServices;
using Veygo.Platform.Iam.Domain.Model.Aggregates;
using Veygo.Platform.Iam.Infrastructure.Tokens.Jwt.Configuration;
using Veygo.Platform.Shared.Interfaces.Rest.Transform;

namespace Veygo.Platform.Iam.Infrastructure.Tokens.Jwt.Services;

/// <summary>
///     JWT implementation of <see cref="ITokenService" /> (HMAC-SHA256 signed tokens).
/// </summary>
public class TokenService(IOptions<TokenSettings> tokenSettings, ILogger<TokenService> logger) : ITokenService
{
    private readonly TokenSettings _tokenSettings = tokenSettings.Value;

    /// <inheritdoc />
    public string GenerateToken(User user)
    {
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                new Claim(ClaimTypes.Sid, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, EnumValueAssembler.ToValue(user.Role))
            ]),
            Expires = DateTime.UtcNow.AddDays(_tokenSettings.ExpirationDays),
            SigningCredentials = new SigningCredentials(SigningKey(), SecurityAlgorithms.HmacSha256Signature)
        };
        return new JsonWebTokenHandler().CreateToken(tokenDescriptor);
    }

    /// <inheritdoc />
    public async Task<int?> ValidateToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;

        var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = SigningKey(),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        });

        if (!result.IsValid)
        {
            logger.LogInformation("Invalid access token: {Reason}", result.Exception?.Message);
            return null;
        }

        var userId = result.ClaimsIdentity.FindFirst(ClaimTypes.Sid)?.Value;
        return int.TryParse(userId, out var id) ? id : null;
    }

    private SymmetricSecurityKey SigningKey() => new(Encoding.UTF8.GetBytes(_tokenSettings.Secret));
}
