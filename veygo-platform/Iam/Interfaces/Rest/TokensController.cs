using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Veygo.Platform.Iam.Application.CommandServices;
using Veygo.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using Veygo.Platform.Iam.Interfaces.Rest.Resources;
using Veygo.Platform.Iam.Interfaces.Rest.Transform;
using Veygo.Platform.Shared.Interfaces.Rest.Transform;
using Veygo.Platform.Shared.Resources.Errors;

namespace Veygo.Platform.Iam.Interfaces.Rest;

/// <summary>
///     REST controller for access tokens (IAM bounded context): sign-in.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Authentication")]
public class TokensController(
    IUserCommandService userCommandService,
    IStringLocalizer<ErrorMessages> errorLocalizer)
    : ControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    [EndpointSummary("Signs in")]
    [EndpointDescription("Checks the email and password and returns the user with a JWT access token. Send it in the header 'Authorization: Bearer {token}'.")]
    [ProducesResponseType(typeof(AuthenticatedUserResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> SignIn([FromBody] SignInResource resource, CancellationToken cancellationToken)
    {
        var command = UserCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await userCommandService.Handle(command, cancellationToken);
        return result.Match<ActionResult>(
            signedIn => Ok(UserResourceFromEntityAssembler.ToAuthenticatedResource(signedIn.User, signedIn.Token)),
            error => ActionResultFromErrorAssembler.ToActionResultFromError(error, this, errorLocalizer));
    }
}
