using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Interfaces;

namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Rule;

internal class EmailMustBeUniqueRule : IBusinessRule
{
    private readonly string _email;
    private readonly IDemandeCreationAccountCounter _demandeCreationAccountCounter;

    public EmailMustBeUniqueRule(string email, IDemandeCreationAccountCounter demandeCreationAccountCounter)
    {
        _email = email;
        _demandeCreationAccountCounter = demandeCreationAccountCounter;
    }

    public string Message => "L'adresse e-mail existe déjà.";

    public bool IsBroken() => _demandeCreationAccountCounter.CounterDemandeCreationAccountByEmail(_email) > 0;
}
