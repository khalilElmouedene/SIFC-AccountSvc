
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Interfaces;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Rule;
using Sifc.AccountSvc.Domain.PaysAggregate;

namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;


public class PersonnePhysique : DemandeCreationAccount
{
    public string Nom { get; private set; }
    public string Prenom { get; private set; }
    public PaysId? PaysId { get; private set; }
    public bool Etranger { get; private set; }
    public Sexe  Sexe { get; private set; }
    public DateTimeOffset DateNaissance { get; private set; }
    public string LieuNaissance { get; private set; }


    private PersonnePhysique()
    {

    }

    private PersonnePhysique(
        string nom, string prenom, TypeIdentification typeIdentification, string numeroIdentification, bool etranger, PaysId? nationality, Sexe sexe, DateTimeOffset dateNaissance, string lieuNaissance,
        string numDemandeCreation, 
          string email, StatusDemandeCreationAccount statusDemandeCreationAccount)
        : base( email,  numDemandeCreation, typeIdentification, numeroIdentification, TypeAccount.PersonnePhysique, statusDemandeCreationAccount)
    {
        Nom = nom;
        Prenom = prenom;
        PaysId = nationality;
        Sexe = sexe;
        DateNaissance = dateNaissance;
        LieuNaissance = lieuNaissance;
        Etranger= etranger;
    }

    public static PersonnePhysique CreateNew(
        string nom, string prenom, TypeIdentification typeIdentification, string numeroIdentification, bool etranger, PaysId? nationality, Sexe sexe, DateTimeOffset dateNaissance, string lieuNaissance,
        string numDemandeCreation, string email, StatusDemandeCreationAccount statusDemandeCreationAccount, IDemandeCreationAccountCounter demandeCreationAccountCounter)
    {
        CheckRule(new EmailMustBeUniqueRule(email, demandeCreationAccountCounter));

        return new PersonnePhysique(nom, prenom, typeIdentification, numeroIdentification, etranger, nationality, sexe, dateNaissance, lieuNaissance, numDemandeCreation, email, statusDemandeCreationAccount);
    }

    public void EditPersonnePhysique(string nom, string prenom)
    {
        Nom = nom;
        Prenom = prenom;
        EditDemandeCreationAccount();

    }
}

