using Sifc.AccountSvc.Application.Features.Roles.CreateRole;
using Sifc.AccountSvc.Application.IntegrationEvents.Events.Roles;

namespace Sifc.AccountSvc.Application.Consumers.Roles;
public class RoleCreatedEventConsumer(IMediator mediator) : IConsumer<CreateRoleEvent>
{

    public async Task Consume(ConsumeContext<CreateRoleEvent> context)
    {
        var eventMessage = context.Message;

        ////var command = new CreateRoleCommand(
        ////    eventMessage.RoleId,
        ////    eventMessage.Intitule,
        ////    eventMessage.Groupe,
        ////    eventMessage.Intitule.ToUpperInvariant().Replace(" ", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty),
        ////    eventMessage.Portee,
        ////    eventMessage.Workflow,
        ////    eventMessage.TypedActeur,
        ////    eventMessage.Permissions
        ////);

        ////var result = await mediator.Send(command, context.CancellationToken);

        //Console.WriteLine($"Rôle ajouté dans Service Account avec ID : {result}");
    }
}