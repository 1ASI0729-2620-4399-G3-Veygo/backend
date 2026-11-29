namespace Veygo.Platform.Iam.Domain.Model.Commands;

/// <summary>
///     Command to sign in with email and password.
/// </summary>
public record SignInCommand(string Email, string Password);