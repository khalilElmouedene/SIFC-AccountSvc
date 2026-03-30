

namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
public class DemandeCreationAccountHistorique : AuditableEntity<DemandeCreationAccountHistoriqueId>
{
    public DemandeCreationAccountId DemandeCreationAccountId { get; private set; }
    public string? Motif { get; private set; }
    public Guid ValidatorId { get; private set; }
    public StatusDemandeCreationAccount AncienStatut { get; private set; }
    public StatusDemandeCreationAccount NouveauStatut { get; private set; }


    private DemandeCreationAccountHistorique()
    {

    }
    private DemandeCreationAccountHistorique(DemandeCreationAccountId demandeCreationAccountId, StatusDemandeCreationAccount ancienStatut, StatusDemandeCreationAccount nouveauStatut, string? motif)
    {
        Id = DemandeCreationAccountHistoriqueId.New();
        DemandeCreationAccountId = demandeCreationAccountId;
        Motif = motif;
        AncienStatut = ancienStatut;
        NouveauStatut = nouveauStatut;
    }

    public static DemandeCreationAccountHistorique CreateNew(DemandeCreationAccountId demandeCreationAccountId, StatusDemandeCreationAccount ancienStatut, StatusDemandeCreationAccount nouveauStatut, string? motif)
    {
        return new DemandeCreationAccountHistorique(demandeCreationAccountId,  ancienStatut, nouveauStatut, motif);
    }
}
