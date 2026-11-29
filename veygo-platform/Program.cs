using Veygo.Platform.Booking.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;
using Veygo.Platform.Communication.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;
using Veygo.Platform.Engagement.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;
using Veygo.Platform.Fleet.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;
using Veygo.Platform.Iam.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;
using Veygo.Platform.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using Veygo.Platform.Notification.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;
using Veygo.Platform.Reputation.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;
using Veygo.Platform.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using Veygo.Platform.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;
using Veygo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Veygo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Seeding;
using SharedConfiguration = Veygo.Platform.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions.WebApplicationBuilderExtensions;
using Scalar.AspNetCore;
using Microsoft.OpenApi;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Lowercase URLs and kebab-case controller routes (e.g. /api/v1/blocked-dates)
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()));

// Localization of error messages (Shared/Resources/Errors/ErrorMessages*.resx)
builder.Services.AddLocalization();

// OpenAPI document (/openapi/v1.json) and Scalar API reference (/scalar)
builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
{
    document.Info.Title = "Veygo Platform API";
    document.Info.Description =
        "RESTful API of Veygo (Zyntra): vehicle rental marketplace. Bounded contexts: IAM, Fleet, Booking, Engagement, Reputation, Communication and Notification. " +
        "Sign in with POST /api/v1/tokens and send the token in the header 'Authorization: Bearer {token}'.";

    // JWT bearer authentication, so the token can be entered in the API reference
    document.Components ??= new OpenApiComponents();
    document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
    document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Access token returned by POST /api/v1/tokens."
    };
    document.Security ??= [];
    document.Security.Add(new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference("Bearer", document)] = [] });
    return Task.CompletedTask;
}));

// Bounded contexts
builder.AddSharedContextServices();
builder.AddIamContextServices();
builder.AddFleetContextServices();
builder.AddBookingContextServices();
builder.AddEngagementContextServices();
builder.AddReputationContextServices();
builder.AddCommunicationContextServices();
builder.AddNotificationContextServices();

var app = builder.Build();

// Create the database schema and load the sample users and data (Database:SeedSampleData)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();
    if (app.Configuration.GetValue<bool>("Database:SeedSampleData"))
    {
        var seeder = scope.ServiceProvider.GetRequiredService<SampleDataSeeder>();
        await seeder.SeedUsersAsync(Path.Combine(AppContext.BaseDirectory, "SampleData", "veygo-sample-users.json"));
        await seeder.SeedAsync(Path.Combine(AppContext.BaseDirectory, "SampleData", "veygo-sample-data.json"));
    }
}

// Localization runs first so errors and documentation follow the Accept-Language header
string[] supportedCultures = ["en", "en-US", "es", "es-PE"];
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);
localizationOptions.ApplyCurrentCultureToResponseHeaders = true;
app.UseRequestLocalization(localizationOptions);

app.UseExceptionHandler();
app.UseCors(SharedConfiguration.WebApplicationCorsPolicy);

// Reads the Authorization: Bearer token and sets the signed-in user ([Authorize] endpoints require one)
app.UseRequestAuthorization();

app.MapOpenApi();
app.MapScalarApiReference();
app.MapControllers();

app.Run();
