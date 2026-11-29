using Veygo.Platform.Iam.Application.CommandServices;
using Veygo.Platform.Iam.Application.Internal.OutboundServices;
using Veygo.Platform.Iam.Domain.Model.Aggregates;
using Veygo.Platform.Iam.Domain.Model.Commands;
using Veygo.Platform.Iam.Domain.Model.Errors;
using Veygo.Platform.Iam.Domain.Repositories;
using Veygo.Platform.Shared.Application.Model;
using Veygo.Platform.Shared.Domain.Repositories;

namespace Veygo.Platform.Iam.Application.Internal.CommandServices;

/// <summary>
///     Command service implementation for users.
/// </summary>
public class UserCommandService(
    IUserRepository userRepository,
    IHashingService hashingService,
    ITokenService tokenService,
    IUnitOfWork unitOfWork)
    : IUserCommandService
{
    /// <inheritdoc />
    public async Task<Result<User>> Handle(SignUpCommand command, CancellationToken cancellationToken = default)
    {
        EnsureValidPassword(command.Password);
        var email = User.NormalizeEmail(command.Email);
        if (await userRepository.ExistsByEmailAsync(email, null, cancellationToken))
            return Result<User>.Failure(IamErrors.EmailAlreadyRegistered);

        var user = new User(command, hashingService.HashPassword(command.Password));
        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<User>.Success(user);
    }

    /// <inheritdoc />
    public async Task<Result<(User User, string Token)>> Handle(SignInCommand command,
        CancellationToken cancellationToken = default)
    {
        var email = (command.Email ?? string.Empty).Trim().ToLowerInvariant();
        var user = await userRepository.FindByEmailAsync(email, cancellationToken);
        if (user is null || !hashingService.VerifyPassword(command.Password ?? string.Empty, user.PasswordHash))
            return Result<(User User, string Token)>.Failure(IamErrors.InvalidCredentials);

        return Result<(User User, string Token)>.Success((user, tokenService.GenerateToken(user)));
    }

    /// <inheritdoc />
    public async Task<Result<User>> Handle(UpdateUserProfileCommand command,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.FindByIdAsync(command.UserId, cancellationToken);
        if (user is null) return Result<User>.Failure(IamErrors.UserNotFound);

        if (command.Email is not null)
        {
            var email = User.NormalizeEmail(command.Email);
            if (email != user.Email && await userRepository.ExistsByEmailAsync(email, user.Id, cancellationToken))
                return Result<User>.Failure(IamErrors.EmailAlreadyRegistered);
        }

        user.UpdateProfile(command);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<User>.Success(user);
    }

    /// <inheritdoc />
    public async Task<Result<User>> Handle(ChangePasswordCommand command,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.FindByIdAsync(command.UserId, cancellationToken);
        if (user is null) return Result<User>.Failure(IamErrors.UserNotFound);
        if (!hashingService.VerifyPassword(command.CurrentPassword ?? string.Empty, user.PasswordHash))
            return Result<User>.Failure(IamErrors.WrongCurrentPassword);

        EnsureValidPassword(command.NewPassword);
        user.ChangePasswordHash(hashingService.HashPassword(command.NewPassword));
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<User>.Success(user);
    }

    /// <inheritdoc />
    public async Task<Result<User>> Handle(DeleteUserCommand command, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.FindByIdAsync(command.UserId, cancellationToken);
        if (user is null) return Result<User>.Failure(IamErrors.UserNotFound);

        userRepository.Remove(user);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<User>.Success(user);
    }

    /// <inheritdoc />
    public async Task<Result<User>> Handle(UpdateUserReputationCommand command,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.FindByIdAsync(command.UserId, cancellationToken);
        if (user is null) return Result<User>.Failure(IamErrors.UserNotFound);

        user.UpdateReputation(command.Rating, command.ReviewsCount);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<User>.Success(user);
    }

    private static void EnsureValidPassword(string? password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < User.MinPasswordLength)
            throw new ArgumentException($"The password must have at least {User.MinPasswordLength} characters.",
                nameof(password));
    }
}
