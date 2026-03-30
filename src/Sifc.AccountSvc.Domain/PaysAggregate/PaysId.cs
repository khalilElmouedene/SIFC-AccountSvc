namespace Sifc.AccountSvc.Domain.PaysAggregate;
public record PaysId(Guid Value)
{
    public static PaysId FromValue(Guid Value) => new(Value);
    public static PaysId New() => FromValue(Guid.NewGuid());
}
