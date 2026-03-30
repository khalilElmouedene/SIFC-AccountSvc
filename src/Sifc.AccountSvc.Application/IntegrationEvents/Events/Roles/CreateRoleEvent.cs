namespace Sifc.AccountSvc.Application.IntegrationEvents.Events.Roles;
public record CreateRoleEvent(Guid RoleId,
    string Intitule,
    string[] Groupe,
    string Portee,
    string Workflow,
    string TypedActeur,
    string[] Permissions) : IntegrationEvent;
