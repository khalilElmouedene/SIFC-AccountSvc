using Sifc.AccountSvc.Application.Features.Members.KeycloackMember;

namespace Sifc.AccountSvc.Application.Features.Members.GetMemberByKeycloakId;

public record GetMemberByKeycloakIdQuery(string KeycloakId) : IQuery<GetMemberKeycloackDto?>;