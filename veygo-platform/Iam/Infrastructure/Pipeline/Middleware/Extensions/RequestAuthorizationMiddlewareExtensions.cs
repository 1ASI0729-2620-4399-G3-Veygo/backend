using Veygo.Platform.Iam.Infrastructure.Pipeline.Middleware.Components;

namespace Veygo.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;

/// <summary>
///     Registers <see cref="RequestAuthorizationMiddleware" /> in the request pipeline.
/// </summary>
public static class RequestAuthorizationMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestAuthorization(this IApplicationBuilder builder) =>
        builder.UseMiddleware<RequestAuthorizationMiddleware>();
}
