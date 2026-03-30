
namespace Sifc.AccountSvc.Domain.TypeDocumentAggregate;
public sealed class TypeDocument : AuditableEntity<TypeDocumentId>, IAggregateRoot
{
    public string Libelle { get; private set; }
    private TypeDocument()
    {
    }
    private TypeDocument(TypeDocumentId id, string libelle)
    {
        Id = id;
        Libelle = libelle;
    }
    public static TypeDocument CreateNew(TypeDocumentId id, string libelle)
    {
        return new TypeDocument(id, libelle);
    }
    public void Edit(string libelle)
    {
        Libelle = libelle;
    }
}
