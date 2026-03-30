namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Execptions;

internal class UnsupportedStatusDemandeCreationAccountException(string value)
    : Exception($"Status Demande Creation Account \"{value}\" is unsupported.")
{
}