namespace Sifc.AccountSvc.Domain.MembersAggregate;
public record MemberFichierId(Guid Value)
{
    public static MemberFichierId FromValue(Guid Value) => new(Value);
    public static MemberFichierId New() => FromValue(Guid.NewGuid());
}
