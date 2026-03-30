using Sifc.AccountSvc.Domain.MembersAggregate.Exeptions;

namespace Sifc.AccountSvc.Domain.MembersAggregate;
/// <summary>
/// Représente le rôle d'un membre dans le système.
/// </summary>
public class MembersRole : ValueObject
{
    public string Value { get; }

    private MembersRole(string value)
    {
        Value = value;
    }

    public static MembersRole Role_Admin_Communal => new("Role_Admin_Communal");
    public static MembersRole Role_Maire => new("Role_Maire");
    public static MembersRole Role_Representant_Etat => new("Role_Representant_Etat");
    public static MembersRole Role_Secretaire_Communal => new("Role_Secretaire_Communal");
    public static MembersRole Role_Super_Admin => new("Role_Super_Admin");

    /// <summary>
    /// Obtient les rôles de membres supportés.
    /// </summary>
    protected static IEnumerable<MembersRole> SupportedMemberRoles
    {
        get
        {
            yield return Role_Admin_Communal;
            yield return Role_Maire;
            yield return Role_Representant_Etat;
            yield return Role_Secretaire_Communal;
            yield return Role_Super_Admin;
        }
    }

    /// <summary>
    /// Crée une instance de <see cref="MembersRole"/> à partir d'une valeur de chaîne.
    /// </summary>
    /// <param name="value">La valeur du rôle.</param>
    /// <returns>Une instance de <see cref="MembersRole"/>.</returns>
    /// <exception cref="UnsupportedMemberRoleExceptio">Lancé si le rôle n'est pas supporté.</exception>
    public static MembersRole From(string value)
    {
        var role = new MembersRole(value);

        if (!SupportedMemberRoles.Contains(role))
        {
            throw new UnsupportedMemberRoleExceptio(value);
        }
        return role;
    }

   
}
