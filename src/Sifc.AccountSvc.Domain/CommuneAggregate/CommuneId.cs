namespace Sifc.AccountSvc.Domain.CommuneAggregate;
public record CommuneId(Guid Value)
{
    public static CommuneId FromValue(Guid Value) => new(Value);
    public static CommuneId New() => FromValue(Guid.NewGuid());
}
