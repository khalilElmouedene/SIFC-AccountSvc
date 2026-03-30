

using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Execptions;

namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
public class Sexe : ValueObject
{
    public Sexe(string value)
    {
        Value = value;
    }
    public string Value { get; }

    internal static Sexe Homme => new("Homme");

    internal static Sexe Femme => new("Femme");
    protected static IEnumerable<Sexe> SupportedSexe
    {
        get
        {
            yield return Homme;
            yield return Femme;
        }
    }
    public static Sexe From(string value)
    {
        var sexe = new Sexe(value);

        if (!SupportedSexe.Contains(sexe))
        {
            throw new UnsupportedSexeException(value);
        }

        return sexe;
    }



}

