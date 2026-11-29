namespace Veygo.Platform.Iam.Interfaces.Rest.Resources;

/// <summary>
///     The signed-in user and its access token. Send the token in the header <c>Authorization: Bearer {token}</c>.
/// </summary>
public record AuthenticatedUserResource(UserResource User, string Token);
