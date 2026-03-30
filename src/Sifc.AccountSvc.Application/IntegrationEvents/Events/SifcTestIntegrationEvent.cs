namespace Sifc.AccountSvc.Application.IntegrationEvents.Events;

public record SifcTestIntegrationEvent(Guid DemandeId) : IntegrationEvent;