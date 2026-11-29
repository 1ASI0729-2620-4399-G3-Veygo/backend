using Veygo.Platform.Iam.Domain.Model.Aggregates;

namespace Veygo.Platform.Iam.Application.Internal.OutboundServices;

/// <summary>
///     Issues and validates the access tokens (JWT) of the users.
/// </summary>
public interface ITokenService
{
    /// <summary>Generates an access token for the user.</summary>
    string GenerateToken(User user);

    /// <summary>Validates an access token.</summary>
    /// <returns>The id of the user of the token, or <c>null</c> if the token is not valid or expired.</returns>
    Task<int?> ValidateToken(string token);
}
