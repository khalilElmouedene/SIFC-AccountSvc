namespace Sifc.AccountSvc.Domain.PaysAggregate;
public sealed class Pays : AuditableEntity<PaysId>, IAggregateRoot
{
    private Pays() { }

    private Pays(PaysId id, string libelle, string code, string nationalite)
    {
        Id = id;
        Libelle = libelle;
        Code = code;
        Nationalite = nationalite;
    }

    public string Libelle { get; private set; }
    public string Code { get; private set; }
    public string Nationalite { get; private set; }

    #region Methods
    public static Pays CreateNew(PaysId id, string libelle, string code, string nationalite)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(libelle, nameof(libelle));
        ArgumentException.ThrowIfNullOrWhiteSpace(code, nameof(code));
        ArgumentException.ThrowIfNullOrWhiteSpace(nationalite, nameof(nationalite));

        return new Pays( id, libelle, code, nationalite);
    }

    public void Edit(string libelle, string code, string nationalite)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(libelle, nameof(libelle));
        ArgumentException.ThrowIfNullOrWhiteSpace(code, nameof(code));
        ArgumentException.ThrowIfNullOrWhiteSpace(nationalite, nameof(nationalite));

        Libelle = libelle;
        Code = code;
        Nationalite = nationalite;
    }
    #endregion
}
