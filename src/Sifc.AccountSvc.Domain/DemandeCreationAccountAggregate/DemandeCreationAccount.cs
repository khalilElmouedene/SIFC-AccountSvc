
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Interfaces;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Rule;
using Sifc.AccountSvc.Domain.PaysAggregate;

namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
public abstract class DemandeCreationAccount : AuditableEntity<DemandeCreationAccountId>, IAggregateRoot
{

    public string Email { get; private set; }
    public string? NodeId { get; private set; }
    public string NumDemandeCreation { get; private set; }
    public string NumeroIdentification { get; private set; }
    public string? KeycloakAccountId { get; private set; }

    public StatusDemandeCreationAccount Status { get; private set; }
    public TypeIdentification Typepieces { get; private set; }
    public TypeAccount Type { get; private set; }
    public ICollection<Fichier> Fichiers { get; private set; } = new List<Fichier>();
    public ICollection<DemandeCreationAccountHistorique> DemandeCreationAccountHistoriques { get; private set; } = new List<DemandeCreationAccountHistorique>();

    protected DemandeCreationAccount()
    {
        
    }

    protected DemandeCreationAccount(string email, string numDemandeCreation,  TypeIdentification typeIdentification , string numeroIdentification ,TypeAccount type, StatusDemandeCreationAccount statusDemandeCreationAccount )
    {
        Id = DemandeCreationAccountId.New();
        Email = email;
        NumDemandeCreation = numDemandeCreation;
        Type = type;
        Status = statusDemandeCreationAccount;
        NumeroIdentification = numeroIdentification;
        Typepieces = typeIdentification;
    }

    public static DemandeCreationAccount CreateNewWithPersonnePhysique( string nom, string prenom, TypeIdentification typeIdentification, string numeroIdentification,bool etranger, PaysId? nationality, Sexe sexe, DateTimeOffset dateNaissance, string lieuNaissance,
        string numDemandeCreation, 
           string email, StatusDemandeCreationAccount statusDemandeCreationAccount, IDemandeCreationAccountCounter demandeCreationAccountCounter)
    {
        CheckRule(new NumeroIdentificationMustBeUniqueRule(numeroIdentification, demandeCreationAccountCounter));

        return PersonnePhysique.CreateNew( nom, prenom, typeIdentification, numeroIdentification,etranger, nationality,sexe,dateNaissance,lieuNaissance, numDemandeCreation, email, statusDemandeCreationAccount,demandeCreationAccountCounter);
    }

    public static DemandeCreationAccount CreateNewWithPersonneMorale(
        string denomination, 
        string numDemandeCreation,
        TypeIdentification typeIdentification, string numeroIdentification,
        string email, 
        string? adresse, 
        StatusDemandeCreationAccount statusDemandeCreationAccount, IDemandeCreationAccountCounter demandeCreationAccountCounter)
    {
        CheckRule(new NumeroIdentificationMustBeUniqueRule(numeroIdentification, demandeCreationAccountCounter));

        return PersonneMorale.CreateNew(denomination, numDemandeCreation, typeIdentification, numeroIdentification,email, adresse, statusDemandeCreationAccount,
           demandeCreationAccountCounter );
    }

    public FichierId AddFichierCin(string fileName, TypeIdentification typeIdentification, string nodeId)
    {
        var fichier = Fichier.CreateNew(Id, typeIdentification, fileName, nodeId);
        Fichiers.Add(fichier);
        return fichier.Id;
    }
    public void SetNode(string nodeId)
    {
        NodeId = nodeId;
    }


    public void AccepterDemande(string keycloakAccountId)
    {
        var changeStatus = DemandeCreationAccountHistorique.CreateNew(Id, Status, StatusDemandeCreationAccount.Accepter, null);
        Status = StatusDemandeCreationAccount.Accepter;
        KeycloakAccountId = keycloakAccountId;
        DemandeCreationAccountHistoriques.Add(changeStatus);


    }
    public void RefuseeDemande(string? motif)
    {
        var changeStatus = DemandeCreationAccountHistorique.CreateNew(Id, Status, StatusDemandeCreationAccount.Refusée, motif);
        Status = StatusDemandeCreationAccount.Refusée;
        DemandeCreationAccountHistoriques.Add(changeStatus);



    }

    public void EditDemandeCreationAccount()
    {
        Status = StatusDemandeCreationAccount.Enattente;
    }

}
