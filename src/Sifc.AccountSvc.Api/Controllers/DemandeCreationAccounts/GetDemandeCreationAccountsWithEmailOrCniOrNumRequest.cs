namespace Sifc.AccountSvc.Api.Controllers.DemandeCreationAccounts;

public record GetDemandeCreationAccountsWithEmailOrCniOrNumRequest(
    string? Email,
    string? Cni,
    string? NumeroIdentification,
    string? PhoneNumber);

