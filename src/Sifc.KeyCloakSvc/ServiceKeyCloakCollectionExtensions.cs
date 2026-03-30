using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sifc.KeyCloakSvc.Common;
using Sifc.KeyCloakSvc.Services;

namespace Sifc.KeyCloakSvc;
public static class ServiceKeyCloakCollectionExtensions
{
    public static IServiceCollection AddKeycloakService(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<KeycloakSettings>(
            configuration.GetSection("Keycloak"));
        services.AddHttpClient();

        services.AddScoped<IKeycloakService, KeycloakService>();

        return services;
    }
}
