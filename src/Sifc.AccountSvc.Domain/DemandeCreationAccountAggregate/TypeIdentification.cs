
using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Execptions;

namespace Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate;

public class TypeIdentification : ValueObject
{
    private TypeIdentification(string value)
    {
        Value = value;
    }

    public string Value { get; }

    internal static TypeIdentification RC => new("RC");

    internal static TypeIdentification NINEA => new("NINEA");
    internal static TypeIdentification CNI => new("CNI");
    internal static TypeIdentification Passeport => new("Passeport");
    internal static TypeIdentification Autre => new("Autre");
    protected static IEnumerable<TypeIdentification> SupportedTypeIdentification
    {
        get
        {
            yield return RC;
            yield return NINEA;
            yield return Autre;
            yield return CNI;
            yield return Passeport;
        }
    }

    public static TypeIdentification From(string value)
    {
        var status = new TypeIdentification(value);

        if (!SupportedTypeIdentification.Contains(status))
        {
            throw new UnsupportedTypeIdentificationException(value);
        }

        return status;
    }
}