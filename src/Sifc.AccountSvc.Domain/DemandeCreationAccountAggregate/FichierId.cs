namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
public record FichierId(Guid Value)
{
    public static FichierId FromValue(Guid Value) => new(Value);
    public static FichierId New() => FromValue(Guid.NewGuid());
}
