namespace Sifc.AccountSvc.Api.Controllers.Members;

public record GetAllMembersRequest(
    Guid? CommuneId,
    List<string>? MemberRole,
    bool? Status,
    string? Sort, string? SearchTerm, int Take = 10, int Skip = 0);
