using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Localization;
using Veygo.Platform.Iam.Domain.Model.Aggregates;
using Veygo.Platform.Iam.Domain.Model.Errors;
using Veygo.Platform.Shared.Resources.Errors;

namespace Veygo.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;

/// <summary>
///     Requires a signed-in user (a valid <c>Authorization: Bearer</c> token) to use a controller or an action.
/// </summary>
/// <remarks>
///     The user is set by <c>RequestAuthorizationMiddleware</c>. Actions marked with
///     <see cref="AllowAnonymousAttribute" /> are skipped. Without a user, it answers 401 with Problem Details.
/// </remarks>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeAttribute : Attribute, IAuthorizationFilter
{
    /// <summary>Key of the signed-in user in <c>HttpContext.Items</c>.</summary>
    public const string UserItemKey = "User";

    /// <inheritdoc />
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (context.ActionDescriptor.EndpointMetadata.OfType<AllowAnonymousAttribute>().Any()) return;
        if (context.HttpContext.Items[UserItemKey] is User) return;

        var localizer = context.HttpContext.RequestServices.GetRequiredService<IStringLocalizer<ErrorMessages>>();
        var error = IamErrors.Unauthorized;
        var detail = localizer[error.Code];
        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = localizer[$"ErrorType.{error.Type}"].Value,
            Detail = detail.ResourceNotFound ? error.Message : detail.Value,
            Instance = context.HttpContext.Request.Path
        };
        problemDetails.Extensions["code"] = error.Code;
        context.Result = new ObjectResult(problemDetails) { StatusCode = StatusCodes.Status401Unauthorized };
    }
}
