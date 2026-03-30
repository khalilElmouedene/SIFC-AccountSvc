namespace Sifc.AccountSvc.Domain.MembersAggregate;
public class TypeFichierMember : ValueObject
{
    private TypeFichierMember(string value)
    {
        Value = value;
    }

    public string Value { get; }
    internal static TypeFichierMember LettreDeNomination => new("LettreDeNomination");
    internal static TypeFichierMember CNI => new("CNI");
    protected static IEnumerable<TypeFichierMember> SupportedTypeFichierPersonnePhysique
    {
        get
        {
            yield return LettreDeNomination;
            yield return CNI;
        }
    }

    public static TypeFichierMember From(string value)
    {
        var status = new TypeFichierMember(value);

        if (!SupportedTypeFichierPersonnePhysique.Contains(status))
        {
            throw new UnsupportedTypeFichierTypeFichierMemberException(value);
        }

        return status;
    }
}

internal class UnsupportedTypeFichierTypeFichierMemberException(string value)
    : Exception($"TypeFichier \"{value}\" is unsupported.")
{
}
