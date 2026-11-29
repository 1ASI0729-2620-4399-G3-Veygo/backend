namespace Veygo.Platform.Iam.Domain.Model.Commands;

/// <summary>
///     Command to permanently delete a user account.
/// </summary>
public record DeleteUserCommand(int UserId);