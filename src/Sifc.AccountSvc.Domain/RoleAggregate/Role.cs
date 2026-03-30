using Sifc.AccountSvc.Domain.RoleAggregate.Rules;

namespace Sifc.AccountSvc.Domain.RoleAggregate;
public sealed class Role : AuditableEntity<RoleId>, IAggregateRoot
{
    public string Intitule { get; private set; }
    public string Code { get; private set; }
    public string[]? Groupe { get; private set; }
    public string CodeTypeActeur { get; private set; }
    public Portee Portee { get; private set; }
    public string Workflow { get; private set; }
    public TypedActeur TypedActeur { get; private set; }
    public string[] Permissions { get; private set; } = Array.Empty<string>();
    public bool IsSystemGenerated { get; private set; }

    private Role()
    {
        // EF Core requires a parameterless constructor
    }

    private Role(
        RoleId id,
        string intitule,
        string[]? groupe,
        string code,
        string codeTypeActeur,
        Portee portee,
        string workflow,
        TypedActeur typedActeur,
        string[] permissions,
        bool isSystemGenerated = false)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id), "RoleId cannot be null.");
        Intitule = intitule;
        Code = code;
        Portee = portee;
        Workflow = workflow;
        TypedActeur = typedActeur;
        CodeTypeActeur = codeTypeActeur;
        Groupe = groupe;
        Permissions = permissions;
        IsSystemGenerated = isSystemGenerated;
    }

    public static Role Create(
        RoleId id,
        string intitule, 
        string[]? groupe, 
        string code, 
        string codeTypeActeur, 
        Portee portee, 
        string workflow, 
        TypedActeur typedActeur,
        string[] permissions,
        IRoleRepository roleRepository,
        bool isSystemGenerated = false)
    {
        if (string.IsNullOrWhiteSpace(intitule))
            throw new ArgumentException("Intitule cannot be null or empty.", nameof(intitule));
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Code cannot be null or empty.", nameof(code));
        if (portee == null)
            throw new ArgumentNullException(nameof(portee), "Portee cannot be null.");
        if (string.IsNullOrWhiteSpace(workflow))
            throw new ArgumentException("Workflow cannot be null or empty.", nameof(workflow));

        CheckRule(new CannotCreateRoleWithSameCodeRule(code, roleRepository));

        return new Role(id, intitule, groupe, code, codeTypeActeur, portee, workflow, typedActeur, permissions, isSystemGenerated);
    }


    public void Update(Portee portee, string workflow, string[] groupe, string[] permissions, TypedActeur typedActeur)
    {
        if (string.IsNullOrWhiteSpace(workflow))
            throw new ArgumentException("Workflow cannot be null or empty.", nameof(workflow));

        Portee = portee ?? throw new ArgumentNullException(nameof(portee), "Portee cannot be null.");
        Workflow = workflow;
        TypedActeur = typedActeur;
        Groupe = groupe;
        Permissions = permissions;
    }
}
