using System.ComponentModel.DataAnnotations;

namespace Veygo.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     Credentials to sign in.
/// </summary>
public record SignInResource([Required] string Email, [Required] string Password);
