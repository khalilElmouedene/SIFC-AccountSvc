
namespace Sifc.AccountSvc.Domain.DocumentExigibleAggregate;
public sealed class DocumentExigible : AuditableEntity<DocumentExigibleId>, IAggregateRoot
{
    public string Piece { get; private set; }
    public string TypeDemandeur { get; private set; }

    private DocumentExigible()
    {
        
    }
    private DocumentExigible(DocumentExigibleId id, string piece, string typeDemandeur)
    {
        Id = id;
        Piece = piece;
        TypeDemandeur = typeDemandeur;
    }

    public static DocumentExigible CreateNew(DocumentExigibleId id, string piece, string typeDemandeur)
    {
        return new DocumentExigible(id, piece, typeDemandeur);
    }

    public void Edit(string piece, string typeDemandeur)
    {
        Piece = piece;
        TypeDemandeur = typeDemandeur;
    }


}
