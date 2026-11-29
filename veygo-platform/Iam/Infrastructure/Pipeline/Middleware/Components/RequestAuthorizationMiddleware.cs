using Veygo.Platform.Iam.Application.Internal.OutboundServices;
using Veygo.Platform.Iam.Application.QueryServices;
using Veygo.Platform.Iam.Domain.Model.Queries;
using Veygo.Platform.Iam.Infrastructure.Pipeline.Middleware.Attributes;

namespace Veygo.Platform.Iam.Infrastructure.Pipeline.Middleware.Components;

/// <summary>
///     Reads the <c>Authorization: Bearer</c> token of each request and, when it is valid, sets the signed-in user
///     in <c>HttpContext.Items["User"]</c>.
/// </summary>
/// <remarks>
///     It never rejects a request by itself: <see cref="AuthorizeAttribute" /> decides which endpoints need a user.
/// </remarks>
public class RequestAuthorizationMiddleware(RequestDelegate next)
{
    private const string BearerPrefix = "Bearer ";

    public async Task InvokeAsync(HttpContext context, ITokenService tokenService, IUserQueryService userQueryService)
    {
        var header = context.Request.Headers.Authorization.FirstOrDefault();
        if (header is not null && header.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            var userId = await tokenService.ValidateToken(header[BearerPrefix.Length..].Trim());
            if (userId.HasValue)
            {
                var user = await userQueryService.Handle(new GetUserByIdQuery(userId.Value), context.RequestAborted);
                if (user is not null) context.Items[AuthorizeAttribute.UserItemKey] = user;
            }
        }

        await next(context);
    }
}
