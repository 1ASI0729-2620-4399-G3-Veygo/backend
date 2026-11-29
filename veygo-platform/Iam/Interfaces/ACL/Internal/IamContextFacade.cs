using Veygo.Platform.Iam.Application.QueryServices;
using Veygo.Platform.Iam.Domain.Model.Queries;
using Veygo.Platform.Shared.Interfaces.Rest.Transform;

namespace Veygo.Platform.Iam.Interfaces.ACL.Internal;

/// <summary>
///     Implementation of <see cref="IIamContextFacade" />.
/// </summary>
public class IamContextFacade(IUserQueryService userQueryService) : IIamContextFacade
{
    /// <inheritdoc />
    public async Task<bool> ExistsUserByIdAsync(int userId, CancellationToken cancellationToken = default) =>
        await userQueryService.Handle(new GetUserByIdQuery(userId), cancellationToken) is not null;

    /// <inheritdoc />
    public async Task<string?> FetchUserRoleAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await userQueryService.Handle(new GetUserByIdQuery(userId), cancellationToken);
        return user is null ? null : EnumValueAssembler.ToValue(user.Role);
    }
}
