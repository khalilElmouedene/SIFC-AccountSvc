

namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Interfaces;
public interface IDemandeCreationAccountCounter
{
    //int CounterDemandeCreationAccountByCni(string cni);
    int CounterDemandeCreationAccountByEmail(string email);
    int CounterDemandeCreationAccountByNumeroIdentification(string numeroIdentification);
    //int CounterDemandeCreationAccountByPhoneNumber(string phoneNumber);


}
