namespace Sifc.KeyCloakSvc.Services;

public class RoleWithPermissions
{
    public RoleRepresentation Role { get; set; }
    public List<RoleRepresentation> Permissions { get; set; }
}