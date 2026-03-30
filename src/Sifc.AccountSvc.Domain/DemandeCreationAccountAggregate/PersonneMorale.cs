
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Interfaces;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Rule;

namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;

public class PersonneMorale : DemandeCreationAccount
{
    public string Denomination { get; private set; }
    public string? Adresse { get; private set; }


    private PersonneMorale()
    {

    }

    private PersonneMorale( string denomination,
          string numDemandeCreation , TypeIdentification typeIdentification, string numeroIdentification, string email, string? adresse, StatusDemandeCreationAccount statusDemandeCreationAccount)
           : base( email, numDemandeCreation, typeIdentification, numeroIdentification, TypeAccount.PersonneMorale, statusDemandeCreationAccount)
    {
        Denomination = denomination;
        Adresse = adresse;
    }


    public static PersonneMorale CreateNew(string denomination,
          string numDemandeCreation, TypeIdentification typeIdentification, string numeroIdentification,
           string email, string? adresse, StatusDemandeCreationAccount statusDemandeCreationAccount , IDemandeCreationAccountCounter demandeCreationAccountCounter)
    {
        CheckRule(new EmailMustBeUniqueRule(email, demandeCreationAccountCounter));
        return new PersonneMorale( denomination, numDemandeCreation, typeIdentification, numeroIdentification ,email, adresse, statusDemandeCreationAccount);
    }
    
    public void EditPersonneMorale(string? adresse)
    {
        Adresse = adresse;
        EditDemandeCreationAccount();
    }
}