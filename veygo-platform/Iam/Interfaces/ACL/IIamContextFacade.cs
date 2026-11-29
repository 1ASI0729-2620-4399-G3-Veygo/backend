namespace Veygo.Platform.Iam.Interfaces.ACL;

/// <summary>
///     Facade the other bounded contexts use to query the IAM context (anti-corruption layer).
/// </summary>
public interface IIamContextFacade
{
    /// <summary>Checks whether a user exists.</summary>
    Task<bool> ExistsUserByIdAsync(int userId, CancellationToken cancellationToken = default);

    /// <summary>Gets the role of a user (<c>renter</c> or <c>owner</c>), or <c>null</c> if it does not exist.</summary>
    Task<string?> FetchUserRoleAsync(int userId, CancellationToken cancellationToken = default);
}
