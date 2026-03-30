namespace Sifc.AccountSvc.Domain.TypeDocumentAggregate;

public record TypeDocumentId(Guid Value)
{
    public static TypeDocumentId FromValue(Guid Value) => new(Value);
    public static TypeDocumentId New() => FromValue(Guid.NewGuid());
}
