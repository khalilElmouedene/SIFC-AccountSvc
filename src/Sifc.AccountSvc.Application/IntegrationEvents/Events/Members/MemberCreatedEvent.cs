namespace Sifc.AccountSvc.Application.IntegrationEvents.Events.Members;

public record MemberCreatedEvent(
    Guid MemberId,
    string PhoneNumber,
    string Email,
    string Username,
    string Nom,
    string Prenom,
    string Sexe,
    string NumeroIdentification,
    string TypeIdentification,
    DateTimeOffset? DateNaissance,
    string[]? Roles,
    string KeycloakAccountId,
    string NodeId,
    bool Status
    ) : IntegrationEvent;