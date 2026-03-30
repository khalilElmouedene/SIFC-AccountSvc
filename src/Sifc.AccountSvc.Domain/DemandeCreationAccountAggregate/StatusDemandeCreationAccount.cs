

using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Execptions;

namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
public class StatusDemandeCreationAccount : ValueObject
{
    public StatusDemandeCreationAccount(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static StatusDemandeCreationAccount Enattente => new("Enattente");
    public static StatusDemandeCreationAccount Accepter => new("Accepter");
    public static StatusDemandeCreationAccount Refusée => new("Refusée");


    protected static IEnumerable<StatusDemandeCreationAccount> SupportedStatusDemandeCreationAccount
    {
        get
        {
            yield return Enattente;
            yield return Accepter;
            yield return Refusée;
        


        }
    }

    public static StatusDemandeCreationAccount From(string value)
    {
        var status = new StatusDemandeCreationAccount(value);

        if (!SupportedStatusDemandeCreationAccount.Contains(status))
        {
            throw new UnsupportedStatusDemandeCreationAccountException(value);
        }

        return status;
    }
}
