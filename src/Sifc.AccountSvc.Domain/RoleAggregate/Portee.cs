using Sifc.AccountSvc.Domain.RoleAggregate.Exceptions;

namespace Sifc.AccountSvc.Domain.RoleAggregate;
public class Portee : ValueObject
{
    public string Value { get; private set; }

    public Portee(string value)
    {
        Value = value;
    }

    public static Portee Globale => new("Globale");
    public static Portee Locale => new("Locale");

    protected static IEnumerable<Portee> SupportedPortee
    {
        get
        {
            yield return Globale;
            yield return Locale;
        }
    }

    public static Portee FromValue(string value)
    {
        var type = new Portee(value);
        if (!SupportedPortee.Contains(type))
        {
            throw new UnsupportedPorteeException(value);
        }
        return type;
    }


}
