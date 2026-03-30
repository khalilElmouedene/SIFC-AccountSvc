using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sifc.AccountSvc.Application.Consumers.Communes;
using Sifc.AccountSvc.Application.Consumers.Roles;
using Sifc.AccountSvc.Application.IntegrationEvents.Events;
using Sifc.AccountSvc.Application.IntegrationEvents.Events.Members;
using Sifc.AccountSvc.Application.IntegrationEvents.Events.Roles;
using Sifc.AccountSvc.Domain.CommuneAggregate;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
using Sifc.AccountSvc.Domain.MembersAggregate;
using Sifc.AccountSvc.Domain.PaysAggregate;
using Sifc.AccountSvc.Domain.RoleAggregate;
using Sifc.AccountSvc.Infrastructure.Data;
using Sifc.AccountSvc.Infrastructure.Data.Domains.Communes;
using Sifc.AccountSvc.Infrastructure.Data.Domains.DemandeCreationAccounts;
using Sifc.AccountSvc.Infrastructure.Data.Domains.Members;
using Sifc.AccountSvc.Infrastructure.Data.Domains.Pays;
using Sifc.AccountSvc.Infrastructure.Data.Domains.Roles;
using Sifc.AccountSvc.Infrastructure.Identity;

namespace Sifc.AccountSvc.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCommonSifcInfrastructureServices();

        //Todo: Add Microservice InfrastructureLayer Services

        services.AddApplicationDbContext(configuration);

        services.AddRepositories();
        services.AddHttpContextAccessor();
        services.AddTransient<ICurrentUserService, CurrentUserService>();

        services.AddMessageBroker(configuration);

        return services;
    }

    private static IServiceCollection AddApplicationDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        ArgumentNullException.ThrowIfNull(connectionString, nameof(connectionString));
        services.AddScoped<ISqlConnectionFactory>(_ => new SqlConnectionFactory(connectionString));

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
            options.UseNpgsql(connectionString,
                sqloptions => sqloptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));
        });

        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<ApplicationDbContext>());

        services.AddScoped<ApplicationDbContextInitialiser>();

        return services;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IMemberRepository, MemberRepository>();
        services.AddScoped<ICommuneRepository, CommuneRepository>();
        services.AddTransient<IDemandeCreationAccountRepository, DemandeCreationAccountRepository>();
        services.AddTransient<IPaysRepository, PaysRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();


        return services;
    }

    private static IServiceCollection AddMessageBroker(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddKafkaMessageBroker(
            options =>
            {
                options.BootstrapServers = configuration["Kafka:BootstrapServers"] ?? "localhost:9092";
            },
            configureConsumers: x =>
            {
                x.AddProducer<MemberCreatedEvent>(configuration["Kafka:AccountCreateMember"]);
                x.AddProducer<MemberUpdatedEvent>(configuration["Kafka:AccountUpdateMember"]);
                x.AddProducer<MemberDeletedEvent>(configuration["Kafka:AccountDeleteMember"]);
                x.AddConsumer<RoleCreatedEventConsumer>();
                x.AddConsumer<RoleUpdatedEventConsumer>();
                x.AddConsumer<CommuneCreatedEventConsumer>();
                x.AddConsumer<PaysCreatedEventConsumer>();

            },
            configureTopics: (context, kafka) =>
            {
                kafka.TopicEndpoint<CommuneCreatedEvent>(configuration["Kafka:FirstTopic"], configuration["Kafka:GroupId"], e =>
                {
                    e.ConfigureConsumer<CommuneCreatedEventConsumer>(context);
                });

                kafka.TopicEndpoint<PaysCreatedEvent>(configuration["Kafka:ThirdTopic"], configuration["Kafka:GroupId"], e =>
                {
                    e.ConfigureConsumer<PaysCreatedEventConsumer>(context);
                });

                kafka.TopicEndpoint<CreateRoleEvent>(configuration["Kafka:AdministrationCreateRole"], configuration["Kafka:GroupId"], e =>
                {
                    e.ConfigureConsumer<RoleCreatedEventConsumer>(context);
                });

                kafka.TopicEndpoint<UpdateRoleEvent>(configuration["Kafka:AdministrationUpdateRole"], configuration["Kafka:GroupId"], e =>
                {
                    e.ConfigureConsumer<RoleUpdatedEventConsumer>(context);
                });
            });

        return services;
    }

    public static async Task MigrateDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await dbContext.Database.MigrateAsync();
    }
}