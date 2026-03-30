namespace Sifc.AccountSvc.Domain.RoleAggregate;
public record RoleId(Guid Value)
{
    public static RoleId FromValue(Guid Value) => new(Value);
    public static RoleId New() => FromValue(Guid.NewGuid());
}
