

namespace Sifc.AccountSvc.Application.IntegrationEvents.Events.Members;


public record MemberDeletedEvent(Guid MemberId) : IntegrationEvent;