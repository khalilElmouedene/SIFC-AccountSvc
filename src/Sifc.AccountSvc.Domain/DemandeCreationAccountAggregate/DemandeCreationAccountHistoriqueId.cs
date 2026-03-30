namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;

public record DemandeCreationAccountHistoriqueId(Guid Value)
{
    public static DemandeCreationAccountHistoriqueId FromValue(Guid Value) => new(Value);
    public static DemandeCreationAccountHistoriqueId New() => FromValue(Guid.NewGuid());
}