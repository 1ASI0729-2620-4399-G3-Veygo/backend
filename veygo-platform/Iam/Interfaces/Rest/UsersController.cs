using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Veygo.Platform.Iam.Application.CommandServices;
using Veygo.Platform.Iam.Application.QueryServices;
using Veygo.Platform.Iam.Domain.Model.Aggregates;
using Veygo.Platform.Iam.Domain.Model.Commands;
using Veygo.Platform.Iam.Domain.Model.Errors;
using Veygo.Platform.Iam.Domain.Model.Queries;
using Veygo.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using Veygo.Platform.Iam.Interfaces.Rest.Resources;
using Veygo.Platform.Iam.Interfaces.Rest.Transform;
using Veygo.Platform.Shared.Interfaces.Rest.Transform;
using Veygo.Platform.Shared.Resources.Errors;

namespace Veygo.Platform.Iam.Interfaces.Rest;

/// <summary>
///     REST controller for users (IAM bounded context): sign-up and account management.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Users")]
public class UsersController(
    IUserCommandService userCommandService,
    IUserQueryService userQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer)
    : ControllerBase
{
    private User? SignedInUser => HttpContext.Items[AuthorizeAttribute.UserItemKey] as User;

    [HttpPost]
    [AllowAnonymous]
    [EndpointSummary("Signs up a new user")]
    [EndpointDescription("Creates a renter or owner account. The password is stored as a BCrypt hash. Then sign in with POST /api/v1/tokens.")]
    [ProducesResponseType(typeof(UserResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult> SignUp([FromBody] SignUpResource resource, CancellationToken cancellationToken)
    {
        var command = UserCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await userCommandService.Handle(command, cancellationToken);
        return result.Match<ActionResult>(
            user => CreatedAtAction(nameof(GetUserById), new { id = user.Id },
                UserResourceFromEntityAssembler.ToResourceFromEntity(user)),
            error => ActionResultFromErrorAssembler.ToActionResultFromError(error, this, errorLocalizer));
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [EndpointSummary("Gets a user by id")]
    [EndpointDescription("Returns the full profile for the signed-in user and the public profile (without private data) for anyone else.")]
    [ProducesResponseType(typeof(UserResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> GetUserById(int id, CancellationToken cancellationToken)
    {
        var user = await userQueryService.Handle(new GetUserByIdQuery(id), cancellationToken);
        if (user is null)
            return ActionResultFromErrorAssembler.ToActionResultFromError(IamErrors.UserNotFound, this, errorLocalizer);
        return Ok(UserResourceFromEntityAssembler.ToResourceFromEntity(user, SignedInUser?.Id == id));
    }

    [HttpPatch("{id:int}")]
    [EndpointSummary("Updates the profile of the signed-in user")]
    [EndpointDescription("Changes personal data, photo or preferences. Fields left out keep their value.")]
    [ProducesResponseType(typeof(UserResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult> UpdateUser(int id, [FromBody] UpdateUserResource resource,
        CancellationToken cancellationToken)
    {
        if (SignedInUser?.Id != id)
            return ActionResultFromErrorAssembler.ToActionResultFromError(IamErrors.NotAccountOwner, this, errorLocalizer);

        var command = UserCommandFromResourceAssembler.ToCommandFromResource(id, resource);
        var result = await userCommandService.Handle(command, cancellationToken);
        return result.Match<ActionResult>(
            user => Ok(UserResourceFromEntityAssembler.ToResourceFromEntity(user)),
            error => ActionResultFromErrorAssembler.ToActionResultFromError(error, this, errorLocalizer));
    }

    [HttpPut("{id:int}/password")]
    [EndpointSummary("Changes the password of the signed-in user")]
    [EndpointDescription("Checks the current password and stores the hash of the new one (at least 8 characters).")]
    [ProducesResponseType(typeof(UserResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> ChangePassword(int id, [FromBody] ChangePasswordResource resource,
        CancellationToken cancellationToken)
    {
        if (SignedInUser?.Id != id)
            return ActionResultFromErrorAssembler.ToActionResultFromError(IamErrors.NotAccountOwner, this, errorLocalizer);

        var command = UserCommandFromResourceAssembler.ToCommandFromResource(id, resource);
        var result = await userCommandService.Handle(command, cancellationToken);
        return result.Match<ActionResult>(
            user => Ok(UserResourceFromEntityAssembler.ToResourceFromEntity(user)),
            error => ActionResultFromErrorAssembler.ToActionResultFromError(error, this, errorLocalizer));
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Deletes the account of the signed-in user")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> DeleteUser(int id, CancellationToken cancellationToken)
    {
        if (SignedInUser?.Id != id)
            return ActionResultFromErrorAssembler.ToActionResultFromError(IamErrors.NotAccountOwner, this, errorLocalizer);

        var result = await userCommandService.Handle(new DeleteUserCommand(id), cancellationToken);
        return result.Match<ActionResult>(
            _ => NoContent(),
            error => ActionResultFromErrorAssembler.ToActionResultFromError(error, this, errorLocalizer));
    }
}
