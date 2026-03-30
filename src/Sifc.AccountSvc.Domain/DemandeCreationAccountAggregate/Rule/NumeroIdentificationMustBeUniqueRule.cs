using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Interfaces;

namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Rule;

internal class NumeroIdentificationMustBeUniqueRule : IBusinessRule
{
    private readonly string _numeroIdentification;
    private readonly IDemandeCreationAccountCounter _demandeCreationAccountCounter;

    public NumeroIdentificationMustBeUniqueRule(string numeroIdentification, IDemandeCreationAccountCounter demandeCreationAccountCounter)
    {
        _numeroIdentification = numeroIdentification;
        _demandeCreationAccountCounter = demandeCreationAccountCounter;
    }

    public string Message => "Le numéro d'identification existe déjà.";

    public bool IsBroken() => _demandeCreationAccountCounter.CounterDemandeCreationAccountByNumeroIdentification(_numeroIdentification) > 0;
}

