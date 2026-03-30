using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sifc.MailingSvc.Config;
using Sifc.MailingSvc.Services;

namespace Sifc.MailingSvc;
public static class ServiceMailingCollectionExtensions
{
    public static IServiceCollection AddMailingService(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<SmtpConfiguration>(
            configuration.GetSection("SmtpSettings"));
        services.AddTransient<IMailService, EmailSender>();
        services.AddTransient<IEmailTemplate, EmailTemplate>();
        return services;
    }
}