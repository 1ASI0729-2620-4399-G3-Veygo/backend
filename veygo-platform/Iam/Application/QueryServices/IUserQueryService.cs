using Veygo.Platform.Iam.Domain.Model.Aggregates;
using Veygo.Platform.Iam.Domain.Model.Queries;

namespace Veygo.Platform.Iam.Application.QueryServices;

/// <summary>
///     Query service of users.
/// </summary>
public interface IUserQueryService
{
    Task<User?> Handle(GetUserByIdQuery query, CancellationToken cancellationToken = default);

    Task<User?> Handle(GetUserByEmailQuery query, CancellationToken cancellationToken = default);
}
