

using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Execptions;

namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;
public class StatusFichier : ValueObject
{
    public StatusFichier(int value)
    {
        Value = value;
    }
    public int Value { get; }
    public static StatusFichier Nouveau => new(1);
    public static StatusFichier Ancien => new(2);

    protected static IEnumerable<StatusFichier> SupportedStatusFichier
    {
        get
        {
            yield return Nouveau;
            yield return Ancien;
        }
    }

    public static StatusFichier From(int value)
    {
        var status = new StatusFichier(value);

        if (!SupportedStatusFichier.Contains(status))
        {
            throw new UnsupportedStatusFichierException(value);
        }

        return status;
    }
}

