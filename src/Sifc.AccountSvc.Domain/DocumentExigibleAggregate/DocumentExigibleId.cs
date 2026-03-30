
namespace Sifc.AccountSvc.Domain.DocumentExigibleAggregate;

public record DocumentExigibleId(Guid Value)
{
    public static DocumentExigibleId FromValue(Guid Value) => new(Value);
    public static DocumentExigibleId New() => FromValue(Guid.NewGuid());
}
