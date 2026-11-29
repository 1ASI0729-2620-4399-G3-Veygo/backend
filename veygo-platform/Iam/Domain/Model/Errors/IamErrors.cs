using Veygo.Platform.Shared.Domain.Model.Errors;

namespace Veygo.Platform.Iam.Domain.Model.Errors;

/// <summary>
///     Error catalog of the IAM bounded context.
/// </summary>
public static class IamErrors
{
    public static readonly Error EmailAlreadyRegistered =
        Error.Conflict("Iam.EmailAlreadyRegistered", "The email is already registered.");

    public static readonly Error InvalidCredentials =
        Error.Unauthorized("Iam.InvalidCredentials", "The email or password is incorrect.");

    public static readonly Error UserNotFound =
        Error.NotFound("Iam.UserNotFound", "The user was not found.");

    public static readonly Error WrongCurrentPassword =
        Error.Validation("Iam.WrongCurrentPassword", "The current password is incorrect.");

    public static readonly Error NotAccountOwner =
        Error.Forbidden("Iam.NotAccountOwner", "Only the owner of the account can change it.");

    public static readonly Error Unauthorized =
        Error.Unauthorized("Iam.Unauthorized", "Sign in to use this resource.");
}