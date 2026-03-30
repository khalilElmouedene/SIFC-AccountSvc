using Microsoft.Extensions.DependencyInjection;
using Sifc.AccountSvc.Application.Features.Members;
using Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetDemandeCreationAccountCounter;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Interfaces;
using Sifc.AccountSvc.Domain.MembersAggregate;
using System.Reflection;

namespace Sifc.AccountSvc.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddCommonSifcApplicationServices(Assembly.GetExecutingAssembly());
        services.AddTransient<IMemberCounter, MemberlCounter>();
        services.AddTransient<IDemandeCreationAccountCounter, GetDemandeCreationAccountCounterQuery>();

        //Todo: Add Microservice ApplicationLayer Services
        return services;
    }
}