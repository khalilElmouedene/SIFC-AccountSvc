using Sifc.AccountSvc.Application.Features.Roles.UpdateRole;
using Sifc.AccountSvc.Application.IntegrationEvents.Events.Roles;

namespace Sifc.AccountSvc.Application.Consumers.Roles;
public class RoleUpdatedEventConsumer(IMediator mediator) : IConsumer<UpdateRoleEvent>
{
    public async Task Consume(ConsumeContext<UpdateRoleEvent> context)
    {
        var eventMessage = context.Message;

        var command = new UpdateRoleCommand(
            eventMessage.RoleId,
            eventMessage.Portee,
            eventMessage.Workflow,
            eventMessage.Groupe,
            eventMessage.TypedActeur,
            eventMessage.Permissions
        );

        await mediator.Send(command, context.CancellationToken);

        Console.WriteLine($"Rôle mis à jour dans Service Account avec ID : {eventMessage.RoleId}");
    }
}
