
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Interfaces;

namespace Sifc.AccountSvc.Application.Features.DemandeCreationAccounts.GetDemandeCreationAccountCounter;
internal class GetDemandeCreationAccountCounterQuery(IDemandeCreationAccountRepository demandeCreationAccountRepository) : IDemandeCreationAccountCounter
{
    //public  int CounterDemandeCreationAccountByCni(string numeroIdentification)
    //{
    //    return demandeCreationAccountRepository.GetDemandeByGetDemandeByNumeroIdentificationAsyncsync(numeroIdentification).Result;
    //}

    public int CounterDemandeCreationAccountByEmail(string email)
    {
        return demandeCreationAccountRepository.GetDemandeByEmailAsync(email).Result;
    }

    public int CounterDemandeCreationAccountByNumeroIdentification(string numeroIdentification)
    {
        return demandeCreationAccountRepository.GetDemandeByNumeroIdentificationAsync(numeroIdentification).Result;
    }

    //public  int CounterDemandeCreationAccountByPhoneNumber(string phoneNumber)
    //{
    //    return demandeCreationAccountRepository.GetDemandeByPhoneNumberAsyn(phoneNumber).Result;
    //}
}
