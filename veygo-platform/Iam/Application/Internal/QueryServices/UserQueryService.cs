using Veygo.Platform.Iam.Application.QueryServices;
using Veygo.Platform.Iam.Domain.Model.Aggregates;
using Veygo.Platform.Iam.Domain.Model.Queries;
using Veygo.Platform.Iam.Domain.Repositories;

namespace Veygo.Platform.Iam.Application.Internal.QueryServices;

/// <summary>
///     Query service implementation for users.
/// </summary>
public class UserQueryService(IUserRepository userRepository) : IUserQueryService
{
    /// <inheritdoc />
    public async Task<User?> Handle(GetUserByIdQuery query, CancellationToken cancellationToken = default) =>
        await userRepository.FindByIdAsNoTrackingAsync(query.UserId, cancellationToken);

    /// <inheritdoc />
    public async Task<User?> Handle(GetUserByEmailQuery query, CancellationToken cancellationToken = default) =>
        await userRepository.FindByEmailAsync(query.Email.Trim().ToLowerInvariant(), cancellationToken);
}