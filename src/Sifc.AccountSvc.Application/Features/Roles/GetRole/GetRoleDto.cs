namespace Sifc.AccountSvc.Application.Features.Roles.GetRole;
public class GetRoleDto
{
    public Guid Id { get; set; }
    public string Intitule { get; set; } = string.Empty;
    public string CodeTypeActeur { get; set; } = string.Empty;
    public string Portee { get; set; } = string.Empty;
    public string Groupe { get; private set; }
    public string Permissions { get; set; }
    public string Workflow { get; set; } = string.Empty;
    public string TypedActeur { get; set; } = string.Empty;
    public DateTimeOffset Created { get; set; }
    public DateTimeOffset? Modified { get; set; } = null;
    public string Code { get; set; } = string.Empty;
    public bool IsSystemGenerated { get; set; }
}
