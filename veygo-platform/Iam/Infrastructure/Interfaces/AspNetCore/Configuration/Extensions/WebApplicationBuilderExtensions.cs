using Veygo.Platform.Iam.Application.CommandServices;
using Veygo.Platform.Iam.Application.Internal.CommandServices;
using Veygo.Platform.Iam.Application.Internal.OutboundServices;
using Veygo.Platform.Iam.Application.Internal.QueryServices;
using Veygo.Platform.Iam.Application.QueryServices;
using Veygo.Platform.Iam.Domain.Repositories;
using Veygo.Platform.Iam.Infrastructure.Hashing.BCrypt.Services;
using Veygo.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Veygo.Platform.Iam.Infrastructure.Tokens.Jwt.Configuration;
using Veygo.Platform.Iam.Infrastructure.Tokens.Jwt.Services;
using Veygo.Platform.Iam.Interfaces.ACL;
using Veygo.Platform.Iam.Interfaces.ACL.Internal;

namespace Veygo.Platform.Iam.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;

/// <summary>
///     Dependency injection configuration of the IAM bounded context.
/// </summary>
public static class WebApplicationBuilderExtensions
{
    public static void AddIamContextServices(this WebApplicationBuilder builder)
    {
        // JWT settings: the application does not start without a secret of at least 32 characters
        builder.Services.AddOptions<TokenSettings>()
            .Bind(builder.Configuration.GetSection("TokenSettings"))
            .Validate(settings => settings.Secret.Length >= TokenSettings.MinSecretLength,
                $"TokenSettings:Secret must have at least {TokenSettings.MinSecretLength} characters (set TokenSettings__Secret).")
            .Validate(settings => settings.ExpirationDays > 0, "TokenSettings:ExpirationDays must be positive.")
            .ValidateOnStart();

        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IUserCommandService, UserCommandService>();
        builder.Services.AddScoped<IUserQueryService, UserQueryService>();
        builder.Services.AddScoped<IHashingService, HashingService>();
        builder.Services.AddScoped<ITokenService, TokenService>();
        builder.Services.AddScoped<ExternalReputationService>();
        builder.Services.AddScoped<IIamContextFacade, IamContextFacade>();
    }
}
