using Sifc.AccountSvc.Api;
using Sifc.AccountSvc.Application;
using Sifc.AccountSvc.Infrastructure;
using Sifc.AlfrescoSvc.Configuration;
using Sifc.AlfrescoSvc;
using Sifc.KeyCloakSvc;
using Sifc.MailingSvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using Sifc.AccountSvc.Api.ConfigurationOptions;
using Microsoft.Extensions.Logging;
using Sifc.AccountSvc.Infrastructure.Data;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// Load configuration from appsettings.json and environment variables
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables(); // Add this line to load environment variables

// Bind appsettings.json to AppSettings
var appSettings = new AppSettings();
builder.Configuration.Bind(appSettings);

// Add services to the container.
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddKeycloakService(builder.Configuration);
builder.Services.AddMailingService(builder.Configuration);
builder.Services.AddWebApiServices();


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Authentication:Authority"];
        options.Audience = "account";
        options.RequireHttpsMetadata = true;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Authentication:Authority"],
            ValidateAudience = true,
            ValidAudience = "account",
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                if (context?.Principal?.Identity is ClaimsIdentity claimsIdentity)
                {
                    var potentialUserIdClaim = claimsIdentity.Claims.FirstOrDefault(c =>
                        c.Type == "sub" ||
                        c.Type == ClaimTypes.NameIdentifier ||
                        c.Type == "nameidentifier" ||
                        c.Type == ClaimTypes.Sid ||
                        c.Type.EndsWith("/identity/claims/nameidentifier") ||
                        c.Type.Contains("nameidentifier")
                    );

                    if (potentialUserIdClaim != null)
                    {
                        claimsIdentity.AddClaim(new Claim("userId", potentialUserIdClaim.Value));
                    }

                    var realmAccessClaim = claimsIdentity.Claims
                        .FirstOrDefault(c => c.Type == "realm_access");

                    if (realmAccessClaim != null)
                    {
                        var realmAccess = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string[]>>(realmAccessClaim.Value);
                        if (realmAccess.ContainsKey("roles"))
                        {
                            foreach (var role in realmAccess["roles"])
                            {
                                claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, role));
                            }
                        }
                    }
                }


            }
        };
    });

// Add authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy =>
        policy.RequireRole("admin"));
});

// Add Alfresco settings
builder.Services.Configure<AlfrescoSettings>(builder.Configuration.GetSection("Alfresco"));

// Add Alfresco service
builder.Services.AddHttpClient<IAlfrescoService, AlfrescoService>(client =>
{
    var alfrescoSettings = builder.Configuration.GetSection("Alfresco").Get<AlfrescoSettings>();
    client.BaseAddress = new Uri(alfrescoSettings.BaseUrl);
});

var app = builder.Build();

await EnsureDb(app.Services, app.Logger);

// Configure the HTTP request pipeline.
app.MapHealthChecks("/healthz");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//remove https all containers are behing a proxy in all env,thats ensure secure communicaition
//app.UseHttpsRedirection();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

app.UseAuthentication();
app.UseAuthorization();

app.UseExceptionHandler();

app.MapControllers();

app.Run();

async Task EnsureDb(IServiceProvider service, ILogger logger)
{
    using var scope = service.CreateScope();
    var scopedProvider = scope.ServiceProvider;
    await scope.ServiceProvider.MigrateDatabaseAsync();

    try
    {
        await AccountContextSeed.InitializeAsync(scopedProvider);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred seeding the DB.");
    }
}
