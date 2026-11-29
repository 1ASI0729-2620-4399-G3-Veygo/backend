using System.ComponentModel.DataAnnotations;

namespace Veygo.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     Data to change the password of the signed-in user.
/// </summary>
public record ChangePasswordResource([Required] string CurrentPassword, [Required] [MinLength(8)] string NewPassword);
