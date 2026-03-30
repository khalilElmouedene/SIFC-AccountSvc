namespace Sifc.AccountSvc.Api.Controllers.DemandeCreationAccounts;

public record GetDemandeCreationAccountsRequest(string? Sort, int? Take = 10, int? Skip = 0, string? Status = null,
    int? Type = null,
    string? CreatedBy = null,
    string? KeycloakAccountId = null,
    string? SearchTerm = null);
