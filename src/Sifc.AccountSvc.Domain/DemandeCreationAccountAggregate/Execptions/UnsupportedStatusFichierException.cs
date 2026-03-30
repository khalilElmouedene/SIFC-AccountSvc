

namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Execptions;
internal class UnsupportedStatusFichierException(int value)
    : Exception($"StatusFichier \"{value}\" is unsupported.")
{
}
