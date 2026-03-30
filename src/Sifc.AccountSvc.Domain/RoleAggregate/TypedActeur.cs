using Sifc.AccountSvc.Domain.RoleAggregate.Exceptions;

namespace Sifc.AccountSvc.Domain.RoleAggregate;
public class TypedActeur : ValueObject
{
    public string Value { get; private set; }

    public TypedActeur(string value)
    {
        Value = value;
    }

    protected static IEnumerable<TypedActeur> SupportedTypedActeur
    {
        get
        {
            yield return Procasef;
            yield return Public;
            yield return Communal;
            yield return OperateurFoncier;
            yield return Local;
            yield return National;
            yield return Arrondissement;
            yield return Region;
            yield return Departement;
        }
    }

    public static TypedActeur FromValue(string value)
    {
        var type = new TypedActeur(value);
        if (!SupportedTypedActeur.Contains(type))
        {
            throw new UnsupportedTypeActeurException(value);
        }
        return type;
    }

    public static TypedActeur Procasef => new("Procasef");
    public static TypedActeur Public => new("Public");
    public static TypedActeur Communal => new("Communal");
    public static TypedActeur OperateurFoncier => new("OperateurFoncier");
    public static TypedActeur National => new("National");
    public static TypedActeur Local => new("Local");
    public static TypedActeur Arrondissement => new("Arrondissement");
    public static TypedActeur Departement => new("Departement");
    public static TypedActeur Region => new("Region");

}
