using Veygo.Platform.Iam.Domain.Model.Aggregates;
using Veygo.Platform.Iam.Domain.Model.Commands;
using Veygo.Platform.Shared.Application.Model;

namespace Veygo.Platform.Iam.Application.CommandServices;

/// <summary>
///     Command service of users (sign-up, sign-in and account management).
/// </summary>
public interface IUserCommandService
{
    Task<Result<User>> Handle(SignUpCommand command, CancellationToken cancellationToken = default);

    Task<Result<(User User, string Token)>> Handle(SignInCommand command, CancellationToken cancellationToken = default);

    Task<Result<User>> Handle(UpdateUserProfileCommand command, CancellationToken cancellationToken = default);

    Task<Result<User>> Handle(ChangePasswordCommand command, CancellationToken cancellationToken = default);

    Task<Result<User>> Handle(DeleteUserCommand command, CancellationToken cancellationToken = default);

    Task<Result<User>> Handle(UpdateUserReputationCommand command, CancellationToken cancellationToken = default);
}