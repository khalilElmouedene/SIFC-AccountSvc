namespace Sifc.KeyCloakSvc.Common;
public class AccountUpdatedDto
{
    public string Email { get; set; }
    public string Username { get; set; }
    public string FirstName { get; set; }
    public DateTime UpdatedDate { get; set; } = DateTime.UtcNow;
}