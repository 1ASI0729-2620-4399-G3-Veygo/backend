namespace Veygo.Platform.Iam.Application.Internal.OutboundServices;

/// <summary>
///     Hashes and verifies passwords.
/// </summary>
public interface IHashingService
{
    /// <summary>Hashes a password.</summary>
    string HashPassword(string password);

    /// <summary>Checks a password against a stored hash.</summary>
    bool VerifyPassword(string password, string passwordHash);
}
