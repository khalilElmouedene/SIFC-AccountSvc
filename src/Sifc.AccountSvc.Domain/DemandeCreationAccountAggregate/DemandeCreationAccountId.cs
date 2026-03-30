namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;

public record DemandeCreationAccountId(Guid Value)
{
    public static DemandeCreationAccountId FromValue(Guid Value) => new(Value);
    public static DemandeCreationAccountId New() => FromValue(Guid.NewGuid());
}
