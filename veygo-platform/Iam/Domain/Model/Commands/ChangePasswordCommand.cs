namespace Veygo.Platform.Iam.Domain.Model.Commands;

/// <summary>
///     Command to change the password of a user after checking the current one.
/// </summary>
public record ChangePasswordCommand(int UserId, string CurrentPassword, string NewPassword);