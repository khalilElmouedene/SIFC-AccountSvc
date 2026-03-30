namespace Sifc.AccountSvc.Kafka.EventBus;

public record MemberCreatedEvent(
    Guid MemberId,
    string PhoneNumber,
    string Email,
    string Nom,
    string Prenom,
    string? KeycloakAccountId,
    string MemberRole,
    Guid CommuneId
    );