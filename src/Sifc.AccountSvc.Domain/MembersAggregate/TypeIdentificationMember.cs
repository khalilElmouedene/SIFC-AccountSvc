using Sifc.AccountSvc.Domain.DemandeCreationAccountAggregate.Execptions;

namespace Sifc.AccountSvc.Domain.MembersAggregate;
public class TypeIdentificationMember: ValueObject
{
    private TypeIdentificationMember(string value)
    {
        Value = value;
    }

    public string Value { get; }
    internal static TypeIdentificationMember Autre => new("Autre");
    internal static TypeIdentificationMember CIN => new("CIN");
    internal static TypeIdentificationMember PASSEPORT => new("PASSEPORT");
    protected static IEnumerable<TypeIdentificationMember> SupportedTypeIdentification
    {
        get
        {
            yield return Autre;
            yield return CIN;
            yield return PASSEPORT;
        }
    }

    public static TypeIdentificationMember From(string value)
    {
        var status = new TypeIdentificationMember(value);

        if (!SupportedTypeIdentification.Contains(status))
        {
            throw new UnsupportedTypeIdentificationException(value);
        }

        return status;
    }
}
