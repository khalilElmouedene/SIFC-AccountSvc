
namespace Sifc.AccountSvc.Application.IntegrationEvents.Events;

public record PaysCreatedEvent(Guid PaysId, string Libelle, string Code,string Nationalite)
    : IntegrationEvent;

