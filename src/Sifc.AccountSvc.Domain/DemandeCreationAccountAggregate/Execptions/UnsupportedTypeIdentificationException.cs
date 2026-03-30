namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Execptions;

internal class UnsupportedTypeIdentificationException(string value)
    : Exception($"TypeIdentification \"{value}\" is unsupported.")
{
}