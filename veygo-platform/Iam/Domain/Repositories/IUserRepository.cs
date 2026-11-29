using Veygo.Platform.Iam.Domain.Model.Aggregates;
using Veygo.Platform.Shared.Domain.Repositories;

namespace Veygo.Platform.Iam.Domain.Repositories;

/// <summary>
///     Repository of users.
/// </summary>
public interface IUserRepository : IBaseRepository<User>
{
    /// <summary>Finds a user by email (tracked).</summary>
    Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>Checks whether an email is already registered, optionally ignoring one user.</summary>
    Task<bool> ExistsByEmailAsync(string email, int? exceptUserId = null, CancellationToken cancellationToken = default);
}