namespace Sifc.AccountSvc.Application.IntegrationEvents.Events;
public record CommuneCreatedEvent(Guid CommuneId, string Name, string Code, Guid ArrondissementId);
