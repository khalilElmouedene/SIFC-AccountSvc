using Sifc.AccountSvc.Application.Features.Communes.CreateCommune;
using Sifc.AccountSvc.Application.IntegrationEvents.Events;

namespace Sifc.AccountSvc.Application.Consumers.Communes;
public class CommuneCreatedEventConsumer(IMediator mediator) : IConsumer<CommuneCreatedEvent>
{

    public async Task Consume(ConsumeContext<CommuneCreatedEvent> context)
    {
        var eventMessage = context.Message;

        var command = new CreateCommuneCommand(
            eventMessage.CommuneId,
            eventMessage.Name
        );

        var result = await mediator.Send(command, context.CancellationToken);

        Console.WriteLine($"Commune ajoutée dans Service Account avec ID : {result}");
    }
}
