
using Sifc.AccountSvc.Application.Features.Pays.CreatePays;
using Sifc.AccountSvc.Application.IntegrationEvents.Events;

namespace Sifc.AccountSvc.Application.Consumers.Communes;

public class PaysCreatedEventConsumer : IConsumer<PaysCreatedEvent>
{
    private readonly IMediator _mediator;

    public PaysCreatedEventConsumer(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task Consume(ConsumeContext<PaysCreatedEvent> context)
    {
        var eventMessage = context.Message;

        // Créez et envoyez la commande
        var command = new CreatePaysCommand(
            eventMessage.PaysId,
            eventMessage.Libelle,
            eventMessage.Code,
            eventMessage.Nationalite
        );

        var result = await _mediator.Send(command, context.CancellationToken);

        Console.WriteLine($"Pays ajoutée dans Service AccountSvc avec ID : {result}");
    }
}