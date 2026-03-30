

namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Execptions;

internal class UnsupportedSexeException(string value)
    : Exception($"Unsupported Sexe Exception\"{value}\" is unsupported.")
{
}