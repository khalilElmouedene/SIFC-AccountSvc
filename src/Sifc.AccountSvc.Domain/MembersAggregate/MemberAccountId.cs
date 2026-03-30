namespace Sifc.AccountSvc.Domain.MembersAggregate;
public record MemberAccountId(Guid Value)
{
    public static MemberAccountId FromValue(Guid Value) => new(Value);
    public static MemberAccountId New() => FromValue(Guid.NewGuid());
}
