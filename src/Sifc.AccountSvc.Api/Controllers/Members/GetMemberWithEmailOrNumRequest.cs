namespace Sifc.AccountSvc.Api.Controllers.AggentsCommunals;

public record GetMemberWithEmailOrNumRequest(
    string? Email,
    string? Num);
