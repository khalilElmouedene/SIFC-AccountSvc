


    using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;

    namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetAllDemandeCreationAccounts;
public class DemandeCreationAccountDto
{
    public Guid Id { get; set; }
    public string? KeycloakAccountId { get; set; }
    public string? Email { get; set; }
    public string? NodeId { get; set; }
    public string? NumDemandeCreation { get; set; }
    public string? Adresse { get; set; }
    public string? Status { get; set; }
    public int Type { get; set; }

    public DateTimeOffset? Created { get; set; }

    public string? CreatedBy { get; set; }

    public DateTimeOffset? LastModified { get; set; }

    public string? LastModifiedBy { get; set; }
    //PersonneMoraleDto
    public string? Denomination { get; set; }
    public string? NumeroIdentification { get; set; }
    public string? Typepieces { get; set; }

    //PersonnePhysiqueDto
    public string? Nom { get; set; }
    public string? Prenom { get; set; }
    public bool? Etranger { get; set; }

    public string? NationalityLibelle { get; set; }
    public Guid? NationalityId { get; set; }

    public string? Sexe { get; set; }
    public DateTimeOffset? DateNaissance { get; set; }
    public string? LieuNaissance { get; set; }

    public string? Motif { get; set; }
    public List<DemandeCreationAccountHistoriqueDto> Historique {  get; set; } = new List<DemandeCreationAccountHistoriqueDto>();
    public List<FichierDto> Fichiers { get; set; } = new List<FichierDto>();

}
//public class DemandeCreationAccountHistoriqueDto
//{
//    public Guid Id { get; set; }
//    public string? Motif { get; set; }
//    public Guid ValidatorId { get; set; }
//    public string? AncienStatut { get; set; }
//    public string? NouveauStatut { get; set; }
//}
