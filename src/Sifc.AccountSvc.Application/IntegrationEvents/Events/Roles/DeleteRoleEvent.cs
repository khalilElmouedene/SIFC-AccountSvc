namespace Sifc.AccountSvc.Application.IntegrationEvents.Events.Roles;
public record DeleteRoleEvent(Guid RoleId) : IntegrationEvent;