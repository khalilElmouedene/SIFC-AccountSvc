namespace Sifc.AccountSvc.Domain.MembersAggregate;
public record MemberId(Guid Value)
{
    public static MemberId FromValue(Guid Value) => new(Value);
    public static MemberId New() => FromValue(Guid.NewGuid());
}
