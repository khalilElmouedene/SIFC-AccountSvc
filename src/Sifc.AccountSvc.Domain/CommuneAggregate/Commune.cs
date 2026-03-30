namespace Sifc.AccountSvc.Domain.CommuneAggregate;
public sealed class Commune : AuditableEntity<CommuneId>, IAggregateRoot
{
    public string Libelle { get; set; }

    private Commune()
    {

    }

    private Commune(CommuneId id, string libelle)
    {
        Id = id;
        Libelle = libelle;
    }

    public static Commune CreateNew(CommuneId id, string libelle)
    {
        return new Commune(id, libelle);
    }

    public void Edit(string libelle)
    {
        Libelle = libelle;
    }
}
